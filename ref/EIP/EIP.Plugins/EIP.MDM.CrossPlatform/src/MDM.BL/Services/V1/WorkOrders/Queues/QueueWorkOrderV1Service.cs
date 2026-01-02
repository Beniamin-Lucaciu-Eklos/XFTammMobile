using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Queues;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders.Queues
{
    public class QueueWorkOrderV1Service : MdmV1Service<IMdmUnitOfWork>, IQueueWorkOrderV1Service
    {
        private readonly IWorkOrderV1Repository _repoWorkOrders;
        private readonly IWorkOrderLogV1Repository _repoWorkOrderLog;
        private readonly ICommandV1Repository _repoCommands;

        public QueueWorkOrderV1Service(IWorkOrderV1Repository repoWorkOrders, IWorkOrderLogV1Repository repoWorkOrderLog, ICommandV1Repository repoCommands)
        {
            _repoWorkOrders = repoWorkOrders;
            _repoWorkOrderLog = repoWorkOrderLog;
            _repoCommands = repoCommands;
        }
        
        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoWorkOrders.UnitOfWork = UnitOfWork;
            _repoWorkOrderLog.UnitOfWork = UnitOfWork;
            _repoCommands.UnitOfWork = UnitOfWork;
        }

        public void BulkUpdateForSuccessfulSentCommandsIfAllowed(List<InternalSentWithoutResponseCommandInfoV1> sentCommandsInfo)
        {
            _repoCommands.BulkUpdateForSentCommandsIfAllowed(sentCommandsInfo);
        }

        public bool UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(string responseId, string commandId, CommandRequestContentV1 sentContent, CommandAnswerContentV1 answerForSourceCommand, DateTime answerSentDate)
        {
            try
            {
                string rawContentForAction = sentContent.TrySerializeAsJson(UnitOfWork.Context);
                string rawContentForCommand = answerForSourceCommand.TrySerializeAsJson(UnitOfWork.Context);

                bool result = false;

                result |= _repoWorkOrders.ArchiviateUnplannedOrderResponseAction(responseId, rawContentForAction);

                int count = 0;

                if (!commandId.IsNullOrEmpty())
                    _repoCommands.UpdateAnswerSentInfoToHes(commandId, answerSentDate, rawContentForCommand);

                result |= count > 0;

                return result;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem)
        {
            try
            {
                if (logItem.OperatorDescription.IsNullOrWhiteSpace())
                    logItem.OperatorDescription = MdmConstants.MdmOperatorDescription;


                var createdLog = _repoWorkOrderLog.Create(logItem);
                return createdLog;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to create Work Order Log { logItem }");
                return null;
            }
        }
    }
}
