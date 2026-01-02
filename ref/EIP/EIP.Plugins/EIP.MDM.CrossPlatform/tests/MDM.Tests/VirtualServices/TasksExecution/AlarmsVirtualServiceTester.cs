using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices.TasksExecution
{
    public class AlarmsVirtualServiceForTest : AlarmsVirtualService, IVirtualServiceTester
    {
        // Use a 0 delay to speedup tests
        private const int TaskDelaySec = 0;

        public bool ElaborateAlarmTriggersEnabled { get; set; }
        public bool DeviceEventAlarmsProcessingEnabled { get; set; }
        public bool CommunicationAlarmsProcessingEnabled { get; set; }
        public bool DeviceDataAlarmsProcessingEnabled { get; set; }
        public bool AlarmsCleanupEnabled { get; set; }
        public bool NeverCommunicatingDeviceEnabled { get; set; }
        public bool CommunicationStabilityEnabled { get; set; }

        public AlarmsVirtualServiceForTest(Model.Common.ECDataProvider provider, LoggerManager logger) : base(provider, logger)
        {
            ElaborateAlarmTriggersEnabled = true;
            DeviceEventAlarmsProcessingEnabled = true;
            CommunicationAlarmsProcessingEnabled = true;
            DeviceDataAlarmsProcessingEnabled = true;
            AlarmsCleanupEnabled = true;
            NeverCommunicatingDeviceEnabled = true;
            CommunicationStabilityEnabled = true;
        }

        protected override AlarmsVirtualServiceConfiguration GetVirtualServiceConfiguration()
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultAlarmsVirtualServiceConfiguration();
            configuration.ElaborateAlarmTriggers.Enabled = ElaborateAlarmTriggersEnabled;
            configuration.ElaborateAlarmTriggers.Delay = TaskDelaySec;
            configuration.DeviceEventAlarmsProcessing.Enabled = DeviceEventAlarmsProcessingEnabled;
            configuration.DeviceEventAlarmsProcessing.Delay = TaskDelaySec;
            configuration.CommunicationAlarmsProcessing.Enabled = CommunicationAlarmsProcessingEnabled;
            configuration.CommunicationAlarmsProcessing.Delay = TaskDelaySec;
            configuration.DeviceDataAlarmsProcessing.Enabled = DeviceDataAlarmsProcessingEnabled;
            configuration.DeviceDataAlarmsProcessing.Delay = TaskDelaySec;
            configuration.AlarmsCleanup.Enabled = AlarmsCleanupEnabled;
            configuration.AlarmsCleanup.Delay = TaskDelaySec;
            configuration.NeverCommunicating.Enabled = NeverCommunicatingDeviceEnabled;
            configuration.NeverCommunicating.Delay = TaskDelaySec;
            configuration.CommunicationStability.Enabled = CommunicationStabilityEnabled;
            configuration.CommunicationStability.Delay = TaskDelaySec;

            return configuration;
        }

        protected override async Task ElaborateAlarmTriggersAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task DeviceEventAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task CommunicationAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task DeviceDataAlarmsProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task DeviceEventAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await Task.CompletedTask;
        }

        protected override async Task CommunicationAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await Task.CompletedTask;
        }

        protected override async Task ManuallySolvedAlarmsCleanupAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, uint thresholdDays, CancellationToken token)
        {
            await Task.CompletedTask;
        }

        protected override async Task NeverCommunicatingDeviceProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
        protected override async Task CommunicationStabilityProcessAsync(IAlarmV1UnitOfWork uow, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
    }

    [Collection(NonParallelCollection)]
    public class AlarmsVirtualServiceTester : MdmNonParallelTester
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
        public async Task TestStartVirtualService(bool elaborateAlarmTriggers, bool deviceEventAlarmsProcessing, bool communicationAlarmsProcessing, bool deviceDataAlarmsProcessing, bool alarmsCleanup, bool neverCommunicationDeviceProcessing, bool communicationStabilityProcessing)
        {
            var serviceName = AlarmsVirtualServiceConfiguration.ServiceName;
            var taskKeys = new List<string>()
            {
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.ElaborateAlarmTriggersTaskName}",
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.DeviceEventAlarmsProcessingTaskName}",
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.CommunicationAlarmsProcessingTaskName}",
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.DeviceDataAlarmsProcessingTaskName}",
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.AlarmsCleanupTaskName}",
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.NeverCommunicatingTaskName}",
                $"{serviceName}-{AlarmsVirtualServiceConfiguration.CommunicationStabilityTaskName}",
            };
            var taskEnabled = new List<bool>()
            {
                elaborateAlarmTriggers,
                deviceEventAlarmsProcessing,
                communicationAlarmsProcessing,
                deviceDataAlarmsProcessing,
                alarmsCleanup,
                neverCommunicationDeviceProcessing,
                communicationStabilityProcessing
            };

            var virtualService = new AlarmsVirtualServiceForTest(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager())
            {
                ElaborateAlarmTriggersEnabled = elaborateAlarmTriggers,
                DeviceEventAlarmsProcessingEnabled = deviceEventAlarmsProcessing,
                CommunicationAlarmsProcessingEnabled = communicationAlarmsProcessing,
                DeviceDataAlarmsProcessingEnabled= deviceDataAlarmsProcessing,
                AlarmsCleanupEnabled = alarmsCleanup,
                NeverCommunicatingDeviceEnabled = neverCommunicationDeviceProcessing,
                CommunicationStabilityEnabled = communicationStabilityProcessing
            };

            await VirtualServicesTesterUtils.TestVirtualServiceRunAsync(virtualService, taskKeys, taskEnabled);
        }
    }
}
