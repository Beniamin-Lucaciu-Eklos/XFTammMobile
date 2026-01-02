using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace TammMobile.App;

public class TMSacInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.Use(serviceProvider);

        var configuration = serviceProvider.GetRequiredService<ITrnConfiguration>();

        //TMBL !![APP2APP]
        if (configuration.TryGetSource(SacAppOptions.ApplicationName) is null)
            configuration.AddSource(SacAppOptions.ApplicationName, new TrnMemoryConfigurationSource());

        var logger = serviceProvider.GetRequiredService<ITrnLogger>();
        LoggerManager.Adapter = new TrnTUFDefaultLoggerManagerAdapter(logger);
    }
}