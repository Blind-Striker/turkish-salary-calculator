using System.Globalization;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Turkish.HRSolutions.SalaryCalculator;
using TextAttribute = Terminal.Gui.Drawing.Attribute;

namespace Turkish.HRSolutions.Terminal;

/// <summary>One full year of standard employment, with the selected month's payslip alongside it.</summary>
internal sealed class PayrollWindow : Window
{
    private readonly ISalaryCalculator _calculator;
    private readonly TextField _year = new() { X = 6, Width = 6 };
    private readonly TextField _amount = new() { X = 21, Width = 16, Text = "60000" };
    private readonly Button _modeButton = new() { X = 39, Text = "Gross to net" };
    private readonly Button _calculate = new() { X = 60, Text = "Calculate", IsDefault = true };
    private readonly FrameView _yearPanel = new() { Title = "Monthly payroll · TRY", Y = 3, Width = Dim.Fill(32), Height = Dim.Fill(3) };
    private readonly FrameView _monthPanel = new() { Y = 3, Width = Dim.Fill(), Height = Dim.Fill(3), CanFocus = false };
    private readonly Label _detail = new() { Width = Dim.Fill(), Height = Dim.Fill() };
    private readonly Label _summary = new() { Y = Pos.AnchorEnd(3), Width = Dim.Fill(), Height = 2 };
    private readonly TableView _table = new()
    {
        Width = Dim.Fill(),
        Height = Dim.Fill(),
        FullRowSelect = true,
        MultiSelect = false,
        Style = new TableStyle
        {
            AlwaysShowHeaders = true,
            ExpandLastColumn = false,
            ShowHorizontalHeaderOverline = false,
            ShowVerticalCellLines = false,
            ShowVerticalHeaderLines = false,
        },
    };

    private CalculationMode _mode = CalculationMode.GrossToNet;
    private YearlySalarySnapshot? _payroll;
    private int _selectedRow;

    public PayrollWindow(ISalaryCalculator calculator)
    {
        _calculator = calculator;
        var years = calculator.Parameters.AvailableYears;
        _year.Text = years.Max().ToString(CultureInfo.InvariantCulture);
        BorderStyle = LineStyle.None;
        var inputs = new FrameView
        {
            Title = string.Create(CultureInfo.InvariantCulture, $"Turkish payroll · Standard employee · {years.Min()}–{years.Max()}"),
            Width = Dim.Fill(),
            Height = 3,
        };
        inputs.Add(new Label { Text = "Year" }, _year, new Label { X = 14, Text = "TRY/mo" }, _amount, _modeButton, _calculate);
        _monthPanel.X = Pos.Right(_yearPanel);
        _yearPanel.Add(_table);
        _monthPanel.Add(_detail);
        var accent = new TextAttribute(new Color(ColorName16.BrightCyan), Color.None);
        var highlight = new TextAttribute(new Color(ColorName16.Black), new Color(ColorName16.BrightCyan));
        _table.Style.HeaderScheme = new Scheme(accent);
        _table.SetScheme(new Scheme(new TextAttribute(new Color(ColorName16.Gray), Color.None)) { Focus = highlight });
        _summary.SetScheme(new Scheme(accent));
        for (var index = 1; index <= 3; index++)
        {
            var column = _table.Style.GetOrCreateColumnStyle(index);
            column.Alignment = Alignment.End;
            column.MinWidth = 12;
        }

        var keys = new StatusBar();
        keys.Add(
            new Shortcut { Key = Key.F2, Title = "Mode", Action = NextMode, BindKeyToApplication = true },
            new Shortcut { Key = Key.F3, Title = "Year", Action = () => _year.SetFocus(), BindKeyToApplication = true },
            new Shortcut { Key = Key.F4, Title = "Amount", Action = () => _amount.SetFocus(), BindKeyToApplication = true },
            new Shortcut { Key = Key.F5, Title = "Calculate", Action = Calculate, BindKeyToApplication = true },
            new Shortcut { Key = Key.F10, Title = "Quit", Action = () => App?.RequestStop(), BindKeyToApplication = true });
        Add(inputs, _yearPanel, _monthPanel, _summary, keys);
        _year.ValueChanged += (_, _) => ClearResults("Press F5 to recalculate.");
        _amount.ValueChanged += (_, _) => ClearResults("Press F5 to recalculate.");
        _modeButton.Accepting += (_, e) =>
        {
            e.Handled = true;
            NextMode();
        };
        _calculate.Accepting += (_, e) =>
        {
            e.Handled = true;
            Calculate();
        };
        _table.ValueChanged += (_, _) => ShowMonth();
        Calculate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _year.Dispose();
            _amount.Dispose();
            _modeButton.Dispose();
            _calculate.Dispose();
            _detail.Dispose();
            _summary.Dispose();
            _table.Dispose();
            _yearPanel.Dispose();
            _monthPanel.Dispose();
        }

        base.Dispose(disposing);
    }

    private void NextMode()
    {
        (_mode, _modeButton.Text) = _mode switch
        {
            CalculationMode.GrossToNet => (CalculationMode.NetToGross, "Net to gross"),
            CalculationMode.NetToGross => (CalculationMode.TotalToGross, "Cost to gross"),
            CalculationMode.TotalToGross => (CalculationMode.GrossToNet, "Gross to net"),
            _ => throw new InvalidOperationException("Unknown calculation mode."),
        };
        Calculate();
    }

    private void Calculate()
    {
        if (!int.TryParse(_year.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var year))
        {
            ClearResults("Enter a four-digit year.");
            return;
        }

        if (!decimal.TryParse(_amount.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var amount))
        {
            ClearResults("Enter a non-negative monthly amount in TRY, e.g. 60000.50 (no thousands separators).");
            return;
        }

        var result = _calculator.Calculate(new SalaryCalculationRequest(_mode, year, MonthlyInput.Uniform(amount)));
        if (result.IsFailure)
        {
            ClearResults(string.Join('\n', result.Errors.Select(error => error.Message).Distinct(StringComparer.Ordinal)));
            return;
        }

        // Replacing the table resets its selection. Ignore that event until the previous month is restored.
        _payroll = null;
        _table.Table = PayrollText.Rows(result.Value);
        _table.SetSelection(0, _selectedRow, extendExistingSelection: false);
        _payroll = result.Value;
        _summary.Text = PayrollText.Summary(_payroll);
        ShowMonth();
        _table.SetFocus();
    }

    private void ClearResults(string message)
    {
        _payroll = null;
        _table.Table = null;
        _monthPanel.Title = "Payslip";
        _detail.Text = string.Empty;
        _summary.Text = message;
    }

    private void ShowMonth()
    {
        if (_payroll is null || _table.Value is not { } selection)
        {
            return;
        }

        _selectedRow = selection.SelectedCell.Y;
        var month = _payroll.MonthlyBreakdowns[_selectedRow];
        _monthPanel.Title = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month.Month.Number) + " · TRY";
        _detail.Text = PayrollText.Payslip(month);
    }
}
