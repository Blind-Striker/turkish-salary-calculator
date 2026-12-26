using System.Globalization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The answer key: rule by rule, what the law says. A new edge case is a new row. The expected amount is copied from the
/// source, or computed by hand from the rule beside it.
/// </summary>
public static class LawExamples
{
    /// <summary>The communiqués and the ministry round every step to a kuruş, sometimes up and sometimes down.</summary>
    private const decimal OfficialRounding = 0.03m;

    public static IEnumerable<Func<LawRefusal>> Refusals()
    {
        const string incentives = "Law 4447, provisional article 19: from January 2018, not beyond December 2022";

        foreach (var type in new[] { EmployeeTypeId.Personnel17103, EmployeeTypeId.Personnel27103 })
        {
            yield return () => new LawRefusal(incentives, OnlyIn(2017, 12, 10_000m) with { EmployeeType = type }, ErrorCode.EmployeeTypeNotAvailable);
            yield return () => new LawRefusal(incentives, OnlyIn(2023, 1, 50_000m) with { EmployeeType = type }, ErrorCode.EmployeeTypeNotAvailable);
            yield return () => new LawRefusal(incentives, Year(2026, 60_000m) with { EmployeeType = type }, ErrorCode.EmployeeTypeNotAvailable);
        }

        var nineDays = Year(2026, 0m) with { EmployeeType = EmployeeTypeId.DomesticServices, Months = MonthlyInput.Uniform(60_000m, workedDays: 9) };
        yield return () => new LawRefusal("Law 5510, additional article 9: under ten days another premium applies", nineDays, ErrorCode.InvalidWorkedDays);
    }

    public static IEnumerable<Func<LawExample>> All()
        => new[] { OfficialTables(), EmployerRates(), RnDWageCap(), AdditionalAgi(), AgiByFamily(), Teknokent(), EducationBeforeMarch2016(), Incentives(), PartMonths() }
            .SelectMany(static rows => rows)
            .Select<LawExample, Func<LawExample>>(static row => () => row);

    /// <summary>What the state publishes for every year: tariff, disability deduction, minimum wage and SGK ceiling.</summary>
    private static IEnumerable<LawExample> OfficialTables()
    {
        foreach (var official in OfficialYear.All)
        {
            // A company owner pays no premiums, so the wage is the tax base. Every month fills exactly one bracket, and the
            // taxes so far must be what the tariff states.
            var widths = official.Tariff.Select((bracket, i) => bracket.Limit - (i == 0 ? 0m : official.Tariff[i - 1].Limit)).Append(100_000m).ToList();
            var owner = Year(official.Year, 0m) with
            {
                EmployeeType = EmployeeTypeId.Employer,
                Months = [.. MonthsOfYear.AllMonths.Select((month, i) => new MonthlyInput(month, i < widths.Count ? widths[i] : 0m))],
            };

            for (var i = 0; i < official.Tariff.Length; i++)
            {
                yield return IncomeTax("Income Tax Law, article 103", owner, i + 1, official.Tariff[i].Tax - (i == 0 ? 0m : official.Tariff[i - 1].Tax));
            }

            yield return IncomeTax("Income Tax Law, article 103", owner, widths.Count, 100_000m * official.TopRate);

            foreach (var (month, minimum, ceiling) in official.Wages)
            {
                yield return new LawExample("Law 5510, article 82", Year(official.Year, 1m), month, "minimum wage", static breakdown => breakdown.CalculatedGrossSalary, minimum);
                yield return new LawExample("Law 5510, article 82", Year(official.Year, 1_000_000m), month, "SGK ceiling", static breakdown => breakdown.SgkBase, ceiling);
            }

            for (var degree = 1; degree <= official.Disability.Length; degree++)
            {
                var disabled = Year(official.Year, official.Wages[0].Ceiling) with { Disability = DisabilityDegreeId.FromDegree(degree) };
                yield return new LawExample(
                    string.Create(CultureInfo.InvariantCulture, $"Income Tax Law, article 31, degree {degree}"),
                    disabled,
                    1,
                    "tax base",
                    static breakdown => breakdown.IncomeTaxBase,
                    (official.Wages[0].Ceiling * 0.85m) - official.Disability[degree - 1]);
            }
        }
    }

    /// <summary>The employer's premium on both sides of every change, on a wage of 50,000 TRY (10,000 TRY in 2016).</summary>
    private static IEnumerable<LawExample> EmployerRates()
    {
        const string sgk = "Law 5510, articles 30 and 81, as changed by laws 7524, 7538 and 7566";

        (int Year, int Month, decimal Sgk, decimal Pensioner, decimal Manufacturing, decimal Other)[] periods =
        [
            (2016, 1, 20.5m, 24.5m, 15.5m, 15.5m),
            (2024, 8, 20.5m, 24.5m, 15.5m, 15.5m),
            (2024, 9, 20.75m, 24.75m, 15.75m, 15.75m),
            (2025, 1, 20.75m, 24.75m, 15.75m, 15.75m),
            (2025, 2, 20.75m, 24.75m, 15.75m, 16.75m),
            (2025, 12, 20.75m, 24.75m, 15.75m, 16.75m),
            (2026, 1, 21.75m, 24.75m, 16.75m, 19.75m),
        ];

        foreach (var period in periods)
        {
            var gross = period.Year == 2016 ? 10_000m : 50_000m;
            var standard = Year(period.Year, gross);

            yield return EmployerSgk(sgk, standard, period.Month, gross * period.Sgk / 100m);
            yield return EmployerSgk(sgk + ", pensioner", standard with { IsPensioner = true }, period.Month, gross * period.Pensioner / 100m);
            yield return EmployerSgk(sgk + ", manufacturing", standard with { EmployerDiscount = EmployerSector.Manufacturing }, period.Month, gross * period.Manufacturing / 100m);
            yield return EmployerSgk(sgk + ", other sectors", standard with { EmployerDiscount = EmployerSector.Other }, period.Month, gross * period.Other / 100m);
            yield return EmployerSgk("Law 5746, article 3(3): half of the premium", RnD(EmployeeTypeId.RnD5746, period.Year, gross, 30), period.Month, gross * period.Sgk / 200m);
            yield return new LawExample(sgk + ", pensioner", standard with { IsPensioner = true }, period.Month, "unemployment insurance", static month => month.EmployerUnemploymentInsuranceDeduction, 0m);
        }

        // The state pays half also in the period that starts with the R&D wage cap.
        yield return EmployerSgk("Law 5746, article 3(3): half of the premium", RnD(EmployeeTypeId.RnD5746, 2025, 50_000m, 30), 7, 5_187.50m);
        yield return EmployerSgk("Law 5746, article 3(3): half of the premium", RnD(EmployeeTypeId.RnD5746, 2025, 50_000m, 30), 8, 5_187.50m);
    }

    /// <summary>Communiqué 331, example 1: the first wage of the year is 1,400,000 TRY. The rule starts with August 2025.</summary>
    private static IEnumerable<LawExample> RnDWageCap()
    {
        const string source = "Income Tax Communiqué 331, example 1";

        yield return PayableIncomeTax(source + ", one month before the rule", OnlyRnDIn(7), 7, 0m);
        yield return PayableIncomeTax(source, OnlyRnDIn(8), 8, 102_900.93m);

        static SalaryCalculationRequest OnlyRnDIn(int month) => OnlyIn(2025, month, 1_400_000m, rndDays: 30) with { EmployeeType = EmployeeTypeId.Teknokent4691 };
    }

    /// <summary>AGI makes up a net wage that the brackets push below the minimum wage.</summary>
    private static IEnumerable<LawExample> AdditionalAgi()
    {
        const string c294 = "Income Tax Communiqué 294 (2016)";
        const string c299 = "Income Tax Communiqué 299 (2017)";
        const string c303 = "Income Tax Communiqué 303 (2018)";
        const string ministry = "Net minimum wage of the Ministry of Labour";

        var single = AgiSettings.Unmarried();
        var oneChild = AgiSettings.MarriedSpouseNotWorking(1);
        var threeChildren = AgiSettings.MarriedSpouseNotWorking(3);

        yield return FinalNet(c294 + ", example 1", Year(2016, 1_647m, single), 1, 1_300.99m);
        yield return FinalNet(c294 + ", example 1", Year(2016, 1_647m, single), 10, 1_300.99m);
        yield return FinalNet(c294 + ", example 2", Year(2016, 1_647m, oneChild), 1, 1_344.22m);
        yield return FinalNet(c294 + ", example 2", Year(2016, 1_647m, oneChild), 10, 1_300.99m);
        yield return FinalNet(c294 + ", example 3", Year(2016, 1_700m, AgiSettings.MarriedSpouseWorking()), 1, 1_338.88m);
        yield return FinalNet(c294 + ", example 3", Year(2016, 1_700m, AgiSettings.MarriedSpouseWorking()), 10, 1_300.99m);
        yield return FinalNet(c294 + ", example 4", Year(2016, 1_647m, threeChildren), 1, 1_387.45m);
        yield return FinalNet(c294 + ", example 4", Year(2016, 1_647m, threeChildren), 10, 1_317.45m);
        yield return FinalNet(c299, Year(2017, 1_777.50m, single), 9, 1_404.06m);
        yield return FinalNet(c299, Year(2017, 1_777.50m, single), 11, 1_404.06m);
        yield return FinalNet(c303 + ", example 13", Year(2018, 2_029.50m, single), 9, 1_603.12m);
        yield return FinalNet(c303 + ", example 13", Year(2018, 2_029.50m, single), 12, 1_603.12m);
        yield return FinalNet(c303 + ", example 14", Year(2018, 2_029.50m, oneChild), 1, 1_656.40m);
        yield return FinalNet(c303 + ", example 14", Year(2018, 2_029.50m, oneChild), 12, 1_603.12m);
        yield return FinalNet(c303 + ", example 15", Year(2018, 2_029.50m, threeChildren), 1, 1_709.67m);
        yield return FinalNet(c303 + ", example 15", Year(2018, 2_029.50m, threeChildren), 9, 1_673.39m);
        yield return FinalNet(c303 + ", example 15", Year(2018, 2_029.50m, threeChildren), 12, 1_623.42m);
        yield return FinalNet(ministry, Year(2019, 2_558.40m, single), 12, 2_020.90m);
        yield return FinalNet(ministry, Year(2020, 2_943m, single), 12, 2_324.70m);
        yield return FinalNet(ministry, Year(2021, 3_577.50m, single), 12, 2_825.90m);

        // In 2016 and 2017 only the last months are covered. Earlier high wages push September 2016 and August 2017 into a higher
        // bracket: 1,647 and 1,777.50 pay the ordinary 20 % and 27 %, with an AGI of 123.53 and 133.31.
        var cutInSeptember2016 = MonthlyInput.FillForward((MonthsOfYear.January, 2_500m), (MonthsOfYear.September, 1_647m)).Value;
        yield return FinalNet(c294 + ", article 1", Year(2016, 0m, single) with { Months = cutInSeptember2016 }, 9, 1_230.99m);
        yield return FinalNet(c294 + ", article 1", Year(2016, 0m, single) with { Months = cutInSeptember2016 }, 10, 1_300.99m);
        var cutInAugust2017 = MonthlyInput.FillForward((MonthsOfYear.January, 10_000m), (MonthsOfYear.August, 1_777.50m)).Value;
        yield return FinalNet(c299 + ", article 1", Year(2017, 0m, single) with { Months = cutInAugust2017 }, 8, 1_222.76m);
        yield return FinalNet(c299 + ", article 1", Year(2017, 0m, single) with { Months = cutInAugust2017 }, 9, 1_404.06m);

        // Article 14(8): nothing is made up when days without pay are the reason.
        var leaveInDecember = MonthlyInput.FillForward((MonthsOfYear.January, 2_029.50m, 30, 0), (MonthsOfYear.December, 2_029.50m, 20, 0)).Value;
        yield return Agi(c303 + ", article 14(8)", Year(2018, 0m, single) with { Months = leaveInDecember }, 12, 152.21m);

        // A wage that was higher before does not matter: neither one that was cut, nor one that was free of tax.
        var cutInAugust = MonthlyInput.FillForward((MonthsOfYear.January, 3_577.51m), (MonthsOfYear.August, 3_577.50m)).Value;
        yield return FinalNet(ministry, Year(2021, 0m, single) with { Months = cutInAugust }, 12, 2_825.90m);
        var teknokentInJanuary = MonthlyInput.FillForward((MonthsOfYear.January, 10_000m, 30, 30), (MonthsOfYear.February, 3_577.50m, 30, 0)).Value;
        yield return FinalNet(ministry, Year(2021, 0m, single) with { Months = teknokentInJanuary, EmployeeType = EmployeeTypeId.Teknokent4691 }, 12, 2_825.90m);

        // The wish for the net minimum wage is met by the gross minimum wage in every month, not by a higher one.
        var netMinimumWage = Year(2021, 2_825.90m, single) with { Mode = CalculationMode.NetToGross, IsAgiIncludedInNet = true };
        yield return new LawExample(ministry, netMinimumWage, 12, "gross", static month => month.CalculatedGrossSalary, 3_577.50m);

        // One kuruş more is a real wish: (2,825.91 - 268.3125 AGI) / (85 % x 80 % - 0.759 %) in the second bracket.
        var oneKurusMore = netMinimumWage with { Months = MonthlyInput.Uniform(2_825.91m) };
        yield return new LawExample(ministry + " and one kuruş", oneKurusMore, 12, "gross", static month => month.CalculatedGrossSalary, 3_803.63m);

        var netMinimumWage2016 = netMinimumWage with { Year = 2016, Months = MonthlyInput.Uniform(1_300.99m) };
        yield return new LawExample(c294, netMinimumWage2016, 12, "gross", static month => month.CalculatedGrossSalary, 1_647m);
    }

    /// <summary>50 % for the employee, 10 % for a spouse without income, 7.5 % for each of two children, 10 % for the third, 5 % for others, at most 85 %.</summary>
    private static IEnumerable<LawExample> AgiByFamily()
    {
        const string source = "AGI table of the Revenue Administration (2021)";

        (AgiSettings Family, decimal Amount)[] table =
        [
            (AgiSettings.Unmarried(), 268.31m),
            (AgiSettings.Unmarried(1), 308.56m),
            (AgiSettings.Unmarried(3), 402.47m),
            (AgiSettings.MarriedSpouseWorking(), 268.31m),
            (AgiSettings.MarriedSpouseWorking(1), 308.56m),
            (AgiSettings.MarriedSpouseWorking(2), 348.81m),
            (AgiSettings.MarriedSpouseWorking(3), 402.47m),
            (AgiSettings.MarriedSpouseWorking(4), 429.30m),
            (AgiSettings.MarriedSpouseWorking(5), 456.13m),
            (AgiSettings.MarriedSpouseWorking(7), 456.13m),
            (AgiSettings.MarriedSpouseNotWorking(), 321.98m),
            (AgiSettings.MarriedSpouseNotWorking(1), 362.22m),
            (AgiSettings.MarriedSpouseNotWorking(2), 402.47m),
            (AgiSettings.MarriedSpouseNotWorking(3), 456.13m),
            (AgiSettings.MarriedSpouseNotWorking(6), 456.13m),
        ];

        return table.Select(static row => Agi(string.Create(CultureInfo.InvariantCulture, $"{source}, {row.Family.SpouseStatus} with {row.Family.NumberOfChildren} children"), Year(2021, 10_000m, row.Family), 1, row.Amount));
    }

    /// <summary>Law 4691: until 2 February 2021 the wage for R&amp;D is free of tax for the employee. Since Law 7263 the employer keeps the tax.</summary>
    private static IEnumerable<LawExample> Teknokent()
    {
        const string law = "Law 4691, provisional article 2, before Law 7263";
        var fullYear2020 = RnD(EmployeeTypeId.Teknokent4691, 2020, 10_000m, 30);

        // 8,000 / 85 %: the employee pays only the premiums.
        yield return new LawExample(
            "PwC, Celal Özcan, gross-up of teknopark wages (2020)",
            RnD(EmployeeTypeId.Teknokent4691, 2020, 8_000m, 30) with { Mode = CalculationMode.NetToGross },
            1,
            "gross",
            static month => month.CalculatedGrossSalary,
            9_411.76m);
        yield return Net(law, fullYear2020, 12, 8_500m);
        yield return IncomeTax(law, fullYear2020, 12, 0m);
        yield return StampTax(law, fullYear2020, 12, 0m);
        yield return Net(law, RnD(EmployeeTypeId.EmployerTeknokent4691, 2020, 10_000m, 30), 12, 10_000m);

        // Half of the days: half of the base of 8,500 is taxed with 15 %, and half of 10,000 with 0.759 %.
        yield return IncomeTax(law, RnD(EmployeeTypeId.Teknokent4691, 2020, 10_000m, 15), 1, 637.50m);
        yield return StampTax(law, RnD(EmployeeTypeId.Teknokent4691, 2020, 10_000m, 15), 1, 37.95m);

        // The other half is an ordinary wage: its tax goes to the state, and the disability deduction lowers it (1,400 in 2020).
        yield return PayableIncomeTax(law, RnD(EmployeeTypeId.Teknokent4691, 2020, 10_000m, 15), 1, 637.50m);
        yield return IncomeTax(law + ", disabled", RnD(EmployeeTypeId.Teknokent4691, 2020, 10_000m, 15) with { Disability = DisabilityDegreeId.First }, 1, 427.50m);

        // The free wage of January 2021 is not in the base of February, and from February on the employee pays the tax.
        var year2021 = RnD(EmployeeTypeId.Teknokent4691, 2021, 10_000m, 30);
        yield return Net(law, year2021, 1, 8_500m);
        yield return new LawExample("Law 7263, article 7", year2021, 2, "cumulative base", static month => month.CumulativeIncomeTaxBase, 8_500m);
        yield return IncomeTax("Law 7263, article 7", year2021, 2, 1_275m);
        yield return IncomeTaxIncentive("Law 7263, article 7", year2021, 2, 1_275m);
    }

    /// <summary>Law 5746 before Law 6676: 90 % for a doctorate and 80 % for everybody else, until February 2016. The tax of 10,000 TRY is 1,275 TRY.</summary>
    private static IEnumerable<LawExample> EducationBeforeMarch2016()
    {
        const string law = "Law 5746, article 3(2)";
        var doctorate = RnD(EmployeeTypeId.RnD5746, 2016, 10_000m, 30) with { RnD = RnDSettings.Doctorate() };
        var masters = doctorate with { RnD = RnDSettings.MastersOrFundamentalSciencesBachelors() };
        var scienceMasters = doctorate with { RnD = RnDSettings.FundamentalSciencesMasters() };
        var other = doctorate with { RnD = RnDSettings.Other() };

        yield return IncomeTaxIncentive(law + ", doctorate", doctorate, 1, 1_147.50m);
        yield return IncomeTaxIncentive(law + ", master's", masters, 1, 1_020m);
        yield return IncomeTaxIncentive(law + ", master's in fundamental sciences", scienceMasters, 1, 1_020m);
        yield return IncomeTaxIncentive(law + ", other", other, 1, 1_020m);

        // The stamp tax that is not charged stays with the employer: it is still between the net wage and the gross wage.
        yield return new LawExample(
            "SGK Circular 2020/20, section 9.1, example 1",
            RnD(EmployeeTypeId.RnD5746, 2020, 8_000m, 30) with { Mode = CalculationMode.NetToGross },
            1,
            "gross",
            static month => month.CalculatedGrossSalary,
            11_190.22m);

        // February still has the old rates. It taxes 4,100 with 15 % and 4,400 with 20 %: 1,495.
        yield return IncomeTaxIncentive(law + ", doctorate", doctorate, 2, 1_345.50m);
        yield return IncomeTaxIncentive(law + ", master's in fundamental sciences", scienceMasters, 2, 1_196m);

        // March taxes 8,500 on top of 17,000, all of it with 20 %: 1,700.
        yield return IncomeTaxIncentive(law + " as changed by Law 6676, doctorate", doctorate, 3, 1_615m);
        yield return IncomeTaxIncentive(law + " as changed by Law 6676, master's", masters, 3, 1_530m);
        yield return IncomeTaxIncentive(law + " as changed by Law 6676, master's in fundamental sciences", scienceMasters, 3, 1_615m);
        yield return IncomeTaxIncentive(law + " as changed by Law 6676, other", other, 3, 1_360m);
    }

    private static IEnumerable<LawExample> Incentives()
    {
        const string law = "Law 4447, provisional articles 19 and 21";

        // 27103 at the minimum wage of 2020: 37.5 % premiums, and the income tax after AGI and the stamp tax.
        var law27103 = Year(2020, 2_943m, AgiSettings.Unmarried()) with { EmployeeType = EmployeeTypeId.Personnel27103 };
        yield return SgkSupport(law + ", 27103", law27103, 1, 1_103.63m);
        yield return IncomeTaxIncentive(law + ", 27103", law27103, 1, 154.51m);
        yield return new LawExample(law + ", 27103", law27103, 1, "stamp tax incentive", static month => month.EmployerStampTaxExemption, 22.34m);

        // A working pensioner is not supported, so nothing is left of the three amounts.
        var pensioner = law27103 with { IsPensioner = true };
        yield return SgkSupport(law + ", 27103, pensioner", pensioner, 1, 0m);
        yield return IncomeTaxIncentive(law + ", 27103, pensioner", pensioner, 1, 0m);
        yield return new LawExample(law + ", 27103, pensioner", pensioner, 1, "stamp tax incentive", static month => month.EmployerStampTaxExemption, 0m);

        // 17103: the support is at most one gross minimum wage, and 37.5 % of a wage that is too low for that.
        yield return SgkSupport(law + ", 17103", Year(2020, 10_000m) with { EmployeeType = EmployeeTypeId.Personnel17103 }, 1, 2_943m);
        yield return SgkSupport(law + ", 17103", Year(2020, 5_000m) with { EmployeeType = EmployeeTypeId.Personnel17103 }, 1, 1_875m);

        // The first and the last month of both incentives: the premiums of the minimum wage are 37.5 %.
        foreach (var type in new[] { EmployeeTypeId.Personnel17103, EmployeeTypeId.Personnel27103 })
        {
            yield return SgkSupport(law, OnlyIn(2018, 1, 2_029.50m) with { EmployeeType = type }, 1, 761.06m);
            yield return SgkSupport(law, OnlyIn(2022, 12, 6_471m) with { EmployeeType = type }, 12, 2_426.63m);
        }

        // 6111: the whole employer share, 21.75 % in 2026.
        yield return SgkSupport("Law 4447, provisional article 10 (6111)", Year(2026, 60_000m) with { EmployeeType = EmployeeTypeId.Law6111 }, 1, 13_050m);

        // Domestic work of ten days and more: premiums, but neither income tax nor stamp tax. 20 of 30 days of 60,000.
        var domestic = Year(2026, 60_000m) with { EmployeeType = EmployeeTypeId.DomesticServices, Months = MonthlyInput.Uniform(60_000m, workedDays: 20) };
        yield return EmployerSgk("Law 5510, additional article 9, ten days", domestic with { Months = MonthlyInput.Uniform(60_000m, workedDays: 10) }, 1, 4_350m);
        yield return Net("Law 193, article 23(6), domestic work", domestic, 1, 34_000m);
        yield return new LawExample("Law 5510, additional article 9, domestic work", domestic, 1, "total cost", static month => month.EmployerTotalCost, 49_500m);
    }

    /// <summary>
    /// Months with unpaid days. Written from the law on 26 December 2026 by somebody who had not seen this library.
    /// </summary>
    private static IEnumerable<LawExample> PartMonths()
    {
        const string disability = "Income Tax Communiqué 203, section I: a monthly wage gets the whole monthly deduction, for a part of a month too";
        const string ceiling = "Law 5510, article 82, by days";
        const string exemption = "Income Tax Communiqué 319, for a part month too";
        const string law = "Law 4447, provisional articles 19 and 21, by days";
        var single = AgiSettings.Unmarried();

        // 3,000 for 15 of 30 days, minus 15 %, minus the whole 460 of the second degree. 4,800 for 12 days, minus the whole 1,500 of the first.
        var second = OnlyIn(2016, 1, 6_000m, workedDays: 15) with { Disability = DisabilityDegreeId.Second, Agi = single };
        var first = OnlyIn(2021, 1, 12_000m, workedDays: 12) with { Disability = DisabilityDegreeId.First, Agi = single };
        yield return new LawExample(disability, second, 1, "tax base", static month => month.IncomeTaxBase, 2_090m);
        yield return FinalNet(disability, second, 1, 2_337.26m);
        yield return new LawExample(disability, first, 1, "tax base", static month => month.IncomeTaxBase, 2_580m);
        yield return FinalNet(disability + "; hesaplama.net says the same", first, 1, 3_924.88m);

        // 1,200 for three days: the deduction is higher than what is left after the premiums, so no tax and no AGI.
        var threeDays = OnlyIn(2021, 1, 12_000m, workedDays: 3) with { Disability = DisabilityDegreeId.First, Agi = single };
        yield return new LawExample(disability, threeDays, 1, "tax base", static month => month.IncomeTaxBase, 0m);
        yield return FinalNet(disability, threeDays, 1, 1_010.89m);

        // The ceiling of 15 days in 2016 is 5,352.75 and of 12 days in 2022 15,012. Below it and above it.
        yield return FinalNet(ceiling, OnlyIn(2016, 1, 10_500m, workedDays: 15) with { Agi = single }, 1, 3_876.80m);
        yield return FinalNet(ceiling, OnlyIn(2016, 1, 10_800m, workedDays: 15) with { Agi = single }, 1, 3_990.06m);
        yield return FinalNet(ceiling, OnlyIn(2022, 1, 39_000m, workedDays: 12), 1, 11_903.56m);

        // 3,600 for 12 days of 2022 is below the minimum wage of a full month, and the whole tax is exempt.
        yield return FinalNet(exemption, OnlyIn(2022, 1, 9_000m, workedDays: 12), 1, 3_060m);

        // 17103: at most the minimum wage of the days, 1,353 for 20 and 676.50 for 10; 37.5 % of a lower wage. 27103: 37.5 % of that minimum wage.
        yield return SgkSupport(law + ", 17103", OnlyIn(2018, 1, 9_000m, workedDays: 20) with { EmployeeType = EmployeeTypeId.Personnel17103, Agi = single }, 1, 1_353m);
        yield return SgkSupport(law + ", 17103", OnlyIn(2018, 1, 4_800m, workedDays: 10) with { EmployeeType = EmployeeTypeId.Personnel17103, Agi = single }, 1, 600m);
        yield return SgkSupport(law + ", 27103", OnlyIn(2018, 1, 9_000m, workedDays: 20) with { EmployeeType = EmployeeTypeId.Personnel27103, Agi = single }, 1, 507.38m);
        yield return IncomeTaxIncentive(law + ", 27103", OnlyIn(2018, 1, 9_000m, workedDays: 20) with { EmployeeType = EmployeeTypeId.Personnel27103, Agi = single }, 1, 20.30m);
        yield return IncomeTaxIncentive(law + ", 27103", OnlyIn(2018, 1, 4_800m, workedDays: 10) with { EmployeeType = EmployeeTypeId.Personnel27103, Agi = single }, 1, 0m);

        // All 15 worked days are R&D days, so the whole wage of 6,000 is free of tax for the employee.
        var teknokent = OnlyIn(2021, 1, 12_000m, rndDays: 15, workedDays: 15) with { EmployeeType = EmployeeTypeId.Teknokent4691 };
        yield return IncomeTax("Law 4691, provisional article 2, before Law 7263, by days", teknokent, 1, 0m);
        yield return Net("Law 4691, provisional article 2, before Law 7263, by days", teknokent, 1, 5_100m);
    }

    private static SalaryCalculationRequest Year(int year, decimal gross, AgiSettings? agi = null)
        => new(CalculationMode.GrossToNet, year, MonthlyInput.Uniform(gross), Agi: agi);

    /// <summary>Somebody who works in one month of the year only.</summary>
    private static SalaryCalculationRequest OnlyIn(int year, int month, decimal gross, int rndDays = 0, int workedDays = 30) => Year(year, 0m) with
    {
        Months = [.. MonthsOfYear.AllMonths.Select(each => each.Number == month ? new MonthlyInput(each, gross, workedDays, rndDays) : new MonthlyInput(each, 0m, 0))],
    };

    private static SalaryCalculationRequest RnD(EmployeeTypeId type, int year, decimal gross, int rndDays)
        => new(CalculationMode.GrossToNet, year, MonthlyInput.Uniform(gross, workedDays: 30, rndDays: rndDays), type);

    private static LawExample FinalNet(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "net with AGI", static breakdown => breakdown.FinalNetSalary, expected, OfficialRounding);

    private static LawExample Net(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "net", static breakdown => breakdown.NetSalary, expected);

    private static LawExample Agi(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "AGI", static breakdown => breakdown.AgiAmount, expected);

    private static LawExample IncomeTax(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "income tax", static breakdown => breakdown.EmployeeIncomeTax, expected);

    private static LawExample StampTax(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "stamp tax", static breakdown => breakdown.StampTax, expected);

    private static LawExample IncomeTaxIncentive(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "income tax incentive", static breakdown => breakdown.EmployerIncomeTaxExemptionAmount, expected);

    private static LawExample PayableIncomeTax(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "payable income tax", static breakdown => breakdown.EmployerFinalIncomeTax, expected);

    private static LawExample EmployerSgk(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "employer SGK", static breakdown => breakdown.EmployerFinalSgkDeduction, expected);

    private static LawExample SgkSupport(string source, SalaryCalculationRequest request, int month, decimal expected)
        => new(source, request, month, "premium support", static breakdown => breakdown.TotalSgkExemption, expected);
}
