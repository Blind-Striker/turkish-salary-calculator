using System.Globalization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>The scenarios that cross several settings, and the ones that do not start in January.</summary>
public static partial class ParityScenarios
{
    private static IEnumerable<Func<ParityScenario>> GetAllScenariosComprehensive()
    {
        return WrapScenarios(
            GetAllModesAllTypesScenarios(),
            GetMixedDaysRnDScenarios(),
            GetMinWageExemptionOffScenarios(),
            GetCombinationScenarios(),
            GetStressTestScenarios(),
            GetNewHireScenarios());
    }

    /// <summary>
    /// All calculation modes crossed with all employee types.
    /// Tests comprehensive mode/type coverage.
    /// </summary>
    private static IEnumerable<ParityScenario> GetAllModesAllTypesScenarios()
    {
        var year = LatestYear;

        var modes = new[]
        {
            ("NET_TO_GROSS", 40000m, "nettogross"),
            ("TOTAL_TO_GROSS", 90000m, "totaltogross"),
        };

        // Skip types already covered in GetCalculationModeScenarios (core types)
        var nonCoreTypes = AllEmployeeTypes.Where(t => t.Id is not (1 or 2 or 3 or 5));

        foreach (var (mode, salary, modeName) in modes)
        {
            foreach (var empType in nonCoreTypes)
            {
                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-{modeName}-{salary}-allmodes"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, {mode}, {salary} TRY (all modes coverage)"),
                    year,
                    mode,
                    empType.Id,
                    salary,
                    workedDays: 30);
            }
        }
    }

    /// <summary>
    /// Mixed worked days and RnD days combinations for RnD employee types.
    /// Tests partial month scenarios with varying RnD proportions.
    /// </summary>
    private static IEnumerable<ParityScenario> GetMixedDaysRnDScenarios()
    {
        var year = LatestYear;
        var rndType = RnDEmployeeTypes.FirstOrDefault();
        if (rndType is null)
        {
            yield break;
        }

        var mastersDegree = AllEducationTypes.FirstOrDefault(e => e.Id == 4);
        var educationRate = mastersDegree?.ExemptionRate ?? 0.23m;

        // Various worked/RnD combinations
        var daysCombinations = new[]
        {
            (workedDays: 15, rndDays: 10),
            (workedDays: 20, rndDays: 15),
            (workedDays: 25, rndDays: 20),
            (workedDays: 20, rndDays: 5),
            (workedDays: 10, rndDays: 10),
        };

        foreach (var (workedDays, rndDays) in daysCombinations)
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{rndType.Text.ToLowerInvariant()}-grosstonet-50000-{workedDays}w{rndDays}r"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {rndType.Text}, GrossToNet, {workedDays} worked, {rndDays} RnD days"),
                year,
                "GROSS_TO_NET",
                rndType.Id,
                salaryAmount: 50000m,
                workedDays: workedDays,
                rndDays: rndDays,
                educationExemptionRate: educationRate);

            // Also test NetToGross with mixed days
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{rndType.Text.ToLowerInvariant()}-nettogross-35000-{workedDays}w{rndDays}r"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {rndType.Text}, NetToGross, {workedDays} worked, {rndDays} RnD days"),
                year,
                "NET_TO_GROSS",
                rndType.Id,
                salaryAmount: 35000m,
                workedDays: workedDays,
                rndDays: rndDays,
                educationExemptionRate: educationRate);
        }
    }

    /// <summary>
    /// Tests with minimum wage tax exemption disabled.
    /// </summary>
    private static IEnumerable<ParityScenario> GetMinWageExemptionOffScenarios()
    {
        var year = LatestYear;

        foreach (var empType in CoreEmployeeTypes.Take(2))
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-grosstonet-50000-nominwageexemption"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, GrossToNet, 50000 TRY, No MinWage Exemption"),
                year,
                "GROSS_TO_NET",
                empType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                applyMinWageTaxExemption: false);

            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-nettogross-35000-nominwageexemption"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, NetToGross, 35000 TRY, No MinWage Exemption"),
                year,
                "NET_TO_GROSS",
                empType.Id,
                salaryAmount: 35000m,
                workedDays: 30,
                applyMinWageTaxExemption: false);
        }
    }

    /// <summary>
    /// Combination scenarios: multiple flags enabled together.
    /// </summary>
    private static IEnumerable<ParityScenario> GetCombinationScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        // Disability + Pensioner
        foreach (var degree in new[] { 1, 2 })
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-disability{degree}-pensioner"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, Disability {degree} + Pensioner"),
                year,
                "GROSS_TO_NET",
                standardType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                disabilityDegree: degree,
                isPensioner: true);
        }

        // RnD + Disability
        var rndType = RnDEmployeeTypes.FirstOrDefault();
        if (rndType is not null)
        {
            var mastersDegree = AllEducationTypes.FirstOrDefault(e => e.Id == 4);
            var educationRate = mastersDegree?.ExemptionRate ?? 0.23m;

            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{rndType.Text.ToLowerInvariant()}-grosstonet-50000-rnd20-disability1"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {rndType.Text}, RnD 20 days + Disability 1"),
                year,
                "GROSS_TO_NET",
                rndType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                rndDays: 20,
                disabilityDegree: 1,
                educationExemptionRate: educationRate);
        }

        // Pensioner + 5746 Discount
        var type5746 = Types5746Applicable.FirstOrDefault();
        if (type5746 is not null)
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{type5746.Text.ToLowerInvariant()}-grosstonet-50000-pensioner-5746"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {type5746.Text}, Pensioner + 5746 Discount"),
                year,
                "GROSS_TO_NET",
                type5746.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                isPensioner: true,
                applyEmployerDiscount5746: true);
        }

        // Partial days + Pensioner
        yield return CreateScenario(
            string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-15days-pensioner"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, 15 days + Pensioner"),
            year,
            "GROSS_TO_NET",
            standardType.Id,
            salaryAmount: 50000m,
            workedDays: 15,
            isPensioner: true);

        // Disability + No MinWage Exemption
        yield return CreateScenario(
            string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-disability2-nominwage"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, Disability 2 + No MinWage Exemption"),
            year,
            "GROSS_TO_NET",
            standardType.Id,
            salaryAmount: 50000m,
            workedDays: 30,
            disabilityDegree: 2,
            applyMinWageTaxExemption: false);
    }

    /// <summary>
    /// Stress test scenarios with extreme salaries.
    /// Pushes tax brackets, SGK ceiling, and binary search limits.
    /// </summary>
    private static IEnumerable<ParityScenario> GetStressTestScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        var extremeSalaries = new[] { 300_000m, 500_000m, 1_000_000m };
        var modes = new[]
        {
            ("GROSS_TO_NET", "grosstonet"),
            ("NET_TO_GROSS", "nettogross"),
            ("TOTAL_TO_GROSS", "totaltogross"),
        };

        foreach (var salary in extremeSalaries)
        {
            foreach (var (mode, modeName) in modes)
            {
                // Adjust salary for reverse calculations (net/total are lower than gross)
                var adjustedSalary = mode switch
                {
                    "NET_TO_GROSS" => salary * 0.6m, // Approximate net is 60% of gross for high salaries
                    "TOTAL_TO_GROSS" => salary * 1.3m, // Total cost is ~130% of gross
                    _ => salary,
                };

                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-{modeName}-{salary}-stress"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, {mode}, {salary} TRY (stress test)"),
                    year,
                    mode,
                    standardType.Id,
                    adjustedSalary,
                    workedDays: 30);
            }
        }

        // Also test with partial days at extreme salaries
        yield return CreateScenario(
            string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-500000-15days-stress"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, 500K TRY, 15 days (stress)"),
            year,
            "GROSS_TO_NET",
            standardType.Id,
            salaryAmount: 500_000m,
            workedDays: 15);

        // Extreme with disability
        yield return CreateScenario(
            string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-300000-disability1-stress"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, 300K TRY, Disability 1 (stress)"),
            year,
            "GROSS_TO_NET",
            standardType.Id,
            salaryAmount: 300_000m,
            workedDays: 30,
            disabilityDegree: 1);
    }

    /// <summary>
    /// New hire scenarios where employee starts mid-year.
    /// Tests zero salary/worked days for non-working months.
    /// </summary>
    private static IEnumerable<ParityScenario> GetNewHireScenarios()
    {
        return GetNewHireBasicScenarios()
            .Concat(GetNewHireAdvancedScenarios())
            .Concat(GetNewHireReverseModeScenarios());
    }

    private static IEnumerable<ParityScenario> GetNewHireBasicScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        // New hire starting in March
        yield return CreateNewHireScenario(year, standardType.Id, "march-50000",
            "New hire starting March, 50000 TRY", "GROSS_TO_NET", startMonth: 3, salary: 50_000m);

        // New hire starting in July (second half)
        yield return CreateNewHireScenario(year, standardType.Id, "july-60000",
            "New hire starting July, 60000 TRY", "GROSS_TO_NET", startMonth: 7, salary: 60_000m);

        // New hire starting in November (late year)
        yield return CreateNewHireScenario(year, standardType.Id, "november-55000",
            "New hire starting November, 55000 TRY", "GROSS_TO_NET", startMonth: 11, salary: 55_000m);
    }

    private static IEnumerable<ParityScenario> GetNewHireAdvancedScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);
        var teknokentType = GetEmployeeType(2);

        // New hire with partial first month
        yield return CreateScenarioWithMonthlyArrays(
            string.Create(CultureInfo.InvariantCulture, $"{year}-newhire-march-partial"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, New hire starting mid-March (15 days), 50000 TRY"),
            year, "GROSS_TO_NET", standardType.Id,
            [0, 0, 50_000, 50_000, 50_000, 50_000, 50_000, 50_000, 50_000, 50_000, 50_000, 50_000],
            [0, 0, 15, 30, 30, 30, 30, 30, 30, 30, 30, 30],
            [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);

        // New hire with mid-year salary raise
        yield return CreateScenarioWithMonthlyArrays(
            string.Create(CultureInfo.InvariantCulture, $"{year}-newhire-raise"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, New hire April with raise in September, 40K→60K TRY"),
            year, "GROSS_TO_NET", standardType.Id,
            [0, 0, 0, 40_000, 40_000, 40_000, 40_000, 40_000, 60_000, 60_000, 60_000, 60_000],
            [0, 0, 0, 30, 30, 30, 30, 30, 30, 30, 30, 30],
            [0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0]);

        // Teknokent new hire with R&D days
        yield return CreateScenarioWithMonthlyArrays(
            string.Create(CultureInfo.InvariantCulture, $"{year}-newhire-teknokent-may"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, Teknokent new hire starting May, 80000 TRY, 20 R&D days"),
            year, "GROSS_TO_NET", teknokentType.Id,
            [0, 0, 0, 0, 80_000, 80_000, 80_000, 80_000, 80_000, 80_000, 80_000, 80_000],
            [0, 0, 0, 0, 30, 30, 30, 30, 30, 30, 30, 30],
            [0, 0, 0, 0, 20, 20, 20, 20, 20, 20, 20, 20],
            educationExemptionRate: 0.23m);
    }

    private static IEnumerable<ParityScenario> GetNewHireReverseModeScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        // Net to Gross for new hire (binary search with zeros)
        yield return CreateNewHireScenario(year, standardType.Id, "nettogross-june",
            "New hire June, NetToGross 35000 TRY", "NET_TO_GROSS", startMonth: 6, salary: 35_000m);

        // Total to Gross for new hire
        yield return CreateNewHireScenario(year, standardType.Id, "totaltogross-august",
            "New hire August, TotalToGross 90000 TRY", "TOTAL_TO_GROSS", startMonth: 8, salary: 90_000m);
    }

    private static ParityScenario CreateNewHireScenario(
        int year, int employeeTypeId, string testIdSuffix, string description,
        string mode, int startMonth, decimal salary)
    {
        var salaries = Enumerable.Range(1, 12).Select(m => m >= startMonth ? salary : 0m).ToList();
        var workedDays = Enumerable.Range(1, 12).Select(m => m >= startMonth ? 30 : 0).ToList();
        var rndDays = Enumerable.Repeat(0, 12).ToList();

        return CreateScenarioWithMonthlyArrays(
            string.Create(CultureInfo.InvariantCulture, $"{year}-newhire-{testIdSuffix}"),
            string.Create(CultureInfo.InvariantCulture, $"Year {year}, {description}"),
            year, mode, employeeTypeId, salaries, workedDays, rndDays);
    }
}
