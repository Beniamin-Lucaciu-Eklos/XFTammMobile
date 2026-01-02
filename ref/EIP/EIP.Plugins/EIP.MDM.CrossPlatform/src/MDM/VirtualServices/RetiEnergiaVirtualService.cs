using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.VirtualService;
using Terranova.EIP.Plugin.MDM.App;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.VirtualServices
{
    [VirtualService(VirtualServicesKeys.RetiEnergiaVirtualServiceConfiguration.ServiceName, typeof(GlobalResources.VirtualServices))]
    public class RetiEnergiaVirtualService : MdmVirtualService<IMdmUnitOfWork, RetiEnergiaVirtualServiceConfiguration>
    {

        public RetiEnergiaVirtualService(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
             : base(nameof(VirtualServiceLogTags.RetiEnergia), provider, logger)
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

        protected override void OnStart()
        {
            Logger.WriteDebug("Starting", Tag);
            try
            {
                var configuration = this.GetVirtualServiceConfiguration();

                if (configuration == null) //only for Sonarqube
                    return;

                StartTaskForNotifyStandAloneCommandsOutcome(configuration);
                StartTaskForNotifyWorkOrdersOutcome(configuration);
                StartTaskForSupplyPointMetersApplyCommissioningAndNotify(configuration);
                StartTaskForSupplyPointMetersApply2GEnablingAndNotify(configuration);
                StartTaskForSendQuarterHourLoadProfile(configuration);
                StartTaskForWorkOrdersComputePerformanceAndNotify(configuration);
                StartTaskForSendDeviceData(configuration);

                Logger.WriteDebug("Started", Tag);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        protected virtual Task NotifyStandAloneCommandsOutcomeAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task NotifyWorkOrdersOutcomeAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.NotifyWorkOrdersOutcomeToRetiEnergiaAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task SupplyPointMetersApplyCommissioningAndNotifyToErpV1Async(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.ApplyCommissioningAlghorithmAndNotifyToErpAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task SupplyPointMetersApply2GEnablingAndNotifyToErpAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.Apply2GEnablingAlghorithmAndNotifyToErpAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task DataExportSendQuarterHourLoadProfileToErpAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.SendQuarterHourLoadProfileToErpAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task WorkOrdersComputePerformanceAndNotifyForRetiEnergiaAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.ComputeWorkOrderPerformanceAndNotifyForRetiEnergiaAsync(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        protected virtual Task SendDeviceDataAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return uow.RetiEnergia.SendDeviceDataToRetiEnergiaV1Async(maxItemsPerIteration, maxIterations, cancellationToken);
        }

        private void StartTaskForNotifyStandAloneCommandsOutcome(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.NotifyStandAloneCommandsOutcomeToErpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await NotifyStandAloneCommandsOutcomeAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.NotifyStandAloneCommandsOutcomeToErp);
        }

        private void StartTaskForNotifyWorkOrdersOutcome(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.WorkOrderNotifyOutcomeToErpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await NotifyWorkOrdersOutcomeAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersNotifyOutcomeToErp);
        }

        private void StartTaskForSupplyPointMetersApplyCommissioningAndNotify(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.SupplyPointMetersCommissioningAndNotifyToErpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await SupplyPointMetersApplyCommissioningAndNotifyToErpV1Async(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.SupplyPointMetersCommissioningAndNotifyToErp);
        }

        private void StartTaskForSupplyPointMetersApply2GEnablingAndNotify(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.SupplyPointMeters2GEnablingAndNotifyToErpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await SupplyPointMetersApply2GEnablingAndNotifyToErpAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.SupplyPointMeters2GEnablingAndNotifyToErp);
        }

        private void StartTaskForSendQuarterHourLoadProfile(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.DataExportSendQuarterHourLoadProfileToErpTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await DataExportSendQuarterHourLoadProfileToErpAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.DataExportSendQuarterHourLoadProfileToErp);
        }

        private void StartTaskForWorkOrdersComputePerformanceAndNotify(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.WorkOrdersComputePerformanceAndNotifyForRetiEnergiaTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await WorkOrdersComputePerformanceAndNotifyForRetiEnergiaAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token).ConfigureAwait(false);
                    }
                },
                configuration.WorkOrdersComputePerformanceAndNotifyForRetiEnergia);
        }

        private void StartTaskForSendDeviceData(RetiEnergiaVirtualServiceConfiguration configuration)
        {
            CreateTask(RetiEnergiaVirtualServiceConfiguration.ServiceName, RetiEnergiaVirtualServiceConfiguration.SendSendDeviceDataToRetiEnergiaTaskName, BuildUnitOfWork(),
                async (maxItemsPerIteration, maxIterations) =>
                {
                    using (IMdmUnitOfWork internaluow = BuildUnitOfWork())
                    {
                        await SendDeviceDataAsync(internaluow, maxItemsPerIteration, maxIterations, CancellationTokenSource.Token);
                    }
                },
                configuration.SendDeviceDataToRetiEnergia);
        }
    }
}