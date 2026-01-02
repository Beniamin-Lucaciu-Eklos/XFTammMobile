using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaHesIntegration;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public class TerranovaHesIntegrationVirtualServiceForTest : TerranovaHesIntegrationVirtualService, IVirtualServiceTester
    {
        // Use a 0 delay to speedup tests
        private const int TaskDelaySec = 0;

        public bool MasterfilesCreateAndUpdateTaskEnabled { get; set; }
        public bool FirmwareAlignOnHesTaskEnabled { get; set; }

        public TerranovaHesIntegrationVirtualServiceForTest(Model.Common.ECDataProvider provider, LoggerManager logger) : base(provider, logger)
        {
            MasterfilesCreateAndUpdateTaskEnabled = true;
            FirmwareAlignOnHesTaskEnabled = true;
        }

        protected override TerranovaHesIntegrationVirtualServiceConfiguration GetVirtualServiceConfiguration()
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultTerranovaHesIntegrationVirtualServiceConfiguration();
            configuration.MasterfilesCreateAndUpdate.Enabled = MasterfilesCreateAndUpdateTaskEnabled;
            configuration.MasterfilesCreateAndUpdate.Delay = TaskDelaySec;
            configuration.FirmwareAlignment.Enabled = FirmwareAlignOnHesTaskEnabled;
            configuration.FirmwareAlignment.Delay = TaskDelaySec;

            return configuration;
        }

        protected override async Task ElaborateTriggerHesProtocolCodesUpdateAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task ElaborateTriggerMasterfilesCreateAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task ElaborateTriggerMasterfilesUpdateAsync(ITerranovaHesIntegrationV1UnitOfWork uow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task FirmwareAlignmentAsync(IDeviceFirmwareV1Service firmwareService, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
    }

    [Collection(NonParallelCollection)]
    public class TaskExecutionTerranovaHesIntegrationVirtualServiceTester : MdmNonParallelTester
    {
        [Theory()]
        [InlineData(false, false)]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(true, true)]
        public async Task TestStartVirtualServiceAsync(bool masterfileCreateAndUpdateTaskEnabled, bool firmwareAlignOnHesTaskEnabled)
        {
            var serviceName = TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName;
            var taskKeys = new List<string>()
            {
                $"{serviceName}-{TerranovaHesIntegrationVirtualServiceConfiguration.MasterfilesCreateAndUpdateTaskName}",
                $"{serviceName}-{TerranovaHesIntegrationVirtualServiceConfiguration.FirmwareAlignmentTaskName}",
            };
            var taskEnabled = new List<bool>()
            {
                masterfileCreateAndUpdateTaskEnabled,
                firmwareAlignOnHesTaskEnabled
            };

            var virtualService = new TerranovaHesIntegrationVirtualServiceForTest(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager())
            {
                MasterfilesCreateAndUpdateTaskEnabled = masterfileCreateAndUpdateTaskEnabled,
                FirmwareAlignOnHesTaskEnabled = firmwareAlignOnHesTaskEnabled
            };

            await VirtualServicesTesterUtils.TestVirtualServiceRunAsync(virtualService, taskKeys, taskEnabled).ConfigureAwait(false);
        }
    }
}
