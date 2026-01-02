using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Tsm.Comm;

namespace TammMobile.Core.App;

public interface ITMPlatformService : ITrnMobilePlatformService
{
    TammMobilePlatform GetCurrentTammMobilePlatform();

    string ExternalStoragePath { get; }

    void DeleteLogFilesOlderThan(TMAppOptions appSettings, TMFileStorageOptions fileStorageSettings, DateTime lastDateToKeep, ITrnLogger logger);

    AppToAppIncomingData IncomingData { get; }

    AppToAppOutcomingData OutcomingData { get; }

    void SetOutcomingData(AppToAppOutcomingData outcomingData);

    Task<bool> IsBluetoothEnabledAsync();

    Task<bool> IsNfcEnabledAsync();

    Task<ICommDevice> AcquireNfcDevice(CancellationToken token);

    void ReleaseNfcDevice();

    string InstanceId { get; }
}