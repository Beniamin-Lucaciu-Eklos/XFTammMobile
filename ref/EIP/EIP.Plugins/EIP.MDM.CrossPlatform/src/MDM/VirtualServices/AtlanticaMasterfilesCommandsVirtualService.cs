using System;
using System.Threading;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.AtlMasterfilesCommandsVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class AtlanticaMasterfilesCommandsVirtualService : MdmVirtualService<IMdmUnitOfWork, AtlMasterfilesCommandsVirtualServiceConfiguration>
    {

        public AtlanticaMasterfilesCommandsVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.MasterfilesManagement), provider, logger)
        {
        }

        protected override IMdmUnitOfWork BuildUnitOfWork()
        {
            IMdmContext context = BuildContext();
            return new MdmV1UnitOfWork(context);
        }

        protected virtual IMdmContext BuildContext()
        {
            var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
            return context;
        }

        public virtual IAtlanticaMasterfileCommandsV1UnitOfWork BuildAtlMasterfileCommandsV1UnitOfWork()
        {
            return DependencyResolverV1.GetAtlMasterfileCommandsV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();
                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForMasterFileCommandsCreation(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private void StartTaskForMasterFileCommandsCreation(AtlMasterfilesCommandsVirtualServiceConfiguration configuration)
        {
            CreateTask(AtlMasterfilesCommandsVirtualServiceConfiguration.ServiceName, AtlMasterfilesCommandsVirtualServiceConfiguration.AtlMasterfileCommandsTaskName, BuildUnitOfWork(),
                    async (maxItemsPerIteration, maxIterations) =>
                    {
                        using (IAtlanticaMasterfileCommandsV1UnitOfWork internaluow = BuildAtlMasterfileCommandsV1UnitOfWork())
                        {
                            await internaluow.AtlMasterfileCommandsV1Service.ProcessTriggersForCommandCreationAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token)
                                    .ConfigureAwait(false);
                        }
                    },
                configuration.AtlMasterfileCommands);
        }
    }
}