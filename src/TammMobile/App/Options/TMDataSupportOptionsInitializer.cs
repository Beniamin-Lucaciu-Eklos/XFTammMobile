using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace TammMobile.App;

public class TMDataSupportOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var appSettings = serviceProvider.GetRequiredService<ITMAppOptionsService>();
        var fileStorageSettings = serviceProvider.GetRequiredService<ITMFileStorageOptionsService>();

        var databaseName = $"{appSettings.Name}.db";
        var databasePathFileName = Path.Combine(fileStorageSettings.DatabasePath, databaseName);

        var builder = new TMDataSupportOptionsBuilder(serviceProvider)
                .ResetToDefaults()
                .Name(TMDataSupportOptionsService.SqLiteDbSectionKey)
                .DatabaseName(databaseName)
                .DatabaseKind(TrnDatabaseKind.SQLite)
                .DatabaseVersion(appSettings.DatabaseVersion)
                .ConnectionString($"Data Source={databasePathFileName}")
                .MapperBehaviourKind(TrnMapperBehaviourKind.TerranovaMapperBehaviour)
                .Dto(TrnDtoSettings.Default);

        var sqLiteDbOptions = builder.Build().Clone();

        var application = serviceProvider.GetRequiredService<ITMApplication>();
        application.RootConfigurationProvider.Set(sqLiteDbOptions.Name, sqLiteDbOptions);
    }
}
