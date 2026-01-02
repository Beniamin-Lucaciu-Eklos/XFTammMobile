using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.App;
using TammMobile.Core.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Tsm.Comm;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace TammMobile.App
{
    public abstract class TMPlatformService : TrnMobilePlatformService, ITMPlatformService
    {
        protected TMPlatformService()
        {
            //TMBL !![APP2APP]
            InstanceId = Guid.NewGuid().ToString("N");
        }

        public override async Task InitializeAsync(ITrnPermissionsManager permissionsManager)
        {
            try
            {
                PermissionsManager = permissionsManager;

                var permissionsStatus = await TryGrantTMPermissionsAsync();

                if (permissionsStatus != PermissionStatus.Granted)
                    throw new TrnUnauthorizeException($"{nameof(PermissionStatus)}: {permissionsStatus}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw;
            }
        }

        protected virtual async Task<PermissionStatus> TryGrantTMPermissionsAsync()
        {
            PermissionStatus status;

            try
            {
                if (Xamarin.Forms.Device.RuntimePlatform != Xamarin.Forms.Device.Android)
                {
                    status = await PermissionsManager.TryGrantPermissionAsync<Permissions.StorageRead>();
                    if (status != PermissionStatus.Granted)
                        return status;

                    status = await PermissionsManager.TryGrantPermissionAsync<Permissions.StorageWrite>();
                    if (status != PermissionStatus.Granted)
                        return status;
                }

                status = await PermissionsManager.TryGrantPermissionAsync<Permissions.Phone>();
                if (status != PermissionStatus.Granted)
                    return status;

                return status;
            }
            catch (Exception ex)
            {
                _ = ex;
                status = PermissionStatus.Unknown;
            }

            return status;
        }

        public TammMobilePlatform GetCurrentTammMobilePlatform()
        {
            var platform = DeviceInfo.Platform.ToString();

            return platform switch
            {
                "Android" => TammMobilePlatform.AndroidXamarin,

                "UWP" => TammMobilePlatform.UWPXamarin,

                "iOS" => Device.Idiom == TargetIdiom.Phone ? TammMobilePlatform.iOSXamarin : TammMobilePlatform.iPadOSXamarin,

                _ => TammMobilePlatform.Unknown
            };
        }

        public abstract string ExternalStoragePath { get; }

        public void DeleteLogFilesOlderThan(TMAppOptions appOptions, TMFileStorageOptions fileStorageOptions, DateTime lastDateToKeep, ITrnLogger logger)
        {
            try
            {
                var logFiles = Directory.GetFiles(fileStorageOptions.LogPath, "*.log");
                if (logFiles?.Length > 0)
                {
                    var prefixLength = appOptions.Name.Length + 1;
                    var dateTextLength = 8;

                    foreach (var logFile in logFiles)
                    {
                        var logFileName = Path.GetFileName(logFile);
                        DateTime? logFileDate = logFileName.SubstringSafe(prefixLength, dateTextLength).TryParseAsDateTime("yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        if (logFileDate?.Date < lastDateToKeep && File.Exists(logFile))
                        {
                            logger.WriteInfo($"Deleting {logFile}");
                            File.Delete(logFile);
                        }
                    }
                }
            }
            catch
            {
                //intentionally empty
            }
        }

        public void SetIncomingData(AppToAppIncomingData incomingData)
        {
            IncomingData = incomingData;
        }

        public void SetOutcomingData(AppToAppOutcomingData outcomingData)
        {
            OutcomingData = outcomingData;
        }

        public abstract Task<bool> IsBluetoothEnabledAsync();

        public abstract Task<bool> IsNfcEnabledAsync();

        public abstract Task<ICommDevice> AcquireNfcDevice(CancellationToken token);

        public abstract void ReleaseNfcDevice();

        public string InstanceId { get; }

        public AppToAppIncomingData IncomingData { get; private set; }

        public AppToAppOutcomingData OutcomingData { get; private set; }
    }
}
