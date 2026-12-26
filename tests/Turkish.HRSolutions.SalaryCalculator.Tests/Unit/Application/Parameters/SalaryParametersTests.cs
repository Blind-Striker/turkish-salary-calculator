using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Tests.Support;
using Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Parameters;

public sealed class SalaryParametersTests
{
    private const char ByteOrderMark = '\uFEFF';

    private const string Year2027 =
        """{ "year": 2027, "minGrossWages": [{ "startMonth": 1, "amount": 42966, "SGKCeil": 386694 }], "minWageEmployeeTaxExemption": true, "taxSlices": [{ "rate": 0.15, "ceil": null }], "disabledMonthlyIncomeTaxDiscountBases": [{ "degree": 1, "amount": 3 }, { "degree": 2, "amount": 2 }, { "degree": 3, "amount": 1 }] }""";

    private static readonly SalaryParameters Embedded = SalaryParameters.Embedded;

    private static readonly YearParameter Year2026 = Embedded.FindYear(2026)!;

    [Test]
    public async Task Embedded_Should_Contain_Every_Supported_Year_In_Order()
    {
        await Assert.That(Embedded.AvailableYears.SequenceEqual(Enumerable.Range(2016, 11))).IsTrue();
        await Assert.That(Embedded.Years.Select(static year => year.Year).SequenceEqual(Embedded.AvailableYears)).IsTrue();
        await Assert.That(Embedded.FindYear(1900)).IsNull();
    }

    [Test]
    public async Task WithYears_Should_Add_A_Year_And_Keep_The_Others()
    {
        var parameters = Embedded.WithYears([Year2026 with { Year = 2027 }]);

        await Assert.That(parameters.AvailableYears.SequenceEqual(Enumerable.Range(2016, 12))).IsTrue();
        await Assert.That(Embedded.AvailableYears).DoesNotContain(2027);
    }

    [Test]
    public async Task WithYears_Should_Replace_An_Equal_Year()
    {
        var corrected = Year2026 with { MinGrossWages = [new MinGrossWage(StartMonth: 1, Amount: 40_000m, SgkCeil: 360_000m)] };

        var parameters = Embedded.WithYears([corrected]);

        await Assert.That(parameters.FindYear(2026)).IsSameReferenceAs(corrected);
        await Assert.That(parameters.FindYear(2025)).IsSameReferenceAs(Embedded.FindYear(2025));
        await Assert.That(parameters.AvailableYears.SequenceEqual(Embedded.AvailableYears)).IsTrue();
    }

    /// <summary>The first employer rates start in January 2016, so a year before has no rates.</summary>
    [Test]
    public async Task WithYears_Should_Refuse_A_Year_That_The_Constants_Do_Not_Reach()
    {
        var exception = await Assert.That(() => Embedded.WithYears([Year2026 with { Year = 2015 }])).ThrowsExactly<SalaryCalculatorConfigurationException>();

        var error = await Assert.That(exception!.Errors).HasSingleItem();
        await Assert.That(error.Message).Contains("CALCULATION_CONSTANTS.employer[4]");
    }

    [Test]
    public async Task WithYearsFromFile_Should_Read_A_File_With_One_Year()
    {
        using var file = await TemporaryFile.CreateAsync("""{ "formatVersion": 1, "yearParameters": [""" + Year2027 + "] }");

        var parameters = Embedded.WithYearsFromFile(file.Path);

        await Assert.That(parameters.AvailableYears.SequenceEqual(Enumerable.Range(2016, 12))).IsTrue();
    }

    [Test]
    public async Task WithConstants_Should_Replace_The_Rates_And_Keep_The_Years()
    {
        using var file = await TemporaryFile.CreateAsync(ParameterJson.Change(ParameterJson.ConstantsFile, "$.CALCULATION_CONSTANTS.stampTaxRate", "0.00948"));
        var constants = Embedded.Constants;

        var fromFile = Embedded.WithConstantsFromFile(file.Path);
        var fromData = Embedded.WithConstants(constants with { CalculationConstants = constants.CalculationConstants with { StampTaxRate = 0.00948m } });

        await Assert.That(fromFile.Constants.CalculationConstants.StampTaxRate).IsEqualTo(0.00948m);
        await Assert.That(fromFile.FindYear(2026)).IsSameReferenceAs(Year2026);
        await Assert.That(fromData.Revision).IsEqualTo(fromFile.Revision);
        await Assert.That(() => Embedded.WithConstants(constants with { AgiOptions = [] })).ThrowsExactly<SalaryCalculatorConfigurationException>();
    }

    [Test]
    public async Task FromData_Should_Not_Follow_A_List_That_Changes_Later()
    {
        List<YearParameter> years = [Year2026];

        var parameters = SalaryParameters.FromData(years, Embedded.Constants);
        years.Clear();

        await Assert.That(parameters.AvailableYears).IsEquivalentTo([2026]);
    }

    [Test]
    public async Task FromData_Should_Refuse_Arrays_That_Were_Never_Set()
    {
        var year = new YearParameter(2027, default, MinWageEmployeeTaxExemption: true, default, default);
        var rates = Embedded.Constants.CalculationConstants with { AdditionalAgi = default, Employer = default };

        var exception = await Assert.That(() => SalaryParameters.FromData([year], Embedded.Constants with { CalculationConstants = rates }))
            .ThrowsExactly<SalaryCalculatorConfigurationException>();

        await Assert.That(exception!.Errors.Select(static error => error.Message[..error.Message.IndexOf(':', StringComparison.Ordinal)])).IsEquivalentTo(
        [
            "yearParameters[2027].minGrossWages",
            "yearParameters[2027].taxSlices",
            "yearParameters[2027].disabledMonthlyIncomeTaxDiscountBases",
            "CALCULATION_CONSTANTS.additionalAgi",
            "CALCULATION_CONSTANTS.employer",
        ]);
    }

    /// <summary>A program without nullable annotations, or a mapper, can leave anything out.</summary>
    [Test]
    public async Task FromData_Should_Refuse_Values_That_Are_Null()
    {
        var constants = Embedded.Constants;
        PayrollConstants[] incomplete =
        [
            constants with { CalculationConstants = null! },
            constants with { CalculationConstants = constants.CalculationConstants with { Employee = null! } },
            constants with { EmployeeTypes = null! },
            constants with { EmployeeTypes = constants.EmployeeTypes.SetItem(0, constants.EmployeeTypes[0] with { Text = null! }) },
            constants with { EducationTypes = constants.EducationTypes.SetItem(0, constants.EducationTypes[0] with { Text = null! }) },
            constants with { DisabilityOptions = constants.DisabilityOptions.SetItem(0, constants.DisabilityOptions[0] with { Text = null! }) },
            constants with { AgiOptions = constants.AgiOptions.SetItem(0, constants.AgiOptions[0] with { Text = null! }) },
            constants with { AgiOptions = constants.AgiOptions.SetItem(0, null!) },
        ];

        foreach (var data in incomplete)
        {
            await Assert.That(() => SalaryParameters.FromData([Year2026], data)).ThrowsExactly<SalaryCalculatorConfigurationException>();
        }
    }

    [Test]
    public async Task FromFiles_Should_Name_Every_File_That_Is_Missing()
    {
        var exception = await Assert.That(() => SalaryParameters.FromFiles("no-years.json", "no-constants.json")).ThrowsExactly<SalaryCalculatorConfigurationException>();

        await Assert.That(exception!.Errors.Select(static error => error.Code)).IsEquivalentTo([ErrorCode.ConfigurationFileNotFound, ErrorCode.ConfigurationFileNotFound]);
        await Assert.That(exception.Message).Contains("no-years.json");
        await Assert.That(exception.Message).Contains("no-constants.json");
        await Assert.That(exception.InnerException).IsTypeOf<FileNotFoundException>();
    }

    [Test]
    public async Task FromFiles_Should_Refuse_A_Blank_Path()
    {
        await Assert.That(() => SalaryParameters.FromFiles(" ", "constants.json")).Throws<ArgumentException>();
        await Assert.That(() => SalaryParameters.FromFiles("years.json", "")).Throws<ArgumentException>();
    }

    [Test]
    public async Task FromFiles_Should_Accept_A_Byte_Order_Mark()
    {
        using var years = await TemporaryFile.CreateAsync(ByteOrderMark + ParameterJson.Read(ParameterJson.YearsFile));
        using var constants = await TemporaryFile.CreateAsync(ByteOrderMark + ParameterJson.Read(ParameterJson.ConstantsFile));

        await Assert.That(SalaryParameters.FromFiles(years.Path, constants.Path).AvailableYears.SequenceEqual(Embedded.AvailableYears)).IsTrue();
    }

    [Test]
    [Arguments(" ", ErrorCode.ConfigurationFileEmpty)]
    [Arguments("{ not json", ErrorCode.JsonDeserializationFailed)]
    [Arguments("[]", ErrorCode.JsonDeserializationFailed)]
    [Arguments("null", ErrorCode.JsonDeserializationFailed)]
    [Arguments("{}", ErrorCode.JsonDeserializationFailed)]
    public async Task WithYearsFromFile_Should_Say_Why_When_The_File_Has_No_Parameters(string content, ErrorCode expected)
    {
        using var file = await TemporaryFile.CreateAsync(content);

        var exception = await Assert.That(() => Embedded.WithYearsFromFile(file.Path)).ThrowsExactly<SalaryCalculatorConfigurationException>();

        var error = await Assert.That(exception!.Errors).HasSingleItem();
        await Assert.That(error.Code).IsEqualTo(expected);
        await Assert.That(error.Message).Contains(file.Path);
    }

    [Test]
    public async Task Revision_Should_Be_Equal_For_Equal_Data_And_Differ_After_A_Change()
    {
        var constants = ParameterJson.Read(ParameterJson.ConstantsFile);
        var fromText = SalaryParameters.FromJson(ParameterJson.Read(ParameterJson.YearsFile), constants);
        var fromData = SalaryParameters.FromData(Embedded.Years.Reverse(), Embedded.Constants);
        var changed = SalaryParameters.FromJson(ParameterJson.Change(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0].rate", "0.16"), constants);

        await Assert.That(fromText.Revision).Matches("^custom [0-9a-f]{12}$");
        await Assert.That(fromData.Revision).IsEqualTo(fromText.Revision);
        await Assert.That(changed.Revision).IsNotEqualTo(fromText.Revision);
        await Assert.That(fromText.Revision).IsSameReferenceAs(fromText.Revision);
    }

    [Test]
    public async Task Revision_Of_The_Embedded_Data_Should_Name_The_Version()
    {
        await Assert.That(Embedded.Revision).Matches(@"^embedded \d+\.\d+\.\d+");
    }
}
