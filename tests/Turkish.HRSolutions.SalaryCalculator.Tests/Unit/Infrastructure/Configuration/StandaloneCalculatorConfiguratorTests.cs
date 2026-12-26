using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Configuration;

public sealed class StandaloneCalculatorConfiguratorTests
{
    [Test]
    public async Task UseEmbeddedResources_Should_ConfigureEmbeddedProviders()
    {
        // Arrange
        var configurator = new StandaloneCalculatorConfigurator();

        // Act
        configurator.UseEmbeddedResources();
        var (yearProvider, constantsProvider) = configurator.Build();

        // Assert
        await Assert.That(yearProvider).IsSameReferenceAs(YearParameterProvider.Embedded);
        await Assert.That(constantsProvider).IsSameReferenceAs(CalculationConstantsProvider.Embedded);
    }

    [Test]
    public async Task UseFileSystem_Should_ConfigureFileSystemProviders()
    {
        // Arrange
        var configurator = new StandaloneCalculatorConfigurator();

        // Act
        configurator.UseFileSystem("years.json", "constants.json");
        var (yearProvider, constantsProvider) = configurator.Build();

        // Assert
        await Assert.That(yearProvider.LoadErrors[0].Message).Contains("years.json");
        await Assert.That(constantsProvider.LoadErrors[0].Message).Contains("constants.json");
    }

    private sealed class CustomYearProvider : IYearParameterProvider
    {
        public IReadOnlyList<int> AvailableYears => [];
        public YearParameter? GetParameter(int year) => null;
        public bool HasYear(int year) => false;
    }

    [Test]
    public async Task WithCustomYearProvider_Should_UseProvidedInstance()
    {
        // Arrange
        var configurator = new StandaloneCalculatorConfigurator();
        var custom = new CustomYearProvider();

        // Act
        configurator.WithCustomYearProvider(custom);
        var (yearProvider, _) = configurator.Build();

        // Assert
        await Assert.That(yearProvider).IsSameReferenceAs(custom);
    }
}
