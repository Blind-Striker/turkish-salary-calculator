using System.Collections.Immutable;
using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// The rules about the rates and the employee, education, disability and AGI types.
/// </summary>
internal static class PayrollConstantsValidator
{
    /// <summary>The request check allows as many worked days in a month.</summary>
    private const int DaysInMonth = 30;

    /// <summary>The stamp tax on wages is 0.759 %, so a rate from here on is a percentage that nobody divided.</summary>
    private const decimal StampTaxLimit = 0.05m;

    /// <summary>The AGI options have to answer up to this number of children.</summary>
    private const int MostChildren = 10;

    private static readonly int[] SelectableDegrees = [-1, 1, 2, 3];
    private static readonly int[] EmployeeTypeIds = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
    private static readonly int[] EducationTypeIds = [1, 2, 3, 4];

    public static void Check(PayrollConstants constants, ParameterFaults faults)
    {
        CheckRates(constants.CalculationConstants, faults);
        CheckEmployeeTypes(constants.EmployeeTypes.AsSpan(), faults);
        CheckEducationTypes(constants.EducationTypes.AsSpan(), faults);
        CheckDisabilityOptions(constants.DisabilityOptions.AsSpan(), faults);
        CheckAgiOptions(constants.AgiOptions.AsSpan(), faults);
    }

    private static void CheckRates(CalculationConstant? rates, ParameterFaults faults)
    {
        var place = new ParameterPlace("CALCULATION_CONSTANTS");

        faults.Require(rates is not null, place, "must have a value", value: (string?)null);

        if (rates is null)
        {
            return;
        }

        faults.Require(rates.MonthDayCount == DaysInMonth, place.At("monthDayCount"), "must be 30", rates.MonthDayCount);
        faults.Require(rates.StampTaxRate is >= 0m and < StampTaxLimit, place.At("stampTaxRate"), "must be at least 0 and below 0.05", rates.StampTaxRate);
        faults.Require(IsPayrollMonthOrNull(rates.TeknokentWagesExemptUntil), place.At("teknokentWagesExemptUntil"), "must be a month such as 202409", rates.TeknokentWagesExemptUntil);

        CheckAdditionalAgi(new ParameterPlace("CALCULATION_CONSTANTS.additionalAgi"), rates.AdditionalAgi, faults);
        CheckEmployee(new ParameterPlace("CALCULATION_CONSTANTS.employee"), rates.Employee, faults);
        CheckEmployer(new ParameterPlace("CALCULATION_CONSTANTS.employer"), rates.Employer.AsSpan(), faults);
    }

    private static void CheckAdditionalAgi(in ParameterPlace list, ImmutableArray<AdditionalAgiPeriod> periods, ParameterFaults faults)
    {
        // No period is a valid answer, a list that was never set is not.
        faults.Require(!periods.IsDefault, list, "must be a list", value: (string?)null);

        if (!faults.RequireNoGap(list, periods.AsSpan()))
        {
            return;
        }

        var previousLastMonth = 0;

        for (var i = 0; i < periods.AsSpan().Length; i++)
        {
            var period = periods[i];
            var place = list.Entry(i);

            faults.Require(PayrollMonth.IsValid(period.FirstMonth), place.At("firstMonth"), "must be a month such as 202409", period.FirstMonth);
            faults.Require(PayrollMonth.IsValid(period.LastMonth), place.At("lastMonth"), "must be a month such as 202409", period.LastMonth);
            faults.Require(period.FirstMonth > previousLastMonth, place.At("firstMonth"), "must be after the period above it, without an overlap", period.FirstMonth);
            faults.Require(period.LastMonth >= period.FirstMonth, place.At("lastMonth"), "must not be before the first month", period.LastMonth);
            faults.Require(period.NetWageFloor is null or > 0m, place.At("netWageFloor"), "must be null or above 0", period.NetWageFloor);
            previousLastMonth = period.LastMonth;
        }
    }

    private static void CheckEmployee(in ParameterPlace place, EmployeeConstant? employee, ParameterFaults faults)
    {
        faults.Require(employee is not null, place, "must have a value", value: (string?)null);

        if (employee is null)
        {
            return;
        }

        faults.RequireRate(place.At("SGKDeductionRate"), employee.SgkDeductionRate);
        faults.RequireRate(place.At("SGDPDeductionRate"), employee.SgdpDeductionRate);
        faults.RequireRate(place.At("unemploymentInsuranceRate"), employee.UnemploymentInsuranceRate);
        faults.RequireRate(place.At("pensionerUnemploymentInsuranceRate"), employee.PensionerUnemploymentInsuranceRate);
    }

    private static void CheckEmployer(in ParameterPlace list, ReadOnlySpan<EmployerConstant> periods, ParameterFaults faults)
    {
        if (!faults.RequireEntries(list, periods))
        {
            return;
        }

        for (var i = 0; i < periods.Length; i++)
        {
            var period = periods[i];
            var place = list.Entry(i);

            faults.Require(PayrollMonth.IsMonth(period.StartMonth), place.At("startMonth"), "must be from 1 to 12", period.StartMonth);
            faults.Require(PayrollMonth.IsYear(period.StartYear), place.At("startYear"), "must be from 2000 to 2100", period.StartYear);
            faults.Require(i == 0 || period.FirstMonth < periods[i - 1].FirstMonth, place, "must start before the entry above it, because the latest period stands first", period.FirstMonth);

            faults.RequireRate(place.At("SGKDeductionRate"), period.SgkDeductionRate);
            faults.RequireRate(place.At("SGDPDeductionRate"), period.SgdpDeductionRate);
            faults.RequireRate(place.At("manufacturingDiscount"), period.ManufacturingDiscount);
            faults.RequireRate(place.At("otherSectorsDiscount"), period.OtherSectorsDiscount);
            faults.RequireRate(place.At("unemploymentInsuranceRate"), period.UnemploymentInsuranceRate);
            faults.RequireRate(place.At("pensionerUnemploymentInsuranceRate"), period.PensionerUnemploymentInsuranceRate);
            faults.RequireRate(place.At("SGK5746AdditionalDiscount"), period.Sgk5746AdditionalDiscount);

            const string discountRule = "must not be above the SGK premium that it reduces";
            faults.Require(period.ManufacturingDiscount <= period.SgkDeductionRate, place.At("manufacturingDiscount"), discountRule, period.ManufacturingDiscount);
            faults.Require(period.OtherSectorsDiscount <= period.SgkDeductionRate, place.At("otherSectorsDiscount"), discountRule, period.OtherSectorsDiscount);
            faults.Require(period.RnDWageCap is null or >= 1m, place.At("RnDWageCap"), "must be null or at least 1", period.RnDWageCap);
        }
    }

    private static void CheckEmployeeTypes(ReadOnlySpan<EmployeeTypeConstant> types, ParameterFaults faults)
    {
        var list = new ParameterPlace("EMPLOYEE_TYPES");

        if (!faults.RequireEntries(list, types))
        {
            return;
        }

        faults.RequireKeys(list, "id", types, static type => type.Id, EmployeeTypeIds);

        for (var i = 0; i < types.Length; i++)
        {
            var type = types[i];
            var place = list.Entry(i);

            // A request without an employee type has the number 0 and means the standard type.
            faults.Require(type.Id > 0, place.At("id"), "must be above 0", type.Id);
            faults.RequireText(place.At("text"), type.Text);
            faults.Require(IsPayrollMonthOrNull(type.FirstMonth), place.At("firstMonth"), "must be a month such as 202409", type.FirstMonth);
            faults.Require(IsPayrollMonthOrNull(type.LastMonth), place.At("lastMonth"), "must be a month such as 202409", type.LastMonth);
            faults.Require(!(type.FirstMonth > type.LastMonth), place.At("lastMonth"), "must not be before the first month", type.LastMonth);
            faults.Require(type.MinWorkedDays is >= 0 and <= DaysInMonth, place.At("minWorkedDays"), "must be from 0 to 30", type.MinWorkedDays);
            faults.Require(
                !type.EmployerSgkShareTotalExemption || !(type.EmployerDiscountApplicable || type.Employer5746AdditionalDiscountApplicable),
                place.At("employerSGKShareTotalExemption"), "must be false beside an employer discount, because both would reduce the same premium", "true");
        }
    }

    private static void CheckEducationTypes(ReadOnlySpan<EmployeeEducationTypeConstant> types, ParameterFaults faults)
    {
        var list = new ParameterPlace("EMPLOYEE_EDUCATION_TYPES");

        if (!faults.RequireEntries(list, types))
        {
            return;
        }

        faults.RequireKeys(list, "id", types, static type => type.Id, EducationTypeIds);

        for (var i = 0; i < types.Length; i++)
        {
            var place = list.Entry(i);

            faults.RequireText(place.At("text"), types[i].Text);
            faults.RequireRate(place.At("exemptionRate"), types[i].ExemptionRate);
            faults.RequireRate(place.At("exemptionRateBeforeMarch2016"), types[i].ExemptionRateBeforeMarch2016);
        }
    }

    private static void CheckDisabilityOptions(ReadOnlySpan<DisabilityConstant> options, ParameterFaults faults)
    {
        var list = new ParameterPlace("DISABILITY_OPTIONS");

        if (!faults.RequireEntries(list, options))
        {
            return;
        }

        faults.RequireKeys(list, "degree", options, static option => option.Degree, SelectableDegrees);

        for (var i = 0; i < options.Length; i++)
        {
            var place = list.Entry(i);

            // A year has a deduction for the three degrees of the law, so another one would give none without a word.
            faults.Require(SelectableDegrees.Contains(options[i].Degree), place.At("degree"), "must be -1, 1, 2 or 3", options[i].Degree);
            faults.RequireText(place.At("text"), options[i].Text);
        }
    }

    private static void CheckAgiOptions(ReadOnlySpan<AgiConstant> options, ParameterFaults faults)
    {
        var list = new ParameterPlace("AGI_OPTIONS");

        if (!faults.RequireEntries(list, options))
        {
            return;
        }

        faults.RequireKeys(list, "id", options, static option => option.Id, required: []);

        for (var i = 0; i < options.Length; i++)
        {
            var option = options[i];
            var place = list.Entry(i);

            faults.RequireText(place.At("text"), option.Text);
            faults.Require(option.Type is SpouseStatus.UnmarriedKey or SpouseStatus.WorkingKey or SpouseStatus.UnemployedKey, place.At("type"), "must be Unmarried, Working or Unemployed", option.Type);
            faults.Require(option.Equality is "Eq" or "Gt" or "Gte" or "Lt" or "Lte", place.At("equality"), "must be Eq, Gt, Gte, Lt or Lte", option.Equality);
            faults.Require(option.Children >= 0, place.At("children"), "must not be below 0", option.Children);
            faults.RequireRate(place.At("rate"), option.Rate);
        }

        CheckChildren(options, SpouseStatus.UnmarriedKey, 0, faults);
        CheckChildren(options, SpouseStatus.WorkingKey, MostChildren, faults);
        CheckChildren(options, SpouseStatus.UnemployedKey, MostChildren, faults);
    }

    /// <summary>Every family needs one option. With two, the order of the list would decide the amount.</summary>
    private static void CheckChildren(ReadOnlySpan<AgiConstant> options, string type, int mostChildren, ParameterFaults faults)
    {
        for (var children = 0; children <= mostChildren; children++)
        {
            var count = 0;

            foreach (var option in options)
            {
                count += string.Equals(option.Type, type, StringComparison.Ordinal) && option.Covers(children) ? 1 : 0;
            }

            if (count != 1)
            {
                faults.Add(
                    new ParameterPlace("AGI_OPTIONS"),
                    string.Create(CultureInfo.InvariantCulture, $"must have one entry of the type {type} for {children} children"),
                    count.ToString(CultureInfo.InvariantCulture));
            }
        }
    }

    private static bool IsPayrollMonthOrNull(int? month) => month is not { } value || PayrollMonth.IsValid(value);
}
