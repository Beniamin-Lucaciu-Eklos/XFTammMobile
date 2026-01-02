using System;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Abstractions.Users;
using Terranova.EIP.Model.BusinessLogic;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Multiprocess.DependencyInjection;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.App;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.GlobalResources;
using Terranova.EIP.Plugin.MDM.Security;
using Terranova.WebApi.App;
using Terranova.WebApi.IO;
using Unity;
using static System.FormattableString;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmApplication : TrnWebApiApplication, IMdmApplication
    {
        protected MdmApplication(ITrnDIContainer container)
            : base(container)
        {
        }

        public static IMdmApplication Current => Ensure(DIGlobal.Container);

        public static bool IsRegistered(IUnityContainer container) => container?.IsRegistered<IMdmApplication>() ?? false;

        public static IMdmApplication Ensure(IUnityContainer container)
        {
            IMdmApplication application = null;

            if (IsRegistered(container))
            {
                application = container.Resolve<IMdmApplication>();
            }
            else
            {
                TrnLogger.Instance.WriteInfo($"Registering application...");
                try
                {
#if DEBUG_TEST_FEATURES || RELEASE_TEST_FEATURES
                    container.AddExtension(new Diagnostic());
#endif
                    application = new MdmApplication(new TrnDIContainer(container));
                    container.RegisterFactory<IMdmApplication>(c => application);
                }
                catch (Exception ex)
                {
                    TrnLogger.Instance.WriteError(ex);
                    throw;
                }
            }

            return application;
        }

        public static void EnsureWebPages(UserControlBase uc)
        {
            TrnLogger.Instance.WriteInfo($"Start {nameof(EnsureWebPages)}");

            Ensure(DIGlobal.Container);

            DIGlobal.Container.BuildUp(uc.GetType().BaseType, uc);

            TrnLogger.Instance.WriteInfo($"End {nameof(EnsureWebPages)}");
        }

        protected override void Initialize()
        {
            TrnLogger.Instance.WriteInfo($"{PluginSettings.TAMMPluginCode}: Application initialize");

            Settings = new MdmAppSettings();
            Settings.Name = Properties.Resources.PluginName;
            Settings.Description = Name;

            Settings.PluginCode = PluginSettings.TAMMPluginCode;

            Settings.ModuleBase = PluginSettings.ModuleBase;

            Settings.PermissionCommandSend = PluginSettings.PermissionCommandSend;

            Settings.Version = Assembly.GetExecutingAssembly().GetVersion();

            Settings.HostId = ComputeHostId();

            Settings.StorageInfo = new MdmAppStorageInfo();

            Settings.LanguageTag = TrnUser.DefaultLanguageTag;
            Settings.LogTraceEnabled = true;

            InitializePaths();
        }

        private void InitializePaths()
        {
            OnInitializePaths();
            OnInitializeTemplateFolderContent();
        }

        protected virtual void OnInitializePaths()
        {
            var settingsName = Settings.Name;
            var storageInfo = Settings.StorageInfo;

            storageInfo.AppPath = Assembly.GetExecutingAssembly().GetPath();
            storageInfo.PersistentPath = EipPathHelper.GetPluginPersistentPath(settingsName);
            storageInfo.TemporaryPath = EipPathHelper.GetPluginTemporaryPath(settingsName);
            storageInfo.TemplatesPath = new TrnStoragePath(Path.Combine(storageInfo.PersistentPath.FullPath, "Templates"), mustCreateDirectory: true);
        }

        protected virtual void OnInitializeTemplateFolderContent()
        {
            try
            {
                string templatesPath = Settings.StorageInfo.TemplatesPath.FullPath;

                string versionPathFileName = FileStorageV1MappingHelper.EnsureTemplatesVersionFile(templatesPath);

                string installedTemplateVersion = File.ReadAllText(versionPathFileName);
                string currentVersion = FileStorageV1MappingHelper.TemplatesVersion.ToString();

                if (currentVersion != installedTemplateVersion)
                {
                    var templateResourceStore = FileStorageV1MappingHelper.FileTemplateAndGuideMap();

                    string currentNamespace = "Terranova.EIP.Plugin.MDM.Templates.";
                    var templateFiles = Directory.GetFiles(templatesPath);

                    if (templateFiles.Length > 0)
                    {
                        foreach (string file in templateFiles)
                        {
                            File.Delete(Path.Combine(templatesPath, file));
                        }
                    }

                    foreach (var resource in templateResourceStore)
                    {
                        Stream resFilestream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"{currentNamespace}{resource.Value}");

                        if (resFilestream != null)
                        {
                            using (resFilestream)
                            using (BinaryReader br = new BinaryReader(resFilestream))
                            using (FileStream fs = new FileStream(Path.Combine(templatesPath, resource.Value), FileMode.Create))
                            using (BinaryWriter bw = new BinaryWriter(fs))
                            {
                                byte[] ba = new byte[resFilestream.Length];
                                resFilestream.Read(ba, 0, ba.Length);
                                bw.Write(ba);
                            }
                        }
                    }

                    File.WriteAllText(versionPathFileName, currentVersion);
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        protected virtual string ComputeHostId()
        {
            using (var dp = new Model.Common.ECDataProvider())
            {
                var server = new lServer(dp);
                long? hostId = server.Current(Model.ORMapping.MachineComponentType.Core)?.UniqueID;

                return Invariant($"{hostId}").IfNullOrWhiteSpace(() => MdmConstants.AllHostsId);
            }
        }

        protected override void OnRegisterTypes()
        {
            try
            {
                Container.RegisterFactory<ITrnLogger>(c => TrnLogger.Instance);
                Container.RegisterInstance<ITrnResourcesService>(MdmResourceManager.Instance);
                Container.RegisterInstance<ITrnTextEncryptor>(new MdmTextEncryptor());

#if !DEBUG_TEST_FEATURES
                Container.RegisterType<IMdmDataSupportFactory, MdmDataSupportFactory>();
#else
                Container.RegisterType<IMdmDataSupportFactory, MdmDataSupportFactoryForTest>();
#endif

                Container.RegisterFactory<IMdmMetricsFactory>(c => MdmMetricsFactory.Instance);

                Container.RegisterFactory<IMdmMetaMetricsFactory>(c => MdmMetaMetricsFactory.Instance);

                Container.RegisterFactory<IMdmTracesFactory>(c => MdmTracesFactory.Instance);

                Container.RegisterFactory<IMdmHealthFactory>(c => MdmHealthFactory.Instance);

                Container.RegisterType<IMdmContextFactory, MdmContextFactory>();

                Container.RegisterFactory<IMdmUser>(c => new MdmUser());

                Container.RegisterType<IDeviceSecurityKeysRepositoryFactory, DeviceSecurityKeysRepositoryFactory>();
                Container.RegisterType<IDeviceSecurityTokenRepositoryFactory, DeviceSecurityTokenRepositoryFactory>();
                
                Container.RegisterFactory<MdmMassiveProcessingMarkerSettings>(c =>
                {
                    return new MdmMassiveProcessingMarkerSettings
                    {
                        MinValue = MdmConstants.DefaultProcessingMarkerMinValue,
                        MaxValue = MdmConstants.DefaultProcessingMarkerMaxValue,
                        CleanupHours = MdmConstants.DefaultProcessingMarkerCleanupHours
                    };
                });

                Container.RegisterSingleton<IMdmMassiveProcessingMarker, MdmMassiveProcessingMarker>();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        protected IMdmMetricsFactory MetricsFactory => Container.Resolve<IMdmMetricsFactory>();

        protected IMdmMetaMetricsFactory MetaMetricsFactory => Container.Resolve<IMdmMetaMetricsFactory>();

        protected IMdmTracesFactory TracesFactory => Container.Resolve<IMdmTracesFactory>();

        protected IMdmHealthFactory HealthFactory => Container.Resolve<IMdmHealthFactory>();

        public IMdmContextFactory ContextFactory => Container.Resolve<IMdmContextFactory>();

        public new IMdmStorageInfo StorageInfo => (IMdmStorageInfo)base.StorageInfo;

        public new MdmAppSettings Settings
        {
            get => (MdmAppSettings)base.Settings;
            set => base.Settings = value;
        }
    }
}