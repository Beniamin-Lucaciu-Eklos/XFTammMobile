using Microsoft.Extensions.Options;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;

namespace TammMobile.Core.Diagnostics;

public interface ITMDiagnosticsSettingsService : ITrnOptionsService<TMDiagnosticsOptions>
{
    public TrnReadonlyFlagsDictionary<string> LogTags { get; }
}

public class TMDiagnosticsOptionsService : TrnOptionsMonitorService<TMDiagnosticsOptions>, ITMDiagnosticsSettingsService
{
    public TMDiagnosticsOptionsService(IOptionsMonitor<TMDiagnosticsOptions> settings)
        : base(settings)
    {
    }

    public TrnReadonlyFlagsDictionary<string> LogTags => Options.LogTags;
}
