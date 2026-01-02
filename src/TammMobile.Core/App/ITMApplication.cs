using System.Threading.Tasks;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.IO;
using TammMobile.Core.SoftwareOptions;
using Terranova.CrossPlatform.Core.Abstractions.Configuration;
using Terranova.CrossPlatform.Mobile.Core.App;

namespace TammMobile.Core.App;

public interface ITMApplication : ITrnMobileApplication
{
    Task RunAsync();

    new ITMPlatformService PlatformService { get; }

    ITrnConfigurationProvider RootConfigurationProvider { get; }

    new ITMAppOptionsService Options { get; }

    new ITMFileStorageOptionsService FileStorageOptions { get; }

    ITMSoftwareOptionsService SoftwareOptions { get; }

    ITMDiagnosticsSettingsService DiagnosticsOptions { get; }

#if DEBUG_TEST_FEATURES
    Debugging.ITMDebugSettingsService DebugOptions { get; }
#endif

    AppToApp AppToApp { get; }

    ITMSacRedis SacRedis { get; }
}