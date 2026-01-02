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
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.RegisteredMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat
{
    public class EnelTwoBeatWSV1UnitOfWork : MdmV1UnitOfWork, IEnelTwoBeatWSV1UnitOfWork
    {
#if DEBUG 
        private static readonly TimeSpan QueueCycleTimeInterval = TimeSpan.FromMilliseconds(200);
        private static readonly TimeSpan PauseBetweenConsecutiveSendQueueLoadingFromDb = TimeSpan.FromMilliseconds(200);
        private static readonly TimeSpan PauseAfterConnectionFailInterval = TimeSpan.FromMilliseconds(200);
        private const int WaitForStoppingMsecs = 8000;
        private const int MaxItemsPerIterationForLoadingFromDb = 1000;
#else
        private static readonly TimeSpan QueueCycleTimeInterval = TimeSpan.FromMilliseconds(100);
        private static readonly TimeSpan PauseBetweenConsecutiveSendQueueLoadingFromDb = TimeSpan.FromMilliseconds(60000);
        private static readonly TimeSpan PauseAfterConnectionFailInterval = TimeSpan.FromMilliseconds(60000);
        private const int WaitForStoppingMsecs = 8000;
        private const int MaxItemsPerIterationForLoadingFromDb = 1000;
#endif

        private const string LogTag = "EnelTwoBeatWSV1UnitOfWork";
        private const string SendingStatisticsLogTag = "Two Beat WS Sending Statistics";
        private const string DBConnectionTroubleLogTag = "Two Beat WS DB Connection trouble";

        private Thread _thSender;

        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        protected Lazy<WorkOrderV1Service> _svcWorkOrder;

        protected readonly Dictionary<MdmInternalWorkOrderCode, Lazy<IDeviceWSSenderService>> _svcWorkOrderWSSender = new Dictionary<MdmInternalWorkOrderCode, Lazy<IDeviceWSSenderService>>();

        protected ConcurrentQueue<QueueCommandV1> _sendQueue;

        private long _sentMessagesCount = 0;

        private readonly ConcurrentDictionary<string, string> _companyModes = new ConcurrentDictionary<string, string>();

        //DISPOSING AVOID DI due to a costructor with two parameters
        public EnelTwoBeatWSV1UnitOfWork(IMdmContext context, ConcurrentQueue<QueueCommandV1> sendQueue)
        : base(context)
        {
            Initialize(sendQueue);
        }

        protected virtual void Initialize(ConcurrentQueue<QueueCommandV1> sendQueue)
        {
            _svcWorkOrder = new Lazy<WorkOrderV1Service>(() =>
            {
                var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };
                var repoWorkOrderLogs = new WorkOrderLogV1DbRepository() { UnitOfWork = this };
                var repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                var repoMassiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = this };
                var repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                var repoReadings = new ReadingV1DbRepository() { UnitOfWork = this };
                var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = this };
                var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = this };
                var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                var repositoryMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = this };
                var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = this };
                var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = this };
                var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = this };
                var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = this };
                var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = this };
                var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = this };
                var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = this };
                var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = this };
                var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = this };
                var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = this };
                var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };

                var service = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLogs, repoCommands, repoMassiveWorkOrders, repoReadingsRawData, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repositoryMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                { UnitOfWork = this };

                return service;
            });

            _svcWorkOrderWSSender.Add(MdmInternalWorkOrderCode.EndDeviceConfiguration, new Lazy<IDeviceWSSenderService>(() =>
            {
                var registeredMeterRepository = new RegisteredMeterV1DbRepository() { UnitOfWork = this };
                var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = this };
                var endDeviceConfigurationRepositoryFactory = new EndDeviceConfigurationRepositoryFactory();
                var securityTokenRepositoryFactory = new DeviceSecurityTokenRepositoryFactory();

                var service = new EndDeviceConfigurationV1Service(registeredMeterRepository, repoPlugins, endDeviceConfigurationRepositoryFactory, securityTokenRepositoryFactory) { UnitOfWork = this };

                return service;
            }));

            _sendQueue = sendQueue;
        }

        public ThreadState? GetSendThreadStatus()
        {
            return _thSender?.ThreadState;
        }

        public void StartSending(bool isPrimaryServer, bool loadRequestsFromDb = false)
        {
            try
            {
                string paramMessage = isPrimaryServer ? "primary" : "secondary";
                paramMessage += " with load commands from db strategy: " + (loadRequestsFromDb ? "ON" : "OFF");
                Logger.WriteInfo($"{LogTag} StartSending on {paramMessage} server");

                TryLoadCompanyModes();

                _thSender = this.CreateLocalizedBackgroundThread(async () => await WsSenderLoop(loadRequestsFromDb), name: "WsSender");

                _thSender.Start();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Unable to start Senders: {ex.Message}");
                throw;
            }
        }

        public Tuple<List<QueueCommandV1>, List<QueueCommandV1>> EnqueueIfNeeded(List<QueueCommandV1> queueCommands)
        {
            var enqueued = new List<QueueCommandV1>();
            var failed = new List<QueueCommandV1>();

            if (!queueCommands.IsNullOrEmpty())
            {
                foreach (var queueCommand in queueCommands)
                {
                    var queueMessage = queueCommand.EnqueuingResponse?.HesQueueMessage;

                    if (queueMessage == null)
                        continue;
                    if (queueMessage.CompanyInternalId.IsNullOrWhiteSpace()
                        || queueMessage.QueueName.IsNullOrWhiteSpace()
                        || queueMessage.Value.IsNullOrWhiteSpace())
                        continue;

                    bool isFailed = queueCommand.EnqueuingResponse?.Status == MdmCommandRequestedStatus.Failed;

                    if (!isFailed && !_sendQueue.Any(x => x.Command?.Id == queueCommand.Command?.Id))
                    {
                        _sendQueue.Enqueue(queueCommand);
                        enqueued.Add(queueCommand);

                        Logger.WriteDebug($"{LogTag}: enqueue new command for WS ({_sendQueue.Count} enqueued items until now)", EnelLogTags.EnqueueCommand);
                    }
                    else
                    {
                        if (isFailed)
                        {
                            failed.Add(queueCommand);
                            Logger.WriteDebug($"{LogTag}: not enqueue for WS command {queueCommand.Command?.CleanId} due to failure: {queueCommand?.EnqueuingResponse?.FailureInfo.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)} ", EnelLogTags.EnqueueCommand);
                        }
                        else
                        {
                            Logger.WriteDebug($"{LogTag}: {queueCommand.Command?.CleanId} already enqueued for WS", EnelLogTags.EnqueueCommand);
                        }
                    }
                }
            }

            return new Tuple<List<QueueCommandV1>, List<QueueCommandV1>>(enqueued, failed);
        }

        public int PopulateWSSendQueueFromDb(int maxItemsPerIteration)
        {
            int enqueuedCount = 0;

            var failedCommands = new List<QueueCommandV1>();

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while enqueuing single send strategy work order commands for WS", EnelLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            BulkUpdateForUndeliverableCommandsIfAllowed(failedCommands);

            return enqueuedCount;
        }

        public void BulkUpdateForUndeliverableCommandsIfAllowed(List<QueueCommandV1> failedCommands)
        {
            try
            {
                if (!failedCommands.IsNullOrEmpty())
                {
                    var commandInfo = failedCommands.Select(x => new InternalUndeliverableCommandInfoV1()
                    {
                        Id = x.Command.Id,
                        FailureInfo = x.EnqueuingResponse?.FailureInfo,
                        RequestContent = x.EnqueuingResponse?.RequestContent,
                        RequestDate = DateTime.Now,
                    }).ToList();

                    int updatedCount = Telemanagement.BulkUpdateForUndeliverableCommandsIfAllowed(commandInfo, true);

                    Logger.WriteDebug($"{LogTag}: update {updatedCount} commands in failed status during enqueue from db operation)", EnelLogTags.EnqueueCommand);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while update failed build commands", EnelLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }
        }

        public async Task<Tuple<int, bool>> ApplyPopulateQueueFromDbStrategyAsync(Func<int, int> PopulateQueueFromDbFunc, int lastLoadFromDbCount, bool skipLoadingFromDb, CancellationToken cancellationToken)
        {
            int count = 0;
            try
            {
                if (!skipLoadingFromDb)
                {
                    if (ConnectionState != TrnConnectionState.Open)
                    {
                        Logger.WriteDebug($"{DBConnectionTroubleLogTag} - Wait for connection");

                        await ConnectAndWaitAsync(PauseAfterConnectionFailInterval, cancellationToken).ConfigureAwait(false);
                        cancellationToken.ThrowIfCancellationRequested();
                    }

                    count = PopulateQueueFromDbFunc(MaxItemsPerIterationForLoadingFromDb);
                    skipLoadingFromDb = count < MaxItemsPerIterationForLoadingFromDb;

                    Logger.WriteDebug($"{LogTag}: founded {count} new commands from DB. Skip next iteration: {skipLoadingFromDb}", EnelLogTags.EnqueueCommand);
                }
                else
                {
                    skipLoadingFromDb = false;

                    Logger.WriteDebug($"{LogTag}: skip loading from DB operation ({lastLoadFromDbCount} commands found in the last search)");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                cancellationToken.ThrowIfCancellationRequested();

                if (ConnectionState != TrnConnectionState.Open)
                {
                    Logger.WriteDebug($"{DBConnectionTroubleLogTag} - Wait for connection");

                    await ConnectAndWaitAsync(PauseAfterConnectionFailInterval, cancellationToken).ConfigureAwait(false);
                    cancellationToken.ThrowIfCancellationRequested();
                }
            }

            return new Tuple<int, bool>(count, skipLoadingFromDb);
        }

        protected async Task WsSenderLoop(bool loadRequestsFromDb)
        {

            try
            {
                int lastLoadFromDbCount = 0;
                bool skipNextLoadingFromDb = false;

                while (true)
                {
                    _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                    while (_sendQueue.IsEmpty)
                    {
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                        if (loadRequestsFromDb)
                        {
                            var strategyOutcome = await ApplyPopulateQueueFromDbStrategyAsync(PopulateWSSendQueueFromDb, lastLoadFromDbCount, skipNextLoadingFromDb, _cancellationTokenSource.Token).ConfigureAwait(false);
                            lastLoadFromDbCount = strategyOutcome.Item1;
                            skipNextLoadingFromDb = strategyOutcome.Item2;
                        }

                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                        if (_sendQueue.IsEmpty)
                        {
                            skipNextLoadingFromDb = false;

                            var delay = loadRequestsFromDb ? PauseBetweenConsecutiveSendQueueLoadingFromDb : QueueCycleTimeInterval;
                            await Task.Delay(delay, _cancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    }

                    QueueCommandV1 queueCommand;
                    if (_sendQueue.TryPeek(out queueCommand))
                    {
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                        try
                        {
                            if (queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed)
                            {
                                if (!_svcWorkOrderWSSender.ContainsKey(queueCommand.Command.WorkOrderCode))
                                    throw new Exception($"Missing WS sender for work order code {queueCommand.Command.WorkOrderCode}");

                                var wsSenderService = _svcWorkOrderWSSender[queueCommand.Command.WorkOrderCode].Value;

                                var hesPluginId = queueCommand.Command.HesPluginId;

                                var serverFeatures = wsSenderService.GetServerFeatures(hesPluginId);
                                var wsName = queueCommand?.EnqueuingResponse?.HesQueueMessage?.QueueName;
                                if (IsWsEnabled(wsName, serverFeatures))
                                {
                                    await SendCommand(queueCommand, wsSenderService, hesPluginId);
                                }
                                else
                                    Logger.WriteWarning($"Skipping message to send on disabled WS: {wsName}");
                            }
                            else
                            {
                                var hesQueueMessage = queueCommand?.EnqueuingResponse?.HesQueueMessage;
                                Logger.WriteDebug($"Skipping failed message to send:{Environment.NewLine}{hesQueueMessage.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}");
                            }
                        }
                        catch (TrnCommunicationException ex)
                        {
                            UpdateAndLogFailedCommand(queueCommand, ex.Message);

                            Logger.WriteError($"Error while sending message:{Environment.NewLine}{queueCommand.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{Logger.GetExceptionDetailsMessage(ex)}");
                            await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                        }
                        catch (Exception ex)
                        {
                            UpdateAndLogFailedCommand(queueCommand, ex.Message);

                            Logger.WriteError($"Error while sending message:{Environment.NewLine}{queueCommand.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{Logger.GetExceptionDetailsMessage(ex)}");
                            await Task.Delay(QueueCycleTimeInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                        }

                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                        _sendQueue.TryDequeue(out _);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                //nothing to do here
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }
        }

        private string GetCompanyModeOrEmpty(string companyInternalId)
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

        private void TryLoadCompanyModes()
        {
            try
            {
                Logger.WriteInfo("Loading company modes for EnelTB Hes WS sender");

                Framework.LoadCompanyModes(_companyModes);

                foreach (var kvp in _companyModes)
                {
                    Logger.WriteInfo($"Company mode loaded for WS Sender. {kvp.Key}: {kvp.Value}");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, "Error loading company modes for EnelTB Hes WS sender");
            }
        }

        private async Task SendCommand(QueueCommandV1 queueCommand, IDeviceWSSenderService wsSenderService, string hesPluginId)
        {
            try
            {
                string address = wsSenderService.GetWSAddress(hesPluginId);
                var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;
                var messageToSend = hesQueueMessage.Value;
                wsSenderService.SendToWS(queueCommand, address, messageToSend, hesPluginId, new List<MdmHesPluginKind>() { MdmHesPluginKind.EnelTwoBeat });

                ++_sentMessagesCount;

                UpdateSentMetricsIfNecessary(hesQueueMessage.QueueName, queueCommand.Command.CompanyId);

                queueCommand.EnqueuingResponse.RequestContent.Address = $"{address}{TrnSeparators.ValuesSeparator}{hesQueueMessage.QueueName}";

                Logger.WriteDebug($"{SendingStatisticsLogTag} Message Number:{_sentMessagesCount} server:{address} queue:{hesQueueMessage.QueueName} - Successfully sent message:{Environment.NewLine}{hesQueueMessage.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}");

                while (true)
                {
                    try
                    {
                        UpdateAndLogSuccessfulSentCommand(queueCommand);
                        break;
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);

                        if (ConnectionState != TrnConnectionState.Open)
                        {
                            Logger.WriteDebug($"{DBConnectionTroubleLogTag} - Wait for connection");

                            await ConnectAndWaitAsync(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                        }
                        else
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, "Error sending command to EnelTB WS");
                throw;
            }
        }

        private bool IsWsEnabled(string wsName, string setting)
        {
            bool enabled = false;

            if (setting.IsNullOrWhiteSpace())
                return false;

            if (wsName.IsNullOrEmpty())
                return false;

            List<string> settingItems = setting.Split(new string[] { ";", TrnSeparators.ValuesSeparator }, StringSplitOptions.None).Where(x => !x.IsNullOrWhiteSpace()).ToList();

            settingItems.ForEach(s =>
            {
                var settingWs = s.SafeSplit(TrnSeparators.PropertiesSeparator).FirstOrDefault();

                enabled |= wsName.ToLower() == settingWs?.ToLower();
            });

            return enabled;
        }

        private void UpdateAndLogFailedCommand(QueueCommandV1 queueCommand, string errorMessage)
        {
            var msgForProcLog = errorMessage;
            if (msgForProcLog != null && msgForProcLog.Length > 255)
                msgForProcLog = msgForProcLog.Substring(0, 252) + "...";

            var failureInfo = new CommandFailureInfoV1() { Code = MdmCommandErrorCode.CommunicationError, Message = errorMessage };
            queueCommand.EnqueuingResponse.FailureInfo = failureInfo;

            LogUnsuccessfulCommandToSendIfNeeded(queueCommand, msgForProcLog);

            var failedCommands = new List<QueueCommandV1>() { queueCommand };
            SafeBulkUpdateForUndeliverableCommandsIfAllowed(failedCommands);
        }

        private void SafeBulkUpdateForUndeliverableCommandsIfAllowed(List<QueueCommandV1> failedCommands)
        {
            try
            {
                if (failedCommands.IsNullOrEmpty())
                    return;

                BulkUpdateForUndeliverableCommandsIfAllowed(failedCommands);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"Cannot update undeliverable {failedCommands?.Count} commands for WS");
            }
        }

        private void UpdateSentMetricsIfNecessary(string queueName, string companyId)
        {
            if (queueName.IsNullOrEmpty())
                return;

            var companyInternalId = string.Empty;
            var companyMode = string.Empty;
            try
            {
                companyInternalId = TrnModelKey.FromId<SINFOKEY>(companyId, this.Encryptor).IDN;
                companyMode = GetCompanyModeOrEmpty(companyInternalId);
            }
            catch (Exception ex)
            {
                Logger.WriteDebug($"Error while getting company internal ID from {companyId}");
            }

            switch (queueName)
            {
                case JMSEnelTwoBeatContants.EnterCmoRequestQueueName:
                    Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add
                    (
                        JMSEnelTwoBeatContants.EnterCmoRequestQueueName,
                        1,
                        DateTimeOffset.Now,
                        Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                    break;
                default:
                    break;
            }
        }

        private bool IsGroupedMessage(QueueCommandV1 queueCommand)
        {
            return queueCommand.LinkedCommands != null && queueCommand.LinkedCommands.Count > 0;
        }

        private void UpdateAndLogSuccessfulSentCommand(QueueCommandV1 queueCommand)
        {
            if (IsGroupedMessage(queueCommand))
            {
                var sentCommands = queueCommand.LinkedCommands.Select(hesCommand =>
                     new InternalSentCommandInfoV1()
                     {
                         Id = hesCommand.Id,
                         Status = hesCommand.Status,
                         Ticket = hesCommand.HesTicket,
                         TicketGroup = hesCommand.HesTicketForGroup,
                         RequestDate = hesCommand.RequestSentDate,
                         ResponseDate = hesCommand.RequestAnswerDate,
                         OutcomeDate = hesCommand.OutcomeDate,
                         RequestContent = hesCommand.RequestContent,
                         ResponseContent = hesCommand.RequestAnswerContent,
                         OutcomeContent = hesCommand.OutcomeContent,
                         FailureInfo = new CommandFailureInfoV1()
                     }
                ).ToList();

                WorkOrderService.BulkUpdateForSuccessfulSentCommandsIfAllowed(MdmCommandSource.WorkForceOrder, sentCommands);
            }
            else
            {
                var sentCommand = new InternalSentCommandInfoV1()
                {
                    Id = queueCommand.Command.Id,
                    Status = queueCommand.EnqueuingResponse.Status == MdmCommandRequestedStatus.Completed ? MdmCommandStatus.Received : MdmCommandStatus.Failed,
                    Ticket = queueCommand.Command.HesTicket,
                    TicketGroup = queueCommand.Command.HesTicketForGroup,
                    RequestDate = queueCommand.EnqueuingResponse.RequestSentDate,
                    ResponseDate = queueCommand.EnqueuingResponse.RequestAnswerDate,
                    OutcomeDate = queueCommand.EnqueuingResponse.OutcomeDate,
                    RequestContent = queueCommand.EnqueuingResponse.RequestContent,
                    ResponseContent = queueCommand.EnqueuingResponse.RequestAnswerContent,
                    OutcomeContent = queueCommand.EnqueuingResponse.OutcomeContent,
                    FailureInfo = new CommandFailureInfoV1()
                };

                var sentCommands = new List<InternalSentCommandInfoV1>() { sentCommand };
                WorkOrderService.BulkUpdateForSuccessfulSentCommandsIfAllowed(MdmCommandSource.WorkOrder, sentCommands);

                if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                {
                    var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, queueCommand.Command.Code, queueCommand.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);
                    SafeCreateLog(log);
                }
            }
        }

        protected virtual void LogUnsuccessfulCommandToSendIfNeeded(QueueCommandV1 queueCommand, string errorMessage)
        {
            if (!IsGroupedMessage(queueCommand))
            {
                var failureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.CommunicationError,
                    Message = $"Error sending to WS: {errorMessage}",
                };

                if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                {
                    var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, queueCommand.Command?.Code, queueCommand.Command?.WorkOrder?.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, false, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                    SafeCreateLog(log);
                }
            }
        }

        public void StopAll()
        {
            try
            {
                Logger.WriteInfo($"{LogTag} Stop Requested");

                _cancellationTokenSource.Cancel();

                try
                {
                    _thSender?.Join(WaitForStoppingMsecs);
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
                throw;
            }
        }

        public IWorkOrderV1Service WorkOrderService => _svcWorkOrder.Value;

        public InternalWorkOrderLogV1 SafeCreateLog(InternalWorkOrderLogV1 logItem)
        {
            return WorkOrderService.SafeCreateLog(logItem);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                try
                {
                    _cancellationTokenSource?.Dispose();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}