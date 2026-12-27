using Terminal.Gui.App;
using Turkish.HRSolutions.SalaryCalculator;
using Turkish.HRSolutions.Terminal;

if (Console.IsInputRedirected || Console.IsOutputRedirected)
{
    await Console.Error.WriteLineAsync("Run the payroll example in an interactive terminal.").ConfigureAwait(false);
    return 1;
}

using var app = Application.Create();
app.Init();
using var window = new PayrollWindow(SalaryCalculatorBuilder.Create());
// The window owns the run loop. F10 and the terminal's quit key both call RequestStop.
await app.RunAsync(window, CancellationToken.None).ConfigureAwait(false);
return 0;
