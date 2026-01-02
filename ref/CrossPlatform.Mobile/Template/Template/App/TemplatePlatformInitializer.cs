using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Mobile.Core.App;
using Xamarin.Essentials;

namespace Terranova.CrossPlatform.Mobile.Template
{
    public interface ITemplatePlatformInitializer : ITrnMobilePlatformInitializer
    {
        ITemplateAppConfiguration Configuration { get; }

        string WFMCode { get; }

        string DatabaseName { get; }

        TemplateAppStorageInfo StorageInfo { get; }

        string LanguageTag { get; }
    }

    public abstract class TemplatePlatformInitializer : TrnMobilePlatformInitializer, ITemplatePlatformInitializer
    {
        private const string ApplicationName = "Terranova.Template";

        public override async Task InitializeAsync(bool isAppToApp, string externalStoragePath)
        {
            try
            {
                IsAppToApp = isAppToApp;

                Configuration.Version.Acquire(GetVersion());

                LanguageTag = Thread.CurrentThread.CurrentCulture.Name;

                var permissionsStatus = await TryGrantPermissionsAsync();
                if (permissionsStatus != PermissionStatus.Granted)
                    throw new TrnAuthException($"{nameof(PermissionStatus)}: {permissionsStatus}");

                InitializePaths(externalStoragePath);
                InitializeLogger(TraceEnabled);
                LogApplicationStart();
            }
            catch (Exception ex)
            {
                Console.WriteLine(TrnLogger.GetExceptionDetailsMessage(ex));
            }
        }

        private async Task<PermissionStatus> TryGrantPermissionsAsync()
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
            StorageInfo.AppPath = new TrnStoragePath(externalStoragePath, "Template");

            StorageInfo.PersistentPath = new TrnStoragePath(externalStoragePath, "Template");

            StorageInfo.TemporaryPath = new TrnStoragePath(StorageInfo.AppPath.Root, Path.Combine(StorageInfo.AppPath.Path, "Temp"));

            StorageInfo.LogPath = new TrnStoragePath(StorageInfo.AppPath.Root, Path.Combine(StorageInfo.AppPath.Path, "Log"));

            StorageInfo.DatabasePath = new TrnStoragePath(StorageInfo.AppPath.Root, Path.Combine(StorageInfo.AppPath.Path, "Db"));

            StorageInfo.ImportPath = new TrnStoragePath(StorageInfo.AppPath.Root, Path.Combine(StorageInfo.AppPath.Path, "Import"));
        }

        private void InitializeLogger(bool traceEnabled)
        {
            var fileName = ApplicationName + "_${date:format=yyyyMMdd}.log";
            var pathFileName = Path.Combine(StorageInfo.LogPath.FullPath, fileName);
            TrnLogger.Setup(pathFileName, traceEnabled, true);
        }

        private void LogApplicationStart()
        {
            string mode = IsAppToApp ? "AppToApp" : "Stand-alone";
            TrnLogger.Instance.WriteApplicationStart(Configuration.Version, mode);
        }

        public string WFMCode => "TemplateWFMCode";

        public string DatabaseName => $"{ApplicationName}.db";

        public string LanguageTag { get; private set; }

        public TemplateAppStorageInfo StorageInfo { get; } = new TemplateAppStorageInfo();

        public ITemplateAppConfiguration Configuration { get; } = new InitializerConfiguration();

        public readonly bool TraceEnabled = true;

        private class InitializerConfiguration : TemplateAppConfiguration
        {
            public InitializerConfiguration()
            {
#if !DEBUG
                WebApiTimeout = TimeSpan.FromSeconds(15);
                WebApiLoginTimeout = TimeSpan.FromSeconds(15);
                HasLicenseManagement = true;
                HasUserProfileManagement = false;
#else
                WebApiLoginTimeout = TimeSpan.FromSeconds(15);
                WebApiTimeout = Timeout.InfiniteTimeSpan;

                HasLicenseManagement = true;
                HasUserProfileManagement = false;
#endif
            }
        }
    }
}
