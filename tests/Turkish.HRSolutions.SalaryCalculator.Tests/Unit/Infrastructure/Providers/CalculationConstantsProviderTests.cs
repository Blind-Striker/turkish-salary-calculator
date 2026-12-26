using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Providers;

public sealed class CalculationConstantsProviderTests
{
    private const string ValidJson = """
                                     {
                                       "CALCULATION_CONSTANTS": {
                                         "monthDayCount": 30,
                                         "stampTaxRate": 0.00759, "additionalAgi": [], "teknokentWagesExemptUntil": null,
                                         "employee": {
                                           "SGKDeductionRate": 0.14,
                                           "SGDPDeductionRate": 0.075,
                                           "unemploymentInsuranceRate": 0.01,
                                           "pensionerUnemploymentInsuranceRate": 0
                                         },
                                         "employer": [
                                           {
                                             "startYear": 2016,
                                             "startMonth": 1,
                                             "SGKDeductionRate": 0.205,
                                             "SGDPDeductionRate": 0.245,
                                             "manufacturingDiscount": 0.05,
                                             "otherSectorsDiscount": 0.05,
                                             "unemploymentInsuranceRate": 0.02,
                                             "pensionerUnemploymentInsuranceRate": 0,
                                             "SGK5746AdditionalDiscount": 0.5,
                                             "RnDWageCap": null
                                           }
                                         ]
                                       },
                                       "EMPLOYEE_EDUCATION_TYPES": [],
                                       "DISABILITY_OPTIONS": [],
                                       "EMPLOYEE_TYPES": [],
                                       "AGI_OPTIONS": []
                                     }
                                     """;

    [Test]
    public async Task Embedded_Should_Contain_The_Constants_And_Every_Type()
    {
        var provider = CalculationConstantsProvider.Embedded;

        await Assert.That(provider.LoadErrors).IsEmpty();
        await Assert.That(provider.Constants.MonthDayCount).IsEqualTo(30);
        await Assert.That(provider.AllEmployeeTypes).IsNotEmpty();
        await Assert.That(provider.AllEducationTypes).IsNotEmpty();
        await Assert.That(provider.GetEmployeeType(EmployeeTypeId.Standard)!.Id).IsEqualTo(1);
        await Assert.That(provider.GetDisability(DisabilityDegreeId.Second)!.Degree).IsEqualTo(2);
        await Assert.That(provider.GetEducationType(EducationTypeId.Doctorate)!.ExemptionRate).IsEqualTo(0.95m);
        await Assert.That(provider.GetAgi(provider.AllAgiOptions[0].Id)).IsEqualTo(provider.AllAgiOptions[0]);
    }

    [Test]
    [Arguments(2016, 1, 0.205, 0.245, 0.05, 0.05)]
    [Arguments(2024, 8, 0.205, 0.245, 0.05, 0.05)]
    [Arguments(2024, 9, 0.2075, 0.2475, 0.05, 0.05)]
    [Arguments(2025, 1, 0.2075, 0.2475, 0.05, 0.05)]
    [Arguments(2025, 2, 0.2075, 0.2475, 0.05, 0.04)]
    [Arguments(2025, 12, 0.2075, 0.2475, 0.05, 0.04)]
    [Arguments(2026, 1, 0.2175, 0.2475, 0.05, 0.02)]
    [Arguments(2026, 12, 0.2175, 0.2475, 0.05, 0.02)]
    public async Task Embedded_Should_Have_The_Employer_Rates_Of_The_Law(int year, int month, decimal sgk, decimal sgdp, decimal manufacturing, decimal other)
    {
        // Law 5510, articles 30 and 81, as changed by laws 7524, 7538 and 7566; SGK Circular 2026/1.
        var employer = CalculationConstantsProvider.Embedded.Constants.FindEmployer(PayrollMonth.From(year, month))!;

        await Assert.That(employer.SgkDeductionRate).IsEqualTo(sgk);
        await Assert.That(employer.SgdpDeductionRate).IsEqualTo(sgdp);
        await Assert.That(employer.Discount(EmployerSector.Manufacturing)).IsEqualTo(manufacturing);
        await Assert.That(employer.Discount(EmployerSector.Other)).IsEqualTo(other);
    }

    [Test]
    [Arguments(2025, 7, null)]
    [Arguments(2025, 8, 40)]
    [Arguments(2026, 1, 40)]
    public async Task Embedded_Should_Cap_RnDWages_Since_August2025(int year, int month, int? cap)
    {
        // Law 7555; Official Gazette 33007, 4 September 2025, for payments from 1 August 2025.
        await Assert.That(CalculationConstantsProvider.Embedded.Constants.FindEmployer(PayrollMonth.From(year, month))!.RnDWageCap).IsEqualTo(cap);
    }

    [Test]
    public async Task FromFile_Should_RefuseEmployerPeriods_When_TheLatestIsNotFirst()
    {
        const string later = """{ "startYear": 2027, "startMonth": 1, "SGKDeductionRate": 0.3, "SGDPDeductionRate": 0.3, "manufacturingDiscount": 0, "otherSectorsDiscount": 0, "unemploymentInsuranceRate": 0.02, "pensionerUnemploymentInsuranceRate": 0, "SGK5746AdditionalDiscount": 0.5, "RnDWageCap": 40 }""";
        using var file = await TemporaryFile.CreateAsync(ValidJson.Replace("null\n", "null\n }, " + later[..^1] + "\n", StringComparison.Ordinal));

        var error = await Assert.That(CalculationConstantsProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Message).Contains("latest period");
    }

    [Test]
    public async Task FromFile_Should_ReadTheFile_When_ItIsValid()
    {
        using var file = await TemporaryFile.CreateAsync(ValidJson);
        var provider = CalculationConstantsProvider.FromFile(file.Path);

        await Assert.That(provider.LoadErrors).IsEmpty();
        await Assert.That(provider.Constants.Employer[0].SgkDeductionRate).IsEqualTo(0.205m);
    }

    [Test]
    [Arguments("[ null ]", "without a value")]
    [Arguments("""[ { "id": 1, "degree": 1, "text": "a" }, { "id": 2, "degree": 1, "text": "b" } ]""", "twice")]
    public async Task FromFile_Should_RefuseAList_When_AnEntryIsEmptyOrRepeated(string disabilities, string expected)
    {
        using var file = await TemporaryFile.CreateAsync(
            ValidJson.Replace("\"DISABILITY_OPTIONS\": []", "\"DISABILITY_OPTIONS\": " + disabilities, StringComparison.Ordinal));

        var error = await Assert.That(CalculationConstantsProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Message).Contains("DISABILITY_OPTIONS");
        await Assert.That(error.Message).Contains(expected);
    }

    [Test]
    public async Task Create_Should_Throw_When_AnEmployeeTypeIsMissing()
    {
        using var file = await TemporaryFile.CreateAsync(ValidJson);

        var exception = await Assert.That(() => SalaryCalculatorBuilder.Create(config => config.WithCustomConstantsProvider(CalculationConstantsProvider.FromFile(file.Path))))
            .ThrowsExactly<SalaryCalculatorConfigurationException>();

        await Assert.That(exception!.Message).Contains(nameof(ErrorCode.MissingEmployeeTypeDefinition));
    }

    [Test]
    public async Task Constants_Should_Throw_The_LoadError_When_TheFileIsMissing()
    {
        var provider = CalculationConstantsProvider.FromFile("missing-constants.json");

        await Assert.That(provider.LoadErrors[0].Code).IsEqualTo(ErrorCode.ConfigurationFileNotFound);
        await Assert.That(provider.AllEmployeeTypes).IsEmpty();
        var exception = await Assert.That(() => provider.Constants).ThrowsExactly<SalaryCalculatorConfigurationException>();
        await Assert.That(exception!.Message).Contains("missing-constants.json");
    }

    [Test]
    [Arguments("2016")]
    [Arguments("201613")]
    public async Task FromFile_Should_RefuseAMonth_When_ItIsNotOne(string month)
    {
        using var file = await TemporaryFile.CreateAsync(ValidJson.Replace("\"teknokentWagesExemptUntil\": null", "\"teknokentWagesExemptUntil\": " + month, StringComparison.Ordinal));

        var error = await Assert.That(CalculationConstantsProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Message).Contains("teknokentWagesExemptUntil");
    }

    [Test]
    [Arguments("""{ "firstMonth": 201610, "lastMonth": 201709, "netWageFloor": 1 }, { "firstMonth": 201709, "lastMonth": 201712, "netWageFloor": 2 }""")]
    [Arguments("""{ "firstMonth": 201612, "lastMonth": 201610, "netWageFloor": null }""")]
    [Arguments("null")]
    public async Task FromFile_Should_RefuseAdditionalAgi_When_ThePeriodsOverlapOrRunBackwards(string periods)
    {
        using var file = await TemporaryFile.CreateAsync(ValidJson.Replace("\"additionalAgi\": []", "\"additionalAgi\": [" + periods + "]", StringComparison.Ordinal));

        var error = await Assert.That(CalculationConstantsProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Message).Contains("without an overlap");
    }
}
