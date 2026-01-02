using Microsoft.AspNet.SignalR.Hosting;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes
{
    public class CommandV1HesStandardIntegrationRepository : ICommandV1HesRepository
    {
        private readonly InternalHesPluginMainInfoV1 _plugin;
        private readonly string _companyInternalId;
        private ITrnUnitOfWork UnitOfWork { get; }

        public CommandV1HesStandardIntegrationRepository(InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow)
        {
            _plugin = plugin;
            _companyInternalId = _plugin.CompanyInternalId;
            UnitOfWork = uow;
        }

        public List<QueueCommandV1> EnqueueGrouped(List<InternalCommandHesV1> commands, string serverFeaturesRaw)
        {
            List<QueueCommandV1> queueCommands = new List<QueueCommandV1>();

            try
            {
                Dictionary<string, List<InternalCommandHesV1>> requestsByQueue = new Dictionary<string, List<InternalCommandHesV1>>();

                Guid hesTicketForGroup = Guid.NewGuid();

                commands.ForEach(command =>
                {
                    string queueName = StandardHesIntegrationV1MappingHelper.MapJmsRequestQueueName(command.Code, command.IsMassiveWorkOrder && command.WorkOrderExecutionMode.HasValue && command.WorkOrderExecutionMode.Value == MdmWorkOrderExecutionMode.Remote, command.LinkedCommandCode);

                    if (!requestsByQueue.ContainsKey(queueName))
                    {
                        requestsByQueue.Add(queueName, new List<InternalCommandHesV1>());
                    }

                    if (!command.HesTicket.HasValue)
                        command.HesTicket = Guid.NewGuid();

                    command.HesTicketForGroup = hesTicketForGroup;

                    requestsByQueue[queueName].Add(command);

                    CommandEnqueuingResponseV1 response = Create(command.Id, command.HesTicket.Value, hesTicketForGroup);

                    queueCommands.Add(new QueueCommandV1 { Command = command, EnqueuingResponse = response });
                });

                foreach (KeyValuePair<string, List<InternalCommandHesV1>> requestByQueue in requestsByQueue)
                {
                    string queueName = requestByQueue.Key;

                    var messageVersion = StandardHesIntegrationV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);

                    List<InternalCommandHesV1> requestsForQueue = requestByQueue.Value;

                    string message = StandardHesIntegrationV1XmlMappingHelper.MapXmlRequestMessageGrouped(requestsForQueue, hesTicketForGroup, messageVersion, UnitOfWork.Context);

                    var jmsMessage = new QueueTextMessageV1()
                    {
                        CompanyInternalId = _companyInternalId,
                        Timestamp = DateTime.Now,
                        QueueName = queueName,
                        Value = message
                    };

                    queueCommands.ForEach(queueCommand =>
                    {
                        FillEnqueuingResponseWithRequestInfo(queueCommand.EnqueuingResponse, queueName, jmsMessage);
                    });

                    UnitOfWork.Logger.WriteInfo($"Standard Hes Integration Enqueue Grouped: Company InternalId: {_companyInternalId}, Queue: {queueName}, sent message: [{Environment.NewLine}{message}{Environment.NewLine}] !");

                    queueCommands.ForEach(queueCommand =>
                    {
                        FillEnqueuingResponseForCompletedEnqueuing(queueCommand.EnqueuingResponse);
                    });
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                queueCommands.ForEach(queueCommand =>
                {
                    FillEnqueuingResponseForFailedRequest(queueCommand.EnqueuingResponse, ex.Message);
                });
            }

            return queueCommands;
        }

        private QueueCommandV1 EnqueueResponse(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            QueueCommandV1 queueCommand = new QueueCommandV1
            {
                Command = command
            };

            try
            {
                string queueName = StandardHesIntegrationV1MappingHelper.MapJmsResponseQueueName(command.Code);

                var messageVersion = StandardHesIntegrationV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);

                queueCommand.EnqueuingResponse = Create(command.Id, Guid.NewGuid(), null);

                string message = StandardHesIntegrationV1XmlMappingHelper.MapXmlMessage(command, messageVersion, UnitOfWork.Context);

                var jmsMessage = new QueueTextMessageV1()
                {
                    CompanyInternalId = _companyInternalId,
                    Timestamp = DateTime.Now,
                    QueueName = queueName,
                    Value = message
                };

                FillEnqueuingResponseWithRequestInfo(queueCommand.EnqueuingResponse, queueName, jmsMessage);
                FillEnqueuingResponseWithAnswerInfo(queueCommand.EnqueuingResponse, queueName, jmsMessage);
                FillEnqueuingResponseForCompletedEnqueuing(queueCommand.EnqueuingResponse);

                UnitOfWork.Logger.WriteInfo($"Standard Hes Integration Enqueue RESPONSE: Company InternalId: {_companyInternalId}, Queue: {queueName}, message: [{Environment.NewLine}{message}{Environment.NewLine}] !");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                FillEnqueuingResponseForFailedRequest(queueCommand.EnqueuingResponse, ex.Message);
            }

            return queueCommand;
        }

        private QueueCommandV1 EnqueueRequest(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            QueueCommandV1 queueCommand = new QueueCommandV1
            {
                Command = command
            };

            try
            {
                string queueName = StandardHesIntegrationV1MappingHelper.MapJmsRequestQueueName(command.Code, command.IsMassiveRemoteWorkOrder, command.LinkedCommandCode);

                var messageVersion = StandardHesIntegrationV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);

                if (!command.HesTicket.HasValue)
                    command.HesTicket = Guid.NewGuid();

                queueCommand.EnqueuingResponse = Create(command.Id, command.HesTicket.Value, null);

                string message = StandardHesIntegrationV1XmlMappingHelper.MapXmlMessage(command, messageVersion, UnitOfWork.Context);

                var jmsMessage = new QueueTextMessageV1()
                {
                    CompanyInternalId = _companyInternalId,
                    Timestamp = DateTime.Now,
                    QueueName = queueName,
                    Value = message
                };

                FillEnqueuingResponseWithRequestInfo(queueCommand.EnqueuingResponse, queueName, jmsMessage);
                FillEnqueuingResponseForCompletedEnqueuing(queueCommand.EnqueuingResponse);

                UnitOfWork.Logger.WriteInfo($"Standard Hes Integration Enqueue REQUEST: Company InternalId: {_companyInternalId}, Queue: {queueName}, message: [{Environment.NewLine}{message}{Environment.NewLine}] !");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                FillEnqueuingResponseForFailedRequest(queueCommand.EnqueuingResponse, ex.Message);
            }

            return queueCommand;
        }

        public QueueCommandV1 Enqueue(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            var queueCommand = command.IsRequest ? EnqueueRequest(command, serverFeaturesRaw) : EnqueueResponse(command, serverFeaturesRaw);
            return queueCommand;
        }

        private CommandEnqueuingResponseV1 Create(string requestId, Guid hesTicket, Guid? hesTicketForGroup)
        {
            CommandEnqueuingResponseV1 response = new CommandEnqueuingResponseV1();
            response.Id = requestId;
            response.HesTicket = hesTicket;
            response.HesTicketForGroup = hesTicketForGroup;

            return response;
        }

        private void FillEnqueuingResponseWithRequestInfo(CommandEnqueuingResponseV1 response, string queueName, QueueTextMessageV1 hesQueueMessage)
        {
            response.RequestSentDate = DateTime.Now;
            response.HesQueueMessage = hesQueueMessage;
            response.RequestContent = new CommandRequestContentV1()
            {
                Target = StandardHesIntegrationV1MappingHelper.MapCommandRequestTarget(queueName),
                Raw = hesQueueMessage.Value,
            };
        }

        private void FillEnqueuingResponseWithAnswerInfo(CommandEnqueuingResponseV1 response, string queueName, QueueTextMessageV1 hesQueueMessage)
        {
            response.RequestAnswerContent = new CommandAnswerContentV1()
            {
                Source = StandardHesIntegrationV1MappingHelper.MapCommandAnswerSource(queueName),
                Raw = hesQueueMessage.Value,
            };
        }

        private void FillEnqueuingResponseForCompletedEnqueuing(CommandEnqueuingResponseV1 response)
        {
            response.Status = MdmCommandRequestedStatus.Delivered;
        }

        private void FillEnqueuingResponseForFailedRequest(CommandEnqueuingResponseV1 response, string errorMessage)
        {
            response.Status = MdmCommandRequestedStatus.Failed;
            response.FailureInfo = new CommandFailureInfoV1()
            {
                Code = MdmCommandErrorCode.GenericError,
                Message = errorMessage
            };
        }

        public List<QueueCommandV1> EnqueueForDataset(List<InternalCommandHesV1> command, string marker = null, string serverFeaturesRaw = null)
        {
            throw new NotImplementedException("Must use EnqueueGrouped for Standard Hes Integration");
        }

        public DeviceCommunicationTestOutcomeV1 SendCommunicationTestRequest(string hesTicket, DeviceCommunicationTestRequestV1 clientRequest)
        {
            throw new NotImplementedException("Communication test not supported by Standard Hes Integration");
        }
    }
}
