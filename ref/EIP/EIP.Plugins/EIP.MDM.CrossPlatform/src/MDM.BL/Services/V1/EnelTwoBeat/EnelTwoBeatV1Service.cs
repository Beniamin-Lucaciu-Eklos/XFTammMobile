using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.EnelTwoBeat
{
    public class EnelTwoBeatV1Service : MdmV1Service<IEnelTwoBeatQueuesV1UnitOfWork>, IEnelTwoBeatV1Service
    {
        private const string DefaultOperatorDescriptionForBEAT = "BEAT";

        private readonly IEnelTwoBeatCommandV1Repository _repoEnelTwoBeatXml;
        private readonly IWorkOrderV1Repository _repoWorkOrders;
        private readonly ICompanyV1Repository _repoCompanies;
        private readonly ICompanySettingV1Repository _repoCompanySettings;
        private readonly IReadingRawDataV1Repository _repoReadingsRawData;
        private readonly IQuarterHourLoadProfileRawDataV1Repository _repoQuarterHourLoadProfilesRawData;
        private readonly ICommandV1Repository _repoCommands;
        private readonly ICommandRawDataV1Repository _repoBufferedCommands;
        private readonly IDeviceRawDataV1Repository _repoDeviceRawData;
        private readonly IHesPluginV1Repository _repoHesPlugin;
        private readonly MdmCommunicationsTraceExternalSystem _externalSystemForLoggingTrace;

        public EnelTwoBeatV1Service(IEnelTwoBeatCommandV1Repository EnelTwoBeatXmlRepository, IWorkOrderV1Repository workOrderRepository, ICompanyV1Repository companyRepository, ICompanySettingV1Repository companySettingRepository, IReadingRawDataV1Repository readingsRawDataRepository, IQuarterHourLoadProfileRawDataV1Repository quarterHourLoadProfilesRawDataRepository, ICommandV1Repository commandsRepository, ICommandRawDataV1Repository bufferedCommandsRepository, IDeviceRawDataV1Repository deviceRawDataRepository, IHesPluginV1Repository hesPluginRepository)
        {
            _repoEnelTwoBeatXml = EnelTwoBeatXmlRepository;
            _repoWorkOrders = workOrderRepository;
            _repoCompanies = companyRepository;
            _repoCompanySettings = companySettingRepository;
            _repoReadingsRawData = readingsRawDataRepository;
            _repoQuarterHourLoadProfilesRawData = quarterHourLoadProfilesRawDataRepository;
            _repoCommands = commandsRepository;
            _repoBufferedCommands = bufferedCommandsRepository;
            _repoDeviceRawData = deviceRawDataRepository;
            _repoHesPlugin = hesPluginRepository;
            _externalSystemForLoggingTrace = MdmCommunicationsTraceExternalSystem.EnelTwoBeatHes;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoEnelTwoBeatXml.UnitOfWork = UnitOfWork;
            _repoWorkOrders.UnitOfWork = UnitOfWork;
            _repoCompanies.UnitOfWork = UnitOfWork;
            _repoCompanySettings.UnitOfWork = UnitOfWork;
            _repoReadingsRawData.UnitOfWork = UnitOfWork;
            _repoQuarterHourLoadProfilesRawData.UnitOfWork = UnitOfWork;
            _repoCommands.UnitOfWork = UnitOfWork;
            _repoBufferedCommands.UnitOfWork = UnitOfWork;
            _repoDeviceRawData.UnitOfWork = UnitOfWork;
            _repoHesPlugin.UnitOfWork = UnitOfWork;
        }

        public List<JmsListenerInfo> LoadEnelTwoBeatListenerInfos(bool isPrimaryServer, List<JMSEnelTwoBeatQueueInfo> queueItems)
        {
            string serverKindForLog = GetServerKindForLog(isPrimaryServer);

            List<JmsListenerInfo> listenerInfos = new List<JmsListenerInfo>();

            List<CompanyV1> companyItems = _repoCompanies.Search(new CompanyV1Filters(), new TrnSearchSettingsV1() { MaxItems = 0 });

            UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: found {companyItems.Count} companies, search for EnelTwoBeat settings...");

            foreach (CompanyV1 company in companyItems)
            {
                var hesPlugins = _repoHesPlugin.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(company.Id), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.EnelTwoBeat) });

                if (!hesPlugins.IsNullOrEmpty())
                {
                    foreach (var hesPlugin in hesPlugins)
                    {
                        var pluginListenerInfos = new List<JmsListenerInfo>();

                        string providerUrl = GetServerAddress(hesPlugin, isPrimaryServer);
                        if (providerUrl.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), EnelTwoBeat {serverKindForLog} address setting NOT found. Skip...");
                            continue;
                        }

                        string connectionFactory = hesPlugin.ConnectionFactory;
                        if (connectionFactory.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), EnelTwoBeat connection factory setting NOT found. Skip...");
                            continue;
                        }

                        string queuesEnabled = GetServerEnabledQueues(hesPlugin, isPrimaryServer);
                        if (queuesEnabled.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), EnelTwoBeat {serverKindForLog} enabled queues setting NOT found. Skip...");
                            continue;
                        }

                        UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), found settings: \"Address\" = \"{providerUrl}\", \"Connection factory\" = \"{connectionFactory}\", \"Queues enabled\" = \"{queuesEnabled}\"");

                        foreach (JMSEnelTwoBeatQueueInfo queue in queueItems)
                        {
                            if (queue.QueueName.ToLower().Contains("inputqueue"))
                            {
                                // it's a sender queue...
                                continue;
                            }

                            if (!IsQueueEnabled(queue.QueueName, queuesEnabled))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), Queue \"{queue.QueueName}\" NOT enabled!");
                                continue;
                            }

                            if (queue.QueueName.ToLower().Contains("/enter") && queue.QueueName.ToLower().EndsWith("outputqueue"))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create listener for Response Queue \"{queue.QueueName}\"");

                                pluginListenerInfos.Add(new JmsListenerInfo()
                                {
                                    QueueName = queue.QueueName,
                                    ConsumeTextMessage = OnEnterResponseMessage
                                });
                            }
                            else if (queue.QueueName.ToLower().Contains("/acquire") || queue.QueueName.ToLower().Contains("/publish"))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create listener for Publish Queue \"{queue.QueueName}\"");

                                pluginListenerInfos.Add(new JmsListenerInfo()
                                {
                                    QueueName = queue.QueueName,
                                    ConsumeTextMessage = OnPublishEventMessage
                                });
                            }
                        }

                        pluginListenerInfos.ForEach(l =>
                        {
                            l.ConnectionKey = company.InternalId;
                            l.ProviderUrl = providerUrl;
                            l.ConnectionFactory = connectionFactory;
                        });

                        listenerInfos.AddRange(pluginListenerInfos);
                    }
                }
            }

            return listenerInfos;
        }

        private static string GetServerAddress(InternalHesPluginV1 hesPlugin, bool isPrimaryServer)
        {
            return isPrimaryServer ? hesPlugin?.PrimaryAddress : hesPlugin?.SecondaryAddress;
        }

        private static string GetServerEnabledQueues(InternalHesPluginV1 hesPlugin, bool isPrimaryServer)
        {
            return isPrimaryServer ? hesPlugin?.PrimaryAddressFeatures : hesPlugin?.SecondaryAddressFeatures;
        }

        private static string GetServerKindForLog(bool isPrimaryServer) => isPrimaryServer ? "primary" : "secondary";

        public List<JmsListenerInfo> LoadEnelTwoBeatSenderInfos(bool isPrimaryServer)
        {
            string serverKindForLog = GetServerKindForLog(isPrimaryServer);

            List<JmsListenerInfo> senderInfos = new List<JmsListenerInfo>();

            List<CompanyV1> companies = _repoCompanies.Search(new CompanyV1Filters(), new TrnSearchSettingsV1() { MaxItems = 0 }) ?? new List<CompanyV1>();

            UnitOfWork.Logger.WriteDebug($"LoadEnelTwoBeatSenderInfos: found {companies?.Count} companies, search for EnelTwoBeat settings settings...");

            foreach (CompanyV1 company in companies)
            {
                var hesPlugins = _repoHesPlugin.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(company.Id), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.EnelTwoBeat) });

                if (!hesPlugins.IsNullOrEmpty())
                {
                    foreach (var hesPlugin in hesPlugins)
                    {
                        string providerUrl = GetServerAddress(hesPlugin, isPrimaryServer);
                        if (providerUrl.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteDebug($"LoadEnelTwoBeatSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), EnelTwoBeat {serverKindForLog} address setting NOT found. Skip...");
                            continue;
                        }

                        string connectionFactory = hesPlugin.ConnectionFactory;
                        if (connectionFactory.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteDebug($"LoadEnelTwoBeatSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), EnelTwoBeat connection factory setting NOT found. Skip...");
                            continue;
                        }

                        string queuesEnabled = GetServerEnabledQueues(hesPlugin, isPrimaryServer);
                        if (queuesEnabled.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteDebug($"LoadEnelTwoBeatSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), EnelTwoBeat {serverKindForLog} enabled queues setting NOT found. Skip...");
                            continue;
                        }

                        UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), found settings: \"Address\" = \"{providerUrl}\", \"Connection factory\" = \"{connectionFactory}\", \"Queues enabled\" = \"{queuesEnabled}\"");

                        foreach (JMSEnelTwoBeatQueueInfo queue in JMSEnelTwoBeatContants.GetDefaultSenderQueueInfo())
                        {
                            if (!IsQueueEnabled(queue.QueueName, queuesEnabled))
                            {
                                UnitOfWork.Logger.WriteDebug($"LoadEnelTwoBeatSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), Queue \"{queue.QueueName}\" NOT enabled!");
                                continue;
                            }

                            UnitOfWork.Logger.WriteInfo($"LoadEnelTwoBeatSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create sender for Input Queue \"{queue.QueueName}\"");

                            senderInfos.Add(new JmsListenerInfo()
                            {
                                QueueName = queue.QueueName,
                                ConnectionKey = company.InternalId,
                                ProviderUrl = providerUrl,
                                ConnectionFactory = connectionFactory,
                            });
                        }
                    }
                }
            }

            return senderInfos;
        }

        /// <summary>
        /// Checks whether a Enel TwoBeat queue is enabled on CFGNEG
        /// </summary>
        /// <param name="queue">Queue name (full)</param>
        /// <param name="setting">CFGNEG setting, part of queue name, for example for queue name jms/foreign/EnterCmoInputQueue, setting values on CFGNEG is EnterCmoInput</param>
        /// <returns></returns>
        public static bool IsQueueEnabled(string queue, string setting)
        {
            bool enabled = false;

            if (setting.IsNullOrWhiteSpace())
                return false;

            List<string> settingItems = setting.Split(new string[] { ";", TrnSeparators.ValuesSeparator }, StringSplitOptions.None).Where(x => !x.IsNullOrWhiteSpace()).ToList();

            settingItems.ForEach(s =>
            {
                var settingQueue = s.SafeSplit(TrnSeparators.PropertiesSeparator).FirstOrDefault();

                enabled |= queue.ToLower().Contains(settingQueue.ToLower());
            });

            return enabled;
        }

        /// <summary>
        /// MessageEventHandler delegate for Enter Response (LoadProfile, Meter, Cmo, Rro)
        /// </summary>
        /// <param name="consumer"></param>
        /// <param name="args"></param>
        public QueueMessageConsumeResult OnEnterResponseMessage(IQueueTextMessageV1 message)
        {
            var errorMessage = string.Empty;
            var outcome = QueueMessageConsumeResult.Consumed; // as default value

            try
            {
                UnitOfWork.Logger.WriteDebug(message.Value);

                if (message.QueueName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QueueName);

                if (message.Value.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.XmlMessage);

                //add here code to distinguish by companyId, e.g.
                //EnterCmoRequestEDY or EnterCmoRequestBRE
                //EnterCmoRequestB5 or EnterCmoRequest0061

                switch (message.QueueName)
                {
                    case JMSEnelTwoBeatContants.EnterLpResponseQueueName: // TODO(Gabriele): currently assuming LoadProfile inside WorkOrders
                    case JMSEnelTwoBeatContants.EnterMeterResponseQueueName: // TODO(Gabriele): currently assuming EnterMeter inside WorkOrders
                    case JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName: // TODO(Gabriele): currently assuming Rro inside WorkOrders
                    case JMSEnelTwoBeatContants.EnterCmoResponseQueueName:
                    case JMSEnelTwoBeatContants.EnterLvnResponseQueueName:
                    case JMSEnelTwoBeatContants.EnterViroResponseQueueName:
                    case JMSEnelTwoBeatContants.EnterVvroResponseQueueName:
                        ParseEnterResponse(message);
                        break;

                    default:
                        throw new TrnNotSupportedException($"EnelTwoBeatV1Service: Parsing of Response messages from queue \"{message.QueueName}\" not supported");
                }

                outcome = QueueMessageConsumeResult.Consumed;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;

                UnitOfWork.Logger.WriteError(ex, $"Error on consuming Response ({message.Value})");

                outcome = RescheduledOrFailedQueueMessageResult();
            }
            finally
            {
                UnitOfWork.CommunicationsTraceBuffer.TraceResponseQueueReceivedMessage(message, outcome, errorMessage, _externalSystemForLoggingTrace);
            }

            return outcome;
        }

        /// <summary>
        /// MessageEventHandler delegate for Publish Event (LoadProfile, Commissioning, Cmo, Rro)
        /// </summary>
        /// <param name="consumer"></param>
        /// <param name="args"></param>
        public QueueMessageConsumeResult OnPublishEventMessage(IQueueTextMessageV1 message)
        {
            var errorMessage = string.Empty;
            var outcome = QueueMessageConsumeResult.Consumed; // as default value

            try
            {
                if (message.QueueName.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.QueueName);

                if (message.Value.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.XmlMessage);

                ParsePublishEvent(message);

                outcome = QueueMessageConsumeResult.Consumed;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;

                UnitOfWork.Logger.WriteError(ex, $"Error on consuming Publish event ({message.Value})");

                outcome = RescheduledOrFailedQueueMessageResult();
            }
            finally
            {
                //TODO [TRACES]
                UnitOfWork.CommunicationsTraceBuffer.TracePublishQueueReceivedMessage(message, outcome, errorMessage, _externalSystemForLoggingTrace);
            }

            return outcome;
        }

        private QueueMessageConsumeResult RescheduledOrFailedQueueMessageResult()
        {
            if (UnitOfWork.ConnectionState != TrnConnectionState.Open)
            {
                return QueueMessageConsumeResult.Rescheduled;
            }

            return QueueMessageConsumeResult.Rejected;
        }

        public List<InternalCommandV1> ParseEnterResponse(IQueueTextMessageV1 message)
        {
            List<InternalCommandV1> rejectedCommands = new List<InternalCommandV1>();

            List<InternalCommandV1> acceptedCommands = new List<InternalCommandV1>();

            List<InternalCommandV1> completedCommands = new List<InternalCommandV1>();

            List<InternalCommandV1> cancellationCommands = new List<InternalCommandV1>();

            List<InternalCommandV1> enterResponses = _repoEnelTwoBeatXml.ParseEnterResponse(message.QueueName, message.Value);

            if (enterResponses == null || enterResponses.Count == 0)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseEnterResponse: could not parse the Xml message:{Environment.NewLine}{message.Value}", null, null);

            foreach (InternalCommandV1 enterResponse in enterResponses)
            {
                if (enterResponse.HesTicket.HasValue)
                {
                    if (enterResponse.IsCancellationCommand)
                    {
                        if (enterResponse.OutcomeContent != null)
                            enterResponse.OutcomeContent.Address = message.Address;

                        cancellationCommands.Add(enterResponse);
                        continue;
                    }

                    switch (message.QueueName)
                    {
                        case JMSEnelTwoBeatContants.EnterLpResponseQueueName:
                        case JMSEnelTwoBeatContants.EnterMeterResponseQueueName:
                        case JMSEnelTwoBeatContants.EnterLvnResponseQueueName:
                            {
                                if (enterResponse.OutcomeContent != null)
                                    enterResponse.OutcomeContent.Address = message.Address;

                                if (enterResponse.Status == MdmCommandStatus.Completed || enterResponse.Status == MdmCommandStatus.Failed)
                                {
                                    completedCommands.Add(enterResponse);
                                }
                            }
                            break;

                        case JMSEnelTwoBeatContants.EnterCmoResponseQueueName:
                        case JMSEnelTwoBeatContants.EnterViroResponseQueueName:
                        case JMSEnelTwoBeatContants.EnterVvroResponseQueueName:
                            {
                                if (enterResponse.RequestAnswerContent != null)
                                    enterResponse.RequestAnswerContent.Address = message.Address;

                                if (enterResponse.Status == MdmCommandStatus.Failed)
                                {
                                    rejectedCommands.Add(enterResponse);
                                }
                                else
                                {
                                    acceptedCommands.Add(enterResponse);
                                }
                            }
                            break;

                        case JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName:
                            {
                                if (enterResponse.RequestAnswerContent != null)
                                    enterResponse.RequestAnswerContent.Address = message.Address;

                                if (enterResponse.Status == MdmCommandStatus.Failed)
                                {
                                    rejectedCommands.Add(enterResponse);
                                }
                            }
                            break;

                        default:
                            throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{message.QueueName}\" not supported");
                    }
                }
            }

            if (rejectedCommands.Count > 0)
            {
                var rejectedCommandsInfo = rejectedCommands.Select(x =>
                     new InternalRejectedCommandInfoV1()
                     {
                         Hestkt = x.HesTicket?.ToString(),
                         Date = x.RequestAnswerDate,
                         FailureInfo = x.FailureInfo,
                         ResponseRawContent = x.RequestAnswerContent.TrySerializeAsJson(UnitOfWork.Context)
                     }
                ).ToList();

                _repoCommands.BulkUpdateForRejectedCommandsIfAllowed(rejectedCommandsInfo);
            }

            if (completedCommands.Count > 0)
            {
                completedCommands.ForEach(x =>
                    _repoCommands.UpdateOutcomeReceivedInfoFromHes(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent)
                );
            }

            if (acceptedCommands.Count > 0)
            {
                acceptedCommands.ForEach(x =>
                {
                    _repoCommands.UpdateAnswerReceivedInfoFromHes(x.HesTicket.Value.ToString(), true, DateTime.Now, x.RequestAnswerContent.TrySerializeAsJson(UnitOfWork.Context), null, null, null);
                });
            }

            if (cancellationCommands.Count > 0)
            {
                cancellationCommands.ForEach(x =>
                {
                    if (x != null && x.OutcomeContent != null && x.HesTicket.HasValue)
                    {
                        _repoCommands.UpdateOutcomeReceivedInfoFromHesForAdditionalCommand(x.HesTicket.Value.ToString(), DateTime.Now, x.OutcomeContent);
                    }
                });
            }

            return enterResponses;
        }

        public void ParsePublishEvent(IQueueTextMessageV1 message)
        {
            try
            {
                switch (message.QueueName)
                {
                    case JMSEnelTwoBeatContants.PublishCmoQueueName:

                        ProcessPublishCmoForInternalCommands(message.Value, message.Address);

                        break;

                    case JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName:

                        ProcessPublishRroForBufferedInternalCommands(message.Value);

                        break;

                    case JMSEnelTwoBeatContants.PublishLpEventQueueName:

                        ParsePublishLoadProfile(message.Value, message.CompanyInternalId);

                        break;

                    case JMSEnelTwoBeatContants.PublishCommissioningEventQueueName:

                        ProcessPublishCommissioning(message.Value);

                        break;

                    case JMSEnelTwoBeatContants.PublishDCEventQueueName:

                        ParsePublishDailyClosure(message.Value, message.CompanyInternalId);

                        break;

                    case JMSEnelTwoBeatContants.PublishViroQueueName:

                        ProcessPublishViroForInternalCommands(message.Value, message.Address);

                        break;

                    case JMSEnelTwoBeatContants.PublishVvroQueueName:

                        ProcessPublishVvroForInternalCommands(message.Value, message.Address);

                        break;

                    default:
                        throw new TrnNotSupportedException($"Publish for queue {message.QueueName} not supported");
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void ProcessPublishRroForBufferedInternalCommands(string xmlMessage)
        {
            List<InternalCommandRawDataV1> bufferedCommands = _repoEnelTwoBeatXml.ParsePublishRroForInternalCommandsRawData(xmlMessage);

            if (bufferedCommands == null || bufferedCommands.Count == 0)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ProcessPublishRroForBufferedInternalCommands: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            CreateForInternalBufferedCommands(bufferedCommands);
        }

        private void ProcessPublishCommissioning(string xmlMessage)
        {
            ProcessPublishCommissioningForInternalCommand(xmlMessage);
            ProcessPublishCommissioningForDeviceData(xmlMessage);
        }

        private void ProcessPublishCommissioningForInternalCommand(string xmlMessage)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessPublishCommissioningForInternalCommand: {message}";
            };

            List<InternalCommandV1> commandItems = _repoEnelTwoBeatXml.ParsePublishCommissioningForInternalCommands(xmlMessage);

            if (commandItems == null || commandItems?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no InternalCommandV1 found): {xmlMessage}"));
                return;
            }

            foreach (InternalCommandV1 command in commandItems)
            {
                try
                {
                    if (!command.HesTicket.HasValue)
                        throw new TrnMissingParameterException(UnitOfWork.Context.Resources, nameof(command.HesTicket));

                    InternalCommandV1 iCommand = _repoCommands.Search(new InternalCommandV1Filters() { HesTicket = new TrnStringArrayFilter(command.HesTicket.Value.ToString()) }, new TrnSearchSettingsV1()).FirstOrDefault();

                    if (iCommand?.Id.IsNullOrWhiteSpace() ?? true)
                        throw new TrnResourceNotFoundException(UnitOfWork.Context.Resources, $"No InternalCommandV1 found for HesTicket {command.HesTicket}", nameof(command.HesTicket).ToKvp(command.HesTicket));

                    var logItem = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.CommissioningInfoReceived, null, iCommand.WorkOrder?.Id, command.ExecutionDate ?? DateTime.Now, null, MdmWorkOrderSoftwareCode.HesGeneric, MdmWorkOrderSoftwareCode.Tamm, command.Status == MdmCommandStatus.Completed, new WorkOrderFailureInfoV1() { Code = command.FailureInfo?.Code, Message = command.FailureInfo?.Message }, DefaultOperatorDescriptionForBEAT);

                    logItem = UnitOfWork.SafeCreateLog(logItem);

                    if (logItem == null || logItem.Id.IsNullOrWhiteSpace())
                        throw new TrnCriticalException($"InternalWorkOrderLogV1 not created");
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Unable to add Log for the InternalCommandV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                }
            }
        }

        private void ProcessPublishCommissioningForDeviceData(string xmlMessage)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ProcessPublishCommissioningForDeviceData: {message}";
            };

            DateTime dtNow = DateTime.Now;

            List<DeviceRawDataV1> deviceDataItems = _repoEnelTwoBeatXml.ParsePublishCommissioningForDeviceData(xmlMessage);

            if (deviceDataItems == null || deviceDataItems?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no DeviceRawDataV1 found): {xmlMessage}"));
                return;
            }

            foreach (var deviceData in deviceDataItems)
            {
                UnitOfWork.DeviceDiagnostic.CreateDeviceRawData(deviceData, MdmExternalSoftware.EnelTwoBeatHes, dtNow, MdmDataSourceKind.Read);
            }
        }

        private void ProcessPublishCmoForInternalCommands(string xmlMessage, string address)
        {
            List<InternalCommandV1> commands = _repoEnelTwoBeatXml.ParsePublishCmoForInternalCommands(xmlMessage);

            if (commands == null || commands.Count == 0)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParsePublishCmoForInternalCommands: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            UpdateCommandOutcomeReceivedInfo(commands, address);
        }

        private void UpdateCommandOutcomeReceivedInfo(List<InternalCommandV1> commands, string address)
        {
            foreach (InternalCommandV1 command in commands)
            {
                try
                {
                    if (command.HesTicket.HasValue)
                    {
                        if (command.OutcomeContent != null)
                            command.OutcomeContent.Address = address;

                        _repoCommands.UpdateOutcomeReceivedInfoFromHes(command.HesTicket.Value.ToString(), DateTime.Now, command.OutcomeContent);
                    }
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"UpdateForInternalCommands: Unable to update InternalCommandV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                    throw;
                }
            }
        }

        private void CreateForInternalBufferedCommands(List<InternalCommandRawDataV1> commands)
        {
            foreach (InternalCommandRawDataV1 command in commands)
            {
                try
                {
                    _repoBufferedCommands.Create(command);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"CreateForInternalBufferedCommands: Unable to create the BufferedInternalCommandV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
                    throw;
                }
            }
        }

        private void ParsePublishLoadProfile(string xmlMessage, string companyInternalId)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"{nameof(ParsePublishLoadProfile)}: {message}";
            };

            List<InternalQuarterHourLoadProfileRawDataV1> loadProfiles = _repoEnelTwoBeatXml.ParsePublishLoadProfile(xmlMessage);

            if (loadProfiles == null || loadProfiles?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no QuarterHourLoadProfileRawDataV1 found): {xmlMessage}"));
                return;
            }

            //TODO [METRICS] ParsePublishLoadProfile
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
                    var companyMode = UnitOfWork.GetCompanyModeOrEmpty(companyInternalId);

                    UnitOfWork.Metrics.LoadProfiles.EnelMeterInsertedItems.Add
                    (
                        JMSEnelTwoBeatContants.PublishLpEventQueueName,
                        insertedItemsCount,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for received message on queue {JMSEnelTwoBeatContants.PublishLpEventQueueName}");
                }
            }
        }

        private void ParsePublishDailyClosure(string xmlMessage, string companyInternalId)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ParsePublishDailyClosure: {message}";
            };

            List<InternalReadingRawDataV1> readings = _repoEnelTwoBeatXml.ParsePublishDailyClosureForReadings(xmlMessage);

            if (readings == null || readings?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no InternalReadingRawDataV1 found): {xmlMessage}"));
                return;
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
                    var companyMode = UnitOfWork.GetCompanyModeOrEmpty(companyInternalId);

                    UnitOfWork.Metrics.Readings.EnelMeterInsertedItems.Add
                    (
                        JMSEnelTwoBeatContants.PublishDCEventQueueName,
                        insertedItemsCount,
                        DateTimeOffset.Now,
                        UnitOfWork.Context.Settings.HostId,
                        companyInternalId,
                        companyMode
                    );
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, $"Cannot update metrics for received message on queue {JMSEnelTwoBeatContants.PublishDCEventQueueName}");
                }
            }
        }

        private void ProcessPublishViroForInternalCommands(string xmlMessage, string address)
        {
            List<InternalCommandV1> commands = _repoEnelTwoBeatXml.ParsePublishViroForInternalCommands(xmlMessage);

            if (commands == null || commands.Count == 0)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParsePublishViroForInternalCommands: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            UpdateCommandOutcomeReceivedInfo(commands, address);
        }

        private void ProcessPublishVvroForInternalCommands(string xmlMessage, string address)
        {
            List<InternalCommandV1> commands = _repoEnelTwoBeatXml.ParsePublishVvroForInternalCommands(xmlMessage);

            if (commands == null || commands.Count == 0)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParsePublishVvroForInternalCommands: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            UpdateCommandOutcomeReceivedInfo(commands, address);
        }
    }
}