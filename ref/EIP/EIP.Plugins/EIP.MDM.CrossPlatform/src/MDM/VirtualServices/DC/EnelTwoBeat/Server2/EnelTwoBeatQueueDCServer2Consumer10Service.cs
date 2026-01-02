using System.Collections.Concurrent;
using Terranova.EIP.Multiprocess.Attributes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.DC.EnelTwoBeat
{
    //TODO [CR][TWOBEAT AXE]
    [VirtualService("TBDCS2C10", typeof(GlobalResources.VirtualServices))]
    public class EnelTwoBeatQueueDCServer2Consumer10Service : EnelTwoBeatQueueDCServiceBase
    {
        private static readonly bool _connectToPrimaryServer = false;

        public EnelTwoBeatQueueDCServer2Consumer10Service(Model.Common.ECDataProvider provider, TUFramework.Logging.LoggerManager logger)
            : base(nameof(EnelTwoBeatQueueDCServer2Consumer10Service), new ConcurrentQueue<QueueCommandV1>(), provider, logger, _connectToPrimaryServer)
        {
        }
    }
}