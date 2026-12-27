# Payroll examples

Choose an example and run it from the repository root with the SDK pinned in [global.json](../global.json).
Both use the library in this checkout and its embedded payroll parameters.

| To try | Example |
|---|---|
| Compare monthly pay, tax and employer cost without a server | [Interactive terminal](terminal/) |
| Call the calculator over HTTP or explore the endpoints in Scalar | [Web API and Aspire AppHost](api/) |

## Interactive terminal

```bash
dotnet run --project playground/terminal
```

Use an interactive terminal at least 80 columns wide and 22 rows high. The example starts with a standard employee
earning 60,000 TRY gross for all twelve months of the latest available year. It uses the library defaults, including
no employer discount and no AGI. The minimum-wage floor can raise the resulting gross wage.

| Key | Action |
|---|---|
| F2 | Cycle through gross to net, net to gross and employer cost to gross. The same input amount is recalculated in the new mode. |
| F3 / F4 | Edit the year or monthly amount in TRY. Use a decimal point and no thousands separators, for example `60000.50`. |
| F5 | Recalculate and focus the monthly table. |
| ↑ / ↓ | Select a month to inspect its payslip and cumulative income tax base. |
| F10 | Quit. |

[PayrollWindow.cs](terminal/PayrollWindow.cs) builds a `SalaryCalculationRequest` and calls the calculator directly.
[PayrollText.cs](terminal/PayrollText.cs) formats the result for display.

## Web API and Aspire AppHost

Run the API on its own:

```bash
dotnet run --project playground/api/Turkish.HRSolutions.SalaryCalculatorApi --launch-profile http
```

Open [Scalar](http://localhost:5220/scalar/v1) to try the endpoints, or request
[`GET /api/v1/meta/years`](http://localhost:5220/api/v1/meta/years) to see which years you can calculate.

To start the API under Aspire instead, run:

```bash
dotnet run --project playground/api/Turkish.HRSolutions.AppHost
```

Use the dashboard link printed by the AppHost to find the API endpoint. The AppHost, API and service defaults live
together under [api/](api/). Each additional example gets its own directory under `playground/` and an entry in the table above.
