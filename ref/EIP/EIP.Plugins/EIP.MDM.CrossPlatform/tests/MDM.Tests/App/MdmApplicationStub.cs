using System;
using System.IO;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.IO;
using Terranova.EIP.Multiprocess.DependencyInjection;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.App;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Users;
using Terranova.EIP.Plugin.MDM.App;
using Unity;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public class MdmApplicationStub : MdmApplication
    {
        public MdmApplicationStub(TrnDIContainer container)
            : base(container)
        {
        }

        public static new MdmApplicationStub Current => Ensure(DIGlobal.Container);

        public static new MdmApplicationStub Ensure(IUnityContainer container)
        {
            MdmApplicationStub application = null;

            if (MdmApplicationStub.IsRegistered(container))
            {
                application = (MdmApplicationStub)container.Resolve<IMdmApplication>();
            }
            else
            {
                TrnLogger.Instance.WriteInfo($"Registering application...");
                try
                {
                    container.AddExtension(new Diagnostic());

                    application = new MdmApplicationStub(new TrnDIContainer(container));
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

        protected override void OnInitializePaths()
        {
            var storageInfo = Settings.StorageInfo;

            storageInfo.AppPath = new TrnStoragePath(Path.GetFullPath(Path.Combine(Assembly.GetExecutingAssembly().GetPath().FullPath, "..\\..\\..\\..\\")));
            storageInfo.PersistentPath = new TrnStoragePath(Path.Combine(storageInfo.AppPath.FullPath, "Persistent"));
            storageInfo.TemporaryPath = new TrnStoragePath(Path.Combine(storageInfo.AppPath.FullPath, "Temporary"));
            storageInfo.TemplatesPath = new TrnStoragePath(Path.Combine(storageInfo.PersistentPath.FullPath, "Templates"), mustCreateDirectory: true);
        }

        protected override string ComputeHostId()
        {
            return MdmConstants.AllHostsId;
        }

        protected override void OnRegisterTypes()
        {
            base.OnRegisterTypes();

            Container.RegisterFactory<ITrnLogger>(c => new TrnLoggerStub());

            Container.RegisterType<IMdmDataSupportFactory, MdmDataSupportFactoryStub>();

            Container.RegisterFactory<IMdmMetricsFactory>(c => MdmMetricsFactoryStub.Instance);

            Container.RegisterFactory<IMdmMetaMetricsFactory>(c => MdmMetaMetricsFactoryStub.Instance);

            Container.RegisterFactory<IMdmTracesFactory>(c => MdmTracesFactoryStub.Instance);

            Container.RegisterFactory<IMdmHealthFactory>(c => MdmHealthFactoryStub.Instance);

            Container.RegisterType<IMdmContextFactory, MdmContextFactoryStub>();

            Container.RegisterFactory<IMdmUser>(c => new MdmUser().Acquire(MdmContextFactoryStub.GetAuthenticatedUser()));
        }

        public new MdmContextFactoryStub ContextFactory => (MdmContextFactoryStub)Container.Resolve<IMdmContextFactory>();
    }
}
