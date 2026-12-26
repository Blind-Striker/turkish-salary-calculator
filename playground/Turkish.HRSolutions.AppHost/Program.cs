var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("salary-calculator-api", "../Turkish.HRSolutions.SalaryCalculatorApi/Turkish.HRSolutions.SalaryCalculatorApi.csproj");

await builder.Build().RunAsync().ConfigureAwait(false);
