using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesProtocols;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class TerranovaHesIntegrationVirtualService : MdmVirtualService<IMdmUnitOfWork, TerranovaHesIntegrationVirtualServiceConfiguration>
    {
        public TerranovaHesIntegrationVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.TerranovaHesIntegration), provider, logger)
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

        public virtual ITerranovaHesIntegrationV1UnitOfWork BuildTerranovaHesIntegrationV1UnitOfWork()
        {
            return DependencyResolverV1.GetTerranovaHesIntegrationV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForMasterfilesCreateAndUpdateTriggerProcessing(configuration);
                StartTaskForFirmwareAlignment(configuration);
                StartTaskForSendCommands(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual Task ElaborateTriggerHesProtocolCodesUpdateAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.TerranovaHesIntegrationV1Service.ElaborateTriggerHesProtocolCodesUpdateAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ElaborateTriggerMasterfilesCreateAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.TerranovaHesIntegrationV1Service.ElaborateTriggerMasterfilesCreateAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ElaborateTriggerMasterfilesUpdateAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.TerranovaHesIntegrationV1Service.ElaborateTriggerMasterfilesUpdateAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task ElaborateTriggerMasterfilesSubstituteAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.TerranovaHesIntegrationV1Service.ElaborateTriggerMasterfilesSubstituteAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task FirmwareAlignmentAsync(IDeviceFirmwareV1Service firmwareService, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return firmwareService.AlignOnHesAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        private void StartTaskForMasterfilesCreateAndUpdateTriggerProcessing(TerranovaHesIntegrationVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName, TerranovaHesIntegrationVirtualServiceConfiguration.MasterfilesCreateAndUpdateTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (ITerranovaHesIntegrationV1UnitOfWork internaluow = BuildTerranovaHesIntegrationV1UnitOfWork())
                    {
                        // before the masterfiles creation, update the enabled protocol codes so that they can be used
                        await ElaborateTriggerHesProtocolCodesUpdateAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        await ElaborateTriggerMasterfilesCreateAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        await ElaborateTriggerMasterfilesUpdateAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                        await ElaborateTriggerMasterfilesSubstituteAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.MasterfilesCreateAndUpdate);
        }

        private void StartTaskForSendCommands(TerranovaHesIntegrationVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName, TerranovaHesIntegrationVirtualServiceConfiguration.SendCommandsTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (ITerranovaHesIntegrationV1UnitOfWork internaluow = BuildTerranovaHesIntegrationV1UnitOfWork())
                    {
                        await internaluow.Telemanagement.SendCommandsToTerranovaHesAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.SendCommands);
        }

        private void StartTaskForFirmwareAlignment(TerranovaHesIntegrationVirtualServiceConfiguration configuration)
        {
            CreateTask(TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName, TerranovaHesIntegrationVirtualServiceConfiguration.FirmwareAlignmentTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (var uow = BuildUnitOfWork())
                    {
                        var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                        var repoHesProtocol = new HesProtocolV1DbRepository() { UnitOfWork = uow };
                        var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                        var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = uow };
                        var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                        IDeviceFirmwareV1Service firmwareService = new DeviceFirmwareV1Service(repoFirmware, repoHesProtocol, repoPlugin, repoAttachments, repoFileStorage)
                        { UnitOfWork = uow };

                        await FirmwareAlignmentAsync(firmwareService, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.FirmwareAlignment);
        }
    }
}