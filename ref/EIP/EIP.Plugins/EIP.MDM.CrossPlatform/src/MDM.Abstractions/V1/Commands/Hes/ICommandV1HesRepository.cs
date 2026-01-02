using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes
{
    public interface ICommandV1HesRepository
    {
        QueueCommandV1 Enqueue(InternalCommandHesV1 command, string serverFeaturesRaw);
        List<QueueCommandV1> EnqueueForDataset(List<InternalCommandHesV1> command, string marker = null, string serverFeaturesRaw = null);
        List<QueueCommandV1> EnqueueGrouped(List<InternalCommandHesV1> commands, string serverFeaturesRaw);
        DeviceCommunicationTestOutcomeV1 SendCommunicationTestRequest(string hesTicket, DeviceCommunicationTestRequestV1 request);
    }
}
