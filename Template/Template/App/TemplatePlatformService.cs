using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.App;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.App;
using Terranova.CrossPlatform.Mobile.Template.Data;
using Xamarin.Essentials;

namespace Terranova.CrossPlatform.Mobile.Template.App
{
    public abstract class TemplatePlatformService : TrnMobilePlatformService, ITemplatePlatformService
    {
        public override async Task InitializeAsync(string externalStoragePath)
        {
            try
            {
                Configuration = new InitializerConfiguration();

                Configuration.Version.Acquire(GetVersion());

                var permissionsStatus = await TryGrantTMPermissionsAsync();
                if (permissionsStatus != PermissionStatus.Granted)
                    throw new TrnAuthException($"{nameof(PermissionStatus)}: {permissionsStatus}");

                InitializePaths(externalStoragePath);
                InitializeLogger(TraceEnabled);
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
                status = await TryGrantPermissionAsync<Permissions.StorageRead>();
                if (status != PermissionStatus.Granted)
                    return status;

                status = await TryGrantPermissionAsync<Permissions.StorageWrite>();
                if (status != PermissionStatus.Granted)
                    return status;

                status = await TryGrantPermissionAsync<Permissions.Phone>();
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

        private void InitializePaths(string externalStoragePath)
        {
            var storageInfo = Configuration.StorageInfo;

            storageInfo.AppPath = new TrnStoragePath(externalStoragePath, InitializerConfiguration.ApplicationFolder);

            storageInfo.PersistentPath = new TrnStoragePath(externalStoragePath, InitializerConfiguration.ApplicationFolder);

            storageInfo.TemporaryPath = new TrnStoragePath(storageInfo.AppPath.Root, Path.Combine(storageInfo.AppPath.Path, "Temp"));

            storageInfo.LogPath = new TrnStoragePath(storageInfo.AppPath.Root, Path.Combine(storageInfo.AppPath.Path, "Log"));

            storageInfo.DatabasePath = new TrnStoragePath(storageInfo.AppPath.Root, Path.Combine(storageInfo.AppPath.Path, "Db"));


        }

        private void InitializeLogger(bool traceEnabled)
        {
            TraceEnabled = true;
            var fileName = Configuration.Name + "_${date:format=yyyyMMdd}.log";
            var pathFileName = Path.Combine(Configuration.StorageInfo.LogPath.FullPath, fileName);
            TrnLogger.Setup(pathFileName, traceEnabled, true);
        }



        public new ITemplateAppConfiguration Configuration
        {
            get { return (ITemplateAppConfiguration)base.Configuration; }
            protected set { base.Configuration = value; }
        }

        public bool TraceEnabled { get; private set; }

        private class InitializerConfiguration : TemplateAppConfiguration
        {
            public const string ApplicationName = "TammMobile";

            public const string ApplicationFolder = "TAMM";

            public InitializerConfiguration()
            {
                Name = ApplicationName;

                Version = new TrnAppVersion();

                StorageInfo = new TemplateAppStorageInfo();

                DatabaseName = $"{ApplicationName}.db";

                WebApiTimeout = TimeSpan.FromSeconds(15);
                WebApiLoginTimeout = TimeSpan.FromSeconds(15);


            }
        }
    }
}
