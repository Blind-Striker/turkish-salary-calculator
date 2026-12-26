using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Static data source for parity test scenarios.
/// AOT-compatible: uses static methods returning IEnumerable{Func{T}}.
/// All scenario data is driven by library providers (no hardcoded values).
/// </summary>
public static partial class ParityScenarios
{
    /// <summary>Calculator instance for accessing providers.</summary>
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create(static config => config.UseEmbeddedResources().WithCustomConstantsProvider(new AngularConstantsProvider()));

    /// <summary>Year parameter provider from calculator.</summary>
    private static readonly IYearParameterProvider YearProvider = Calculator.YearProvider;

    /// <summary>Calculation constants provider from calculator.</summary>
    private static readonly ICalculationConstantsProvider ConstantsProvider = Calculator.ConstantsProvider;

    /// <summary>The last year that the Angular project knows. Raise it when an update of the submodule brings a new year.</summary>
    private const int LatestAngularYear = 2026;

    /// <summary>The years that both sides know.</summary>
    private static IReadOnlyList<int> AvailableYears { get; } = [.. YearProvider.AvailableYears.Where(year => year <= LatestAngularYear)];

    /// <summary>All employee types from provider.</summary>
    private static IReadOnlyList<EmployeeTypeConstant> AllEmployeeTypes => ConstantsProvider.AllEmployeeTypes;

    /// <summary>All AGI options from provider.</summary>
    private static IReadOnlyList<AgiConstant> AllAgiOptions => ConstantsProvider.AllAgiOptions;

    /// <summary>All education types from provider.</summary>
    private static IReadOnlyList<EmployeeEducationTypeConstant> AllEducationTypes => ConstantsProvider.AllEducationTypes;

    /// <summary>Most recent available year.</summary>
    private static int LatestYear => AvailableYears.Max();

    /// <summary>Recent 6 years for testing.</summary>
    private static IEnumerable<int> RecentYears => AvailableYears.OrderByDescending(y => y).Take(6);

    /// <summary>Years where AGI was applicable (discontinued in 2022).</summary>
    private static IEnumerable<int> YearsWithAgi => AvailableYears.Where(y => y <= 2021);

    /// <summary>Years with mid-year minimum wage changes.</summary>
    private static IEnumerable<int> MidYearChangeYears => AvailableYears.Where(y => y is 2022 or 2023);

    /// <summary>Core employee types for focused testing (Standard, Teknokent, ARGE, Employer).</summary>
    private static IEnumerable<EmployeeTypeConstant> CoreEmployeeTypes =>
        AllEmployeeTypes.Where(t => t.Id is 1 or 2 or 3 or 5);

    /// <summary>RnD employee types (those with ResearchAndDevelopmentTaxExemption).</summary>
    private static IEnumerable<EmployeeTypeConstant> RnDEmployeeTypes =>
        AllEmployeeTypes.Where(t => t.ResearchAndDevelopmentTaxExemption);

    /// <summary>Employee types that support the employer discount.</summary>
    private static IEnumerable<EmployeeTypeConstant> Types5746Applicable =>
        AllEmployeeTypes.Where(t => t.EmployerDiscountApplicable);

    /// <summary>
    /// Returns all parity scenarios as Func{ParityScenario} for TUnit's MethodDataSource.
    /// Each scenario is wrapped in Func to ensure fresh instances per test.
    /// </summary>
    /// <returns>Enumerable of scenario factory functions.</returns>
    public static IEnumerable<Func<ParityScenario>> GetAllScenarios()
    {
        return GetAllScenariosCore().Concat(GetAllScenariosFeatures()).Concat(GetAllScenariosComprehensive());
    }

    private static IEnumerable<Func<ParityScenario>> GetAllScenariosCore()
    {
        return WrapScenarios(
            GetBasicYearScenarios(),
            GetEmployeeTypeScenarios(),
            GetCalculationModeScenarios(),
            GetPartialDaysScenarios(),
            GetDisabilityScenarios(),
            GetHighSalaryScenarios(),
            GetRnDScenarios(),
            GetMidYearWageChangeScenarios(),
            GetEveryYearScenarios());
    }

    private static IEnumerable<Func<ParityScenario>> GetAllScenariosFeatures()
    {
        return WrapScenarios(
            GetPensionerScenarios(),
            Get5746DiscountScenarios(),
            GetAgiScenarios(),
            GetEducationExemptionScenarios());
    }

    private static IEnumerable<Func<ParityScenario>> WrapScenarios(params IEnumerable<ParityScenario>[] scenarioSets)
    {
        return scenarioSets.SelectMany(set => set.Select<ParityScenario, Func<ParityScenario>>(s => () => s));
    }

    private static IEnumerable<ParityScenario> GetBasicYearScenarios()
    {
        var standardType = GetEmployeeType(1);

        foreach (var year in RecentYears)
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-30days"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, 50000 TRY, 30 days"),
                year,
                "GROSS_TO_NET",
                employeeTypeId: standardType.Id,
                salaryAmount: 50000m,
                workedDays: 30);
        }
    }

    private static IEnumerable<ParityScenario> GetEmployeeTypeScenarios()
    {
        var year = LatestYear;
        const decimal salary = 50000m;

        foreach (var empType in AllEmployeeTypes)
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-grosstonet-{salary}-30days"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, GrossToNet, {salary} TRY, 30 days"),
                year,
                "GROSS_TO_NET",
                empType.Id,
                salary,
                workedDays: 30);
        }
    }

    private static IEnumerable<ParityScenario> GetCalculationModeScenarios()
    {
        var year = LatestYear;

        var modes = new[]
        {
            ("GROSS_TO_NET", 50000m, "grosstonet"),
            ("NET_TO_GROSS", 35000m, "nettogross"),
            ("TOTAL_TO_GROSS", 80000m, "totaltogross"),
        };

        foreach (var (mode, salary, modeName) in modes)
        {
            foreach (var empType in CoreEmployeeTypes)
            {
                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-{modeName}-{salary}-30days"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, {mode}, {salary} TRY, 30 days"),
                    year,
                    mode,
                    empType.Id,
                    salary,
                    workedDays: 30);
            }
        }
    }

    private static IEnumerable<ParityScenario> GetPartialDaysScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        foreach (var days in new[] { 1, 15, 20 })
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-{days}days"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, 50000 TRY, {days} days"),
                year,
                "GROSS_TO_NET",
                employeeTypeId: standardType.Id,
                salaryAmount: 50000m,
                workedDays: days);

            // The search of the Angular project ends too early for one day and pays 991.67 of the desired 1,166.67 TRY.
            if (days == 1)
            {
                continue;
            }

            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-nettogross-35000-{days}days"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, NetToGross, 35000 TRY, {days} days"),
                year,
                "NET_TO_GROSS",
                employeeTypeId: standardType.Id,
                salaryAmount: 35000m,
                workedDays: days);
        }
    }

    private static IEnumerable<ParityScenario> GetDisabilityScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        // Disability degrees 1, 2, 3 (skip 0 = no disability)
        foreach (var degree in new[] { 1, 2, 3 })
        {
            var disability = ConstantsProvider.GetDisability(degree);
            if (disability is null)
            {
                continue;
            }

            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-disability{degree}"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, 50000 TRY, Disability degree {degree}"),
                year,
                "GROSS_TO_NET",
                employeeTypeId: standardType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                disabilityDegree: degree);
        }
    }

    private static IEnumerable<ParityScenario> GetHighSalaryScenarios()
    {
        var year = LatestYear;
        var standardType = GetEmployeeType(1);

        foreach (var salary in new[] { 100000m, 200000m, 500000m })
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-{salary}-highsalary"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, {salary} TRY (high salary)"),
                year,
                "GROSS_TO_NET",
                employeeTypeId: standardType.Id,
                salaryAmount: salary,
                workedDays: 30);
        }
    }

    private static IEnumerable<ParityScenario> GetRnDScenarios()
    {
        var year = LatestYear;

        // Get a sample education type for exemption rate (Master's degree)
        var mastersDegree = AllEducationTypes.FirstOrDefault(e => e.Id == 4);
        var educationRate = mastersDegree?.ExemptionRate ?? 0.23m;

        foreach (var rndDays in new[] { 10, 15, 20, 30 })
        {
            foreach (var empType in RnDEmployeeTypes.Take(2)) // Teknokent and ARGE
            {
                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-grosstonet-50000-rnd{rndDays}"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, GrossToNet, 50000 TRY, {rndDays} R&D days"),
                    year,
                    "GROSS_TO_NET",
                    employeeTypeId: empType.Id,
                    salaryAmount: 50000m,
                    workedDays: 30,
                    rndDays: rndDays,
                    educationExemptionRate: educationRate);
            }
        }
    }

    /// <summary>
    /// Every parameter of every year: a wage above the SGK ceiling that reaches the highest brackets, and each disability degree.
    /// </summary>
    private static IEnumerable<ParityScenario> GetEveryYearScenarios()
    {
        foreach (var year in AvailableYears)
        {
            var minimumWage = YearProvider.GetParameter(year)!.MinGrossWages.Max(wage => wage.Amount);

            foreach (var (degree, multiple) in new[] { (0, 40), (1, 3), (2, 3), (3, 3) })
            {
                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"every-year-{year}-{multiple}x-disability{degree}"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year}, {multiple} times the minimum wage, disability degree {degree}"),
                    year,
                    "GROSS_TO_NET",
                    employeeTypeId: 1,
                    salaryAmount: minimumWage * multiple,
                    workedDays: 30,
                    disabilityDegree: degree);
            }
        }
    }

    private static IEnumerable<ParityScenario> GetMidYearWageChangeScenarios()
    {
        foreach (var year in MidYearChangeYears)
        {
            foreach (var empType in CoreEmployeeTypes)
            {
                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-grosstonet-50000-midyear"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year} (mid-year change), {empType.Text}, GrossToNet, 50000 TRY"),
                    year,
                    "GROSS_TO_NET",
                    empType.Id,
                    salaryAmount: 50000m,
                    workedDays: 30);

                // Additional modes for employer-related types
                if (empType.Id is 5 or 8 or 9)
                {
                    yield return CreateScenario(
                        string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-nettogross-35000-midyear"),
                        string.Create(CultureInfo.InvariantCulture, $"Year {year} (mid-year change), {empType.Text}, NetToGross, 35000 TRY"),
                        year,
                        "NET_TO_GROSS",
                        empType.Id,
                        salaryAmount: 35000m,
                        workedDays: 30);

                    yield return CreateScenario(
                        string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-totaltogross-80000-midyear"),
                        string.Create(CultureInfo.InvariantCulture, $"Year {year} (mid-year change), {empType.Text}, TotalToGross, 80000 TRY"),
                        year,
                        "TOTAL_TO_GROSS",
                        empType.Id,
                        salaryAmount: 80000m,
                        workedDays: 30);
                }
            }
        }
    }

    private static IEnumerable<ParityScenario> GetPensionerScenarios()
    {
        var year = LatestYear;

        // Test pensioner flag with core employee types
        foreach (var empType in CoreEmployeeTypes)
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-grosstonet-50000-pensioner"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, GrossToNet, 50000 TRY, Pensioner"),
                year,
                "GROSS_TO_NET",
                empType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                isPensioner: true);
        }
    }

    private static IEnumerable<ParityScenario> Get5746DiscountScenarios()
    {
        var year = LatestYear;

        // Test 5746 employer discount for applicable employee types
        foreach (var empType in Types5746Applicable.Take(3))
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{empType.Text.ToLowerInvariant()}-grosstonet-50000-5746discount"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {empType.Text}, GrossToNet, 50000 TRY, 5746 Discount"),
                year,
                "GROSS_TO_NET",
                empType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                applyEmployerDiscount5746: true);
        }
    }

    private static IEnumerable<ParityScenario> GetAgiScenarios()
    {
        // AGI was discontinued in 2022, only test for earlier years
        var yearsToTest = YearsWithAgi.OrderByDescending(y => y).Take(2);
        var agiOptionsToTest = AllAgiOptions.Take(3);

        foreach (var year in yearsToTest)
        {
            foreach (var agi in agiOptionsToTest)
            {
                var standardType = GetEmployeeType(1);
                yield return CreateScenario(
                    string.Create(CultureInfo.InvariantCulture, $"{year}-{standardType.Text.ToLowerInvariant()}-grosstonet-50000-agi{agi.Id}"),
                    string.Create(CultureInfo.InvariantCulture, $"Year {year}, {standardType.Text}, GrossToNet, 50000 TRY, AGI {agi.Text}"),
                    year,
                    "GROSS_TO_NET",
                    standardType.Id,
                    salaryAmount: 50000m,
                    workedDays: 30,
                    agiRate: agi.Rate,
                    isAgiCalculationEnabled: true);
            }
        }
    }

    private static IEnumerable<ParityScenario> GetEducationExemptionScenarios()
    {
        var year = LatestYear;

        // Test education exemption rates for R&D employee types
        var rndType = RnDEmployeeTypes.FirstOrDefault();
        if (rndType is null)
        {
            yield break;
        }

        foreach (var eduType in AllEducationTypes)
        {
            yield return CreateScenario(
                string.Create(CultureInfo.InvariantCulture, $"{year}-{rndType.Text.ToLowerInvariant()}-grosstonet-50000-edu{eduType.Id}"),
                string.Create(CultureInfo.InvariantCulture, $"Year {year}, {rndType.Text}, GrossToNet, 50000 TRY, Education: {eduType.Text}"),
                year,
                "GROSS_TO_NET",
                rndType.Id,
                salaryAmount: 50000m,
                workedDays: 30,
                rndDays: 30,
                educationExemptionRate: eduType.ExemptionRate);
        }
    }

    private static ParityScenario CreateScenario(
        string testId,
        string description,
        int year,
        string calculationMode,
        int employeeTypeId,
        decimal salaryAmount,
        int workedDays,
        int rndDays = 0,
        int disabilityDegree = 0,
        decimal agiRate = 0m,
        decimal educationExemptionRate = 0m,
        bool isPensioner = false,
        bool applyEmployerDiscount5746 = false,
        bool isAgiIncludedNet = false,
        bool isAgiIncludedTax = false,
        bool applyMinWageTaxExemption = true,
        bool isAgiCalculationEnabled = false)
    {
        return new ParityScenario
        {
            TestId = testId,
            Description = description,
            Input = new TestInput
            {
                Year = year,
                CalculationMode = calculationMode,
                EmployeeTypeId = employeeTypeId,
                SalaryAmount = salaryAmount,
                WorkedDays = workedDays,
                ResearchAndDevelopmentWorkedDays = rndDays,
                DisabilityDegree = disabilityDegree,
                AgiRate = agiRate,
                EducationExemptionRate = educationExemptionRate,
                IsPensioner = isPensioner,
                ApplyEmployerDiscount5746 = applyEmployerDiscount5746,
                IsAgiIncludedNet = isAgiIncludedNet,
                IsAgiIncludedTax = isAgiIncludedTax,
                ApplyMinWageTaxExemption = applyMinWageTaxExemption,
                IsAgiCalculationEnabled = isAgiCalculationEnabled,
            },
        };
    }

    private static ParityScenario CreateScenarioWithMonthlyArrays(
        string testId,
        string description,
        int year,
        string calculationMode,
        int employeeTypeId,
        IReadOnlyList<decimal> monthlySalaries,
        IReadOnlyList<int> monthlyWorkedDays,
        IReadOnlyList<int> monthlyRnDDays,
        int disabilityDegree = 0,
        decimal agiRate = 0m,
        decimal educationExemptionRate = 0m,
        bool isPensioner = false,
        bool applyEmployerDiscount5746 = false,
        bool isAgiIncludedNet = false,
        bool isAgiIncludedTax = false,
        bool applyMinWageTaxExemption = true,
        bool isAgiCalculationEnabled = false)
    {
        // Use first non-zero values as the "uniform" fallback values
        var firstNonZeroSalary = monthlySalaries.FirstOrDefault(s => s > 0);
        var firstNonZeroWorkedDays = monthlyWorkedDays.FirstOrDefault(d => d > 0);
        var firstNonZeroRndDays = monthlyRnDDays.FirstOrDefault(d => d > 0);

        return new ParityScenario
        {
            TestId = testId,
            Description = description,
            Input = new TestInput
            {
                Year = year,
                CalculationMode = calculationMode,
                EmployeeTypeId = employeeTypeId,
                // Fallback uniform values (required by TestInput)
                SalaryAmount = firstNonZeroSalary,
                WorkedDays = firstNonZeroWorkedDays,
                ResearchAndDevelopmentWorkedDays = firstNonZeroRndDays,
                // Per-month arrays
                MonthlySalaryAmounts = monthlySalaries,
                MonthlyWorkedDays = monthlyWorkedDays,
                MonthlyRnDDays = monthlyRnDDays,
                // Other settings
                DisabilityDegree = disabilityDegree,
                AgiRate = agiRate,
                EducationExemptionRate = educationExemptionRate,
                IsPensioner = isPensioner,
                ApplyEmployerDiscount5746 = applyEmployerDiscount5746,
                IsAgiIncludedNet = isAgiIncludedNet,
                IsAgiIncludedTax = isAgiIncludedTax,
                ApplyMinWageTaxExemption = applyMinWageTaxExemption,
                IsAgiCalculationEnabled = isAgiCalculationEnabled,
            },
        };
    }

    private static EmployeeTypeConstant GetEmployeeType(int id) =>
        ConstantsProvider.GetEmployeeType(id) ?? throw new InvalidOperationException(string.Create(CultureInfo.InvariantCulture, $"Employee type {id} not found"));
}
