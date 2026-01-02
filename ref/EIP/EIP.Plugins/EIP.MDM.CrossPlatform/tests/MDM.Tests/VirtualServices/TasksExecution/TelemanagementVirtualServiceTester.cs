using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public class TelemanagementVirtualServiceForTest : TelemanagementVirtualService, IVirtualServiceTester
    {
        // Use a 0 delay to speedup tests
        private const int TaskDelaySec = 0;

        public bool WorkOrdersValidateAndProcessIncomingRequestsTaskEnabled { get; set; }
        public bool WorkOrdersWorkFlowManagerTaskEnabled { get; set; }
        public bool WorkOrdersProcessExpiredTaskEnabled { get; set; }
        public bool WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled { get; set; }
        public bool WorkOrdersImportBufferedCommandsTaskEnabled { get; set; }
        public bool CommandsProcessStandAloneCommandsTaskEnabled { get; set; }

        public TelemanagementVirtualServiceForTest(Model.Common.ECDataProvider provider, LoggerManager logger) : base(provider, logger)
        {
            WorkOrdersValidateAndProcessIncomingRequestsTaskEnabled = true;
            WorkOrdersWorkFlowManagerTaskEnabled = true;
            WorkOrdersProcessExpiredTaskEnabled = true;
            WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled = true;
            WorkOrdersImportBufferedCommandsTaskEnabled = true;
            CommandsProcessStandAloneCommandsTaskEnabled = true;
        }

        protected override TelemanagementVirtualServiceConfiguration GetVirtualServiceConfiguration()
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultTelemanagementVirtualServiceConfiguration();
            configuration.WorkOrdersValidateAndProcessIncomingRequests.Enabled = WorkOrdersValidateAndProcessIncomingRequestsTaskEnabled;
            configuration.WorkOrdersValidateAndProcessIncomingRequests.Delay = TaskDelaySec;
            configuration.WorkOrdersWorkFlowManager.Enabled = WorkOrdersWorkFlowManagerTaskEnabled;
            configuration.WorkOrdersWorkFlowManager.Delay = TaskDelaySec;
            configuration.WorkOrdersProcessExpired.Enabled = WorkOrdersProcessExpiredTaskEnabled;
            configuration.WorkOrdersProcessExpired.Delay = TaskDelaySec;
            configuration.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures.Enabled = WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled;
            configuration.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures.Delay = TaskDelaySec;
            configuration.WorkOrdersImportCommandsRawData.Enabled = WorkOrdersImportBufferedCommandsTaskEnabled;
            configuration.WorkOrdersImportCommandsRawData.Delay = TaskDelaySec;
            configuration.CommandsProcessStandAloneCommands.Enabled = CommandsProcessStandAloneCommandsTaskEnabled;
            configuration.CommandsProcessStandAloneCommands.Delay = TaskDelaySec;

            return configuration;
        }

        protected override async Task ValidateAndProcessIncomingWorkOrdersAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task WorkOrdersWorkFlowManagerAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task ApplyStrategyForExpiredWorkOrdersAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task ApplyMassiveWorkOrdersUpdateProceduresAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task WorkOrdersImportCommandsRawDataAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task ProcessStandAloneCommandsAsync(IMdmUnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
    }

    [Collection(NonParallelCollection)]
    public class TelemanagementVirtualServiceTester : MdmNonParallelTester
    {
        [Theory()]
        [InlineData(true, false, false, false, false, false)]
        [InlineData(false, true, false, false, false, false)]
        [InlineData(false, false, true, false, false, false)]
        [InlineData(false, false, false, true, false, false)]
        [InlineData(false, false, false, false, true, false)]
        [InlineData(false, false, false, false, false, true)]
        [InlineData(true, true, true, true, true, true)]
        public async Task TestStartVirtualServiceAsync(bool workOrdersValidateAndProcessIncomingRequestsTaskEnabled, bool workOrdersWorkFlowManagerTaskEnabled, bool workOrdersProcessExpiredTaskEnabled, bool workOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled, bool workOrdersImportBufferedCommandsTaskEnabled, bool commandsProcessStandAloneCommandsTaskEnabled)
        {
            var serviceName = TelemanagementVirtualServiceConfiguration.ServiceName;
            var taskKeys = new List<string>()
            {
                $"{serviceName}-{TelemanagementVirtualServiceConfiguration.WorkOrdersValidateAndProcessIncomingRequestsTaskName}",
                $"{serviceName}-{TelemanagementVirtualServiceConfiguration.WorkOrdersWorkFlowManagerTaskName}",
                $"{serviceName}-{TelemanagementVirtualServiceConfiguration.WorkOrdersProcessExpiredTaskName}",
                $"{serviceName}-{TelemanagementVirtualServiceConfiguration.WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskName}",
                $"{serviceName}-{TelemanagementVirtualServiceConfiguration.WorkOrdersImportCommandsRawDataTaskName}",
                $"{serviceName}-{TelemanagementVirtualServiceConfiguration.CommandsProcessStandAloneCommandsTaskName}",
            };
            var taskEnabled = new List<bool>()
            {
                workOrdersValidateAndProcessIncomingRequestsTaskEnabled,
                workOrdersWorkFlowManagerTaskEnabled,
                workOrdersProcessExpiredTaskEnabled,
                workOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled,
                workOrdersImportBufferedCommandsTaskEnabled,
                commandsProcessStandAloneCommandsTaskEnabled
            };

            var virtualService = new TelemanagementVirtualServiceForTest(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager())
            {
                WorkOrdersValidateAndProcessIncomingRequestsTaskEnabled = workOrdersValidateAndProcessIncomingRequestsTaskEnabled,
                WorkOrdersWorkFlowManagerTaskEnabled = workOrdersWorkFlowManagerTaskEnabled,
                WorkOrdersProcessExpiredTaskEnabled = workOrdersProcessExpiredTaskEnabled,
                WorkOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled = workOrdersApplyMassiveWorkOrdersUpdateProceduresTaskEnabled,
                WorkOrdersImportBufferedCommandsTaskEnabled = workOrdersImportBufferedCommandsTaskEnabled,
                CommandsProcessStandAloneCommandsTaskEnabled = commandsProcessStandAloneCommandsTaskEnabled,
            };

            await VirtualServicesTesterUtils.TestVirtualServiceRunAsync(virtualService, taskKeys, taskEnabled).ConfigureAwait(false);
        }
    }
}

