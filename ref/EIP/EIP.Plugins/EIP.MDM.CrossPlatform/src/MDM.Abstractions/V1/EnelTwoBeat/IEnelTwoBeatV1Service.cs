using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    public interface IEnelTwoBeatV1Service : IMdmService<IEnelTwoBeatQueuesV1UnitOfWork>
    {
        List<InternalCommandV1> ParseEnterResponse(IQueueTextMessageV1 message);
        void ParsePublishEvent(IQueueTextMessageV1 message);
        List<JmsListenerInfo> LoadEnelTwoBeatListenerInfos(bool isPrimaryServer, List<JMSEnelTwoBeatQueueInfo> queueItems);
        List<JmsListenerInfo> LoadEnelTwoBeatSenderInfos(bool isPrimaryServer);
    }
}