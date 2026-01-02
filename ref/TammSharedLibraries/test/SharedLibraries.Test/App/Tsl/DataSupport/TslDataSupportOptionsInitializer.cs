using Microsoft.Extensions.DependencyInjection;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.SharedLibraries.Test.App;

public class TslDataSupportOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ITslApplicationFake>();

        var options = new TslAppOptions();

        var builder = new TslDataSupportOptionsBuilder(serviceProvider)
            .ResetToDefaults()
            .Name(TslDataSupportOptionsService.LocalDbSectionKey)
            .ConnectionString("Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog=TDevOps_TMdmDevelop_TestComplete; Integrated Security = True; Persist Security Info = False; Pooling = False; MultipleActiveResultSets = False; Encrypt = False; TrustServerCertificate = False;")
            .DatabaseKind(TrnDatabaseKind.SqlServer);

        var localDbOptions = builder.Build().Clone();

        application.RootConfigurationProvider.Set(localDbOptions.Name, localDbOptions);

        builder.ResetToDefaults()
                .Name(TslDataSupportOptionsService.TMdmDevelopDbSectionKey)
                .ConnectionString("Data Source=172.31.60.68;Initial Catalog=TMdmDevelop_Tests;User Id=mdmapp;Password=t3rran0va!;")
                .DatabaseKind(TrnDatabaseKind.SqlServer);

        var TMdmDevelopOptions = builder.Build().Clone();

        application.RootConfigurationProvider.Set(TMdmDevelopOptions.Name, TMdmDevelopOptions);

        builder.ResetToDefaults()
                .Name(TslDataSupportOptionsService.TwsURA_LACESDbSectionKey)
                .ConnectionString("Data Source=10.0.120.138,1433;Initial Catalog=twsURA_LACES;User Id=retapp;Password=rasapi;")
                .DatabaseKind(TrnDatabaseKind.SqlServer);

        var TwsUraLacesOptions = builder.Build().Clone();
        application.RootConfigurationProvider.Set(TwsUraLacesOptions.Name, TwsUraLacesOptions);
    }
}
