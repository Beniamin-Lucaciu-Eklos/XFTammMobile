using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Diagnostics;
using Terranova.EIP.Model.Unit;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics.Health;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;
using Terranova.EIP.Plugin.MDM.DAL.JMS;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.QuarterHourLoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Queueing;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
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
using Terranova.WebApi.Query.V1;
using WebLogic.Messaging;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica
{
    public class AtlanticaQueuesV1UnitOfWork : MdmV1UnitOfWork, IAtlanticaQueuesV1UnitOfWork
    {
#if DEBUG 
        private const int ReceiveTimeoutMsecs = int.MaxValue - 1;
        private static readonly TimeSpan QueueCycleTimeInterval = TimeSpan.MaxValue;
        private static readonly TimeSpan PauseBetweenConsecutiveSendQueueLoadingFromDb = TimeSpan.FromMilliseconds(10000);
        private static readonly TimeSpan PauseBetweenSocketAndFileStorageInterval = TimeSpan.FromMilliseconds(100);
        private static readonly TimeSpan PauseAfterConnectionFailInterval = TimeSpan.FromMilliseconds(10000);
        private const int WaitForStoppingMsecs = 8000;
        private const int MaxItemsPerIterationForLoadingFromDb = 1000;
#else
        private const int ReceiveTimeoutMsecs = 100;
        private static readonly TimeSpan QueueCycleTimeInterval = TimeSpan.FromMilliseconds(100);
        private static readonly TimeSpan PauseBetweenConsecutiveSendQueueLoadingFromDb = TimeSpan.FromMilliseconds(60000);
        private static readonly TimeSpan PauseBetweenSocketAndFileStorageInterval = TimeSpan.FromMilliseconds(100);
        private static readonly TimeSpan PauseAfterConnectionFailInterval = TimeSpan.FromMilliseconds(60000);
        private const int WaitForStoppingMsecs = 8000;
        private const int MaxItemsPerIterationForLoadingFromDb = 1000;
#endif
        public const int MinIntervalForUpdateTaskExecutionInfoMs = 15000;
        public const int HealthMaxSec = 300;

        private const string LogTag = "AtlanticaQueuesV1UnitOfWork";
        private const string SendingStatisticsLogTag = "Atlantica Sending Statistics";
        private const string ReceivingStatisticsLogTag = "Atlantica Receiving Statistics";
        private const string TwoBeatServerTroubleLogTag = "Atlantica Server Connection trouble";
        private const string DBConnectionTroubleLogTag = "Atlantica DB Connection trouble";
        private const string FileStorageLogTag = "Atlantica FileStorage";

        private Lazy<WorkOrderV1Service> _svcWorkOrder;
        private Lazy<AtlanticaV1Service> _svcHes;

        private ConcurrentQueue<QueueCommandV1> _sendQueue;

        private Thread _thSender;
        private Thread _thReceiver;

        private DateTime? _lastSenderTaskExecutionUpdate;
        private DateTime? _lastReceiverTaskExecutionUpdate;

        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();

        private readonly ConcurrentDictionary<string, string> _companyModes = new ConcurrentDictionary<string, string>();

        //DISPOSING AVOID DI due to a costructor with two parameters
        public AtlanticaQueuesV1UnitOfWork(IMdmContext context, ConcurrentQueue<QueueCommandV1> sendQueue)
            : base(context)
        {
            Initialize(sendQueue);
        }

        public AtlanticaQueuesV1UnitOfWork(IMdmUnitOfWork parent, ConcurrentQueue<QueueCommandV1> sendQueue)
            : base(parent)
        {
            Initialize(sendQueue);
        }

        private void Initialize(ConcurrentQueue<QueueCommandV1> sendQueue)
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

            _svcHes = new Lazy<AtlanticaV1Service>(() =>
            {
                StandardHesIntegrationV1XmlRepository repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = this };
                WorkOrderV1DbRepository repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = this };
                CompanyV1DbRepository repoCompanies = new CompanyV1DbRepository() { UnitOfWork = this };
                CompanySettingV1DbRepository repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = this };
                ReadingRawDataV1DBRepository repoReadingsRawData = new ReadingRawDataV1DBRepository() { UnitOfWork = this };
                QuarterHourLoadProfileRawDataV1DbRepository repoQuarterHourLoadProfilesRawData = new QuarterHourLoadProfileRawDataV1DbRepository() { UnitOfWork = this };
                CommandV1DbRepository repoCommands = new CommandV1DbRepository() { UnitOfWork = this };
                CommandRawDataV1DbRepository repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = this };
                DeviceRawDataV1DbRepository repoDeviceRawData = new DeviceRawDataV1DbRepository() { UnitOfWork = this };
                HesPluginV1DbRepository repoHesPlugin = new HesPluginV1DbRepository() { UnitOfWork = this };

                var service = new AtlanticaV1Service(repoStandardHesIntegrationXml, repoWorkOrders, repoCompanies, repoCompanySettings, repoReadingsRawData, repoQuarterHourLoadProfilesRawData, repoCommands, repoBufferedCommands, repoDeviceRawData, repoHesPlugin)
                { UnitOfWork = this };

                return service;
            });

            _sendQueue = sendQueue;
        }

        public void StartListening(bool isPrimaryServer, List<StandardHesIntegrationQueueInfo> queueItems)
        {
            try
            {
                string paramMessage = isPrimaryServer ? "primary" : "secondary";
                Logger.WriteInfo($"{LogTag} StartListening  on {paramMessage} server");

                TryLoadCompanyModes();

                List<JmsListenerInfo> listenerInfoes = AtlanticaService.LoadListenerInfos(isPrimaryServer, queueItems);

                if (listenerInfoes == null || listenerInfoes.Count == 0)
                {
                    Logger.WriteInfo($"{LogTag} No listeners to manage");
                    return;
                }

                _thReceiver = CreateReceiverThread(listenerInfoes);
                _thReceiver.Start();
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Unable to start Std listeners: {ex.Message}");
                throw;
            }
        }

        public void StartSending(bool isPrimaryServer, bool loadRequestsFromDb = false)
        {
            try
            {
                string paramMessage = isPrimaryServer ? "primary" : "secondary";
                paramMessage += " with load commands from db strategy: " + (loadRequestsFromDb ? "ON" : "OFF");
                Logger.WriteInfo($"{LogTag} StartSending on {paramMessage} server");

                TryLoadCompanyModes();

                List<JmsListenerInfo> senderInfoes = AtlanticaService.LoadSenderInfos(isPrimaryServer);

                if (senderInfoes == null || senderInfoes.Count == 0)
                {
                    Logger.WriteInfo($"{LogTag} No sending queues to manage");
                    return;
                }

                _thSender = CreateSenderThread(senderInfoes, loadRequestsFromDb);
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
                    bool isFailed = queueCommand.EnqueuingResponse?.Status == MdmCommandRequestedStatus.Failed;

                    if (!isFailed)
                    {
                        var queueMessage = queueCommand.EnqueuingResponse?.HesQueueMessage;

                        if (queueMessage == null)
                            continue;

                        if (queueMessage.CompanyInternalId.IsNullOrWhiteSpace()
                            || queueMessage.QueueName.IsNullOrWhiteSpace()
                            || queueMessage.Value.IsNullOrWhiteSpace())
                            continue;

                        bool isEnqueued = EnqueueIfNotExist(queueCommand);

                        if (isEnqueued)
                        {
                            enqueued.Add(queueCommand);

                            Logger.WriteDebug($"{LogTag}: enqueue new command ({_sendQueue.Count} enqueued items until now)", AtlanticaLogTags.EnqueueCommand);
                        }
                        else
                        {
                            Logger.WriteDebug($"{LogTag}: {queueCommand.Command?.CleanId} already enqueued", AtlanticaLogTags.EnqueueCommand);
                        }
                    }
                    else
                    {
                        failed.Add(queueCommand);
                        Logger.WriteDebug($"{LogTag}: not enqueue command {queueCommand.Command?.CleanId} for failure reason: {queueCommand?.EnqueuingResponse?.FailureInfo.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)} ", AtlanticaLogTags.EnqueueCommand);
                    }
                }
            }

            return new Tuple<List<QueueCommandV1>, List<QueueCommandV1>>(enqueued, failed);
        }

        private bool EnqueueIfNotExist(QueueCommandV1 queueCommand)
        {
            bool isEqueued = false;

            if (!_sendQueue.Any(x => x.Command?.Id == queueCommand.Command?.Id))
            {
                _sendQueue.Enqueue(queueCommand);
                isEqueued = true;
            }

            return isEqueued;
        }

        public int PopulateSendQueueFromDb(int maxItemsPerIteration)
        {
            int enqueuedCount = 0;

            var failedCommands = new List<QueueCommandV1>();

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildCustomerManagementOrderRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue CMO commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildUnplannedOrderResponsesForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue work order responses", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildGroupedReadingOrderRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                if (!hesCommands.IsNullOrEmpty())
                    foreach (var group in hesCommands)
                        enqueuedCount += group.LinkedCommands?.Count ?? 0;

                foreach (var group in enqueueInfo.Item2)
                {
                    if (!group.LinkedCommands.IsNullOrEmpty())
                    {
                        foreach (var cmd in group.LinkedCommands)
                        {
                            failedCommands.Add(new QueueCommandV1()
                            {
                                Command = cmd,
                                EnqueuingResponse = group.EnqueuingResponse,
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue grouped reading order commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildLowVoltageNetworkInventoryRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue LVN commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildMasterfileMeterRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue masterfile meter commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildMasterfileOperationalUnitRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue masterfile operational unit commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildMasterfileOperatorRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue masterfile operator commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildMasterfileSupplyPointMeterInventoryRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue supply point meter inventory commands", AtlanticaLogTags.EnqueueCommand);

                if (ConnectionState != TrnConnectionState.Open)
                    throw;
            }

            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

            try
            {
                var hesCommands = Telemanagement.MarkAndBuildMasterfileSupplyPointRequestsForStandardHesIntegration(MdmHesPluginKind.Atlantica, maxItemsPerIteration);
                var enqueueInfo = EnqueueIfNeeded(hesCommands);

                enqueuedCount += hesCommands?.Count ?? 0;
                failedCommands.AddRange(enqueueInfo.Item2);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while marking and enqueue masterfile supply point commands", AtlanticaLogTags.EnqueueCommand);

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
                    var failedRequests = failedCommands.Where(x => x.Command.IsRequest).ToList();
                    var failedResponses = failedCommands.Where(x => x.Command.IsResponse).ToList();

                    if (!failedRequests.IsNullOrEmpty())
                    {
                        var commandInfo = failedRequests.Select(x => new InternalUndeliverableCommandInfoV1()
                        {
                            Id = x.Command.Id,
                            FailureInfo = x.EnqueuingResponse?.FailureInfo,
                            RequestContent = x.EnqueuingResponse?.RequestContent,
                            RequestDate = DateTime.Now,
                        }).ToList();

                        int updatedCount = Telemanagement.BulkUpdateForUndeliverableCommandsIfAllowed(commandInfo, true);

                        Logger.WriteDebug($"{LogTag}: update {updatedCount} REQUEST commands in failed status during enqueue from db operation", AtlanticaLogTags.EnqueueCommand);
                    }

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

                            bool res = Telemanagement.UpdateForUndeliverableHesUnplannedWorkOrderResponse(commandInfo);
                            int updatedCount = res ? 1 : 0;

                            Logger.WriteDebug($"{LogTag}: update {updatedCount} RESPONSE command in failed status during enqueue from db operation", AtlanticaLogTags.EnqueueCommand);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, $"{LogTag} Error while update failed build commands", AtlanticaLogTags.EnqueueCommand);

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

                    Logger.WriteDebug($"{LogTag}: founded {count} new commands from DB. Skip next iteration: {skipLoadingFromDb}", AtlanticaLogTags.EnqueueCommand);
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

        public string GetCompanyModeOrEmpty(string companyInternalId)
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
                Logger.WriteInfo("Loading company modes for Atlantica Hes");

                Framework.LoadCompanyModes(_companyModes);

                foreach (var kvp in _companyModes)
                {
                    Logger.WriteInfo($"Company mode loaded for {kvp.Key}: {kvp.Value}");
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, "Error loading company modes for Atlantica Hes");
            }
        }

        private Thread CreateSenderThread(List<JmsListenerInfo> listenerInfoes, bool loadRequestsFromDb)
        {
            Thread thSender = this.CreateLocalizedBackgroundThread(async () =>
            {
                JmsConnectionManagerAx manager = null;
                long sentMessagesCount = 0;

                try
                {
                    while (true)
                    {
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                        try
                        {
                            manager = BuildConnectionManager(listenerInfoes, _cancellationTokenSource.Token);
                            break;
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError($"{LogTag} Error while building connections for {listenerInfoes.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{Logger.GetExceptionDetailsMessage(ex)}");
                            await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    }

                    int lastLoadFromDbCount = 0;
                    bool skipNextLoadingFromDb = false;

                    while (true)
                    {
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                        while (_sendQueue.IsEmpty)
                        {
                            _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                            TryUpdateLastJMSSenderTaskExecutionIfNecessary();

                            if (loadRequestsFromDb)
                            {
                                var strategyOutcome = await ApplyPopulateQueueFromDbStrategyAsync(PopulateSendQueueFromDb, lastLoadFromDbCount, skipNextLoadingFromDb, _cancellationTokenSource.Token).ConfigureAwait(false);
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

                        bool reAddToQueue = false;
                        QueueCommandV1 queueCommand;

                        if (_sendQueue.TryPeek(out queueCommand))
                        {
                            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                            try
                            {
                                TryUpdateLastJMSSenderTaskExecutionIfNecessary();

                                var hesQueueMessage = queueCommand.EnqueuingResponse.HesQueueMessage;

                                if (queueCommand.EnqueuingResponse.Status != MdmCommandRequestedStatus.Failed)
                                {
                                    var connectionKey = manager.GetConnectionKeyOrDefault(hesQueueMessage.CompanyInternalId);

                                    manager.Send(connectionKey, hesQueueMessage.QueueName, hesQueueMessage.Value);

                                    ++sentMessagesCount;

                                    UpdateSentMetricsIfNecessary(hesQueueMessage.QueueName, hesQueueMessage.CompanyInternalId);

                                    string address = manager.GetProviderUrl(connectionKey, hesQueueMessage.QueueName);

                                    queueCommand.EnqueuingResponse.RequestContent.Address = $"{address}{TrnSeparators.ValuesSeparator}{hesQueueMessage.QueueName}";

                                    Logger.WriteDebug($"{SendingStatisticsLogTag} Message Number:{sentMessagesCount} server:{address} queue:{hesQueueMessage.QueueName} - Successfully sent message:{Environment.NewLine}{hesQueueMessage.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}");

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
                                else
                                    Logger.WriteDebug($"Skip message because failed:{Environment.NewLine}{hesQueueMessage.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}");
                            }
                            catch (TrnCommunicationException ex)
                            {
                                reAddToQueue = true;

                                LogUnsuccessfulCommandToSendIfNeeded(queueCommand);

                                Logger.WriteError($"Error while sending message:{Environment.NewLine}{queueCommand.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{TrnLogger.GetExceptionDetailsMessage(ex)}");
                                await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                                try
                                {
                                    manager = await DestroyAndRebuildConnectionManagerAsync(manager, listenerInfoes, _cancellationTokenSource.Token)
                                                .ConfigureAwait(false);
                                }
                                catch (Exception exRebuild)
                                {
                                    Logger.WriteError($"Error while rebuild connections for {listenerInfoes.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{TrnLogger.GetExceptionDetailsMessage(exRebuild)}");
                                    await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token)
                                            .ConfigureAwait(false);
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteError($"Error while sending message:{Environment.NewLine}{queueCommand.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{TrnLogger.GetExceptionDetailsMessage(ex)}");
                                await Task.Delay(QueueCycleTimeInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                            }

                            _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                            _sendQueue.TryDequeue(out _);

                            if (reAddToQueue)
                            {
                                EnqueueIfNotExist(queueCommand);
                            }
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
                finally
                {
                    try
                    {
                        if (manager != null)
                            await manager.CloseAllAsync(_cancellationTokenSource.Token)
                                .ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                }
            },
            name: "JmsSender");

            return thSender;
        }

        private void TryUpdateLastJMSSenderTaskExecutionIfNecessary()
        {
            try
            {
                var now = DateTime.Now;

                if (_lastSenderTaskExecutionUpdate == null ||
                    (now.Subtract(_lastSenderTaskExecutionUpdate.Value).TotalMilliseconds >= MinIntervalForUpdateTaskExecutionInfoMs))
                {
                    Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.SendToJMSAtlanticaTaskName, now);
                    _lastSenderTaskExecutionUpdate = now;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        private void UpdateSentMetricsIfNecessary(string queueName, string companyInternalId)
        {
            if (queueName.IsNullOrEmpty())
                return;

            var companyMode = GetCompanyModeOrEmpty(companyInternalId);

            switch (queueName)
            {
                case StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName:
                    Metrics.WorkOrders.EnelMeterCmoSentRequestMessages.Add
                    (
                        StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName,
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

        private Thread CreateReceiverThread(List<JmsListenerInfo> listenerInfoes)
        {
            Thread thReceiver = this.CreateLocalizedBackgroundThread(async () =>
            {
                JmsConnectionManagerAx manager = null;
                QueuesFileStorageV1Repository repoFileStorage = new QueuesFileStorageV1Repository() { UnitOfWork = this };
                long receivedMessagesCount = 0;

                try
                {
                    while (true)
                    {
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                        try
                        {
                            manager = BuildConnectionManager(listenerInfoes, _cancellationTokenSource.Token);
                            break;
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError($"{TwoBeatServerTroubleLogTag} Error while building connections for {listenerInfoes.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{TrnLogger.GetExceptionDetailsMessage(ex)}");
                            await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                        }
                    }

                    while (true)
                    {
                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                        foreach (JmsListenerInfo listener in listenerInfoes)
                        {
                            try
                            {
                                _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                                IMessage msg = null;
                                try
                                {
                                    msg = manager.Receive(listener.ConnectionKey, listener.QueueName, ReceiveTimeoutMsecs);

                                    TryUpdateLastJMSReceiverTaskExecutionIfNecessary();
                                }
                                catch (Exception ex)
                                {
                                    Logger.WriteError($"Error while receiving from:{listener.QueueName}{Environment.NewLine}{TrnLogger.GetExceptionDetailsMessage(ex)}");

                                    await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                                    try
                                    {
                                        manager = await DestroyAndRebuildConnectionManagerAsync(manager, listenerInfoes, _cancellationTokenSource.Token)
                                                    .ConfigureAwait(false);
                                    }
                                    catch (Exception exRebuild)
                                    {
                                        Logger.WriteError($"Error while rebuild connections for {listenerInfoes.TrySerializeAsJson(TrnJsonSettings.ForLog, Logger)}{Environment.NewLine}{TrnLogger.GetExceptionDetailsMessage(exRebuild)}");
                                        await Task.Delay(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
                                    }
                                    break;
                                }

                                if (msg == null)
                                {
                                    continue;
                                }

                                ++receivedMessagesCount;

                                var companyInternalId = listener.ConnectionKey;
                                UpdateAcquiredMetricsIfNecessary(listener.QueueName, companyInternalId);

                                string server = manager.GetProviderUrl(listener.ConnectionKey, listener.QueueName);

                                Logger.WriteDebug($"{ReceivingStatisticsLogTag} Message Number:{receivedMessagesCount} server:{server} queue:{listener.QueueName}");

                                var message = new QueueTextMessageV1()
                                {
                                    QueueName = listener.QueueName,
                                    Value = (msg as ITextMessage)?.Text,
                                    Timestamp = DateTime.Now,
                                    Address = $"{server}{TrnSeparators.ValuesSeparator}{listener.QueueName}",
                                };

                                try
                                {
                                    var consumeResult = listener.ConsumeTextMessage(message);
                                    if (consumeResult != QueueMessageConsumeResult.Consumed)
                                        throw new("Unable to consume message");

                                    break;
                                }
                                catch (Exception ex)
                                {
                                    _ = ex;

                                    try
                                    {
                                        Logger.WriteDebug($"{FileStorageLogTag} - Save file from {message.QueueName}");

                                        string queuePath = repoFileStorage.GetNormalizedQueuePath(Context.Settings.StorageInfo.PersistentPath.FullPath, message.QueueName);
                                        repoFileStorage.CreateMessageFile(queuePath, message.Value);
                                    }
                                    catch (Exception exFile)
                                    {
                                        Logger.WriteError(exFile);
                                    }

                                    if (ConnectionState != TrnConnectionState.Open)
                                    {
                                        Logger.WriteDebug($"{DBConnectionTroubleLogTag} - Wait for connection");

                                        await ConnectAndWaitAsync(PauseAfterConnectionFailInterval, _cancellationTokenSource.Token)
                                            .ConfigureAwait(false);
                                        _cancellationTokenSource.Token.ThrowIfCancellationRequested();
                                    }
                                    else
                                        break;
                                }
                            }
                            catch (OperationCanceledException)
                            {
                                break;
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteError(ex);
                                continue;
                            }
                        }

                        await Task.Delay(PauseBetweenSocketAndFileStorageInterval, _cancellationTokenSource.Token).ConfigureAwait(false);

                        foreach (JmsListenerInfo listener in listenerInfoes)
                        {
                            try
                            {
                                _cancellationTokenSource.Token.ThrowIfCancellationRequested();

                                string queuePath = repoFileStorage.GetNormalizedQueuePath(Context.Settings.StorageInfo.PersistentPath.FullPath, listener.QueueName);

                                repoFileStorage.ConsumeMessageFiles(queuePath, listener.QueueName, listener.ConsumeTextMessage, _cancellationTokenSource.Token);
                            }
                            catch (OperationCanceledException)
                            {
                                break;
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteError(ex);
                                continue;
                            }
                        }

                        await Task.Delay(QueueCycleTimeInterval, _cancellationTokenSource.Token).ConfigureAwait(false);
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
                finally
                {
                    try
                    {
                        if (manager != null)
                            await manager.CloseAllAsync(_cancellationTokenSource.Token)
                                .ConfigureAwait(false);
                    }
                    catch (Exception ex)
                    {
                        Logger.WriteError(ex);
                    }
                }
            },
            name: "JmsListenerDefault");

            return thReceiver;
        }

        private void TryUpdateLastJMSReceiverTaskExecutionIfNecessary()
        {
            try
            {
                var now = DateTime.Now;

                if (_lastReceiverTaskExecutionUpdate == null ||
                    (now.Subtract(_lastReceiverTaskExecutionUpdate.Value).TotalMilliseconds >= MinIntervalForUpdateTaskExecutionInfoMs))
                {
                    Health.HealthInfo.UpdateLastExecutionIfExists(MdmHealthTaskExecutionKeys.ReceiveFromJMSAtlanticaTaskName, now);
                    _lastReceiverTaskExecutionUpdate = now;
                }
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        private void UpdateAcquiredMetricsIfNecessary(string queueName, string companyInternalId)
        {
            if (queueName.IsNullOrEmpty())
                return;

            var companyMode = GetCompanyModeOrEmpty(companyInternalId);

            switch (queueName)
            {
                case StandardHesIntegrationConstants.PublishLoadProfileQueueName:
                    Metrics.LoadProfiles.EnelMeterAcquiredMessages.Add
                    (
                        StandardHesIntegrationConstants.PublishLoadProfileQueueName,
                        1,
                        DateTimeOffset.Now,
                        Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                    break;
                case StandardHesIntegrationConstants.PublishReadingsQueueName:
                    Metrics.Readings.EnelMeterAcquiredMessages.Add
                        (
                            StandardHesIntegrationConstants.PublishReadingsQueueName,
                            1,
                            DateTimeOffset.Now,
                            Context.Settings.HostId,
                            companyInternalId,
                            companyMode
                        );
                    break;
                case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                    Metrics.WorkOrders.EnelMeterCmoAcquiredResponseMessages.Add
                    (
                        StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName,
                        1,
                        DateTimeOffset.Now,
                        Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                    break;
                case StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName:
                    Metrics.WorkOrders.EnelMeterCmoAcquiredPublishMessages.Add
                    (
                        StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName,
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

        public void UpdateAndLogSuccessfulSentCommand(QueueCommandV1 queueCommand)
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

                WorkOrderService.BulkUpdateForSuccessfulSentCommandsIfAllowed(sentCommands);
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
                        RawContent = queueCommand.EnqueuingResponse.RequestContent.TrySerializeAsJson(Context)
                    };

                    var sentCommands = new List<InternalSentWithoutResponseCommandInfoV1>() { sentCommand };
                    WorkOrderService.BulkUpdateForSuccessfulSentCommandsIfAllowed(sentCommands);

                    if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.RequestSent, queueCommand.Command.Code, queueCommand.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        SafeCreateLog(log);
                    }
                }
                else
                {
                    var sentContent = queueCommand.EnqueuingResponse.RequestContent;
                    var answerForSourceCommand = queueCommand.EnqueuingResponse.RequestAnswerContent;

                    if (answerForSourceCommand != null && sentContent != null)
                        answerForSourceCommand.Address = sentContent.Address;

                    WorkOrderService.UpdateForSuccessfulSentHesUnplannedWorkOrderResponse(queueCommand.Command.Id, queueCommand.Command.LinkedCommandId, sentContent, answerForSourceCommand, DateTime.Now);

                    if (queueCommand.Command.WorkOrder != null && !queueCommand.Command.WorkOrder.Id.IsNullOrWhiteSpace())
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.AnswerSent, queueCommand.Command.Code, queueCommand.Command.WorkOrder.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, true, null, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        SafeCreateLog(log);
                    }
                }
            }
        }

        private void LogUnsuccessfulCommandToSendIfNeeded(QueueCommandV1 queueCommand)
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
                        SafeCreateLog(log);
                    }
                    else
                    {
                        var log = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.AnswerSent, queueCommand.Command?.Code, queueCommand.Command?.WorkOrder?.Id, DateTime.Now, null, MdmWorkOrderSoftwareCode.Tamm, MdmWorkOrderSoftwareCode.HesGeneric, false, failureInfo, MdmConstants.DefaultOperatorDescriptionForScheduler);
                        SafeCreateLog(log);
                    }
                }
            }
        }

        private async Task<JmsConnectionManagerAx> DestroyAndRebuildConnectionManagerAsync(JmsConnectionManagerAx manager, List<JmsListenerInfo> listenerInfoes, CancellationToken cancellationToken)
        {
            Logger.WriteInfo($"{TwoBeatServerTroubleLogTag} {nameof(DestroyAndRebuildConnectionManagerAsync)}");

            try
            {
                if (manager != null)
                    await manager.CloseAllAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            manager = BuildConnectionManager(listenerInfoes, cancellationToken);
            return manager;
        }

        private JmsConnectionManagerAx BuildConnectionManager(List<JmsListenerInfo> listenerInfoes, CancellationToken cancellationToken)
        {
            Logger.WriteInfo($"{LogTag} BuildConnectionManager");

            JmsConnectionManagerAx manager = new JmsConnectionManagerAx(Logger, CommunicationsTraceBuffer, MdmCommunicationsTraceExternalSystem.AtlanticaHes);

            foreach (JmsListenerInfo listener in listenerInfoes)
            {
                cancellationToken.ThrowIfCancellationRequested();

                manager.AddConnection(listener.ConnectionKey, new JmsConnectionInfoAx(manager.CreateOrGetContext, listener.ProviderUrl, listener.ConnectionFactory));
            }

            return manager;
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
                try
                {
                    _thReceiver?.Join(WaitForStoppingMsecs);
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

        public IAtlanticaV1Service AtlanticaService => _svcHes.Value;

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

