using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data.Oracle;
using Terranova.CrossPlatform.Core.Data.PostgreSQL;
using Terranova.CrossPlatform.Core.Data.Sqlite;
using Terranova.CrossPlatform.Core.Data.SqlServer;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public interface ITslDataSupportFactory : ITrnDataSupportFactory<TslDataSupportOptionsBuilder>
{
}

public class TslDataSupportFactory : TrnDataSupportFactory<TslDataSupportOptionsBuilder>, ITslDataSupportFactory
{
    public TslDataSupportFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override TslDataSupportOptionsBuilder CreateBuilder()
    {
        return new TslDataSupportOptionsBuilder(ServiceProvider);
    }

    protected override ITrnDataSupport CreateCore(TrnDataSupportOptions options)
    {
        ITrnDataSupport dataSupport;

        switch (options.DatabaseKind)
        {
            case TrnDatabaseKind.SqlServer:
                dataSupport = ServiceProvider.GetRequiredService<ITrnSqlServerSupport>();
                break;

            case TrnDatabaseKind.Oracle:
                dataSupport = ServiceProvider.GetRequiredService<ITrnOracleSupport>();
                break;

            case TrnDatabaseKind.PostgreSQL:
                dataSupport = ServiceProvider.GetRequiredService<ITrnPostgreSQLSupport>();
                break;

            case TrnDatabaseKind.SQLite:
                dataSupport = ServiceProvider.GetRequiredService<ITrnSqliteSupport>();
                break;

            case TrnDatabaseKind.Undefined:
                dataSupport = ServiceProvider.GetRequiredService<ITrnUndefinedDataSupport>();
                break;

            default:
                throw new TrnNotSupportedException($"Unsupported database: {options.DatabaseKind}");
        }

        var svcDataSupportSettings = new TslDataSupportOptionsService(options);

        dataSupport.Use(svcDataSupportSettings);

        return dataSupport;
    }
}
