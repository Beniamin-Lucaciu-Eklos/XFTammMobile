using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.LPR.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBLPS1C9", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueLPServer1Consumer9Service : EnelTwoBeatQueueLPRServiceBase
    {
        private static readonly bool _connectToPrimaryServer = true;

        public EnelTwoBeatQueueLPServer1Consumer9Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueLPServer1Consumer9Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}