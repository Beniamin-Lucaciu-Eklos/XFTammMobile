using NPOI.SS.Formula.PTG;
using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queues.Configurations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues
{
    public class RabbitMQQueueService : QueueV1ServiceBase, IQueueV1Service
    {
        private const int MaxSendCycles = 3;
        protected int SendTryCycleDelayMsec;

        public const int MinIntervalForUpdateTaskExecutionInfoMs = 5000;

        private DateTime? _lastSenderTaskExecutionUpdate;
        private DateTime? _lastReceiverTaskExecutionUpdate;

        public RabbitMQQueueService(MdmCommunicationsTraceExternalSystem externalSystem, MdmHesPluginKind hesPluginKind, IHesPluginV1Repository repoHesPlugin, IDequeuedMessagesV1Repository repoDequeuedFiles, IQueueV1Repository repoQueue, IStandardHesIntegrationCommandV1Repository repoXml, ICommandV1Repository repoCommands, IQuarterHourLoadProfileRawDataV1Repository repoQuarterHourLoadProfilesRawData, IReadingRawDataV1Repository readingsRawDataRepository, ICommandRawDataV1Repository repoBufferedCommands, IWorkOrderV1Repository repoWorkOrders, string defaultOperatorDescription) 
            : base(externalSystem, hesPluginKind, repoHesPlugin, repoDequeuedFiles, repoQueue, repoXml, repoCommands, repoQuarterHourLoadProfilesRawData, readingsRawDataRepository, repoBufferedCommands, repoWorkOrders, defaultOperatorDescription)
        {
            SendTryCycleDelayMsec = 5000;
        }

        public override async Task ProcessQueueAsync(string companyInternalId, QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, uint maxThresholdForMessagesDequeue, uint delayWithoutMessagesToDisconnectMSec, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessQueueAsync)}({companyInternalId}): {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                TryUpdateLastSenderTaskExecutionIfNecessary();
                TryUpdateLastReceiverTaskExecutionIfNecessary();

                if (!ValidateQueueInfo(queueInfo))
                {
                    UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Cannot process queue with invalid configuration. IDN: {companyInternalId} Queue name: {queueInfo?.QueueName} Queue address: {queueInfo?.ServerAddress}"));
                    return;
                }

                if (queueInfo is RabbitMQQueueInfo rabbitQueueInfo)
                {
                    TryLoadCompanyModes();

                    Func<int, CancellationToken, Task<int>> processingFunction = null;

                    var knownListenerQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();

                    // NOTE: the configured queue name may contain also the IDN as prefix
                    if (knownListenerQueues.Exists(el => rabbitQueueInfo.QueueName.Contains(el.QueueName)))
                    {
                        processingFunction = async (maxItems, ct) => 
                        {
                            TryUpdateLastReceiverTaskExecutionIfNecessary();

                            var itemsCount = await Dequeue(rabbitQueueInfo, maxItems, maxThresholdForMessagesDequeue, delayWithoutMessagesToDisconnectMSec, ct);

                            return itemsCount;
                        };
                    }
                    else
                    {
                        var knownSenderQueues = StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo();
                        if (knownSenderQueues.Exists(el => rabbitQueueInfo.QueueName.Contains(el.QueueName)))
                        {
                            processingFunction = async (maxItems, ct) =>
                            {
                                TryUpdateLastSenderTaskExecutionIfNecessary();

                                var itemsCount = await SendMessages(companyInternalId, rabbitQueueInfo, maxItems, ct);

                                return itemsCount;
                            };
                        }
                    }

                    if (processingFunction == null)
                    {
                        UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unrecognized configured queue to process with name: {rabbitQueueInfo.QueueName}"));
                    }
                    else
                    {
                        maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                        maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                        await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, processingFunction, cancellationToken).ConfigureAwait(false);
                    }
                }
                else
                {
                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Unexpected queue info in RabbitMQ Queue Service. Queue Name: {queueInfo.QueueName}"));
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public override async Task ProcessMessagesAsync(QueueInfo queueInfo, int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            try
            {
                Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(ProcessMessagesAsync)}: {message}"; };

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START"));

                if (!ValidateQueueInfo(queueInfo, false))
                {
                    UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Cannot process queue messages with invalid queue configuration. Queue name: {queueInfo?.QueueName}"));
                    return;
                }

                if (queueInfo is RabbitMQQueueInfo rabbitQueueInfo)
                {
                    TryLoadCompanyModes();

                    Func<int, CancellationToken, Task<int>> processingFunction = (maxItems, ct) =>
                    {
                        var nProcessedMessages = 0;
                        var isEmptyQueue = false;
                        while (!isEmptyQueue && nProcessedMessages < maxItems)
                        {
                            if (cancellationToken.IsCancellationRequested)
                                break;

                            int? nProcessedItems = null;
                            try
                            {
                                nProcessedItems = _repoDequeuedMessages.ReadAndProcessMessageItems(queueInfo, (QueueInfo queueInfo, string message) => ProcessMessageItems(queueInfo, message));

                                if (nProcessedItems.HasValue)
                                    nProcessedMessages++;
                                else
                                    isEmptyQueue = true;
                            }
                            catch (Exception ex)
                            {
                                UnitOfWork.Logger.WriteError(ex, $"Error reading and processing message from queue name: {queueInfo.QueueName}");
                                throw;
                            }
                            finally
                            {
                                if (nProcessedItems.HasValue)
                                    TryUpdateMetricsForInsertedQueueItemsIfNecessary(queueInfo.QueueName, nProcessedItems.Value, queueInfo.CompanyInternalId);
                            }
                        }

                        return Task.FromResult(nProcessedMessages);
                    };

                    maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);
                    maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

                    await ApplyMassiveProcessingStrategyAsync(maxItemsPerIteration, maxIterations, processingFunction, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    UnitOfWork.Logger.WriteError(GetCompleteLogMessage($"Unexpected queue info in RabbitMQ Queue Service. Queue Name: {queueInfo.QueueName}"));
                }

                UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END"));
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override async Task<int> SendMessages(string companyInternalId, RabbitMQQueueInfo queueInfo, int maxItems, CancellationToken cancellationToken)
        {
            try
            {
                ProcessingCommands processingCommands = MarkAndBuildCommands(companyInternalId, HesPluginKind, queueInfo.QueueName, maxItems);

                if (processingCommands == null || 
                    (processingCommands.CommandsToSend.IsNullOrEmpty() && processingCommands.FailedCommands.IsNullOrEmpty()))
                    return 0;

                var nCmdToSend = processingCommands.CommandsToSend?.Count() ?? 0;
                var nFailedCmds = processingCommands.FailedCommands?.Count() ?? 0;
                var nProcessingCommands = nCmdToSend + nFailedCmds;

                if (cancellationToken.IsCancellationRequested)
                    return 0;

                if (nFailedCmds > 0)
                {
                    UnitOfWork.Logger.WriteWarning($"Not enqueued failed commands: {nFailedCmds}", QueueLogTags.EnqueueCommand);

                    BulkUpdateForUndeliverableCommandsIfAllowed(processingCommands.FailedCommands);
                }

                if (nCmdToSend > 0)
                {
                    processingCommands.CommandsToSend = RemoveInvalidAndDuplicated(processingCommands.CommandsToSend);
                    nCmdToSend = processingCommands.CommandsToSend?.Count() ?? 0;
                    
                    _repoQueue.Connect(queueInfo);

                    _ = await SendCommandsWithRetry(queueInfo, processingCommands.CommandsToSend, cancellationToken);
                }

                return nProcessingCommands;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error sending messages to {queueInfo.QueueName}: {ex.Message}");
                throw;
            }
            finally
            {
                _repoQueue.Disconnect();
            }
        }

        protected override void TryUpdateLastSenderTaskExecutionIfNecessary()
        {
            try
            {
                var now = DateTime.Now;

                if (_lastSenderTaskExecutionUpdate == null ||
                    (now.Subtract(_lastSenderTaskExecutionUpdate.Value).TotalMilliseconds >= MinIntervalForUpdateTaskExecutionInfoMs))
                {
                    var taskName = GetSendHealthTaskName();

                    UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(taskName, now);
                    _lastSenderTaskExecutionUpdate = now;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        protected override void TryUpdateLastReceiverTaskExecutionIfNecessary()
        {
            try
            {
                var now = DateTime.Now;

                if (_lastReceiverTaskExecutionUpdate == null ||
                    (now.Subtract(_lastReceiverTaskExecutionUpdate.Value).TotalMilliseconds >= MinIntervalForUpdateTaskExecutionInfoMs))
                {
                    var taskName = GetReceiveHealthTaskName();

                    UnitOfWork.Health.HealthInfo.UpdateLastExecutionIfExists(taskName, now);
                    _lastReceiverTaskExecutionUpdate = now;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        private string GetSendHealthTaskName()
        {
            string result;
            switch (HesPluginKind)
            {
                case MdmHesPluginKind.Zecca:
                    result = MdmHealthTaskExecutionKeys.SendToZeccaTaskName;
                    break;
                case MdmHesPluginKind.IBM:
                    result = MdmHealthTaskExecutionKeys.SendToIBMTaskName;
                    break;
                default:
                    result = "UnknownTask";
                    break;
            }

            return result;
        }

        private string GetReceiveHealthTaskName()
        {
            string result;
            switch (HesPluginKind)
            {
                case MdmHesPluginKind.Zecca:
                    result = MdmHealthTaskExecutionKeys.ReceiveFromZeccaTaskName;
                    break;
                case MdmHesPluginKind.IBM:
                    result = MdmHealthTaskExecutionKeys.ReceiveFromIBMTaskName;
                    break;
                default:
                    result = "UnknownTask";
                    break;
            }

            return result;
        }

        private async Task<int> SendCommandsWithRetry(RabbitMQQueueInfo queueInfo, IEnumerable<QueueCommandV1> commandsToSend, CancellationToken cancellationToken)
        {
            if (commandsToSend == null)
                return 0;

            int totCommands = commandsToSend.Count();
            int nTries = 0;
            int nSentCommands = 0;
            while (commandsToSend.Count() > 0 && nTries < MaxSendCycles)
            {
                nTries++;

                if (cancellationToken.IsCancellationRequested)
                {
                    UnitOfWork.Logger.WriteWarning($"Operation cancelled before sending {commandsToSend.Count()} commands. Sent commands: {nSentCommands}");
                    return nSentCommands;
                }

                var sentCommandIds = SendCommands(queueInfo, commandsToSend, cancellationToken);

                nSentCommands += sentCommandIds.Count();

                if (!sentCommandIds.IsNullOrEmpty())
                    commandsToSend = commandsToSend.Where(cmd => !sentCommandIds.Contains(cmd.Command.Id));

                if (commandsToSend.Count() > 0)
                {
                    try
                    {
                        await Task.Delay(SendTryCycleDelayMsec, cancellationToken);
                    }
                    catch (TaskCanceledException)
                    {
                        UnitOfWork.Logger.WriteWarning($"Operation cancelled before sending {commandsToSend.Count()} remaining commands. Sent commands: {nSentCommands}");
                        return nSentCommands;
                    }
                }
            }

            UnitOfWork.Logger.WriteInfo($"Processed {nSentCommands}/{totCommands} in {nTries} try/tries");

            return nSentCommands;
        }

        private List<string> SendCommands(QueueInfo queueInfo, IEnumerable<QueueCommandV1> commandsToSend, CancellationToken cancellationToken)
        {
            var sentCommandIds = new List<string>();

            try {
                foreach (var command in commandsToSend)
                {
                    var hesQueueMessage = command.EnqueuingResponse.HesQueueMessage;

                    try
                    {
                        TryUpdateLastSenderTaskExecutionIfNecessary();

                        try
                        {
                            _repoQueue.Send(hesQueueMessage.Value);

                            TryTraceCommunication(queueInfo, hesQueueMessage.Value, true, string.Empty, false);
                        }
                        catch (Exception sendEx)
                        {
                            var errMsg = $"Error sending command with Id ({command.Command.Id}): {sendEx.Message}";

                            TryTraceCommunication(queueInfo, hesQueueMessage.Value, true, errMsg, true);

                            UnitOfWork.Logger.WriteError(errMsg);

                            LogUnsuccessfulCommandToSendIfNeeded(command);

                            throw;
                        }

                        var commandAddress = $"{queueInfo.ServerAddress}{TrnSeparators.ValuesSeparator}{hesQueueMessage.QueueName}";
                        command.EnqueuingResponse.RequestContent.Address = commandAddress;

                        UpdateAndLogSuccessfulSentCommand(command);

                        sentCommandIds.Add(command.Command.Id);

                        TryUpdateSentMetricsIfNecessary(queueInfo);

                        UnitOfWork.Logger.WriteDebug($"Command number: {sentCommandIds.Count()} Server: {command.EnqueuingResponse.RequestContent.Address} Queue:{hesQueueMessage.QueueName} - Successfully sent message:{Environment.NewLine}{hesQueueMessage.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}", QueueLogTags.EnqueueCommand);

                        if (cancellationToken.IsCancellationRequested)
                        {
                            UnitOfWork.Logger.WriteWarning($"Operation cancelled before sending {commandsToSend.Count()} remaining commands. Sent commands: {sentCommandIds.Count()}");
                            return sentCommandIds;
                        }
                    }
                    catch (Exception sendEx)
                    {
                        UnitOfWork.Logger.WriteError(sendEx, $"Error managing command with Id: {command.Command.Id}");
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Error sending commands ({sentCommandIds.Count()} sent): {ex.Message}");
            }

            return sentCommandIds;
        }

        private void TryUpdateSentMetricsIfNecessary(QueueInfo queueInfo)
        {
            try
            {
                if (queueInfo == null)
                    return;

                if (queueInfo.QueueName.IsNullOrEmpty())
                    return;

                var companyMode = GetCompanyModeOrEmpty(queueInfo.CompanyInternalId);

                switch (queueInfo.QueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName:
                        UnitOfWork.Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add
                        (
                            StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName,
                            1,
                            DateTimeOffset.Now,
                            UnitOfWork.Context.Settings.HostId,
                            queueInfo.CompanyInternalId,
                            companyMode
                        );
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for sent messages on queue {StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName}");
            }
        }
    }
}
