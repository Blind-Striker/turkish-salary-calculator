using Microsoft.Extensions.DependencyInjection;
using TUnit.Assertions.Enums;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.DependencyInjection;

public sealed class ServiceCollectionExtensionsTests
{
    [Test]
    public async Task AddSalaryCalculator_Should_RegisterDefaults_When_NoActionProvided()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSalaryCalculator();

        // Assert
        await using var serviceProvider = services.BuildServiceProvider();
        var yearProvider = serviceProvider.GetService<IYearParameterProvider>();
        var constantsProvider = serviceProvider.GetService<ICalculationConstantsProvider>();
        var metadata = serviceProvider.GetService<ISalaryCalculatorMetadata>();
        var calculator = serviceProvider.GetService<ISalaryCalculator>();

        await Assert.That(yearProvider).IsSameReferenceAs(YearParameterProvider.Embedded);
        await Assert.That(constantsProvider).IsSameReferenceAs(CalculationConstantsProvider.Embedded);
        await Assert.That(metadata).IsNotNull();
        await Assert.That(calculator).IsNotNull();
    }

    [Test]
    public async Task AddSalaryCalculator_Should_ApplyConfiguration_When_ActionProvided()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddSalaryCalculator(config => config.UseFileSystem("y.json", "c.json"));

        // Assert
        await using var serviceProvider = services.BuildServiceProvider();
        var yearProvider = serviceProvider.GetService<IYearParameterProvider>();

        await Assert.That(yearProvider!.LoadErrors[0].Message).Contains("y.json");
    }

    [Test]
    [Arguments(ServiceLifetime.Singleton, ServiceLifetime.Singleton, ServiceLifetime.Singleton)]
    [Arguments(ServiceLifetime.Scoped, ServiceLifetime.Singleton, ServiceLifetime.Scoped)]
    [Arguments(ServiceLifetime.Scoped, ServiceLifetime.Transient, ServiceLifetime.Transient)]
    public async Task AddSalaryCalculator_Should_LiveNoLongerThanItsProviders(ServiceLifetime years, ServiceLifetime constants, ServiceLifetime expected)
    {
        var services = new ServiceCollection();
        services.AddSalaryCalculator(config => config
            .WithCustomYearProvider(_ => YearParameterProvider.Embedded, years)
            .WithCustomConstantsProvider(_ => CalculationConstantsProvider.Embedded, constants));

        var lifetimes = services
            .Where(service => service.ServiceType == typeof(ISalaryCalculator) || service.ServiceType == typeof(ISalaryCalculatorMetadata))
            .Select(service => service.Lifetime);

        await Assert.That(lifetimes).IsEquivalentTo([expected, expected], CollectionOrdering.Matching);
    }

    [Test]
    public async Task AddSalaryCalculator_Should_ThrowInvalidOperationException_When_ConfigActionProvided_But_NoProvidersRegistered()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        await Assert.That(() => services.AddSalaryCalculator(_ =>
        {
            // User provides a configure action but doesn't call any methods to register providers
        })).Throws<InvalidOperationException>();
    }
}
