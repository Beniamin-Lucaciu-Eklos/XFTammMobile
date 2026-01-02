using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
using Terranova.Tamm.Abstractions.App;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public static class TslAppBuilderFakeExtensions
{
    public static TslAppBuilderFake AddAppOptions(this TslAppBuilderFake builder)
    {
        builder.Services.Configure<TslAppOptions>(builder.Configuration.GetSection(TslAppOptions.SectionKey));
        builder.Services.TryAddSingleton<ITrnAppOptionsService, TslAppOptionsService>();
        builder.Services.TryAddSingleton<ITslAppOptionsService, TslAppOptionsService>();
        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TslAppOptionsInitializer>());

        return builder;
    }

    public static TslAppBuilderFake AddFileStorageOptions(this TslAppBuilderFake builder)
    {
        builder.Services.Configure<TslFileStorageOptions>(builder.Configuration.GetSection(TslFileStorageOptions.SectionKey), b =>
        {
            b.BindNonPublicProperties = true;
        });

        builder.Services.TryAddSingleton<ITrnFileStorageOptionsService, TslFileStorageOptionsService>();
        builder.Services.TryAddSingleton<IFileStorageOptionsService, TslFileStorageOptionsService>();
        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TslFileStorageOptionsInitializer>());

        return builder;
    }

    public static TslAppBuilderFake AddResources(this TslAppBuilderFake builder)
    {
        builder.Services.TryAddSingleton<ITrnResourcesService>(sp =>
        {
            var resources = new TslResourcesServiceFake();
            var messageBuilder = sp.GetRequiredService<ITrnLogMessageBuilder>();
            messageBuilder.Use(resources);
            resources.Use(() => messageBuilder);

            return resources;
        });

        return builder;
    }

    public static TslAppBuilderFake AddLogger(this TslAppBuilderFake builder)
    {
        builder.Services.TryAddSingleton<ITrnLogger>(sp =>
        {
            var factory = sp.GetRequiredService<TslLoggerFactory>();
            var logger = factory.Create(b => b.Build());
            return logger.Value;
        });

        builder.Services.TryAddTransient<ITrnLogMessageBuilder, TrnLogMessageBuilder>();

        builder.Services.AddOptions<TrnLoggerOptions>();

        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<TrnLogListener, TslLogListener>());
        builder.Services.AddTransient<TslLoggerFactory>();

        return builder;
    }

    public static TslAppBuilderFake AddDataSupport(this TslAppBuilderFake builder)
    {
        builder.Services.Configure<TrnDataSupportOptions>(TslDataSupportOptionsService.LocalDbSectionKey,
                                                    builder.Configuration.GetSection(TslDataSupportOptionsService.LocalDbSectionKey));

        builder.Services.Configure<TrnDataSupportOptions>(TslDataSupportOptionsService.TMdmDevelopDbSectionKey,
                                                    builder.Configuration.GetSection(TslDataSupportOptionsService.TMdmDevelopDbSectionKey));

        builder.Services.Configure<TrnDataSupportOptions>(TslDataSupportOptionsService.TwsURA_LACESDbSectionKey,
                                                    builder.Configuration.GetSection(TslDataSupportOptionsService.TwsURA_LACESDbSectionKey));

        builder.Services.AddSingleton<ITslDataSupportOptionsServiceFactory, TslDataSupportOptionsServiceFactory>();

        builder.Services.TryAddEnumerable(ServiceDescriptor.Transient<ITrnDIInitializeService, TslDataSupportOptionsInitializer>());

        builder.Services.TryAddScoped<ITrnUndefinedDataSupport, TrnUndefinedDataSupport>();
        builder.Services.TryAddScoped<ITrnSqlServerSupport, TrnSqlServerSupport>();
        builder.Services.TryAddScoped<ITrnOracleSupport, TrnOracleSupport>();
        builder.Services.TryAddScoped<ITrnPostgreSQLSupport, TrnPostgreSQLSupport>();
        builder.Services.TryAddScoped<ITrnSqliteSupport, TrnSqliteSupport>();

        builder.Services.TryAddScoped<ITslDataSupportFactory, TslDataSupportFactory>();
        builder.Services.TryAddScoped<ITrnDataSupportFactory<TslDataSupportOptionsBuilder>, TslDataSupportFactory>();

        return builder;
    }

    public static TslAppBuilderFake AddContext(this TslAppBuilderFake builder)
    {
        builder.Services.TryAddSingleton<ITrnTextEncryptor>(c => TrnUnsecureClearTextEncryptor.Instance);

        builder.Services.AddSingleton(typeof(TslLogger), sp => sp.GetRequiredService<ITrnLogger>());

        builder.Services.TryAddSingleton<IMetricsFactoryStub>(c => TslMetricsFactory.Instance);

        builder.Services.TryAddSingleton<ITracesFactoryStub>(c => TslTracesFactory.Instance);

        builder.Services.TryAddSingleton<ITslHealthFactory>(c => TslHealthFactory.Instance);

        builder.Services.TryAddTransient<ITslUser, TslUser>();

        builder.Services.TryAddScoped(typeof(ITslContextFactory<>), typeof(TslContextFactory<>));
        builder.Services.TryAddScoped<ITrnContextFactory<TslDataSupportOptionsBuilder, TslContextOptions, ITslContext, TslContextBuilder<ITslContext>>, TslContextFactory<ITslContext>>();
        builder.Services.TryAddScoped<ITrnContextFactory<TslDataSupportOptionsBuilder, TslContextOptions, ITslContextStub, TslContextBuilder<ITslContextStub>>, TslContextFactory<ITslContextStub>>();
        builder.Services.TryAddScoped<ITslContext, TslContext>();
        builder.Services.TryAddScoped<ITslContextStub, TslContext>();

        return builder;
    }

    public static TslAppBuilderFake AddUnitsOfWork(this TslAppBuilderFake builder)
    {
        builder.Services.TryAddScoped(typeof(ITslUnitOfWorkFactory<,>), typeof(TslUnitOfWorkFactory<,>));

        return builder;
    }
}