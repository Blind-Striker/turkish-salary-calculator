using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.DependencyInjection;

public sealed class ServiceCollectionExtensionsTests
{
    private static readonly SalaryParameters With2027 = SalaryParameters.Embedded.WithYears([SalaryParameters.Embedded.Years[^1] with { Year = 2027 }]);

    [Test]
    public async Task AddSalaryCalculator_Should_Use_The_Embedded_Parameters_When_None_Are_Given()
    {
        await using var provider = new ServiceCollection().AddSalaryCalculator().BuildServiceProvider();

        await Assert.That(provider.GetRequiredService<SalaryParameters>()).IsSameReferenceAs(SalaryParameters.Embedded);
        await Assert.That(provider.GetRequiredService<ISalaryCalculator>().Parameters).IsSameReferenceAs(SalaryParameters.Embedded);
        await Assert.That(provider.GetRequiredService<ISalaryCalculatorMetadata>().GetAvailableYears()).IsSameReferenceAs(SalaryParameters.Embedded.AvailableYears);
    }

    [Test]
    public async Task AddSalaryCalculator_Should_Use_The_Last_Registration_For_Calculator_And_Metadata()
    {
        await using var provider = new ServiceCollection().AddSalaryCalculator().AddSalaryCalculator().AddSalaryCalculator(With2027).BuildServiceProvider();

        var calculator = await Assert.That(provider.GetServices<ISalaryCalculator>()).HasSingleItem();
        var metadata = await Assert.That(provider.GetServices<ISalaryCalculatorMetadata>()).HasSingleItem();

        await Assert.That(calculator.Parameters.AvailableYears).Contains(2027);
        await Assert.That(metadata.GetAvailableYears()).Contains(2027);
        await Assert.That(provider.GetServices<SalaryParameters>()).HasSingleItem();
    }

    [Test]
    public async Task AddSalaryCalculator_Should_Make_One_Calculator_For_Each_Scope_When_The_Factory_Is_Scoped()
    {
        var services = new ServiceCollection()
            .AddScoped<Wages>()
            .AddSalaryCalculator(static provider => provider.GetRequiredService<Wages>().Parameters, ServiceLifetime.Scoped);
        await using var root = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        await using var first = root.CreateAsyncScope();
        await using var second = root.CreateAsyncScope();

        var calculator = first.ServiceProvider.GetRequiredService<ISalaryCalculator>();

        await Assert.That(first.ServiceProvider.GetRequiredService<ISalaryCalculator>()).IsSameReferenceAs(calculator);
        await Assert.That(first.ServiceProvider.GetRequiredService<SalaryParameters>()).IsSameReferenceAs(calculator.Parameters);
        await Assert.That(second.ServiceProvider.GetRequiredService<ISalaryCalculator>()).IsNotSameReferenceAs(calculator);
        await Assert.That(second.ServiceProvider.GetRequiredService<ISalaryCalculator>().Parameters).IsNotSameReferenceAs(calculator.Parameters);
        await Assert.That(() => root.GetRequiredService<ISalaryCalculatorMetadata>()).Throws<InvalidOperationException>();
    }

    [Test]
    public async Task AddSalaryCalculator_Should_Fail_Before_Registration_When_The_Files_Are_Wrong()
    {
        var services = new ServiceCollection();

        await Assert.That(() => services.AddSalaryCalculator(SalaryParameters.FromFiles("no-years.json", "no-constants.json"))).ThrowsExactly<SalaryCalculatorConfigurationException>();

        await Assert.That(services).IsEmpty();
    }

    /// <summary>A source that belongs to a web request, such as a database context.</summary>
    private sealed class Wages
    {
        public SalaryParameters Parameters { get; } = SalaryParameters.Embedded.WithYears([SalaryParameters.Embedded.Years[^1] with { Year = 2027 }]);
    }
}
