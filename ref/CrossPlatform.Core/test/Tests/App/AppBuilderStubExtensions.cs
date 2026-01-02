using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Data.Oracle;
using Terranova.CrossPlatform.Core.Data.PostgreSQL;
using Terranova.CrossPlatform.Core.Data.Sqlite;
using Terranova.CrossPlatform.Core.Data.SqlServer;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Security;

namespace Terranova.CrossPlatform.Core.Tests.App;

public static class AppBuilderStubExtensions
{
    public static AppBuilderStub AddAppOptions(this AppBuilderStub builder)
    {
        builder.Services.Configure<AppOptionsStub>(builder.Configuration.GetSection(AppOptionsStub.SectionKey));
        builder.Services.TryAddSingleton<ITrnAppOptionsService, AppOptionsServiceStub>();
        builder.Services.TryAddSingleton<IAppOptionsServiceStub, AppOptionsServiceStub>();
        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, AppOptionsInitializerStub>());

        return builder;
    }

    public static AppBuilderStub AddFileStorageOptions(this AppBuilderStub builder)
    {
        builder.Services.Configure<FileStorageOptionsStub>(builder.Configuration.GetSection(FileStorageOptionsStub.SectionKey), b =>
        {
            b.BindNonPublicProperties = true;
        });

        builder.Services.TryAddSingleton<ITrnFileStorageOptionsService, FileStorageOptionsServiceStub>();
        builder.Services.TryAddSingleton<IFileStorageOptionsServiceStub, FileStorageOptionsServiceStub>();
        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, FileStorageOptionsInitializerStub>());

        return builder;
    }

    public static AppBuilderStub AddResources(this AppBuilderStub builder)
    {
        builder.Services.TryAddSingleton<ITrnResourcesService>(sp =>
        {
            var resources = new ResourcesServiceStub();
            var messageBuilder = sp.GetRequiredService<ITrnLogMessageBuilder>();
            messageBuilder.Use(resources);
            resources.Use(() => messageBuilder);

            return resources;
        });

        return builder;
    }

    public static AppBuilderStub AddLogger(this AppBuilderStub builder)
    {
        builder.Services.TryAddSingleton<ITrnLogger>(sp =>
        {
            var factory = sp.GetRequiredService<LoggerFactoryStub>();
            var logger = factory.Create(b => b.Build());
            return logger.Value;
        });

        builder.Services.TryAddTransient<ITrnLogMessageBuilder, TrnLogMessageBuilder>();

        builder.Services.AddOptions<TrnLoggerOptions>();

        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<TrnLogListener, LogListenerStub>());
        builder.Services.AddTransient<LoggerFactoryStub>();

        return builder;
    }

    public static AppBuilderStub AddDataSupport(this AppBuilderStub builder)
    {
        builder.Services.Configure<TrnDataSupportOptions>(DataSupportOptionsServiceStub.LocalDbSectionKey,
                                                    builder.Configuration.GetSection(DataSupportOptionsServiceStub.LocalDbSectionKey));

        builder.Services.Configure<TrnDataSupportOptions>(DataSupportOptionsServiceStub.OracleDbSectionKey,
                                                    builder.Configuration.GetSection(DataSupportOptionsServiceStub.OracleDbSectionKey));

        builder.Services.AddSingleton<IDataSupportOptionsServiceFactoryStub, DataSupportOptionsServiceFactoryStub>();

        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, DataSupportOptionsInitializerStub>());

        builder.Services.TryAddScoped<ITrnUndefinedDataSupport, TrnUndefinedDataSupport>();
        builder.Services.TryAddScoped<ITrnSqlServerSupport, TrnSqlServerSupport>();
        builder.Services.TryAddScoped<ITrnOracleSupport, TrnOracleSupport>();
        builder.Services.TryAddScoped<ITrnPostgreSQLSupport, TrnPostgreSQLSupport>();
        builder.Services.TryAddScoped<ITrnSqliteSupport, TrnSqliteSupport>();

        builder.Services.TryAddScoped<IDataSupportFactoryStub, DataSupportFactoryStub>();
        builder.Services.TryAddScoped<ITrnDataSupportFactory<DataSupportOptionsBuilderStub>, DataSupportFactoryStub>();

        return builder;
    }

    public static AppBuilderStub AddContext(this AppBuilderStub builder)
    {
        builder.Services.TryAddSingleton<ITrnTextEncryptor>(c => TrnUnsecureClearTextEncryptor.Instance);

        builder.Services.AddSingleton(typeof(LoggerStub), sp => sp.GetRequiredService<ITrnLogger>());

        builder.Services.TryAddSingleton<IMetricsFactoryStub>(c => MetricsFactoryStub.Instance);

        builder.Services.TryAddSingleton<ITracesFactoryStub>(c => TracesFactoryStub.Instance);

        builder.Services.TryAddSingleton<IHealthFactoryStub>(c => HealthFactoryStub.Instance);

        builder.Services.TryAddTransient<IUserStub, UserStub>();

        builder.Services.TryAddScoped<IContextFactoryStub, ContextFactoryStub>();
        builder.Services.TryAddScoped<ITrnContextFactory<DataSupportOptionsBuilderStub, ContextOptionsStub, IContextStub, ContextBuilderStub>, ContextFactoryStub>();
        builder.Services.TryAddScoped<IContextStub, ContextStub>();

        return builder;
    }

    public static AppBuilderStub AddUnitsOfWork(this AppBuilderStub builder)
    {
        builder.Services.TryAddScoped(typeof(IUnitOfWorkFactoryStub<>), typeof(UnitOfWorkFactoryStub<>));

        return builder;
    }
}