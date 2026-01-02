using Microsoft.Extensions.DependencyInjection;
using SACObjects.Abstractions;
using System;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacFinalizeLoadingOptionsInitializer : ITrnDIInitializeService
{
    public void Initialize(IServiceProvider serviceProvider)
    {
        var application = serviceProvider.GetRequiredService<ISacApplication>();
        application.Configuration.Reload();
    }
}
