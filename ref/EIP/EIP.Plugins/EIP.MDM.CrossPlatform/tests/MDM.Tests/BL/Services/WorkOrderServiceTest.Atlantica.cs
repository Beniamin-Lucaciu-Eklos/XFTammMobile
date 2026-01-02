using System;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services
{
    public partial class WorkOrderServiceTest : MdmNonParallelTester
    {
        private CommandEnqueuingResponseV1 AtlanticaCreateRSCommandResponseV1(InternalCommandHesV1 iCmdHes, string companyInternalId, Guid hesTicket, IMdmUnitOfWork uow)
        {
            string queueName = StandardHesIntegrationV1MappingHelper.MapJmsRequestQueueName(iCmdHes.Code, false, null);

            var messageVersion = StandardHesIntegrationV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, null);

            string message = StandardHesIntegrationV1XmlMappingHelper.MapXmlMessage(iCmdHes, messageVersion, uow.Context);

            var jmsMessage = new QueueTextMessageV1()
            {
                CompanyInternalId = companyInternalId,
                Timestamp = DateTime.Now,
                QueueName = queueName,
                Value = message
            };

            CommandEnqueuingResponseV1 response = new CommandEnqueuingResponseV1()
            {
                Id = iCmdHes.Id,
                Status = MdmCommandRequestedStatus.Delivered,
                FailureInfo = null,
                RequestSentDate = DateTime.Now,
                RequestContent = new CommandRequestContentV1()
                {
                    Target = StandardHesIntegrationV1MappingHelper.MapCommandRequestTarget(queueName),
                    Raw = jmsMessage.Value
                },
                HesQueueMessage = jmsMessage,
                RequestAnswerDate = null,
                RequestAnswerContent = null,
                HesTicket = hesTicket,
                OutcomeContent = null,
                ExecutionDate = null,
            };

            return response;
        }
    }
}
