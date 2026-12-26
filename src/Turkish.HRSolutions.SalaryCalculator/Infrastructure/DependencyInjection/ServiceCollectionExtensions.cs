using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

/// <summary>
/// Extension methods for registering Turkish Salary Calculator services with DI.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="ISalaryCalculator"/>, <see cref="ISalaryCalculatorMetadata"/> and the <see cref="SalaryParameters"/> that both use.
    /// </summary>
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Adds the calculator with the parameters that ship with the library.
        /// </summary>
        /// <returns>The service collection for chaining.</returns>
        public IServiceCollection AddSalaryCalculator() => services.AddSalaryCalculator(static _ => SalaryParameters.Embedded);

        /// <summary>
        /// Adds the calculator with your own parameters. They were checked when they were made, so a wrong file stops the program here
        /// and not at the first request.
        /// </summary>
        /// <param name="parameters">The parameters. Every scope shares them.</param>
        /// <returns>The service collection for chaining.</returns>
        /// <example>
        /// <code>
        /// services.AddSalaryCalculator(SalaryParameters.Embedded.WithYearsFromFile("2027.json"));
        /// </code>
        /// </example>
        public IServiceCollection AddSalaryCalculator(SalaryParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);

            return services.AddSalaryCalculator(_ => parameters);
        }

        /// <summary>
        /// Adds the calculator with parameters that need another service, for example a database. A later call replaces an earlier one.
        /// </summary>
        /// <param name="parameters">Makes the parameters.</param>
        /// <param name="lifetime">How long the parameters, the calculator and the metadata live. With a scoped source, take <see cref="ServiceLifetime.Scoped"/>.</param>
        /// <returns>The service collection for chaining.</returns>
        /// <example>
        /// <code>
        /// services.AddSalaryCalculator(
        ///     provider => SalaryParameters.Embedded.WithYears(provider.GetRequiredService&lt;IWageRepository&gt;().ReadYears()),
        ///     ServiceLifetime.Scoped);
        /// </code>
        /// </example>
        public IServiceCollection AddSalaryCalculator(Func<IServiceProvider, SalaryParameters> parameters, ServiceLifetime lifetime = ServiceLifetime.Singleton)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(parameters);

            services.RemoveAll<SalaryParameters>();
            services.RemoveAll<ISalaryCalculator>();
            services.RemoveAll<ISalaryCalculatorMetadata>();

            services.Add(ServiceDescriptor.Describe(typeof(SalaryParameters), parameters, lifetime));
            services.Add(ServiceDescriptor.Describe(
                typeof(ISalaryCalculator), static provider => SalaryCalculatorBuilder.Create(provider.GetRequiredService<SalaryParameters>()), lifetime));
            services.Add(ServiceDescriptor.Describe(
                typeof(ISalaryCalculatorMetadata), static provider => SalaryCalculatorMetadataBuilder.Create(provider.GetRequiredService<SalaryParameters>()), lifetime));

            return services;
        }
    }
}
