using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBLPS2C5", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueLPServer2Consumer5Service : EnelTwoBeatQueueLPRServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public EnelTwoBeatQueueLPServer2Consumer5Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueLPServer2Consumer5Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}