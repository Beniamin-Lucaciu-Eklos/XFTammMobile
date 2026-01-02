using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Atlantica;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CompanySettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.JMS;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Atlantica
{
    public class AtlanticaV1Service : MdmV1Service<IAtlanticaQueuesV1UnitOfWork>, IAtlanticaV1Service
    {
        private const string DefaultOperatorDescriptionForAtlantica = "ATLANTICA";

        private readonly IStandardHesIntegrationCommandV1Repository _repoXml;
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

        public AtlanticaV1Service(IStandardHesIntegrationCommandV1Repository standardIntegrationXmlRepository, IWorkOrderV1Repository workOrderRepository, ICompanyV1Repository companyRepository, ICompanySettingV1Repository companySettingRepository, IReadingRawDataV1Repository readingsRawDataRepository, IQuarterHourLoadProfileRawDataV1Repository quarterHourLoadProfilesRawDataRepository, ICommandV1Repository commandsRepository, ICommandRawDataV1Repository bufferedCommandsRepository, IDeviceRawDataV1Repository deviceRawDataRepository, IHesPluginV1Repository hesPluginRepository)
        {
            _repoXml = standardIntegrationXmlRepository;
            _repoWorkOrders = workOrderRepository;
            _repoCompanies = companyRepository;
            _repoCompanySettings = companySettingRepository;
            _repoReadingsRawData = readingsRawDataRepository;
            _repoQuarterHourLoadProfilesRawData = quarterHourLoadProfilesRawDataRepository;
            _repoCommands = commandsRepository;
            _repoBufferedCommands = bufferedCommandsRepository;
            _repoDeviceRawData = deviceRawDataRepository;
            _repoHesPlugin = hesPluginRepository;
            _externalSystemForLoggingTrace = MdmCommunicationsTraceExternalSystem.AtlanticaHes;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoXml.UnitOfWork = UnitOfWork;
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

        public List<JmsListenerInfo> LoadListenerInfos(bool isPrimaryServer, List<StandardHesIntegrationQueueInfo> queueItems)
        {
            string serverKindForLog = GetServerKindForLog(isPrimaryServer);

            List<JmsListenerInfo> listenerInfos = new List<JmsListenerInfo>();

            List<CompanyV1> companyItems = _repoCompanies.Search(new CompanyV1Filters(), new TrnSearchSettingsV1() { MaxItems = 0 });

            UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: found {companyItems.Count} companies, search for StandardIntegration settings...");

            foreach (CompanyV1 company in companyItems)
            {
                var hesPlugins = _repoHesPlugin.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(company.Id), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Atlantica) });

                if (!hesPlugins.IsNullOrEmpty())
                {
                    foreach (var hesPlugin in hesPlugins)
                    {
                        var pluginListenerInfos = new List<JmsListenerInfo>();

                        string providerUrl = GetServerAddress(hesPlugin, isPrimaryServer);
                        if (providerUrl.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), StandardIntegration {serverKindForLog} address setting NOT found. Skip...");
                            continue;
                        }

                        string connectionFactory = hesPlugin.ConnectionFactory;
                        if (connectionFactory.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), StandardIntegration connection factory setting NOT found. Skip...");
                            continue;
                        }

                        string queuesEnabled = GetServerEnabledQueues(hesPlugin, isPrimaryServer);
                        if (queuesEnabled.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), StandardIntegration {serverKindForLog} enabled queues setting NOT found. Skip...");
                            continue;
                        }

                        UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), found settings: \"Address\" = \"{providerUrl}\", \"Connection factory\" = \"{connectionFactory}\", \"Queues enabled\" = \"{queuesEnabled}\"");

                        var knownListenerQueues = StandardHesIntegrationConstants.GetDefaultListenerQueuesInfo();

                        foreach (StandardHesIntegrationQueueInfo queue in queueItems)
                        {
                            if (knownListenerQueues.Count(x => x.QueueName == queue.QueueName) == 0)
                            {
                                // it's a sender queue...
                                continue;
                            }

                            if (!IsQueueEnabled(queue.QueueName, queuesEnabled))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), Queue \"{queue.QueueName}\" NOT enabled!");
                                continue;
                            }

                            if (queue.QueueName.ToLower().EndsWith("requests"))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create listener for Request Queue \"{queue.QueueName}\"");

                                pluginListenerInfos.Add(new JmsListenerInfo()
                                {
                                    QueueName = queue.QueueName,
                                    ConsumeTextMessage = OnRequestEventMessage
                                });
                            }
                            else if (queue.QueueName.ToLower().EndsWith("responses"))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create listener for Response Queue \"{queue.QueueName}\"");

                                pluginListenerInfos.Add(new JmsListenerInfo()
                                {
                                    QueueName = queue.QueueName,
                                    ConsumeTextMessage = OnResponseEventMessage
                                });
                            }
                            else if (queue.QueueName.ToLower().Contains("publishes"))
                            {
                                UnitOfWork.Logger.WriteInfo($"LoadListenerInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create listener for Publish Queue \"{queue.QueueName}\"");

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

        public List<JmsListenerInfo> LoadSenderInfos(bool isPrimaryServer)
        {
            string serverKindForLog = GetServerKindForLog(isPrimaryServer);

            List<JmsListenerInfo> senderInfos = new List<JmsListenerInfo>();

            List<CompanyV1> companies = _repoCompanies.Search(new CompanyV1Filters(), new TrnSearchSettingsV1() { MaxItems = 0 }) ?? new List<CompanyV1>();

            UnitOfWork.Logger.WriteDebug($"LoadSenderInfos: found {companies?.Count} companies, search for StandardIntegration settings...");

            foreach (CompanyV1 company in companies)
            {
                var hesPlugins = _repoHesPlugin.Search(new InternalHesPluginV1Filters { CompanyId = new TrnStringArrayFilter(company.Id), Kind = new TrnEnumArrayFilter<MdmHesPluginKind>(MdmHesPluginKind.Atlantica) });

                if (!hesPlugins.IsNullOrEmpty())
                {
                    foreach (var hesPlugin in hesPlugins)
                    {
                        string providerUrl = GetServerAddress(hesPlugin, isPrimaryServer);
                        if (providerUrl.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteDebug($"LoadSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), StandardIntegration {serverKindForLog} address setting NOT found. Skip...");
                            continue;
                        }

                        string connectionFactory = hesPlugin.ConnectionFactory;
                        if (connectionFactory.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteDebug($"LoadSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), StandardIntegration connection factory setting NOT found. Skip...");
                            continue;
                        }

                        string queuesEnabled = GetServerEnabledQueues(hesPlugin, isPrimaryServer);
                        if (queuesEnabled.IsNullOrWhiteSpace())
                        {
                            UnitOfWork.Logger.WriteDebug($"LoadSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), StandardIntegration {serverKindForLog} enabled queues setting NOT found. Skip...");
                            continue;
                        }

                        UnitOfWork.Logger.WriteInfo($"LoadSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), found settings: \"Address\" = \"{providerUrl}\", \"Connection factory\" = \"{connectionFactory}\", \"Queues enabled\" = \"{queuesEnabled}\"");

                        foreach (StandardHesIntegrationQueueInfo queue in StandardHesIntegrationConstants.GetDefaultSenderQueuesInfo())
                        {
                            if (!IsQueueEnabled(queue.QueueName, queuesEnabled))
                            {
                                UnitOfWork.Logger.WriteDebug($"LoadSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), Queue \"{queue.QueueName}\" NOT enabled!");
                                continue;
                            }

                            UnitOfWork.Logger.WriteInfo($"LoadSenderInfos: Company \"{company.Description}\" (InternalId: {company.InternalId}), create sender for Input Queue \"{queue.QueueName}\"");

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
        /// Checks whether a queue is enabled on CFGNEG
        /// </summary>
        /// <param name="queue">Queue name (full)</param>
        /// <param name="setting">CFGNEG setting, part of queue name, for example for queue name workorders/customermanagementorders/responses, setting values on CFGNEG is customermanagementorders</param>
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

        public QueueMessageConsumeResult OnRequestEventMessage(IQueueTextMessageV1 message)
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

                switch (message.QueueName)
                {
                    case StandardHesIntegrationConstants.UnplannedOrderRequestQueueName:
                        ParseRequest(message);
                        break;

                    default:
                        throw new TrnNotSupportedException($"OnRequestEventMessage: Parsing of Request messages from queue \"{message.QueueName}\" not supported");
                }

                outcome = QueueMessageConsumeResult.Consumed;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;

                UnitOfWork.Logger.WriteError(ex, $"Error on consuming Request ({message.Value})", AtlanticaLogTags.XmlMessageEvent);

                outcome = RescheduledOrFailedQueueMessageResult();
            }
            finally
            {
                UnitOfWork.CommunicationsTraceBuffer.TraceRequestQueueReceivedMessage(message, outcome, errorMessage, _externalSystemForLoggingTrace);
            }

            return outcome;
        }

        public QueueMessageConsumeResult OnResponseEventMessage(IQueueTextMessageV1 message)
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

                switch (message.QueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                    case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                    case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                    case StandardHesIntegrationConstants.MeterResponseQueueName:
                    case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                    case StandardHesIntegrationConstants.OperatorResponseQueueName:
                    case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                    case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                        ParseResponse(message);
                        break;

                    default:
                        throw new TrnNotSupportedException($"OnResponseEventMessage: Parsing of Response messages from queue \"{message.QueueName}\" not supported");
                }

                outcome = QueueMessageConsumeResult.Consumed;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;

                UnitOfWork.Logger.WriteError(ex, $"Error on consuming Response ({message.Value})", AtlanticaLogTags.XmlMessageEvent);

                outcome = RescheduledOrFailedQueueMessageResult();
            }
            finally
            {
                UnitOfWork.CommunicationsTraceBuffer.TraceResponseQueueReceivedMessage(message, outcome, errorMessage, _externalSystemForLoggingTrace);
            }

            return outcome;
        }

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

                ParsePublish(message);

                outcome = QueueMessageConsumeResult.Consumed;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;

                UnitOfWork.Logger.WriteError(ex, $"Error on consuming Publish event ({message.Value})", AtlanticaLogTags.XmlMessageEvent);

                outcome = RescheduledOrFailedQueueMessageResult();
            }
            finally
            {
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

        public QueueRequestInfoV1 ParseRequest(IQueueTextMessageV1 message)
        {
            QueueRequestInfoV1 request = _repoXml.ParseRequest(message.QueueName, message.Value);

            if (request == null || request.RequestId.IsNullOrWhiteSpace())
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseRequest from queue {message.QueueName}: could not retrieve the RequestId from the Xml message:{Environment.NewLine}{message.Value}", null, null);

            switch (message.QueueName)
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

                            UnitOfWork.Telemanagement.EnqueueHesUnplannedWorkOrderResponse(response.CompanyCode, true, MdmHesPluginKind.Atlantica, response);
                        }
                        else
                        {
                            var data = _repoXml.ParseUnplannedOrderRequest(message.Value);
                            data.HesPlugin = MdmHesPluginKind.Atlantica;
                            data.Service = MdmServiceKind.Electric;
                            data.RequestContent = new CommandRequestContentV1()
                            {
                                Address = message.Address,
                                Raw = message.Value,
                                Target = MdmCommandRequestTarget.Tamm
                            };
                            data.OutcomeContent = new CommandOutcomeContentV1()
                            {
                                Address = message.Address,
                                Raw = message.Value,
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

                                UnitOfWork.Telemanagement.EnqueueHesUnplannedWorkOrderResponse(response.CompanyCode, true, MdmHesPluginKind.Atlantica, response);
                            }
                        }
                    }
                    break;
            }

            return request;
        }

        public InternalCommandV1 ParseResponse(IQueueTextMessageV1 message)
        {
            InternalCommandV1 rejectedCommand = null;

            InternalCommandV1 acceptedCommand = null;

            InternalCommandV1 completedCommand = null;

            InternalCommandV1 response = _repoXml.ParseResponse(message.QueueName, message.Value);

            if (response == null)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseResponse: could not parse the Xml message:{Environment.NewLine}{message.Value}", null, null);

            if (!response.HesTicket.HasValue)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ParseResponse: could not parse the HesTicket from Xml message:{Environment.NewLine}{message.Value}", null, null);


            string hesTicket = response.HesTicket.Value.ToString();

            switch (message.QueueName)
            {
                case StandardHesIntegrationConstants.MeterResponseQueueName:
                case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                case StandardHesIntegrationConstants.OperatorResponseQueueName:
                case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                    {
                        if (response.OutcomeContent != null)
                            response.OutcomeContent.Address = message.Address;

                        if (response.Status == MdmCommandStatus.Completed || response.Status == MdmCommandStatus.Failed)
                        {
                            completedCommand = response;
                        }
                    }
                    break;

                case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                    {
                        if (response.RequestAnswerContent != null)
                            response.RequestAnswerContent.Address = message.Address;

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
                            response.RequestAnswerContent.Address = message.Address;

                        if (response.Status == MdmCommandStatus.Failed)
                        {
                            rejectedCommand = response;
                        }
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{message.QueueName}\" not supported");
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
                var outcome = _repoXml.ParseResponseForCancellationOutcomeContent(message.QueueName, message.Value);
                if (outcome != null)
                    outcome.Address = message.Address;

                _repoCommands.UpdateOutcomeReceivedInfoFromHesForAdditionalCommand(hesTicket, DateTime.Now, outcome);
            }

            return response;
        }

        public void ParsePublish(IQueueTextMessageV1 message)
        {
            try
            {
                switch (message.QueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName:

                        ProcessCustomerManagementOrderPublishForInternalCommand(message.Value);

                        break;

                    case StandardHesIntegrationConstants.PublishReadingsQueueName:

                        ParsePublishReading(message.Value, message.CompanyInternalId);

                        break;

                    case StandardHesIntegrationConstants.PublishLoadProfileQueueName:

                        ParsePublishLoadProfile(message.Value, message.CompanyInternalId);

                        break;

                    case StandardHesIntegrationConstants.PublishCommissioningQueueName:

                        ProcessPublishCommissioning(message.Value);

                        break;

                    case StandardHesIntegrationConstants.ReadingOrderPublishQueueName:

                        ProcessPublishReadingOrderForInternalCommand(message.Value);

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

        private void ProcessPublishReadingOrderForInternalCommand(string xmlMessage)
        {
            var command = _repoXml.ParsePublishReadingOrderForInternalCommandRawData(xmlMessage);

            if (command == null)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ProcessPublishReadingOrderForInternalCommands: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            CreateForInternalCommands(new InternalCommandRawDataV1[] { command });
        }

        private void ProcessCustomerManagementOrderPublishForInternalCommand(string xmlMessage)
        {
            var command = _repoXml.ParsePublishCustomerManagementOrderForInternalCommand(xmlMessage);

            if (command == null)
                throw new TrnCriticalException(UnitOfWork.Resources, $"ProcessCustomerManagementOrderPublishForInternalCommand: could not parse the Xml message:{Environment.NewLine}{xmlMessage}", null, null);

            UpdateCommandOutcomeReceivedInfo(new InternalCommandV1[] { command });
        }

        private void UpdateCommandOutcomeReceivedInfo(IEnumerable<InternalCommandV1> commands)
        {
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

            var command = _repoXml.ParsePublishCommissioningForInternalCommand(xmlMessage);

            if (command == null)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no InternalCommandV1 found): {xmlMessage}"));
                return;
            }

            try
            {
                if (!command.HesTicket.HasValue)
                    throw new TrnMissingParameterException(UnitOfWork.Context.Resources, nameof(command.HesTicket));

                InternalCommandV1 iCommand = _repoCommands.Search(new InternalCommandV1Filters() { HesTicket = new TrnStringArrayFilter(command.HesTicket.Value.ToString()) }, new TrnSearchSettingsV1()).FirstOrDefault();

                if (iCommand?.Id.IsNullOrWhiteSpace() ?? true)
                    throw new TrnResourceNotFoundException(UnitOfWork.Context.Resources, $"No InternalCommandV1 found for HesTicket {command.HesTicket}", nameof(command.HesTicket).ToKvp(command.HesTicket));

                var logItem = InternalWorkOrderLogV1.Create(MdmWorkOrderPhaseKind.CommissioningInfoReceived, null, iCommand.WorkOrder?.Id, command.ExecutionDate ?? DateTime.Now, null, MdmWorkOrderSoftwareCode.HesGeneric, MdmWorkOrderSoftwareCode.Tamm, command.Status == MdmCommandStatus.Completed, new WorkOrderFailureInfoV1() { Code = command.FailureInfo?.Code, Message = command.FailureInfo?.Message }, DefaultOperatorDescriptionForAtlantica);

                logItem = UnitOfWork.SafeCreateLog(logItem);

                if (logItem == null || logItem.Id.IsNullOrWhiteSpace())
                    throw new TrnCriticalException($"InternalWorkOrderLogV1 not created");
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"Unable to add Log for the InternalCommandV1: {command.TrySerializeAsJson(TrnJsonSettings.ForLog, UnitOfWork.Logger)}");
            }
        }

        private void ProcessPublishCommissioningForDeviceData(string xmlMessage)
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
                return;
            }

            foreach (var deviceData in deviceDataItems)
            {
                UnitOfWork.DeviceDiagnostic.CreateDeviceRawData(deviceData, MdmExternalSoftware.StandardIntegrationHes, dtNow, MdmDataSourceKind.Read);
            }
        }

        private void ParsePublishLoadProfile(string xmlMessage, string companyInternalId)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ParsePublishLoadProfile: {message}";
            };

            List<InternalQuarterHourLoadProfileRawDataV1> loadProfiles = _repoXml.ParsePublishLoadProfile(xmlMessage);

            if (loadProfiles == null || loadProfiles?.Count == 0)
            {
                UnitOfWork.Logger.WriteWarning(GetCompleteLogMessage($"Unable to parse the xmlMessage (no QuarterHourLoadProfileRawDataV1 found): {xmlMessage}"));
                return;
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
                    var companyMode = UnitOfWork.GetCompanyModeOrEmpty(companyInternalId);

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
        }

        private void ParsePublishReading(string xmlMessage, string companyInternalId)
        {
            Func<string, string> GetCompleteLogMessage = (message) =>
            {
                return $"ParsePublishDailyClosure: {message}";
            };

            List<InternalReadingRawDataV1> readings = _repoXml.ParsePublishReading(xmlMessage);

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
        }

        private void CreateForInternalCommands(IEnumerable<InternalCommandRawDataV1> commands)
        {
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
        }
    }
}