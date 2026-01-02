using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Tests.App;

public class DataSupportOptionsInitializerStub : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<IApplicationStub>();

        var builder = new DataSupportOptionsBuilderStub(serviceProvider)
            .ResetToDefaults()
            .Name(DataSupportOptionsServiceStub.LocalDbSectionKey)
            .ConnectionString("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=TDevOps_TMdmDevelop_TestComplete; Max Pool Size=200")
            .DatabaseKind(TrnDatabaseKind.SqlServer);

        var localDbOptions = builder.Build().Clone();

        application.RootConfigurationProvider.Set(localDbOptions.Name, localDbOptions);

        string userId = "EIP.Amdmr";

        builder.ResetToDefaults()
                .Name(DataSupportOptionsServiceStub.OracleDbSectionKey)
                .ConnectionString($"Data Source=(DESCRIPTION=(ADDRESS_LIST=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521)))(CONNECT_DATA=(SERVER=DEDICATED)(SERVICE_NAME=xe)));User ID={userId};password=sasasa")
                .DatabaseKind(TrnDatabaseKind.Oracle);

        var oracleDbOptions = builder.Build().Clone();

        application.RootConfigurationProvider.Set(oracleDbOptions.Name, oracleDbOptions);

        builder.ResetToDefaults()
                .Name(DataSupportOptionsServiceStub.PostgreSQLDbSectionKey)
                .ConnectionString("Server=127.0.0.1;Port=5432;Database=DBCoreTests;User ID=postgres;password=sasasa;")
                .DatabaseKind(TrnDatabaseKind.PostgreSQL);

        var postgreSQLDbOptions = builder.Build().Clone();

        application.RootConfigurationProvider.Set(postgreSQLDbOptions.Name, postgreSQLDbOptions);

        builder.ResetToDefaults()
                .Name(DataSupportOptionsServiceStub.SqLiteDbSectionKey)
                .ConnectionString("Data Source=:memory:")
                .DatabaseKind(TrnDatabaseKind.SQLite);

        var sqLiteDbOptions = builder.Build().Clone();
        application.RootConfigurationProvider.Set(sqLiteDbOptions.Name, sqLiteDbOptions);
    }
}
