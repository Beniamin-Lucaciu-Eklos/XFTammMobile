using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public class RetiEnergiaVirtualServiceForTest : RetiEnergiaVirtualService, IVirtualServiceTester
    {
        // Use a 0 delay to speedup tests
        private const int TaskDelaySec = 0;
        private const int LPExportMonthsBackward = 1;

        public bool NotifyStandAloneCommandsOutcomeToErpEnabled { get; set; }
        public bool WorkOrdersNotifyOutcomeToErpEnabled { get; set; }
        public bool SupplyPointMetersApplyCommissioningAndNotifyToErpEnabled { get; set; }
        public bool SupplyPointMetersApply2GEnablingAndNotifyToErpEnabled { get; set; }
        public bool DataExportSendQuarterHourLoadProfileToErpEnabled { get; set; }
        public bool WorkOrdersComputePerformanceAndNotifyEnabled { get; set; }
        public bool SendDeviceDataToErpEnabled { get; set; }

        public RetiEnergiaVirtualServiceForTest(Model.Common.ECDataProvider provider, LoggerManager logger) : base(provider, logger)
        {
            NotifyStandAloneCommandsOutcomeToErpEnabled = true;
            WorkOrdersNotifyOutcomeToErpEnabled = true;
            SupplyPointMetersApplyCommissioningAndNotifyToErpEnabled = true;
            SupplyPointMetersApply2GEnablingAndNotifyToErpEnabled = true;
            DataExportSendQuarterHourLoadProfileToErpEnabled = true;
            WorkOrdersComputePerformanceAndNotifyEnabled = true;
            SendDeviceDataToErpEnabled = true;
        }

        protected override RetiEnergiaVirtualServiceConfiguration GetVirtualServiceConfiguration()
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultRetiEnergiaVirtualServiceConfiguration();
            configuration.NotifyStandAloneCommandsOutcomeToErp.Enabled = NotifyStandAloneCommandsOutcomeToErpEnabled;
            configuration.NotifyStandAloneCommandsOutcomeToErp.Delay = TaskDelaySec;
            configuration.WorkOrdersNotifyOutcomeToErp.Enabled = WorkOrdersNotifyOutcomeToErpEnabled;
            configuration.WorkOrdersNotifyOutcomeToErp.Delay = TaskDelaySec;
            configuration.SupplyPointMetersCommissioningAndNotifyToErp.Enabled = SupplyPointMetersApplyCommissioningAndNotifyToErpEnabled;
            configuration.SupplyPointMetersCommissioningAndNotifyToErp.Delay = TaskDelaySec;
            configuration.SupplyPointMeters2GEnablingAndNotifyToErp.Enabled = SupplyPointMetersApply2GEnablingAndNotifyToErpEnabled;
            configuration.SupplyPointMeters2GEnablingAndNotifyToErp.Delay = TaskDelaySec;
            configuration.DataExportSendQuarterHourLoadProfileToErp.Enabled = DataExportSendQuarterHourLoadProfileToErpEnabled;
            configuration.DataExportSendQuarterHourLoadProfileToErp.Delay = TaskDelaySec;
            configuration.WorkOrdersComputePerformanceAndNotifyForRetiEnergia.Enabled = WorkOrdersComputePerformanceAndNotifyEnabled;
            configuration.WorkOrdersComputePerformanceAndNotifyForRetiEnergia.Delay = TaskDelaySec;
            configuration.SendDeviceDataToRetiEnergia.Enabled = SendDeviceDataToErpEnabled;
            configuration.SendDeviceDataToRetiEnergia.Delay = TaskDelaySec;

            return configuration;
        }

        protected override Task NotifyStandAloneCommandsOutcomeAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        protected override Task NotifyWorkOrdersOutcomeAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        protected override Task SupplyPointMetersApplyCommissioningAndNotifyToErpV1Async(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        protected override async Task SupplyPointMetersApply2GEnablingAndNotifyToErpAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task DataExportSendQuarterHourLoadProfileToErpAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task WorkOrdersComputePerformanceAndNotifyForRetiEnergiaAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
        protected override async Task SendDeviceDataAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
    }

    [Collection(NonParallelCollection)]
    public class RetiEnergiaVirtualServiceTester : MdmNonParallelTester
    {
        [Theory()]
        [InlineData(false, false, false, false, false, false, false)]
        [InlineData(true, false, false, false, false, false, false)]
        [InlineData(false, true, false, false, false, false, false)]
        [InlineData(false, false, true, false, false, false, false)]
        [InlineData(false, false, false, true, false, false, false)]
        [InlineData(false, false, false, false, true, false, false)]
        [InlineData(false, false, false, false, false, true, false)]
        [InlineData(false, false, false, false, false, false, true)]
        [InlineData(true, true, true, true, true, true, true)]
        public async Task TestStartVirtualServiceAsync(bool notifyStandAloneCommandsOutcome, bool notifyOutcomeToErp, bool applyCommissioning, bool apply2GEnabling, bool sendLoadProfileToErp, bool computePerformance, bool sendDeviceData)
        {
            var serviceName = RetiEnergiaVirtualServiceConfiguration.ServiceName;
            var taskKeys = new List<string>()
            {
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.NotifyStandAloneCommandsOutcomeToErpTaskName}",
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.WorkOrderNotifyOutcomeToErpTaskName}",
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.SupplyPointMetersCommissioningAndNotifyToErpTaskName}",
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.SupplyPointMeters2GEnablingAndNotifyToErpTaskName}",
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.DataExportSendQuarterHourLoadProfileToErpTaskName}",
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.WorkOrdersComputePerformanceAndNotifyForRetiEnergiaTaskName}",
                $"{serviceName}-{RetiEnergiaVirtualServiceConfiguration.SendSendDeviceDataToRetiEnergiaTaskName}"
            };
            var taskEnabled = new List<bool>()
            {
                notifyStandAloneCommandsOutcome,
                notifyOutcomeToErp,
                applyCommissioning,
                apply2GEnabling,
                sendLoadProfileToErp,
                computePerformance,
                sendDeviceData
            };

            var virtualService = new RetiEnergiaVirtualServiceForTest(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager())
            {
                NotifyStandAloneCommandsOutcomeToErpEnabled = notifyStandAloneCommandsOutcome,
                WorkOrdersNotifyOutcomeToErpEnabled = notifyOutcomeToErp,
                SupplyPointMetersApplyCommissioningAndNotifyToErpEnabled = applyCommissioning,
                SupplyPointMetersApply2GEnablingAndNotifyToErpEnabled = apply2GEnabling,
                DataExportSendQuarterHourLoadProfileToErpEnabled = sendLoadProfileToErp,
                WorkOrdersComputePerformanceAndNotifyEnabled = computePerformance,
                SendDeviceDataToErpEnabled = sendDeviceData
            };

            await VirtualServicesTesterUtils.TestVirtualServiceRunAsync(virtualService, taskKeys, taskEnabled).ConfigureAwait(false);
        }
    }
}
