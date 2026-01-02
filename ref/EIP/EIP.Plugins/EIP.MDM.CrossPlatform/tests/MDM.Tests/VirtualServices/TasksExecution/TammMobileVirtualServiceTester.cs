using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Tests.VirtualServices.Mocks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using TUFramework.Logging;
using Xunit;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    public class TammMobileVirtualServiceForTest : TammMobileVirtualService, IVirtualServiceTester
    {
        // Use a 0 delay to speedup tests
        private const int TaskDelaySec = 0;

        public bool LicenseTaskEnabled { get; set; }
        public bool WorkflowTaskEnabled { get; set; }

        public TammMobileVirtualServiceForTest(Model.Common.ECDataProvider provider, LoggerManager logger) : base(provider, logger)
        {
            LicenseTaskEnabled = true;
            WorkflowTaskEnabled = true;
        }

        protected override TammMobileVirtualServiceConfiguration GetVirtualServiceConfiguration()
        {
            var configuration = VirtualServiceConfigurationFactory.DefaultTammMobileVirtualServiceConfiguration();
            configuration.LicenseManagement.Enabled = LicenseTaskEnabled;
            configuration.LicenseManagement.Delay = TaskDelaySec;
            configuration.WorkForceOrderWorkflowManagement.Enabled = WorkflowTaskEnabled;
            configuration.WorkForceOrderWorkflowManagement.Delay = TaskDelaySec;

            return configuration;
        }

        protected override async Task LicenseManagerAsync(ITammMobileV1UnitOfWork internaluow, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        protected override async Task WorkForceOrdersWorkFlowManagerAsync(ITammMobileV1UnitOfWork internaluow, int maxItemsPerIteration, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
    }

    [Collection(NonParallelCollection)]
    public class TammMobileVirtualServiceTester : MdmNonParallelTester
    {
        [Theory()]
        [InlineData(false, true)]
        [InlineData(true, false)]
        [InlineData(false, false)]
        [InlineData(true, true)]
        public async Task TestStartVirtualServiceAsync(bool licenseTaskEnabled, bool workflowTaskEnabled)
        {
            var serviceName = TammMobileVirtualServiceConfiguration.ServiceName;
            var taskKeys = new List<string>()
            {
                $"{serviceName}-{TammMobileVirtualServiceConfiguration.LicenseManagementTaskName}",
                $"{serviceName}-{TammMobileVirtualServiceConfiguration.WorkForceOrderWorkflowManagementTaskName}"
            };
            var taskEnabled = new List<bool>()
            {
                licenseTaskEnabled,
                workflowTaskEnabled
            };

            var virtualService = new TammMobileVirtualServiceForTest(new Model.Common.ECDataProvider(), new TUFramework.Logging.LoggerManager())
            {
                LicenseTaskEnabled = licenseTaskEnabled,
                WorkflowTaskEnabled = workflowTaskEnabled
            };

            await VirtualServicesTesterUtils.TestVirtualServiceRunAsync(virtualService, taskKeys, taskEnabled).ConfigureAwait(false);
        }
    }
}

