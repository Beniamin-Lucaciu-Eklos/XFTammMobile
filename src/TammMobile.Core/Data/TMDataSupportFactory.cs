using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data.Sqlite;

namespace TammMobile.Core.Data;

public interface ITMDataSupportFactory : ITrnDataSupportFactory<TMDataSupportOptionsBuilder>
{
}

public class TMDataSupportFactory : TrnDataSupportFactory<TMDataSupportOptionsBuilder>, ITMDataSupportFactory
{
    public TMDataSupportFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override TMDataSupportOptionsBuilder CreateBuilder()
    {
        return new TMDataSupportOptionsBuilder(ServiceProvider);
    }

    protected override ITrnDataSupport OnCreate()
    {
        var builder = CreateBuilder();

        builder.UseSqLite();

        var options = builder.Build();

        var dataSupport = CreateCore(options);

        return dataSupport;
    }

    protected override ITrnDataSupport CreateCore(TrnDataSupportOptions settings)
    {
        ITrnDataSupport dataSupport;

        switch (settings.DatabaseKind)
        {
            case TrnDatabaseKind.SQLite:
                dataSupport = ServiceProvider.GetRequiredService<ITrnSqliteSupport>();
                break;

            case TrnDatabaseKind.Undefined:
                dataSupport = ServiceProvider.GetRequiredService<ITrnUndefinedDataSupport>();
                break;

            default:
                throw new TrnNotSupportedException($"Unsupported database: {settings.DatabaseKind}");
        }

        var svcDataSupportOptions = new TMDataSupportOptionsService(settings);

        dataSupport.Use(svcDataSupportOptions);

        return dataSupport;
    }
}
