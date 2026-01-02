using System.Threading;
using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.EIP.Plugin.MDM.VirtualServices.DC.Atlantica;
using Xunit;

namespace Terranova.EIP.Plugin.MDM.Tests.VirtualServices
{
    [Collection(NonParallelCollection)]
    public class AtlanticaVirtualServicesTest : MdmNonParallelTester
    {
        [Fact(Skip = "Just for debug")]
        //[Fact]
        public async Task AtlanticaQueueReceiverVirtualServiceTestForDebugAsync()
        {
            var provider = new Model.Common.ECDataProvider();
            var logger = TUFramework.Logging.LoggerManager.GetInstance();

            var svcAtlanticaReadings1 = new AtlanticaQueueDC1Service(provider, logger);
            svcAtlanticaReadings1.Start();
            await Task.Delay(Timeout.Infinite).ConfigureAwait(false);
        }

        [Fact(Skip = "Just for debug")]
        //[Fact]
        public async Task AtlanticaQueueSenderVirtualServiceTestForDebugAsync()
        {
            var provider = new Model.Common.ECDataProvider();
            var logger = TUFramework.Logging.LoggerManager.GetInstance();

            var svcAtlanticaSender = new AtlanticaRequestSender1VirtualService(provider, logger);
            svcAtlanticaSender.Start();
            await Task.Delay(Timeout.Infinite).ConfigureAwait(false);
        }
    }
}
