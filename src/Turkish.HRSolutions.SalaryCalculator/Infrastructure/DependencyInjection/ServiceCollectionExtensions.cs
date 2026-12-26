using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

/// <summary>
/// Extension methods for registering Turkish Salary Calculator services with DI.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configures Turkish salary calculator services.
    /// </summary>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds Turkish Salary Calculator services to the service collection using the Configurator pattern.
        /// </summary>
        /// <param name="configure">Delegate to configure the calculator (optional).</param>
        /// <returns>The service collection for chaining.</returns>
        /// <example>
        /// <code>
        /// // Default (Embedded resources)
        /// services.AddSalaryCalculator();
        ///
        /// // Advanced: Use FileSystem
        /// services.AddSalaryCalculator(config =>
        ///     config.UseFileSystem("/data/years.json", "/data/constants.json"));
        ///
        /// // Expert: Custom Providers with Scoped/Transient lifecycles
        /// services.AddSalaryCalculator(config =>
        ///     config.UseEmbeddedResources().WithCustomYearProvider&lt;MySqlYearProvider&gt;(ServiceLifetime.Scoped));
        /// </code>
        /// </example>
        public IServiceCollection AddSalaryCalculator(Action<IServiceCollectionCalculatorConfigurator>? configure = null)
        {
            ArgumentNullException.ThrowIfNull(services);

            var configurator = new ServiceCollectionCalculatorConfigurator(services);

            if (configure is null)
            {
                // Default to embedded if no configuration provided
                configurator.UseEmbeddedResources();
            }
            else
            {
                // Apply user configuration
                configure(configurator);

                // Fail-fast: Ensure providers are registered when user supplies a configure action
                // This makes it explicit that when you provide configuration, you must register providers
                ValidateProvidersRegistered(services);
            }

            // A calculator keeps its providers, so it must not live longer than they do.
            var lifetime = services
                .Where(static service => service.ServiceType == typeof(IYearParameterProvider) || service.ServiceType == typeof(ICalculationConstantsProvider))
                .Max(static service => service.Lifetime);

            services.Add(ServiceDescriptor.Describe(
                typeof(ISalaryCalculatorMetadata),
                static provider => SalaryCalculatorMetadataBuilder.Create(
                    provider.GetRequiredService<IYearParameterProvider>(), provider.GetRequiredService<ICalculationConstantsProvider>()),
                lifetime));
            services.Add(ServiceDescriptor.Describe(
                typeof(ISalaryCalculator),
                static provider => SalaryCalculatorBuilder.Create(
                    provider.GetRequiredService<IYearParameterProvider>(), provider.GetRequiredService<ICalculationConstantsProvider>()),
                lifetime));

            return services;
        }
    }

    private static void ValidateProvidersRegistered(IServiceCollection services)
    {
        var hasYearProvider = services.Any(sd => sd.ServiceType == typeof(IYearParameterProvider));
        var hasConstantsProvider = services.Any(sd => sd.ServiceType == typeof(ICalculationConstantsProvider));

        if (hasYearProvider && hasConstantsProvider)
        {
            return;
        }

        var missing = new List<string>();
        if (!hasYearProvider)
        {
            missing.Add(nameof(IYearParameterProvider));
        }

        if (!hasConstantsProvider)
        {
            missing.Add(nameof(ICalculationConstantsProvider));
        }

        throw new InvalidOperationException(
            "When providing a configure action, you must register all required providers. " +
            "Missing: " + string.Join(", ", missing) + ". " +
            "Call UseEmbeddedResources(), UseFileSystem(), or WithCustom...Provider() to register providers.");
    }
}
