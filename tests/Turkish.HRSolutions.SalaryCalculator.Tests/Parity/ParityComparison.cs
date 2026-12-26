using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Runs an Angular scenario through the library and compares every monthly field.
/// </summary>
internal static class ParityComparison
{
    public static Result<YearlySalarySnapshot> Calculate(DotNetCalculatorContext dotNet, TestInput input)
    {
        // Build monthly inputs - use per-month arrays if provided, otherwise uniform values
        var allMonths = MonthsOfYear.AllMonths;
        var months = new List<MonthlyInput>(12);

        for (var i = 0; i < 12; i++)
        {
            var salary = input.MonthlySalaryAmounts?[i] ?? input.SalaryAmount;
            var workedDays = input.MonthlyWorkedDays?[i] ?? (int)input.WorkedDays;
            var rndDays = input.MonthlyRnDDays?[i] ?? (int)input.ResearchAndDevelopmentWorkedDays;
            months.Add(new MonthlyInput(allMonths[i], salary, workedDays, rndDays));
        }

        var employeeTypeId = EmployeeTypeId.FromId(input.EmployeeTypeId);
        var disability = DisabilityDegreeId.FromDegree(input.DisabilityDegree);
        var agi = BuildAgiSettings(input);
        var rnd = BuildRnDSettings(dotNet, input, employeeTypeId);
        EmployerSector? discount = input.ApplyEmployerDiscount5746 ? EmployerSector.Other : null;

        return input.CalculationMode switch
        {
            "GROSS_TO_NET" => dotNet.Calculator.Calculate(new SalaryCalculationRequest(
                CalculationMode.GrossToNet,
                input.Year,
                months,
                employeeTypeId,
                disability,
                input.IsPensioner,
                input.ApplyMinWageTaxExemption,
                discount,
                agi,
                rnd)),
            "NET_TO_GROSS" => dotNet.Calculator.Calculate(new SalaryCalculationRequest(
                CalculationMode.NetToGross,
                input.Year,
                months,
                employeeTypeId,
                disability,
                input.IsPensioner,
                input.ApplyMinWageTaxExemption,
                discount,
                agi,
                rnd,
                input.IsAgiIncludedNet)),
            "TOTAL_TO_GROSS" => dotNet.Calculator.Calculate(new SalaryCalculationRequest(
                CalculationMode.TotalToGross,
                input.Year,
                months,
                employeeTypeId,
                disability,
                input.IsPensioner,
                input.ApplyMinWageTaxExemption,
                discount,
                agi,
                rnd)),
            _ => throw new InvalidOperationException($"Unsupported calculation mode: {input.CalculationMode}"),
        };
    }

    private static AgiSettings? BuildAgiSettings(TestInput input)
    {
        if (!input.IsAgiCalculationEnabled)
        {
            return null;
        }

        var (spouseStatus, children) = MapAgiRate(input.AgiRate);
        return new AgiSettings(spouseStatus, children);
    }

    private static RnDSettings? BuildRnDSettings(DotNetCalculatorContext dotNet, TestInput input, EmployeeTypeId employeeTypeId)
    {
        var employeeType = dotNet.Calculator.Parameters.FindEmployeeType(employeeTypeId);
        if (employeeType?.EmployerEducationIncomeTaxExemption != true)
        {
            return null;
        }

        var educationType = dotNet.Calculator.Parameters.Constants.EducationTypes
            .OrderBy(e => Math.Abs(e.ExemptionRate - input.EducationExemptionRate))
            .FirstOrDefault();

        return educationType is null
            ? null
            : new RnDSettings(EducationTypeId.FromId(educationType.Id));
    }

    private static (SpouseStatus SpouseStatus, int Children) MapAgiRate(decimal agiRate)
    {
        return agiRate switch
        {
            0.50m => (SpouseStatus.Unmarried, 0),
            0.575m => (SpouseStatus.SpouseWorking, 1),
            0.60m => (SpouseStatus.SpouseNotWorking, 0),
            0.65m => (SpouseStatus.SpouseWorking, 2),
            0.675m => (SpouseStatus.SpouseNotWorking, 1),
            0.75m => (SpouseStatus.SpouseWorking, 3),
            0.80m => (SpouseStatus.SpouseWorking, 4),
            0.85m => (SpouseStatus.SpouseWorking, 5),
            _ => (SpouseStatus.Unmarried, 0),
        };
    }

    public static TestComparisonResult Compare(
        string testId,
        string description,
        TestInput input,
        TestOutput expected,
        YearlySalarySnapshot actual)
    {
        var results = new List<FieldComparisonResult>();
        var addedNet = 0m;
        var addedCost = 0m;
        var breakdownsByMonth = actual.MonthlyBreakdowns.ToDictionary(b => (int)b.Month.Number, b => b);

        foreach (var expectedMonth in expected.Months)
        {
            if (!breakdownsByMonth.TryGetValue(expectedMonth.MonthNumber, out var actualMonth))
            {
                results.Add(new FieldComparisonResult(
                    string.Create(CultureInfo.InvariantCulture, $"Month {expectedMonth.MonthNumber:00} missing"),
                    0m, 0m, 0m, false));
                continue;
            }

            var correctedMonth = CorrectByTheLaw(input, expectedMonth, actualMonth);
            addedNet += correctedMonth.NetSalary - expectedMonth.NetSalary;
            addedCost += correctedMonth.EmployerTotalCost - expectedMonth.EmployerTotalCost;
            AddMonthComparisons(results, correctedMonth, actualMonth);
        }

        AddComparison(results, "Totals.CalculatedGrossSalary", expected.Totals.CalculatedGrossSalary, actual.CalculatedGrossSalary);
        AddComparison(results, "Totals.NetSalary", expected.Totals.NetSalary + addedNet, actual.NetSalary);
        AddComparison(results, "Totals.FinalNetSalary", expected.Totals.FinalNetSalary + addedNet, actual.FinalNetSalary);
        AddComparison(results, "Totals.EmployerTotalCost", expected.Totals.EmployerTotalCost + addedCost, actual.EmployerTotalCost);
        AddComparison(results, "Totals.TotalSgkExemption", expected.Totals.TotalSgkExemption, actual.TotalSgkExemption);

        return new TestComparisonResult
        {
            TestId = testId,
            Description = description,
            Passed = results.All(f => f.Passed),
            FieldResults = results,
        };
    }

    /// <summary>
    /// The one rule where Angular is wrong and the library follows the law. Since 2022 the minimum wage exemption is the same
    /// for everybody, but Angular lowers it by the disability deduction and computes it with the pensioner's premium
    /// (Income Tax Communiqué 319, articles 5 and 6). The difference goes to the employee, except for the part of the tax that
    /// the employer keeps for R&amp;D days. The comparison expects exactly that and nothing else;
    /// <c>CommuniqueExamplesTests</c> and the public calculators prove the exemption itself.
    /// </summary>
    private static MonthOutput CorrectByTheLaw(TestInput input, MonthOutput angular, MonthlyBreakdown actual)
    {
        if (input.Year < 2022 || !input.ApplyMinWageTaxExemption || !(input.IsPensioner || input.DisabilityDegree > 0))
        {
            return angular;
        }

        var added = actual.EmployeeIncomeTaxExemptionAmount - angular.EmployeeIncomeTaxExemption;
        var keptByEmployer = added * RnDShareOfTax(input);

        return angular with
        {
            EmployeeIncomeTaxExemption = angular.EmployeeIncomeTaxExemption + added,
            EmployeeMinWageTaxExemption = angular.EmployeeMinWageTaxExemption + added,
            NetSalary = angular.NetSalary + added,
            FinalNetSalary = angular.FinalNetSalary + added,
            EmployerIncomeTaxExemption = angular.EmployerIncomeTaxExemption - keptByEmployer,
            EmployerFinalIncomeTax = angular.EmployerFinalIncomeTax - added + keptByEmployer,
            EmployerTotalCost = angular.EmployerTotalCost + keptByEmployer,
        };
    }

    /// <summary>The share of the income tax that the employer keeps: all of it for 4691, a part by education for 5746.</summary>
    private static decimal RnDShareOfTax(TestInput input) => input.EmployeeTypeId switch
    {
        2 or 8 => input.ResearchAndDevelopmentWorkedDays / input.WorkedDays,
        3 or 9 => input.ResearchAndDevelopmentWorkedDays / input.WorkedDays * input.EducationExemptionRate,
        _ => 0m,
    };

    private static void AddMonthComparisons(
        List<FieldComparisonResult> results,
        MonthOutput expected,
        MonthlyBreakdown actual)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"Month {expected.MonthNumber:00}");

        AddComparison(results, $"{prefix}.CalculatedGrossSalary", expected.CalculatedGrossSalary, actual.CalculatedGrossSalary);
        AddComparison(results, $"{prefix}.SgkBase", expected.SgkBase, actual.SgkBase);
        AddComparison(results, $"{prefix}.IncomeTaxBase", expected.IncomeTaxBase, actual.IncomeTaxBase);
        AddComparison(results, $"{prefix}.CumulativeIncomeTaxBase", expected.CumulativeIncomeTaxBase, actual.CumulativeIncomeTaxBase);
        AddComparison(results, $"{prefix}.EmployeeSgkDeduction", expected.EmployeeSgkDeduction, actual.EmployeeSgkDeduction);
        AddComparison(results, $"{prefix}.EmployeeSgkExemption", expected.EmployeeSgkExemption, actual.EmployeeSgkExemption);
        AddComparison(results, $"{prefix}.EmployeeFinalSgkDeduction", expected.EmployeeFinalSgkDeduction, actual.EmployeeFinalSgkDeduction);
        AddComparison(results, $"{prefix}.EmployeeUnemploymentInsuranceDeduction", expected.EmployeeUnemploymentInsuranceDeduction, actual.EmployeeUnemploymentInsuranceDeduction);
        AddComparison(results, $"{prefix}.EmployeeUnemploymentInsuranceExemption", expected.EmployeeUnemploymentInsuranceExemption, actual.EmployeeUnemploymentInsuranceExemption);
        AddComparison(results, $"{prefix}.EmployeeFinalUnemploymentInsuranceDeduction", expected.EmployeeFinalUnemploymentInsuranceDeduction, actual.EmployeeFinalUnemploymentInsuranceDeduction);
        AddComparison(results, $"{prefix}.EmployeeIncomeTax", expected.EmployeeIncomeTax, actual.EmployeeIncomeTax);
        AddComparison(results, $"{prefix}.EmployeeIncomeTaxExemption", expected.EmployeeIncomeTaxExemption, actual.EmployeeIncomeTaxExemptionAmount);
        AddComparison(results, $"{prefix}.StampTax", expected.StampTax, actual.StampTax);
        AddComparison(results, $"{prefix}.EmployeeStampTaxExemption", expected.EmployeeStampTaxExemption, actual.EmployeeStampTaxExemption);
        AddComparison(results, $"{prefix}.EmployerStampTaxExemption", expected.EmployerStampTaxExemption, actual.EmployerStampTaxExemption);
        AddComparison(results, $"{prefix}.TotalStampTaxExemption", expected.TotalStampTaxExemption, actual.TotalStampTaxExemption);
        AddComparison(results, $"{prefix}.EmployerStampTax", expected.EmployerStampTax, actual.EmployerStampTax);
        AddComparison(results, $"{prefix}.NetSalary", expected.NetSalary, actual.NetSalary);
        AddComparison(results, $"{prefix}.AgiAmount", expected.AgiAmount, actual.AgiAmount);
        AddComparison(results, $"{prefix}.FinalNetSalary", expected.FinalNetSalary, actual.FinalNetSalary);
        AddComparison(results, $"{prefix}.EmployerSgkDeduction", expected.EmployerSgkDeduction, actual.EmployerSgkDeduction);
        AddComparison(results, $"{prefix}.EmployerSgkExemption", expected.EmployerSgkExemption, actual.EmployerSgkExemption);
        AddComparison(results, $"{prefix}.EmployerFinalSgkDeduction", expected.EmployerFinalSgkDeduction, actual.EmployerFinalSgkDeduction);
        AddComparison(results, $"{prefix}.EmployerUnemploymentInsuranceDeduction", expected.EmployerUnemploymentInsuranceDeduction, actual.EmployerUnemploymentInsuranceDeduction);
        AddComparison(results, $"{prefix}.EmployerUnemploymentInsuranceExemption", expected.EmployerUnemploymentInsuranceExemption, actual.EmployerUnemploymentInsuranceExemption);
        AddComparison(results, $"{prefix}.EmployerFinalUnemploymentInsuranceDeduction", expected.EmployerFinalUnemploymentInsuranceDeduction, actual.EmployerFinalUnemploymentInsuranceDeduction);
        AddComparison(results, $"{prefix}.EmployerIncomeTaxExemption", expected.EmployerIncomeTaxExemption, actual.EmployerIncomeTaxExemptionAmount);
        AddComparison(results, $"{prefix}.EmployerFinalIncomeTax", expected.EmployerFinalIncomeTax, actual.EmployerFinalIncomeTax);
        AddComparison(results, $"{prefix}.EmployerTotalSgkCost", expected.EmployerTotalSgkCost, actual.EmployerTotalSgkCost);
        AddComparison(results, $"{prefix}.EmployerTotalCost", expected.EmployerTotalCost, actual.EmployerTotalCost);
        AddComparison(results, $"{prefix}.TotalSgkExemption", expected.TotalSgkExemption, actual.TotalSgkExemption);
        AddComparison(results, $"{prefix}.EmployeeMinWageTaxExemption", expected.EmployeeMinWageTaxExemption, actual.EmployeeMinWageTaxExemptionAmount);
    }

    private static void AddComparison(
        List<FieldComparisonResult> results,
        string fieldName,
        decimal expected,
        decimal actual)
    {
        results.Add(FieldComparer.Compare(fieldName, expected, actual));
    }

    public static string FormatFailure(TestComparisonResult result)
    {
        var failedFields = result.FailedFields
            .Take(10)
            .Select(field => string.Create(CultureInfo.InvariantCulture, $"  {field.FieldName}: expected {field.Expected:F4}, actual {field.Actual:F4}, diff {field.Difference:F4}"))
            .ToList();

        var suffix = result.FailedFields.Count() > 10
            ? Environment.NewLine + string.Create(CultureInfo.InvariantCulture, $"  ...and {result.FailedFields.Count() - 10} more")
            : string.Empty;

        return "[" + result.TestId + "] " + result.Description + Environment.NewLine +
               string.Join(Environment.NewLine, failedFields) + suffix;
    }

    public static string FormatErrors(Result<YearlySalarySnapshot> result)
    {
        if (result.IsSuccess)
        {
            return "none";
        }

        return string.Join("; ", result.Errors.Select(e => e.Message));
    }
}
