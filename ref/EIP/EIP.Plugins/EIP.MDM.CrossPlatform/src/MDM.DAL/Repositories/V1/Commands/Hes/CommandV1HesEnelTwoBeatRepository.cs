using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes
{
    public class CommandV1HesEnelTwoBeatRepository : ICommandV1HesRepository
    {
        private readonly InternalHesPluginMainInfoV1 _plugin;
        private readonly string _companyInternalId;
        private ITrnUnitOfWork UnitOfWork { get; }

        public CommandV1HesEnelTwoBeatRepository(InternalHesPluginMainInfoV1 plugin, ITrnUnitOfWork uow)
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
                    string queueName = EnelTwoBeatV1MappingHelper.MapJmsRequestQueueName(command.Code, command.WorkOrderCode);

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

                    var messageVersion = EnelTwoBeatV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);

                    List<InternalCommandHesV1> requestsForQueue = requestByQueue.Value;

                    string message = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessageGrouped(requestsForQueue, hesTicketForGroup, messageVersion, UnitOfWork.Context);

                    var jmsMessage = new QueueTextMessageV1()
                    {
                        CompanyInternalId = _companyInternalId,
                        Timestamp = DateTime.Now,
                        QueueName = queueName,
                        Value = message
                    };

                    queueCommands.ForEach(queueCommand =>
                    {
                        FillEnqueuingResponseMainInfo(queueCommand.EnqueuingResponse, queueName, jmsMessage);
                    });

                    UnitOfWork.Logger.WriteInfo($"EnelTwoBeat Enqueue Grouped: Company InternalId: {_companyInternalId}, Queue: {queueName}, sent message: [{Environment.NewLine}{message}{Environment.NewLine}] !");

                    queueCommands.ForEach(queueCommand =>
                    {
                        FillEnqueuingResponseForCompletedRequest(queueCommand.EnqueuingResponse);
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

        public QueueCommandV1 Enqueue(InternalCommandHesV1 command, string serverFeaturesRaw)
        {
            QueueCommandV1 queueCommand = new QueueCommandV1
            {
                Command = command
            };

            try
            {
                string queueName = EnelTwoBeatV1MappingHelper.MapJmsRequestQueueName(command.Code, command.WorkOrderCode);

                var messageVersion = EnelTwoBeatV1MappingHelper.GetXmlMessageVersionForCompanyOrDefault(queueName, serverFeaturesRaw);

                if (!command.HesTicket.HasValue)
                    command.HesTicket = Guid.NewGuid();

                queueCommand.EnqueuingResponse = Create(command.Id, command.HesTicket.Value, null);

                string message = EnelTwoBeatV1XmlMappingHelper.MapXmlRequestMessage(command, messageVersion, UnitOfWork.Context);

                var jmsMessage = new QueueTextMessageV1()
                {
                    CompanyInternalId = _companyInternalId,
                    Timestamp = DateTime.Now,
                    QueueName = queueName,
                    Value = message
                };

                FillEnqueuingResponseMainInfo(queueCommand.EnqueuingResponse, queueName, jmsMessage);
                FillEnqueuingResponseForCompletedRequest(queueCommand.EnqueuingResponse);

                UnitOfWork.Logger.WriteInfo($"EnelTwoBeat Enqueue: Company InternalId: {_companyInternalId}, Queue: {queueName}, message: [{Environment.NewLine}{message}{Environment.NewLine}] !");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                FillEnqueuingResponseForFailedRequest(queueCommand.EnqueuingResponse, ex.Message);
            }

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

        private void FillEnqueuingResponseMainInfo(CommandEnqueuingResponseV1 response, string queueName, QueueTextMessageV1 hesQueueMessage)
        {
            response.RequestSentDate = DateTime.Now;
            response.HesQueueMessage = hesQueueMessage;
            response.RequestContent = new CommandRequestContentV1()
            {
                Target = EnelTwoBeatV1MappingHelper.MapCommandRequestTarget(queueName),
                Raw = hesQueueMessage.Value
            };
        }

        private void FillEnqueuingResponseForCompletedRequest(CommandEnqueuingResponseV1 response)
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
            throw new NotImplementedException("Must use EnqueueGrouped for EnelTwoBeat Hes");
        }
        public DeviceCommunicationTestOutcomeV1 SendCommunicationTestRequest(string hesTicket, DeviceCommunicationTestRequestV1 clientRequest)
        {
            throw new NotImplementedException("Communication test not supported by EnelTwoBeat Hes");
        }
    }
}
