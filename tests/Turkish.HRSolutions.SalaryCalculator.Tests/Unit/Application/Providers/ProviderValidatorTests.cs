using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Providers;

/// <summary>
/// Tests that a calculator is never made with providers that have no usable data.
/// </summary>
public sealed class ProviderValidatorTests
{
    [Test]
    public async Task Create_Should_Throw_When_YearProviderHasNoYears()
    {
        var exception = await Assert.That(() => SalaryCalculatorBuilder.Create(config => config.WithCustomYearProvider(new EmptyYearParameterProvider())))
            .ThrowsExactly<SalaryCalculatorConfigurationException>();

        await Assert.That(exception!.Message).Contains(nameof(ErrorCode.InvalidYearParameterProvider));
    }

    [Test]
    public async Task CreateMetadata_Should_Throw_When_YearProviderHasNoYears()
    {
        await Assert.That(() => SalaryCalculatorMetadataBuilder.Create(config => config.WithCustomYearProvider(new EmptyYearParameterProvider())))
            .ThrowsExactly<SalaryCalculatorConfigurationException>();
    }

    [Test]
    public async Task DependencyInjection_Should_Throw_When_YearProviderHasNoYears()
    {
        var services = new ServiceCollection();
        services.AddSalaryCalculator(config => config.UseEmbeddedResources().WithCustomYearProvider<EmptyYearParameterProvider>());
        await using var provider = services.BuildServiceProvider();

        await Assert.That(() => provider.GetRequiredService<ISalaryCalculator>()).ThrowsExactly<SalaryCalculatorConfigurationException>();
        await Assert.That(() => provider.GetRequiredService<ISalaryCalculatorMetadata>()).ThrowsExactly<SalaryCalculatorConfigurationException>();
    }

    [Test]
    public async Task Create_Should_Throw_The_LoadErrors_When_FilesAreMissing()
    {
        var exception = await Assert.That(() => SalaryCalculatorBuilder.Create(config => config.UseFileSystem("no-years.json", "no-constants.json")))
            .ThrowsExactly<SalaryCalculatorConfigurationException>();

        await Assert.That(exception!.Message).Contains("no-years.json");
        await Assert.That(exception.Message).Contains("no-constants.json");
        await Assert.That(exception.Message).DoesNotContain(nameof(ErrorCode.InvalidYearParameterProvider));
        await Assert.That(exception.Message).DoesNotContain(nameof(ErrorCode.MissingEmployeeTypeDefinition));
        await Assert.That(exception.InnerException).IsTypeOf<FileNotFoundException>();
    }

    private sealed class EmptyYearParameterProvider : IYearParameterProvider
    {
        public IReadOnlyList<int> AvailableYears => [];

        public YearParameter? GetParameter(int year) => null;

        public bool HasYear(int year) => false;
    }
}
