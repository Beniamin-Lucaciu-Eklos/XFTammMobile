using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.MasterfilesManagementSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceSynchronization;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.MasterfilesManagementVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class MasterfilesManagementVirtualService : MdmVirtualService<IMdmUnitOfWork, MasterfilesManagementVirtualServiceConfiguration>
    {

        public MasterfilesManagementVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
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

        public virtual IWarehouseDeviceV1UnitOfWork BuildWarehouseDeviceV1UnitOfWork()
        {
            return DependencyResolverV1.GetWarehouseDeviceV1UnitOfWork(BuildContext());
        }

        public virtual ISupplyPointMeterV1UnitOfWork BuildSupplyPointMeterV1UnitOfWork()
        {
            return DependencyResolverV1.GetSupplyPointMeterV1UnitOfWork(BuildContext());
        }

        public virtual ISupplyPointV1UnitOfWork BuildSupplyPointV1UnitOfWork()
        {
            return DependencyResolverV1.GetSupplyPointV1UnitOfWork(BuildContext());
        }
        public virtual IWorkForceSynchronizationV1UnitOfWork BuildWorkForceSynchronizationV1UnitOfWork()
        {
            return DependencyResolverV1.GetWorkForceSynchronizationV1UnitOfWork(BuildContext());
        }

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();
                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForMasterFileSynchronization(configuration);
                StartTaskForHesConfigurationChangeTriggerProcessing(configuration);
                StartTaskForWorkforceSynchronization(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private void StartTaskForMasterFileSynchronization(MasterfilesManagementVirtualServiceConfiguration configuration)
        {
            CreateTask(MasterfilesManagementVirtualServiceConfiguration.ServiceName, MasterfilesManagementVirtualServiceConfiguration.MasterfilesSynchronizationTaskName, BuildUnitOfWork(),
                    async (maxItemsPerIteration, maxIterations) =>
                    {
                        using (ISupplyPointV1UnitOfWork internaluow = BuildSupplyPointV1UnitOfWork())
                        {
                            var threshold = configuration?.SupplyPointSynchronization_UpdateTresholdInHours ?? MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;
                            await internaluow.SupplyPointV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                            await internaluow.SupplyPointV1Service.CheckDataChangeForTriggerCreationAsync(maxItemsPerIteration, maxIterations, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                        }
                        using (IWarehouseDeviceV1UnitOfWork internaluow = BuildWarehouseDeviceV1UnitOfWork())
                        {
                            var threshold = configuration?.WarehouseDevicesSynchronization_UpdateTresholdInHours ?? MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;
                            await internaluow.WarehouseDeviceV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                            await internaluow.WarehouseDeviceV1Service.CheckDataChangeForTriggerCreationAsync(maxItemsPerIteration, maxIterations, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                        }
                        using (ISupplyPointMeterV1UnitOfWork internaluow = BuildSupplyPointMeterV1UnitOfWork())
                        {
                            var threshold = configuration?.SupplyPointMeterSynchronization_UpdateTresholdInHours ?? MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;
                            await internaluow.SupplyPointMeterV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                            await internaluow.SupplyPointMeterV1Service.CheckDataChangeForTriggerCreationAsync(maxItemsPerIteration, maxIterations, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    },
                configuration.MasterfileSynchronization);
        }

        private void StartTaskForHesConfigurationChangeTriggerProcessing(MasterfilesManagementVirtualServiceConfiguration configuration)
        {
            CreateTask(MasterfilesManagementVirtualServiceConfiguration.ServiceName, MasterfilesManagementVirtualServiceConfiguration.TriggerHesConfigurationTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IWarehouseDeviceV1UnitOfWork internaluow = BuildWarehouseDeviceV1UnitOfWork())
                    {
                        await internaluow.WarehouseDeviceV1Service.ElaborateTriggerHesConfigurationAsync(maxItemsPerIteration,
                                maxIterations, CancellationTokenSource.Token)
                                .ConfigureAwait(false);
                    }
                },
                configuration.TriggerHesConfiguration);
        }

        private void StartTaskForWorkforceSynchronization(MasterfilesManagementVirtualServiceConfiguration configuration)
        {
            CreateTask(MasterfilesManagementVirtualServiceConfiguration.ServiceName, MasterfilesManagementVirtualServiceConfiguration.WorkforceSynchronizationTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IWorkForceSynchronizationV1UnitOfWork internaluow = BuildWorkForceSynchronizationV1UnitOfWork())
                    {
                        try
                        {
                            var threshold = configuration?.WorkforceSynchronization_UpdateTresholdInHours ?? MasterfilesManagementVirtualServiceConfiguration.DefaultUpdateThresholdInHours;

                            var companies = UnitOfWork.Framework.SearchCompanies(false, null, null);
                            var enabledTriggersForCompanies = internaluow.Masterfiles.GetEnabledWorkforceTriggersForCompanies(UnitOfWork.Context, companies, (companyId, searchParams) => UnitOfWork.Framework.SearchForCompanySwSettingBaseInfo(companyId, searchParams));

                            if (!enabledTriggersForCompanies.IsNullOrEmpty())
                            {
                                // synchronize missing records
                                await internaluow.WorkforceOperationalUnitV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(maxItemsPerIteration, maxIterations, enabledTriggersForCompanies, CancellationTokenSource.Token).ConfigureAwait(false);
                                await internaluow.WorkforceOperatorV1Service.SynchronizeFromMasterTableToTammExtendedTableAsync(maxItemsPerIteration, maxIterations, enabledTriggersForCompanies, CancellationTokenSource.Token).ConfigureAwait(false);

                                // manage data change
                                await internaluow.WorkforceOperationalUnitV1Service.CheckDataChangeForTriggerCreationAsync(maxItemsPerIteration, maxIterations, enabledTriggersForCompanies, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                                await internaluow.WorkforceOperatorV1Service.CheckDataChangeForTriggerCreationAsync(maxItemsPerIteration, maxIterations, enabledTriggersForCompanies, threshold, CancellationTokenSource.Token).ConfigureAwait(false);
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex, "Error running the task for workforce synchronization");
                        }
                    }
                },
                configuration.WorkforceSynchronization);
        }

    }
}
