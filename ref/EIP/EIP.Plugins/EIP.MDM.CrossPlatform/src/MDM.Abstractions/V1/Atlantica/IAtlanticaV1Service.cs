using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica
{
    public interface IAtlanticaV1Service : IMdmService<IAtlanticaQueuesV1UnitOfWork>
    {
        QueueRequestInfoV1 ParseRequest(IQueueTextMessageV1 message);
        InternalCommandV1 ParseResponse(IQueueTextMessageV1 message);
        void ParsePublish(IQueueTextMessageV1 message);
        List<JmsListenerInfo> LoadListenerInfos(bool isPrimaryServer, List<StandardHesIntegrationQueueInfo> queueItems);
        List<JmsListenerInfo> LoadSenderInfos(bool isPrimaryServer);
    }
}