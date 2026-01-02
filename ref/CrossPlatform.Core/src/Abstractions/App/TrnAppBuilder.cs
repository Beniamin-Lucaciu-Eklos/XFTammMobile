using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.App;

[ExcludeFromCodeCoverage]
public abstract class TrnAppBuilder<TPlatformService,
                                    TApplication,
                                    TOptions,
                                    TBuilder>
    where TPlatformService : ITrnPlatformService
    where TApplication : ITrnApplication
    where TOptions : TrnAppOptions, new()
    where TBuilder : TrnAppBuilder<TPlatformService, TApplication, TOptions, TBuilder>
{
    private readonly ServiceCollection _services;
    private Lazy<ITrnConfiguration> _configuration;
    private ILoggingBuilder _logging;

    private Func<IServiceProvider> _createServiceProvider;

    protected TrnAppBuilder(ServiceCollection services, TPlatformService platformService, bool useDefaults)
    {
        _services = services ?? throw new ArgumentNullException(nameof(services));

        PlatformService = platformService ?? throw new ArgumentNullException(nameof(platformService));

        Options = new TOptions();

        // Lazy-load the ConfigurationManager, so it isn't created if it is never used.
        // Don't capture the 'this' variable in AddSingleton, so MauiAppBuilder can be GC'd.
        var configuration = new Lazy<ITrnConfiguration>(() => new TrnConfiguration(new ConfigurationManager()));
        Services.AddSingleton(sp => configuration.Value);
        _configuration = configuration;

        if (useDefaults)
        {
            Services.AddOptions();

            Services.ConfigureTrnDIFactories();

            Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, CoreInitializer>());
        }
    }

    protected abstract void Configure(TApplication application);

    private class CoreInitializer : ITrnDIInitializeService
    {
        public void Initialize(IServiceProvider serviceProvider)
        {
        }
    }

    /// <summary>
    /// Registers a <see cref="IServiceProviderFactory{TBuilder}" /> instance to be used to create the <see cref="IServiceProvider" />.
    /// </summary>
    /// <param name="factory">The <see cref="IServiceProviderFactory{TBuilder}" />.</param>
    /// <param name="configure">
    /// A delegate used to configure the <typeparamref T="TBuilder" />. This can be used to configure services using
    /// APIS specific to the <see cref="IServiceProviderFactory{TBuilder}" /> implementation.
    /// </param>
    /// <typeparam name="TBuilder">The type of builder provided by the <see cref="IServiceProviderFactory{TBuilder}" />.</typeparam>
    /// <remarks>
    /// <para>
    /// <see cref="ConfigureContainer{TBuilder}(IServiceProviderFactory{TBuilder}, Action{TBuilder})"/> is called by <see cref="Build"/>
    /// and so the delegate provided by <paramref name="configure"/> will run after all other services have been registered.
    /// </para>
    /// <para>
    /// Multiple calls to <see cref="ConfigureContainer{TBuilder}(IServiceProviderFactory{TBuilder}, Action{TBuilder})"/> will replace
    /// the previously stored <paramref name="factory"/> and <paramref name="configure"/> delegate.
    /// </para>
    /// </remarks>
    public void ConfigureContainer(IServiceProviderFactory<TBuilder> factory, Action<TBuilder> configure = null)
    {
        factory = factory ?? throw new ArgumentNullException(nameof(factory));

        _createServiceProvider = () =>
        {
            var containerBuilder = factory.CreateBuilder(this.Services);
            configure?.Invoke(containerBuilder);
            var services = factory.CreateServiceProvider(containerBuilder);
            return services;
        };
    }

    /// <summary>
    /// Registers a <see cref="IServiceProviderFactory{TBuilder}" /> instance to be used to create the <see cref="IServiceProvider" />.
    /// </summary>
    /// <param name="factory">The <see cref="IServiceProvider" />.</param>
    /// A delegate used to configure the <typeparamref T="TBuilder" />. This can be used to configure services using
    /// APIS specific to the <see cref="IServiceProviderFactory{TBuilder}" /> implementation.
    /// <remarks>
    /// <para>
    /// Multiple calls to <see cref="ConfigureContainer{TBuilder}(IServiceProviderFactory{TBuilder}, Action{TBuilder})"/> will replace
    /// the previously stored <paramref name="factory"/> and <paramref name="configure"/> delegate.
    /// </para>
    /// </remarks>
    protected virtual IServiceProvider BuildServiceProvider()
    {
        IServiceProvider serviceProvider = _createServiceProvider is not null
                                                ? _createServiceProvider()
                                                : _services.BuildServiceProvider();
        return serviceProvider;
    }

    public abstract TApplication Build();

    /// <summary>
    /// Builds the <see cref="TApplication"/>.
    /// </summary>
    /// <returns>A configured <see cref="TApplication"/>.</returns>
    protected TApplication BuildCore(TApplication application)
    {
        ConfigureDefaultLogging();

        Configure(application);

        IServiceProvider serviceProvider = BuildServiceProvider();

        _services.AddSingleton(serviceProvider);

        application.Use(serviceProvider);

        // Mark the service collection as read-only to prevent future modifications
        _services.MakeReadOnly();

        var initServices = serviceProvider.GetServices<ITrnDIInitializeService>();
        if (initServices is not null)
        {
            foreach (var instance in initServices)
            {
                instance.Initialize(serviceProvider);
            }
        }

        return application;
    }

    protected virtual void ConfigureDefaultLogging()
    {
        // By default, if no one else has configured logging, add a "no-op" LoggerFactory
        // and Logger services with no providers. This way when components try to get an
        // ILogger<> from the IServiceProvider, they don't get 'null'.
        Services.TryAdd(ServiceDescriptor.Singleton<ILoggerFactory, TrnNullLoggerFactory>());
        Services.TryAdd(ServiceDescriptor.Singleton(typeof(ILogger<>), typeof(TrnNullLogger<>)));
    }

    protected TPlatformService PlatformService { get; }

    /// <summary>
    /// A collection of services for the application to compose. This is useful for adding user provided or framework provided services.
    /// </summary>
    public IServiceCollection Services => _services;

    /// <summary>
    /// A collection of configuration providers for the application to compose. This is useful for adding new configuration sources and providers.
    /// </summary>
    public ITrnConfiguration Configuration => _configuration.Value;

    public TOptions Options { get; }

    /// <summary>
    /// A collection of logging providers for the application to compose. This is useful for adding new logging providers.
    /// </summary>
    public ILoggingBuilder Logging
    {
        get
        {
            return _logging ??= InitializeLogging();

            ILoggingBuilder InitializeLogging()
            {
                // if someone accesses the Logging builder, ensure Logging has been initialized.
                Services.AddLogging();
                return new TrnLoggingBuilder(Services);
            }
        }
    }

    private sealed class NullLoggerFactory : ILoggerFactory
    {
        public void AddProvider(ILoggerProvider provider) { }

        public ILogger CreateLogger(string categoryName) => NullLogger.Instance;

        public void Dispose() { }
    }

    private sealed class NullLogger<T> : ILogger<T>, IDisposable
    {
        public IDisposable BeginScope<TState>(TState state) => this;

        public void Dispose() { }

        public bool IsEnabled(LogLevel logLevel) => false;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
        }
    }
}
