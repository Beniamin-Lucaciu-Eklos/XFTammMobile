using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues
{
    public abstract class QueueV1ServiceBase : MdmV1Service<IQueueV1UnitOfWork>, IQueueV1Service
    {
        private const int IntervalOnCheckProcessingCompletionMSec = 500;

        protected readonly IHesPluginV1Repository _repoHesPlugin;
        protected readonly IDequeuedMessagesV1Repository _repoDequeuedMessages;
        protected readonly IQueueV1Repository _repoQueue;
        protected readonly IStandardHesIntegrationCommandV1Repository _repoXml;
        protected readonly ICommandV1Repository _repoCommands;
        protected readonly IQuarterHourLoadProfileRawDataV1Repository _repoQuarterHourLoadProfilesRawData;
        protected readonly IReadingRawDataV1Repository _repoReadingsRawData;
        protected readonly ICommandRawDataV1Repository _repoBufferedCommands;
        protected readonly IWorkOrderV1Repository _repoWorkOrders;

        private object _lockReceivedMessageInfo = new object();
        private ReceivedMessagesInfo _receivedMessagesInfo = new ReceivedMessagesInfo() { ReceivedMessagesCount = 0 };

        public MdmCommunicationsTraceExternalSystem ExternalSystem { get; private set; }

        public MdmHesPluginKind HesPluginKind { get; private set; }

        protected string DefaultOperatorDescription { get; private set; }

        public abstract Task ProcessQueueAsync(string companyInternalId, QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, uint maxThresholdForMessagesDequeue, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken);

        public abstract Task ProcessMessagesAsync(QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken);

        protected abstract Task<int> SendMessages(string companyInternalId, RabbitMQQueueInfo rabbitQueueInfo, int maxItems, CancellationToken ct);

        abstract protected void TryUpdateLastSenderTaskExecutionIfNecessary();
        abstract protected void TryUpdateLastReceiverTaskExecutionIfNecessary();

        private readonly ConcurrentDictionary<string, string> _companyModes = new ConcurrentDictionary<string, string>();

        public QueueV1ServiceBase(MdmCommunicationsTraceExternalSystem externalSystem, MdmHesPluginKind hesPluginKind, IHesPluginV1Repository repoHesPlugin, IDequeuedMessagesV1Repository repoDequeuedFiles, IQueueV1Repository repoQueue, IStandardHesIntegrationCommandV1Repository repoXml, ICommandV1Repository repoCommands, IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData, IReadingRawDataV1Repository repoReadingsRawData, ICommandRawDataV1Repository repoBufferedCommands, IWorkOrderV1Repository repoWorkOrders, string defaultOperatorDescription)
        {
            ExternalSystem = externalSystem;
            HesPluginKind = hesPluginKind;
            DefaultOperatorDescription = defaultOperatorDescription;

            _repoHesPlugin = repoHesPlugin;
            _repoDequeuedMessages = repoDequeuedFiles;
            _repoQueue = repoQueue;
            _repoXml = repoXml;
            _repoCommands = repoCommands;
            _repoQuarterHourLoadProfilesRawData = repoQuarterHourLoadProfilesRawData;
            _repoReadingsRawData = repoReadingsRawData;
            _repoBufferedCommands = repoBufferedCommands;
            _repoWorkOrders = repoWorkOrders;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoHesPlugin.UnitOfWork = UnitOfWork;
            _repoDequeuedMessages.UnitOfWork = UnitOfWork;
            _repoQueue.UnitOfWork = UnitOfWork;
            _repoXml.UnitOfWork = UnitOfWork;
            _repoCommands.UnitOfWork = UnitOfWork;
            _repoQuarterHourLoadProfilesRawData.UnitOfWork = UnitOfWork;
            _repoReadingsRawData.UnitOfWork = UnitOfWork;
            _repoBufferedCommands.UnitOfWork = UnitOfWork;
            _repoWorkOrders.UnitOfWork = UnitOfWork;
        }

        public bool IsListenerQueue(string queueName)
        {
            return StandardHesIntegrationConstants.IsListenerQueue(queueName);
        }

        public EnabledQueuesInfo<QueueInfo> SearchEnabledQueuesForAddress(bool usePrimaryServer, string companyId, List<StandardHesIntegrationQueueInfo> managedQueues)
        {
            var result = new EnabledQueuesInfo<QueueInfo>();

            if (managedQueues.IsNullOrEmpty())
                return result;

            var hesPlugins = _repoHesPlugin.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(companyId), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(HesPluginKind) });

            if (hesPlugins.IsNullOrEmpty())
                return result;

            foreach (var hesPlugin in hesPlugins)
            {
                var serverAddress = usePrimaryServer ? hesPlugin.PrimaryAddress : hesPlugin.SecondaryAddress;
                if (serverAddress.IsNullOrWhiteSpace())
                {
                    UnitOfWork.Logger.WriteWarning($"No address defined for Hes plugin {hesPlugin.Id} (primary: {usePrimaryServer})");
                    continue;
                }

                var enabledQueueConfig = usePrimaryServer ? hesPlugin.PrimaryAddressFeatures : hesPlugin.SecondaryAddressFeatures;
                if (enabledQueueConfig.IsNullOrWhiteSpace())
                    continue;

                var enabledQueues = GetEnabledQueues(enabledQueueConfig);

                foreach (var queue in managedQueues)
                {
                    var enabledConfiguredQueueName = GetEnabledConfiguredQueueName(queue.QueueName, enabledQueues);

                    if (!enabledConfiguredQueueName.IsNullOrWhiteSpace())
                        AddQueueIfNotExist(companyId, serverAddress, hesPlugin.QueueSystemVirtualHost, enabledConfiguredQueueName, hesPlugin.QueueSystemUsername, UnitOfWork.Encryptor.Decrypt(hesPlugin.QueueSystemPassword), result);
                }
            }

            return result;
        }

        protected QueueTextMessageV1 GetLogMessageInfo(QueueInfo queueInfo, string messageContent)
        {
            var baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueInfo.QueueName);
            var logMessageInfo = new QueueTextMessageV1()
            {
                QueueName = baseQueueName,
                Value = messageContent,
                Timestamp = DateTime.Now,
                Address = $"{queueInfo.ServerAddress}{TrnSeparators.ValuesSeparator}{queueInfo.QueueName}",
            };

            return logMessageInfo;
        }

        protected async Task<int> Dequeue(QueueInfo queueInfo, int maxItems, uint maxThresholdForMessagesDequeue, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken)
        {
            int nDequeuedMessages = 0;

            try
            {
                var queuePath = _repoDequeuedMessages.GetNormalizedQueuePath(UnitOfWork.Context.Settings.StorageInfo.PersistentPath.FullPath, queueInfo);

                if (queuePath == null)
                {
                    UnitOfWork.Logger.WriteWarning($"Cannot get repository queue path for queue name: {queueInfo?.QueueName} on server {queueInfo?.ServerAddress}");
                    return nDequeuedMessages;
                }

                var nMessages = _repoDequeuedMessages.CountMessages(queuePath);

                if (nMessages <= maxThresholdForMessagesDequeue)
                {
                    _repoQueue.Connect(queueInfo);

                    if (cancellationToken.IsCancellationRequested)
                        return nDequeuedMessages;

                    ResetReceivedMessagesInfo();

                    _repoQueue.Subscribe(queueInfo.QueueName, messageContent => ProcessReceivedMessage(queueInfo, queuePath, messageContent));

                    await WaitForProcessingCompletion(maxItems, delayWithoutMessagesToDisconnectMSec, cancellationToken);

                    _repoQueue.Unsubscribe();

                    var receivedMessageInfo = GetReceivedMessagesInfo();
                    nDequeuedMessages = receivedMessageInfo.ReceivedMessagesCount;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
            finally
            {
                TryUpdateMetricsForQueueAcquisitionIfNecessary(queueInfo.QueueName, nDequeuedMessages, queueInfo.CompanyInternalId);

                _repoQueue.Disconnect();
            }

            return nDequeuedMessages;
        }

        protected void ProcessReceivedMessage(QueueInfo queueInfo, string queuePath, string messageContent)
        {
            string errMsg = string.Empty;
            bool isFailed = false;
            try
            {
                _repoDequeuedMessages.StoreMessage(queuePath, messageContent);

                UpdateReceivedMessagesInfo();
            }
            catch (Exception ex)
            {
                isFailed = true;
                errMsg = $"Error saving received message to: {queuePath} - {ex.Message}";

                UnitOfWork.Logger.WriteError(errMsg, QueueLogTags.XmlMessageEvent);
            }
            finally
            {
                TryTraceCommunication(queueInfo, messageContent, false, errMsg, isFailed);
            }
        }

        protected void ResetReceivedMessagesInfo()
        {
            lock (_lockReceivedMessageInfo)
            {
                _receivedMessagesInfo.LastReceivedMessageDate = DateTime.Now;
                _receivedMessagesInfo.ReceivedMessagesCount = 0;
            }
        }

        protected void UpdateReceivedMessagesInfo()
        {
            lock (_lockReceivedMessageInfo)
            {
                _receivedMessagesInfo.LastReceivedMessageDate = DateTime.Now;
                _receivedMessagesInfo.ReceivedMessagesCount++;
            }
        }

        protected ReceivedMessagesInfo GetReceivedMessagesInfo()
        {
            var result = new ReceivedMessagesInfo();

            lock (_lockReceivedMessageInfo)
            {
                result.LastReceivedMessageDate = _receivedMessagesInfo.LastReceivedMessageDate;
                result.ReceivedMessagesCount = _receivedMessagesInfo.ReceivedMessagesCount;
            }

            return result;
        }

        protected int ProcessMessageItems(QueueInfo queueInfo, string message)
        {
            if (queueInfo?.QueueName == null || message == null)
                return 0;

            try
            {
                if (queueInfo.QueueName.ToLower().EndsWith(StandardHesIntegrationConstants.RequestsSuffix))
                {
                    return ProcessRequestEventMessage(queueInfo, message);
                }
                else if (queueInfo.QueueName.ToLower().EndsWith(StandardHesIntegrationConstants.ResponsesSuffix))
                {
                    return ProcessResponseEventMessage(queueInfo, message);
                }
                else if (queueInfo.QueueName.ToLower().EndsWith(StandardHesIntegrationConstants.PublishesSuffix))
                {
                    return ProcessPublishEventMessage(queueInfo, message);
                }

                return 0;
            }
            catch (Exception ex)
            {
                // NOTE: if there is an exception on the first message, the DB connection has not been opened yet
                //       If the DB is not in an error state then just trace and continue (do not throw)
                if (UnitOfWork.ConnectionState == TrnConnectionState.Open || UnitOfWork.ConnectionState == TrnConnectionState.NotCreated)
                {
                    var errMsg = $"Error processing message from queue {queueInfo.QueueName}: {ex.Message}";

                    TryTraceCommunication(queueInfo, message, false, errMsg, true);

                    UnitOfWork.Logger.WriteError(ex, errMsg, QueueLogTags.XmlMessageEvent);

                    return 0;
                }
                else
                {
                    UnitOfWork.Logger.WriteError($"Error processing received message with DB connection in status: {UnitOfWork.ConnectionState} from: {queueInfo?.QueueName} - {ex.Message} - Content: {message}", QueueLogTags.XmlMessageEvent);
                    throw;
                }
            }
        }

        protected virtual int ProcessRequestEventMessage(QueueInfo queueInfo, string message)
        {
            try
            {
                int nItems = 0;
                UnitOfWork.Logger.WriteDebug(message);

                if (queueInfo == null)
                    throw new Exception($"Missing queueInfo in {nameof(ProcessRequestEventMessage)}");

                if (queueInfo.QueueName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QueueName);

                if (message.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.XmlMessage);

                string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueInfo.QueueName);
                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.UnplannedOrderRequestQueueName:
                        ParseRequest(queueInfo, message);
                        nItems = 1;
                        break;

                    default:
                        throw new TrnNotSupportedException($"OnRequestEventMessage: Parsing of Request messages from queue \"{queueInfo.QueueName}\" not supported");
                }

                return nItems;
            }
            catch (Exception ex)
            {
                var errMsg = $"Error processing queue request ({message}): {ex.Message}";
                UnitOfWork.Logger.WriteError(ex, errMsg, QueueLogTags.XmlMessageEvent);
                throw;
            }
        }

        protected virtual int ProcessResponseEventMessage(QueueInfo queueInfo, string message)
        {
            try
            {
                int nItems = 0;
                UnitOfWork.Logger.WriteDebug(message);

                if (queueInfo == null)
                    throw new Exception($"Missing queueInfo in {nameof(ProcessResponseEventMessage)}");

                if (queueInfo.QueueName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QueueName);

                if (message.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.XmlMessage);

                string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueInfo.QueueName);
                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                    case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                    case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                    case StandardHesIntegrationConstants.MeterResponseQueueName:
                    case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                    case StandardHesIntegrationConstants.OperatorResponseQueueName:
                    case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                    case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                        ParseResponse(queueInfo, message);
                        nItems = 1;
                        break;

                    default:
                        throw new TrnNotSupportedException($"OnResponseEventMessage: Parsing of Response messages from queue \"{queueInfo.QueueName}\" not supported");
                }

                return nItems;
            }
            catch (Exception ex)
            {
                var errMsg = $"Error on consuming Response: {ex.Message}";
                UnitOfWork.Logger.WriteError(ex, errMsg, QueueLogTags.XmlMessageEvent);
                throw;
            }
        }

        protected virtual int ProcessPublishEventMessage(QueueInfo queueInfo, string message)
        {
            try
            {
                if (queueInfo == null)
                    throw new Exception($"Missing queueInfo in {nameof(ProcessPublishEventMessage)}");

                if (queueInfo.QueueName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QueueName);

                if (message.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.XmlMessage);

                var nItems = ParsePublish(queueInfo, message);

                return nItems;
            }
            catch (Exception ex)
            {
                var errMsg = $"Error on consuming Publish event ({message})";
                UnitOfWork.Logger.WriteError(ex, errMsg, QueueLogTags.XmlMessageEvent);
                throw;
            }
        }

        protected bool ValidateQueueInfo(QueueInfo queueInfo, bool validateServerAddress = true)
        {
            if (queueInfo == null)
                return false;

            if (queueInfo.QueueName.IsNullOrWhiteSpace())
            {
                UnitOfWork.Logger.WriteWarning($"Invalid queue name: {queueInfo.QueueName}");
                return false;
            }

            if (validateServerAddress)
            {
                if (queueInfo.ServerAddress.IsNullOrWhiteSpace())
                {
                    UnitOfWork.Logger.WriteWarning($"Invalid queue address: {queueInfo.ServerAddress}");
                    return false;
                }

                try
                {
                    Uri baseUri = new Uri(queueInfo.ServerAddress);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteWarning($"Cannot get URI from address for queue with name: {queueInfo.QueueName} and address: {queueInfo.ServerAddress} - {ex.Message}");
                    return false;
                }
            }

            return true;
        }

        protected virtual ProcessingCommands MarkAndBuildCommands(string companyInternalId, MdmHesPluginKind hesPluginKind, string queueName, int maxItems)
        {
            var result = new ProcessingCommands()
            {
                CommandsToSend = new List<QueueCommandV1>(),
                FailedCommands = new List<QueueCommandV1>()
            };

            if (queueName.IsNullOrWhiteSpace())
                return result;

            string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueName);

            try
            {
                List<QueueCommandV1> commands;
                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.SupplyPointRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.MeterRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.OperatorRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.OperationalUnitRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    case StandardHesIntegrationConstants.ReadingOrderRequestQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);

                        var linkedFailedCommands = new List<QueueCommandV1>();
                        foreach (var failedCommand in result.FailedCommands)
                        {
                            if (!failedCommand.LinkedCommands.IsNullOrEmpty())
                            {
                                foreach (var linkedCmd in failedCommand.LinkedCommands)
                                {
                                    var linkedQueueCommand = new QueueCommandV1()
                                    {
                                        Command = linkedCmd,
                                        EnqueuingResponse = failedCommand.EnqueuingResponse,
                                    };
                                    linkedFailedCommands.Add(linkedQueueCommand);
                                }
                            }
                        }

                        var completeFailedList = result.FailedCommands.ToList();
                        completeFailedList.AddRange(linkedFailedCommands);
                        result.FailedCommands = completeFailedList;
                        break;
                    case StandardHesIntegrationConstants.UnplannedOrderResponseQueueName:
                        commands = UnitOfWork.Telemanagement.MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(hesPluginKind, maxItems, companyInternalId);
                        SetProcessingCommandsByStatus(commands, result);
                        break;
                    default:
                        throw new Exception($"Unexpected queue name not managed for command sending: {queueName}");
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while marking and building commands (IDN {companyInternalId})", QueueLogTags.EnqueueCommand);

                if (UnitOfWork.ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            return result;
        }

        protected IEnumerable<QueueCommandV1> RemoveInvalidAndDuplicated(IEnumerable<QueueCommandV1> commandsToSend)
        {
            var result = commandsToSend
                .Where(cmd =>
                    cmd != null &&
                    cmd?.Command != null &&
                    cmd?.EnqueuingResponse?.HesQueueMessage != null &&
                    !cmd.EnqueuingResponse.HesQueueMessage.CompanyInternalId.IsNullOrWhiteSpace() &&
                    !cmd.EnqueuingResponse.HesQueueMessage.QueueName.IsNullOrWhiteSpace() &&
                    !cmd.EnqueuingResponse.HesQueueMessage.Value.IsNullOrWhiteSpace())
                .DistinctBy(cmd => cmd.Command.Id);

            return result;
        }

        protected void BulkUpdateForUndeliverableCommandsIfAllowed(IEnumerable<QueueCommandV1> failedCommands)
        {
            try
            {
                if (!failedCommands.IsNullOrEmpty())
                {
                    var failedRequests = failedCommands.Where(x => x.Command.IsRequest).ToList();

                    if (!failedRequests.IsNullOrEmpty())
                    {
                        var commandInfo = failedRequests.Select(x => new InternalUndeliverableCommandInfoV1()
                        {
                            Id = x.Command.Id,
                            FailureInfo = x.EnqueuingResponse?.FailureInfo,
                            RequestContent = x.EnqueuingResponse?.RequestContent,
                            RequestDate = DateTime.Now,
                        }).ToList();

                        int updatedCount = UnitOfWork.Telemanagement.BulkUpdateForUndeliverableCommandsIfAllowed(commandInfo, true);

                        UnitOfWork.Logger.WriteDebug($"Updated {updatedCount} REQUEST commands in failed status", QueueLogTags.EnqueueCommand);
                    }

                    var failedResponses = failedCommands.Where(x => x.Command.IsResponse).ToList();
                    if (!failedResponses.IsNullOrEmpty())
                    {
                        foreach (var response in failedResponses)
                        {
                            var commandInfo = new InternalUndeliverableCommandInfoV1()
                            {
                                Id = response.Command.Id,
                                FailureInfo = response.EnqueuingResponse?.FailureInfo,
                                RequestContent = response.EnqueuingResponse?.RequestContent,
                                RequestDate = DateTime.Now,
                            };

                            bool res = UnitOfWork.Telemanagement.UpdateForUndeliverableHesUnplannedWorkOrderResponse(commandInfo);
                            int updatedCount = res ? 1 : 0;

                            UnitOfWork.Logger.WriteDebug($"Updated {updatedCount} RESPONSE command in failed status", QueueLogTags.EnqueueCommand);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error while updating failed commands", QueueLogTags.EnqueueCommand);

                if (UnitOfWork.ConnectionState != TrnConnectionState.Open)
                    throw;
            }
        }

        protected void UpdateAndLogSuccessfulSentCommand(QueueCommandV1 queueCommand)
        {
            queueCommand.EnqueuingResponse.Status = MdmCommandRequestedStatus.Delivered;

            if (IsGroupedMessage(queueCommand))
            {
                var sentCommands = queueCommand.LinkedCommands.Select(hesCommand =>
                     new InternalSentWithoutResponseCommandInfoV1()
                     {
                         Id = hesCommand.Id,
                         Ticket = hesCommand.HesTicket,
                         TicketGroup = hesCommand.HesTicketForGroup,
                         Date = queueCommand.EnqueuingResponse.RequestSentDate,
                         RawContent = null
                     }
                ).ToList();

                _repoCommands.BulkUpdateForSentCommandsIfAllowed(sentCommands);
            }
            else
            {
                if (queueCommand.Command.IsRequest)
                {
                    var sentCommand = new InternalSentWithoutResponseCommandInfoV1()
                    {
                        Id = queueCommand.Command.Id,
                        Ticket = queueCommand.Command.HesTicket,
                        TicketGroup = queueCommand.Command.HesTicketForGroup,
                        Date = queueCommand.EnqueuingResponse.RequestSentDate,
                        RawContent = queueCommand.EnqueuingResponse.RequestContent.TrySerializeAsJson(UnitOfWork.Context)
                    };

                    var sentCommands = new List<InternalSentWithoutResponseCommandInfoV1>() { sentCommand };
                    _repoCommands.BulkUpdateForSentCommandsIfAllowed(sentCommands);

                    if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, queueCommand.Command.Code, queueCommand.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        UnitOfWork.SafeCreateLog(log);
                    }
                }
                else
                {
                    var sentContent = queueCommand.EnqueuingResponse.RequestContent;
                    var answerForSourceCommand = queueCommand.EnqueuingResponse.RequestAnswerContent;

                    if (answerForSourceCommand != null && sentContent != null)
                        answerForSourceCommand.Address = sentContent.Address;

                    UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(queueCommand.Command.Id, queueCommand.Command.LinkedCommandId, sentContent, answerForSourceCommand, DateTime.Now);

                    if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.AnswerSent, queueCommand.Command.Code, queueCommand.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        UnitOfWork.SafeCreateLog(log);
                    }
                }
            }
        }

        protected void LogUnsuccessfulCommandToSendIfNeeded(QueueCommandV1 queueCommand)
        {
            if (!IsGroupedMessage(queueCommand))
            {
                var failureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.CommunicationError,
                    Message = "Unreachable send queue",
                };

                if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                {
                    if (queueCommand.Command.IsRequest)
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, queueCommand.Command?.Code, queueCommand.Command?.WorkOrder?.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, false, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        UnitOfWork.SafeCreateLog(log);
                    }
                    else
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.AnswerSent, queueCommand.Command?.Code, queueCommand.Command?.WorkOrder?.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, false, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        UnitOfWork.SafeCreateLog(log);
                    }
                }
            }
        }

        protected void TryTraceCommunication(QueueInfo queueInfo, string messageContent, bool isMsgToSend, string errMsg, bool isFailed)
        {
            try
            {
                MdmCommunicationsTraceCommunicationTypeForQueueTechnology communicationType = GetCommunicationTypeOrDefault(queueInfo);
                var logMessageInfo = GetLogMessageInfo(queueInfo, messageContent);

                if (isMsgToSend)
                {
                    var now = DateTime.Now;
                    UnitOfWork.CommunicationsTraceBuffer.TraceQueueSentMessage(false, errMsg, ExternalSystem, now, queueInfo.CompanyInternalId, queueInfo.QueueName, queueInfo.ServerAddress, messageContent);
                }
                else
                {
                    var consumeResult = isFailed ? QueueMessageConsumeResult.Rejected : QueueMessageConsumeResult.Consumed;
                    switch (communicationType)
                    {
                        case MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish:
                            UnitOfWork.CommunicationsTraceBuffer.TracePublishQueueReceivedMessage(logMessageInfo, consumeResult, errMsg, ExternalSystem);
                            break;
                        case MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request:
                            UnitOfWork.CommunicationsTraceBuffer.TraceRequestQueueReceivedMessage(logMessageInfo, consumeResult, errMsg, ExternalSystem);
                            break;
                        case MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response:
                            UnitOfWork.CommunicationsTraceBuffer.TraceResponseQueueReceivedMessage(logMessageInfo, consumeResult, errMsg, ExternalSystem);
                            break;
                        default:
                            UnitOfWork.CommunicationsTraceBuffer.TraceQueueReceivedMessage(logMessageInfo, consumeResult, errMsg, ExternalSystem, communicationType);
                            break;
                    }
                }
            }
            catch (Exception innerEx)
            {
                var subMsg = isMsgToSend ? "message to send to" : "received message from";
                UnitOfWork.Logger.WriteError($"Error tracing {subMsg}: {queueInfo?.QueueName} - {innerEx.Message} - Content: {messageContent}", QueueLogTags.XmlMessageEvent);
            }
        }

        protected void TryLoadCompanyModes()
        {
            try
            {
                UnitOfWork.Logger.WriteInfo("Loading company modes");

                UnitOfWork.Framework.LoadCompanyModes(_companyModes);

                foreach (var kvp in _companyModes)
                {
                    UnitOfWork.Logger.WriteInfo($"Company mode loaded for {kvp.Key}: {kvp.Value}");
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, "Error loading company modes");
            }
        }

        protected void TryUpdateMetricsForQueueAcquisitionIfNecessary(string queueName, int nDequeuedMessages, string companyInternalId)
        {
            try
            {
                if (queueName.IsNullOrEmpty() || nDequeuedMessages <= 0)
                    return;

                string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueName);
                if (baseQueueName.IsNullOrEmpty())
                    return;

                var companyMode = GetCompanyModeOrEmpty(companyInternalId);

                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.PublishLoadProfileQueueName:

                        UnitOfWork.Metrics.LoadProfiles.EnelMeterAcquiredMessages.Add(
                            StandardHesIntegrationConstants.PublishLoadProfileQueueName,
                            nDequeuedMessages,
                            DateTimeOffset.Now,
                            UnitOfWork.Context.Settings.HostId,
                            companyInternalId,
                            companyMode);
                        break;
                    case StandardHesIntegrationConstants.PublishReadingsQueueName:

                        UnitOfWork.Metrics.Readings.EnelMeterAcquiredMessages.Add(
                            StandardHesIntegrationConstants.PublishReadingsQueueName,
                            nDequeuedMessages,
                            DateTimeOffset.Now,
                            UnitOfWork.Context.Settings.HostId,
                            companyInternalId,
                            companyMode);
                        break;
                    case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                        UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Add
                        (
                            StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                            nDequeuedMessages,
                            DateTimeOffset.Now,
                            UnitOfWork.Context.Settings.HostId,
                            companyInternalId,
                            companyMode
                        );
                        break;
                    case StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName:
                        UnitOfWork.Metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Add
                        (
                            StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
                            nDequeuedMessages,
                            DateTimeOffset.Now,
                            UnitOfWork.Context.Settings.HostId,
                            companyInternalId,
                            companyMode
                        );
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot update metrics for {nDequeuedMessages} acquisitions from queue {queueName}: {ex.Message}");
            }
        }

        protected void TryUpdateMetricsForInsertedQueueItemsIfNecessary(string queueName, int nInsertedItems, string companyInternalId)
        {
            try
            {
                if (queueName.IsNullOrEmpty() || nInsertedItems <= 0)
                    return;

                string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueName);
                if (baseQueueName.IsNullOrEmpty())
                    return;

                var companyMode = GetCompanyModeOrEmpty(companyInternalId);

                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.PublishLoadProfileQueueName:

                        UnitOfWork.Metrics.LoadProfiles.EnelMeterInsertedItems.Add(
                            StandardHesIntegrationConstants.PublishLoadProfileQueueName,
                            nInsertedItems,
                            DateTimeOffset.Now,
                            UnitOfWork.Context.Settings.HostId,
                            companyInternalId,
                            companyMode);
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError($"Cannot update metrics for {nInsertedItems} inserts in DB from queue {queueName}: {ex.Message}");
            }
        }

        protected string GetCompanyModeOrEmpty(string companyInternalId)
        {
            try
            {
                if (companyInternalId.IsNullOrWhiteSpace())
                    return string.Empty;

                string companyMode;
                if (!_companyModes.TryGetValue(companyInternalId, out companyMode))
                    companyMode = string.Empty;

                return companyMode;
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private void SetProcessingCommandsByStatus(List<QueueCommandV1> commands, ProcessingCommands result)
        {
            if (commands == null)
                return;

            result.CommandsToSend = commands.Where(cmd => cmd.EnqueuingResponse?.Status != MdmCommandRequestedStatus.Failed);
            result.FailedCommands = commands.Where(cmd => cmd.EnqueuingResponse?.Status == MdmCommandRequestedStatus.Failed);
        }

        private bool UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(string responseId, string commandId, CommandRequestContentV1 sentContent, CommandAnswerContentV1 answerForSourceCommand, DateTime answerSentDate)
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

        private bool IsGroupedMessage(QueueCommandV1 queueCommand)
        {
            return queueCommand.LinkedCommands != null && queueCommand.LinkedCommands.Count > 0;
        }

        private MdmCommunicationsTraceCommunicationTypeForQueueTechnology GetCommunicationTypeOrDefault(QueueInfo queueInfo)
        {
            var communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish;
            if (queueInfo?.QueueName != null)
            {
                if (queueInfo.QueueName.ToLower().EndsWith(StandardHesIntegrationConstants.RequestsSuffix))
                    communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request;
                else if (queueInfo.QueueName.ToLower().EndsWith(StandardHesIntegrationConstants.PublishesSuffix))
                    communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish;
                else if (queueInfo.QueueName.ToLower().EndsWith(StandardHesIntegrationConstants.ResponsesSuffix))
                    communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response;
            }

            return communicationType;
        }

        private void AddQueueIfNotExist(string companyId, string serverAddress, string virtualHost, string queueName, string queueUser, string queuePassword, EnabledQueuesInfo<QueueInfo> queuesInfo)
        {
            if (queuesInfo == null)
                return;

            if (queuesInfo.EnabledQueues == null)
                queuesInfo.EnabledQueues = new List<QueueInfo>();

            if (serverAddress.IsNullOrWhiteSpace())
                return;

            if (queueName.IsNullOrWhiteSpace())
                return;

            if (queuesInfo.EnabledQueues.Where(
                el =>
                el.ServerAddress == serverAddress &&
                el.QueueName == queueName &&
                (el is not RabbitMQQueueInfo rabbitQueueInfo || rabbitQueueInfo.VirtualHost == virtualHost)
                )
                .Count() == 0)
            {
                var companyInternalId = UnitOfWork.Framework.GetCompanyInternalIdFromId(companyId);
                queuesInfo.EnabledQueues.Add(new RabbitMQQueueInfo(companyInternalId, queueName, serverAddress, virtualHost, queueUser, queuePassword));
            }
        }

        private string GetEnabledConfiguredQueueName(string queueName, List<string> enabledQueues)
        {
            if (queueName.IsNullOrWhiteSpace())
                return null;

            if (enabledQueues.IsNullOrEmpty())
                return null;

            // Full queue names must be configured in Tamm.
            // Consider the case when each IDN has its own queue that has the IDN as prefix.
            string result = enabledQueues.Where(item => !item.IsNullOrWhiteSpace() && item.ToLower().Contains(queueName.ToLower())).FirstOrDefault();

            return result;
        }

        private List<string> GetEnabledQueues(string settings)
        {
            var result = new List<string>();

            if (settings.IsNullOrWhiteSpace())
                return result;

            List<string> settingItems = settings.Split(new string[] { ";", TrnSeparators.ValuesSeparator }, StringSplitOptions.None).Where(x => !x.IsNullOrWhiteSpace()).ToList();

            result = settingItems.Select(s => s.SafeSplit(TrnSeparators.PropertiesSeparator).FirstOrDefault()).ToList();

            return result;
        }

        private QueueMessageConsumeResult RescheduledOrFailedQueueMessageResult()
        {
            if (UnitOfWork.ConnectionState != TrnConnectionState.Open)
            {
                return QueueMessageConsumeResult.Rescheduled;
            }

            return QueueMessageConsumeResult.Rejected;
        }

        private async Task WaitForProcessingCompletion(int maxItems, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken)
        {
            var continueProcessing = true;

            while (continueProcessing)
            {
                try
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(IntervalOnCheckProcessingCompletionMSec), cancellationToken).ConfigureAwait(false);

                    TryUpdateLastSenderTaskExecutionIfNecessary();

                    var receivedMessageInfo = GetReceivedMessagesInfo();

                    if (receivedMessageInfo.ReceivedMessagesCount >= maxItems)
                        continueProcessing = false;

                    var delayWithoutMessages = DateTime.Now - receivedMessageInfo.LastReceivedMessageDate;
                    if (delayWithoutMessages.TotalMilliseconds >= delayWithoutMessagesToDisconnectMSec)
                        continueProcessing = false;
                }
                catch (TaskCanceledException)
                {
                    continueProcessing = false;
                }
            }
        }

        private QueueRequestInfoV1 ParseRequest(QueueInfo queueInfo, string message)
        {
            string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueInfo.QueueName);

            QueueRequestInfoV1 request = _repoXml.ParseRequest(baseQueueName, message);

            if (request == null || request.RequestId.IsNullOrWhiteSpace())
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseRequest from queue {queueInfo.QueueName}: could not retrieve the RequestId from the Xml message:{Environment.NewLine}{message}", null, null);

            switch (baseQueueName)
            {
                case StandardHesIntegrationConstants.UnplannedOrderRequestQueueName:
                    {
                        if (!request.ValidationResult.HasValue || !request.ValidationResult.Value)
                        {
                            var response = new WorkOrderResponseV1()
                            {
                                CompanyCode = request.CompanyCode,
                                RequestId = request.RequestId,
                                Result = false,
                                ResponseId = Guid.NewGuid().ToString(),
                                FailureInfo = new FailureInfoV1()
                                {
                                    Code = request.ValidationErrorInfo?.Code ?? StandardHesIntegrationV1GenericErrors.GE01Info.Item1,
                                    Message = request.ValidationErrorInfo?.Message ?? StandardHesIntegrationV1GenericErrors.GE01Info.Item2,
                                },
                            };

                            UnitOfWork.Telemanagement.EnqueueHesUnplannedWorkOrderResponse(response.CompanyCode, true, HesPluginKind, response);
                        }
                        else
                        {
                            var data = _repoXml.ParseUnplannedOrderRequest(message);
                            data.HesPlugin = HesPluginKind;
                            data.Service = MdmServiceKind.Electric;
                            data.RequestContent = new CommandRequestContentV1()
                            {
                                Address = queueInfo.ServerAddress,
                                Raw = message,
                                Target = MdmCommandRequestTarget.Tamm
                            };
                            data.OutcomeContent = new CommandOutcomeContentV1()
                            {
                                Address = queueInfo.ServerAddress,
                                Raw = message,
                                Source = MdmCommandOutcomeSource.StandardXmlHesIntegrationUnplannedOrderRequest
                            };

                            bool enqueueResult = false;
                            string errorMessage = null;
                            try
                            {
                                enqueueResult = UnitOfWork.Telemanagement.EnqueueHesUnplannedWorkOrder(data);
                            }
                            catch (TrnUnauthorizedResourceException exRes)
                            {
                                enqueueResult = false;
                                errorMessage = exRes.Message;
                            }
                            catch (InvalidOperationException exOp)
                            {
                                enqueueResult = false;
                                errorMessage = exOp.Message;
                            }
                            catch (Exception ex)
                            {
                                _ = ex;
                                enqueueResult = false;
                                errorMessage = null;
                            }

                            if (!enqueueResult)
                            {
                                var response = new WorkOrderResponseV1()
                                {
                                    CompanyCode = request.CompanyCode,
                                    RequestId = request.RequestId,
                                    Result = false,
                                    ResponseId = Guid.NewGuid().ToString(),
                                    FailureInfo = new FailureInfoV1()
                                    {
                                        Code = request.ValidationErrorInfo?.Code ?? StandardHesIntegrationV1GenericErrors.GE01Info.Item1,
                                        Message = errorMessage.IfNullOrEmpty(() => MdmConstants.DefaultErrorMessageForRejectedRequest),
                                    },
                                };

                                UnitOfWork.Telemanagement.EnqueueHesUnplannedWorkOrderResponse(response.CompanyCode, true, HesPluginKind, response);
                            }
                        }
                    }
                    break;
            }

            return request;
        }

        private InternalCommandV1 ParseResponse(QueueInfo queueInfo, string message)
        {
            InternalCommandV1 rejectedCommand = null;

            InternalCommandV1 acceptedCommand = null;

            InternalCommandV1 completedCommand = null;

            string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueInfo.QueueName);

            InternalCommandV1 response = _repoXml.ParseResponse(baseQueueName, message);

            if (response == null)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseResponse: could not parse the Xml message:{Environment.NewLine}{message}", null, null);

            if (!response.HesTicket.HasValue)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseResponse: could not parse the HesTicket from Xml message:{Environment.NewLine}{message}", null, null);

            string hesTicket = response.HesTicket.Value.ToString();

            switch (baseQueueName)
            {
                case StandardHesIntegrationConstants.MeterResponseQueueName:
                case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                case StandardHesIntegrationConstants.OperatorResponseQueueName:
                case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                    {
                        if (response.OutcomeContent != null)
                            response.OutcomeContent.Address = queueInfo.ServerAddress;

                        if (response.Status == MdmCommandStatus.Completed || response.Status == MdmCommandStatus.Failed)
                        {
                            completedCommand = response;
                        }
                    }
                    break;

                case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                    {
                        if (response.RequestAnswerContent != null)
                            response.RequestAnswerContent.Address = queueInfo.ServerAddress;

                        if (response.Status == MdmCommandStatus.Failed)
                        {
                            rejectedCommand = response;
                        }
                        else
                        {
                            acceptedCommand = response;
                        }
                    }
                    break;

                case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                    {
                        if (response.RequestAnswerContent != null)
                            response.RequestAnswerContent.Address = queueInfo.ServerAddress;

                        if (response.Status == MdmCommandStatus.Failed)
                        {
                            rejectedCommand = response;
                        }
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{queueInfo.QueueName}\" not supported");
            }

            bool isCancellationResponse = false;

            if (rejectedCommand != null)
            {
                var rejectedCommandInfo = new InternalRejectedCommandInfoV1()
                {
                    Hestkt = hesTicket,
                    Date = rejectedCommand.RequestAnswerDate,
                    FailureInfo = rejectedCommand.FailureInfo,
                    ResponseRawContent = rejectedCommand.RequestAnswerContent.TrySerializeAsJson(UnitOfWork.Context)
                };

                int affectedItems = _repoCommands.BulkUpdateForRejectedCommandsIfAllowed(new List<InternalRejectedCommandInfoV1>() { rejectedCommandInfo });

                isCancellationResponse = affectedItems == 0;
            }

            if (completedCommand != null)
            {
                _repoCommands.UpdateOutcomeReceivedInfoFromHes(hesTicket, DateTime.Now, completedCommand.OutcomeContent);
            }

            if (acceptedCommand != null)
            {
                int affectedItems = _repoCommands.UpdateAnswerReceivedInfoFromHes(hesTicket, true, DateTime.Now, acceptedCommand.RequestAnswerContent.TrySerializeAsJson(UnitOfWork.Context), null, null, null);

                isCancellationResponse = affectedItems == 0;
            }

            if (isCancellationResponse)
            {
                var outcome = _repoXml.ParseResponseForCancellationOutcomeContent(baseQueueName, message);
                if (outcome != null)
                    outcome.Address = queueInfo.ServerAddress;

                _repoCommands.UpdateOutcomeReceivedInfoFromHesForAdditionalCommand(hesTicket, DateTime.Now, outcome);
            }

            return response;
        }

        private int ParsePublish(QueueInfo queueInfo, string message)
        {
            try
            {
                var nItems = 0;
                string baseQueueName = StandardHesIntegrationConstants.GetBaseQueueName(queueInfo.QueueName);

                string companyInternalId = queueInfo.CompanyInternalId;

                switch (baseQueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName:

                        nItems = ProcessCustomerManagementOrderPublishForInternalCommand(message);

                        break;

                    case StandardHesIntegrationConstants.PublishReadingsQueueName:

                        nItems = ParsePublishReading(message, companyInternalId);

                        break;

                    case StandardHesIntegrationConstants.PublishLoadProfileQueueName:

                        nItems = ParsePublishLoadProfile(message, companyInternalId);

                        break;

                    case StandardHesIntegrationConstants.PublishCommissioningQueueName:

                        nItems = ProcessPublishCommissioning(message);

                        break;

                    case StandardHesIntegrationConstants.ReadingOrderPublishQueueName:

                        nItems = ProcessPublishReadingOrderForInternalCommand(message);

                        break;

                    default:
                        throw new TrnNotSupportedException($"Publish for queue {queueInfo.QueueName} not supported");
                }

                return nItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private int ProcessPublishReadingOrderForInternalCommand(string xmlMessage)
        {
            var command = _repoXml.ParsePublishReadingOrderForInternalCommandRawData(xmlMessage);

            if (command == null)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ProcessPublishReadingOrderForInternalCommands: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            var nItems = CreateForInternalCommands(new InternalCommandRawDataV1[] { command });

            return nItems;
        }

        private int ProcessCustomerManagementOrderPublishForInternalCommand(string xmlMessage)
        {
            var command = _repoXml.ParsePublishCustomerManagementOrderForInternalCommand(xmlMessage);

            if (command == null)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ProcessCustomerManagementOrderPublishForInternalCommand: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            var nItems = UpdateCommandOutcomeReceivedInfo(new InternalCommandV1[] { command });

            return nItems;
        }

        private int UpdateCommandOutcomeReceivedInfo(IEnumerable<InternalCommandV1> commands)
        {
            if (commands.IsNullOrEmpty())
                return 0;

            foreach (InternalCommandV1 command in commands)
            {
                try
                {
                    if (command.HesTicket.HasValue)
                    {
                        _repoCommands.UpdateOutcomeReceivedInfoFromHes(command.HesTicket.Value.ToString(), DateTime.Now, command.OutcomeContent);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"UpdateCommandOutcomeReceivedInfo: Unable to update InternalCommandV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                    throw;
                }
            }

            return commands.Count();
        }

        private int ProcessPublishCommissioning(string xmlMessage)
        {
            var nItems = 0;

            nItems += ProcessPublishCommissioningForInternalCommand(xmlMessage);
            nItems += ProcessPublishCommissioningForDeviceData(xmlMessage);

            return nItems;
        }

        private int ProcessPublishCommissioningForInternalCommand(string xmlMessage)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessPublishCommissioningForInternalCommand: {message}";
            };

            var command = _repoXml.ParsePublishCommissioningForInternalCommand(xmlMessage);

            if (command == null)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no InternalCommandV1 found): {xmlMessage}"));
                return 0;
            }

            var nItems = 0;
            try
            {
                if (!command.HesTicket.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Context.Resources, nameof(command.HesTicket));

                InternalCommandV1 iCommand = _repoCommands.Search(new InternalCommandV1Filters() { HesTicket = new TrnStringArrayFilter(command.HesTicket.Value.ToString()) }, new TrnSearchSettingsV1()).FirstOrDefault();

                if (iCommand?.Id.IsNullOrWhiteSpace() ?? true)
                    throw new TrnResourceNotFoundException(UnitOfWork.Context.Resources, $"No InternalCommandV1 found for HesTicket {command.HesTicket}", nameof(command.HesTicket).ToKvp(command.HesTicket));

                var logItem = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.CommissioningInfoReceived, null, iCommand.WorkOrder?.Id, command.ExecutionDate ?? DateTime.Now, null, MdmWorkOrderSoftwareCode.HesGeneric, MdmWorkOrderSoftwareCode.Tamm, command.Status == MdmCommandStatus.Completed, new WorkOrderFailureInfoV1() { Code = command.FailureInfo?.Code, Message = command.FailureInfo?.Message }, DefaultOperatorDescription);

                logItem = UnitOfWork.SafeCreateLog(logItem);

                if (logItem == null || logItem.Id.IsNullOrWhiteSpace())
                    throw new TrnCriticalException($"InternalWorkOrderLogV1 not created");

                nItems = 1;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to add Log for the InternalCommandV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
            }

            return nItems;
        }

        private int ProcessPublishCommissioningForDeviceData(string xmlMessage)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessPublishCommissioningForDeviceData: {message}";
            };

            DateTime dtNow = DateTime.Now;

            List<DeviceRawDataV1> deviceDataItems = _repoXml.ParsePublishCommissioningForDeviceData(xmlMessage);

            if (deviceDataItems == null || deviceDataItems?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no DeviceRawDataV1 found): {xmlMessage}"));
                return 0;
            }

            foreach (var deviceData in deviceDataItems)
            {
                UnitOfWork.DeviceDiagnostic.CreateDeviceRawData(deviceData, MdmExternalSoftware.StandardIntegrationHes, dtNow, MdmDataSourceKind.Read);
            }

            return deviceDataItems.Count;
        }

        private int ParsePublishLoadProfile(string xmlMessage, string companyInternalId)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ParsePublishLoadProfile: {message}";
            };

            List<InternalQuarterHourLoadProfileRawDataV1> loadProfiles = _repoXml.ParsePublishLoadProfile(xmlMessage);

            if (loadProfiles == null || loadProfiles?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no QuarterHourLoadProfileRawDataV1 found): {xmlMessage}"));
                return 0;
            }

            int insertedItemsCount = 0;
            try
            {
                foreach (InternalQuarterHourLoadProfileRawDataV1 loadProfile in loadProfiles)
                {
                    try
                    {
                        _repoQuarterHourLoadProfilesRawData.Create(loadProfile);
                        insertedItemsCount++;
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Unable to import the QuarterHourLoadProfileRawDataV1: {loadProfile.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                        throw;
                    }
                }
            }
            finally
            {
                try
                {
                    var companyMode = GetCompanyModeOrEmpty(companyInternalId);

                    UnitOfWork.Metrics.LoadProfiles.EnelMeterInsertedItems.Add
                    (
                        StandardHesIntegrationConstants.PublishLoadProfileQueueName,
                        insertedItemsCount,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for inserted items from queue {StandardHesIntegrationConstants.PublishLoadProfileQueueName}");
                }
            }

            return loadProfiles.Count;
        }

        private int ParsePublishReading(string xmlMessage, string companyInternalId)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ParsePublishDailyClosure: {message}";
            };

            List<InternalReadingRawDataV1> readings = _repoXml.ParsePublishReading(xmlMessage);

            if (readings == null || readings?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no InternalReadingRawDataV1 found): {xmlMessage}"));
                return 0;
            }

            int insertedItemsCount = 0;
            try
            {
                foreach (InternalReadingRawDataV1 reading in readings)
                {
                    try
                    {
                        _repoReadingsRawData.Create(reading);
                        insertedItemsCount++;
                    }
                    catch (Exception ex)
                    {
                        UnitOfWork.Logger.WriteError(ex, $"Unable to import the InternalReadingRawDataV1: {reading.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                        throw;
                    }
                }
            }
            finally
            {
                try
                {
                    var companyMode = GetCompanyModeOrEmpty(companyInternalId);

                    UnitOfWork.Metrics.Readings.EnelMeterInsertedItems.Add
                    (
                        StandardHesIntegrationConstants.PublishReadingsQueueName,
                        insertedItemsCount,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for inserted items from queue {StandardHesIntegrationConstants.PublishReadingsQueueName}");
                }
            }

            return readings.Count;
        }

        private int CreateForInternalCommands(IEnumerable<InternalCommandRawDataV1> commands)
        {
            if (commands.IsNullOrEmpty())
                return 0;

            foreach (InternalCommandRawDataV1 command in commands)
            {
                try
                {
                    _repoBufferedCommands.Create(command);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"CreateForInternalCommands: Unable to create the InternalCommandRawDataV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                    throw;
                }
            }

            return commands.Count();
        }
    }
}
