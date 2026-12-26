using System.Globalization;
using TUnit.Assertions.Enums;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Tests.Support;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Parameters;

/// <summary>
/// Data that would give a wrong amount without a word is refused before the first calculation.
/// </summary>
public sealed class ParameterValidatorTests
{
    private const string FormatVersion = "\"formatVersion\": 1";

    [Test]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters", "[]")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0]", "null")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].year", "0")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].year", "2025")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].year", "2101")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages", "[]")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages[0]", "null")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages[0].amount", "-1")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages[0].SGKCeil", "100")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages[0].startMonth", "13")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages[0].startMonth", "2")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[3].minGrossWages[0].startMonth", "1")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[3].minGrossWages[0].startMonth", "13")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0].rate", "15")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0]", "null")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0].ceil", "0")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0].ceil", "450000")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0].ceil", "null")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[4].ceil", "9000000")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].disabledMonthlyIncomeTaxDiscountBases", "[]")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].disabledMonthlyIncomeTaxDiscountBases[0].degree", "2")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].disabledMonthlyIncomeTaxDiscountBases[0].degree", "4")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].disabledMonthlyIncomeTaxDiscountBases[0].amount", "0")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.monthDayCount", "31")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.stampTaxRate", "0.759")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.teknokentWagesExemptUntil", "2016")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.teknokentWagesExemptUntil", "201613")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.additionalAgi[0]", "null")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.additionalAgi[0].firstMonth", "201613")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.additionalAgi[1].firstMonth", "201612")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.additionalAgi[0].lastMonth", "201609")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.additionalAgi[2].lastMonth", "202113")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.additionalAgi[0].netWageFloor", "0")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employee.SGKDeductionRate", "14")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employee.SGDPDeductionRate", "7.5")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employee.unemploymentInsuranceRate", "1")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employee.pensionerUnemploymentInsuranceRate", "1")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer", "[]")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].SGKDeductionRate", "-0.1")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].SGDPDeductionRate", "24.75")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].unemploymentInsuranceRate", "2")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].pensionerUnemploymentInsuranceRate", "1")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].SGK5746AdditionalDiscount", "50")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].startMonth", "13")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].startYear", "20260")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].manufacturingDiscount", "0.22")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].manufacturingDiscount", "-0.01")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].otherSectorsDiscount", "0.22")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].otherSectorsDiscount", "-0.01")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[0].RnDWageCap", "0.4")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[0].id", "2")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[0].id", "0")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[0].employerSGKShareTotalExemption", "true")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[1].employerSGKShareTotalExemption", "true")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[0].minWorkedDays", "31")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[5].firstMonth", "201800")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[5].lastMonth", "201712")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[5].lastMonth", "202213")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_EDUCATION_TYPES", "[]")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_EDUCATION_TYPES[0].id", "2")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_EDUCATION_TYPES[0].exemptionRate", "80")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_EDUCATION_TYPES[0].exemptionRateBeforeMarch2016", "80")]
    [Arguments(ParameterJson.ConstantsFile, "$.DISABILITY_OPTIONS", "[]")]
    [Arguments(ParameterJson.ConstantsFile, "$.DISABILITY_OPTIONS[1]", "null")]
    [Arguments(ParameterJson.ConstantsFile, "$.DISABILITY_OPTIONS[1].degree", "2")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS", "[]")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[0].id", "2")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[0].type", "\"Unmaried\"")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[0].equality", "\"=\"")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[0].children", "-1")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[0].rate", "50")]
    public async Task FromJson_Should_Refuse_The_Data_And_Name_The_Place(string file, string path, string value)
    {
        ArgumentNullException.ThrowIfNull(path);

        var exception = await RefuseAsync(file, ParameterJson.Change(file, path, value));

        await Assert.That(exception.Errors.Select(static error => error.Code).Distinct()).IsEquivalentTo([ErrorCode.InvalidParameter], CollectionOrdering.Matching);
        await Assert.That(exception.Message).Contains(path.Split('.')[^1] + ": must");
    }

    /// <summary>A period that starts too late, a type that is gone, a family without an option, and a degree that nobody can select.</summary>
    [Test]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[4].startYear", "2017", "yearParameters[2016].year: must not be before the first rates in CALCULATION_CONSTANTS.employer, which start in 201701")]
    [Arguments(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employer[4].startYear", "2027", "CALCULATION_CONSTANTS.employer[4]: must start before the entry above it")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[6].equality", "\"Eq\"", "AGI_OPTIONS: must have one entry of the type Working for 10 children, but it is 0")]
    [Arguments(ParameterJson.ConstantsFile, "$.EMPLOYEE_TYPES[0].id", "11", "EMPLOYEE_TYPES: must have an entry with the id 1")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[0].children", "1", "AGI_OPTIONS: must have one entry of the type Unmarried for 0 children, but it is 0")]
    [Arguments(ParameterJson.ConstantsFile, "$.AGI_OPTIONS[1].equality", "\"Gte\"", "AGI_OPTIONS: must have one entry of the type Working for 1 children, but it is 2")]
    [Arguments(ParameterJson.ConstantsFile, "$.DISABILITY_OPTIONS", """[{ "id": 1, "degree": -1, "text": "-" }, { "id": 2, "degree": 1, "text": "1" }, { "id": 3, "degree": 2, "text": "2" }, { "id": 4, "degree": 3, "text": "3" }, { "id": 5, "degree": 4, "text": "4" }]""", "DISABILITY_OPTIONS[4].degree: must be -1, 1, 2 or 3")]
    [Arguments(ParameterJson.YearsFile, "$.yearParameters[0].disabledMonthlyIncomeTaxDiscountBases", """[{ "degree": 1, "amount": 4 }, { "degree": 2, "amount": 3 }, { "degree": 3, "amount": 2 }, { "degree": 4, "amount": 1 }]""", "yearParameters[2026].disabledMonthlyIncomeTaxDiscountBases[3].degree: must be from 1 to 3")]
    public async Task FromJson_Should_Refuse_What_The_Entries_Do_Not_Cover(string file, string path, string value, string expected)
    {
        var exception = await RefuseAsync(file, ParameterJson.Change(file, path, value));

        await Assert.That(exception.Message).Contains(expected);
    }

    [Test]
    public async Task FromJson_Should_Name_Every_Fault_At_Once()
    {
        var exception = await RefuseBothAsync(
            ParameterJson.Change(ParameterJson.YearsFile, "$.yearParameters[0].minGrossWages[0].amount", "-1"),
            ParameterJson.Change(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.employee.SGKDeductionRate", "14"));

        await Assert.That(exception.Errors.Select(static error => error.Message)).IsEquivalentTo(
        [
            "yearParameters[2026].minGrossWages[0].amount: must be above 0, but it is -1.",
            "CALCULATION_CONSTANTS.employee.SGKDeductionRate: must be at least 0 and below 1, but it is 14.",
        ], CollectionOrdering.Matching);
    }

    [Test]
    [Arguments("\"formatVersion\": 2,", ErrorCode.UnsupportedParameterFormat)]
    [Arguments("", ErrorCode.JsonDeserializationFailed)]
    public async Task FromJson_Should_Refuse_Another_Format(string version, ErrorCode expected)
    {
        foreach (var file in new[] { ParameterJson.YearsFile, ParameterJson.ConstantsFile })
        {
            var exception = await RefuseAsync(file, ParameterJson.Read(file).Replace(FormatVersion + ",", version, StringComparison.Ordinal));

            var error = await Assert.That(exception.Errors).HasSingleItem();
            await Assert.That(error.Code).IsEqualTo(expected);
            await Assert.That(error.Message).Contains("format");
        }
    }

    /// <summary>The names of another version mean something else, so its version is the fault and not its names.</summary>
    [Test]
    public async Task FromJson_Should_Name_Both_Versions_When_Another_Format_Has_Other_Names()
    {
        var years = ParameterJson.Read(ParameterJson.YearsFile)
            .Replace(FormatVersion + ",", string.Empty, StringComparison.Ordinal)
            .Replace("\"yearParameters\":", "\"years\": [], \"formatVersion\": 2, \"yearParameters\":", StringComparison.Ordinal);

        var error = await Assert.That((await RefuseAsync(ParameterJson.YearsFile, years)).Errors).HasSingleItem();

        await Assert.That(error.Code).IsEqualTo(ErrorCode.UnsupportedParameterFormat);
        await Assert.That(error.Message).Contains("format version 2, but this library reads the format version 1");
    }

    [Test]
    [Arguments("\"SGKDeductionRate\": 0.14", "\"SGKDeductionRat\": 0.14, \"SGKDeductionRate\": 0.14", "SGKDeductionRat")]
    [Arguments("\"SGKDeductionRate\": 0.14", "\"SGKDeductionRate\": 0.14, \"SGKDeductionRate\": 0.15", "SGKDeductionRate")]
    [Arguments("\"SGKDeductionRate\": 0.14,", "", "SGKDeductionRate")]
    [Arguments("\"SGKDeductionRate\": 0.14", "\"SGKDeductionRate\": null", "SGKDeductionRate")]
    public async Task FromJson_Should_Refuse_A_Name_That_Is_Unknown_Or_Missing_Or_Stands_Twice(string text, string replacement, string expected)
    {
        var constants = ParameterJson.Read(ParameterJson.ConstantsFile).Replace(text, replacement, StringComparison.Ordinal);

        var error = await Assert.That((await RefuseAsync(ParameterJson.ConstantsFile, constants)).Errors).HasSingleItem();

        await Assert.That(error.Code).IsEqualTo(ErrorCode.JsonDeserializationFailed);
        await Assert.That(error.Message).Contains(expected);
    }

    [Test]
    public async Task Check_Should_Accept_The_Embedded_Data()
    {
        var faults = new ParameterFaults();

        ParameterValidator.Check([.. SalaryParameters.Embedded.Years], SalaryParameters.Embedded.Constants, faults);

        await Assert.That(faults.Errors).IsEmpty();
    }

    [Test]
    public async Task Messages_Should_Not_Follow_The_Culture()
    {
        var culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            var faults = new ParameterFaults();
            faults.Require(isRight: false, new ParameterPlace("yearParameters", 2027), "must be above 0", -1.5m);

            await Assert.That(faults.Errors[0].Message).Contains("-1.5.");
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    private static Task<SalaryCalculatorConfigurationException> RefuseAsync(string file, string text) => file == ParameterJson.YearsFile
        ? RefuseBothAsync(text, ParameterJson.Read(ParameterJson.ConstantsFile))
        : RefuseBothAsync(ParameterJson.Read(ParameterJson.YearsFile), text);

    private static async Task<SalaryCalculatorConfigurationException> RefuseBothAsync(string years, string constants)
        => (await Assert.That(() => SalaryParameters.FromJson(years, constants)).ThrowsExactly<SalaryCalculatorConfigurationException>())!;
}
