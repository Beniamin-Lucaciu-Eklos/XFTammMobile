using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Queues
{
    public interface IQueueWorkOrderV1Service : IMdmService<IMdmUnitOfWork>
    {
        void BulkUpdateForSuccessfulSentCommandsIfAllowed(List<InternalSentWithoutResponseCommandInfoV1> sentCommandsInfo);

        bool UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(string responseId, string commandId, CommandRequestContentV1 sentContent, CommandAnswerContentV1 answerForSourceCommand, DateTime answerSentDate);

        InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem);
    }
}
