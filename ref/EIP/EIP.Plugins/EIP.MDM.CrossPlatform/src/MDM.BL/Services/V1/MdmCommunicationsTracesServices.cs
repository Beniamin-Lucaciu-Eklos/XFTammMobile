using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CommunicationsTraceLogged;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public class MdmCommunicationsTracesServices : IMdmCommunicationsTracesServices
    {
        private IMdmUnitOfWork _unitOfWork;
        private Lazy<ICommunicationsTraceLoggedV1Service> _svcCommunicationsTraceLoggedService;

        public void Use(Lazy<IMdmUnitOfWork> dependency)
        {
            _unitOfWork = dependency.Value;

            _svcCommunicationsTraceLoggedService = new Lazy<ICommunicationsTraceLoggedV1Service>(() =>
            {
                var repo = new CommunicationsTraceLoggedV1DbRepository();
                var service = new CommunicationsTraceLoggedV1Service(repo) { UnitOfWork = _unitOfWork };
                return service;
            });
        }

        public void Use(IMdmUnitOfWork dependency)
        {
            Use(dependency.AsLazy());
        }

        private InternalCommunicationsTraceBufferedOutcomeV1 Enqueue(InternalCommunicationsTraceBufferedV1 dto)
        {
            InternalCommunicationsTraceBufferedOutcomeV1 dtoOutcome;
            dto.CreationTimestamp = DateTime.MinValue;

            try
            {
                var canEnqueue = _unitOfWork.Traces.InternalCommunications.CanEnqueue(dto);

                if (canEnqueue)
                {
                    _svcCommunicationsTraceLoggedService.Value.Enqueue(dto);
                    dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(dto, true, false, false);
                }
                else
                {
                    dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(dto, false, true, false);
                }
            }
            catch (Exception ex)
            {
                dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(dto, false, false, true);
                _unitOfWork.Logger.WriteError(ex);
            }

            return dtoOutcome;
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 TraceQueueSentMessage(bool outcome, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem, DateTime? timestamp, string connectionKey, string queueName, string address, string xmlMessage)
        {
            InternalCommunicationsTraceBufferedOutcomeV1 dtoOutcome;

            try
            {
                MdmCommunicationsTraceCommunicationTypeForQueueTechnology communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request;
                if (queueName.ToLower().EndsWith(StandardHesIntegrationConstants.ResponsesSuffix))
                {
                    communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response;
                }
                else if (queueName.ToLower().EndsWith(StandardHesIntegrationConstants.PublishesSuffix))
                {
                    communicationType = MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish;
                }

                var communicationStatus = outcome ? MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred : MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed;
                var direction = MdmCommunicationsTraceDirection.Outcoming;

                var timestampForLog = timestamp.HasValue ? timestamp.Value : DateTime.Now;

                var additionalContent = new InternalCommunicationsTraceBufferedAdditionalContentForQueueTechnologyV1()
                {
                    Outcome = outcome.ToString(),
                    ErrorMessage = errorMessage,
                };

                dtoOutcome = BufferForQueueTechnology(externalSystem, timestampForLog, communicationType, direction, communicationStatus, queueName, address, connectionKey, xmlMessage, additionalContent);
            }
            catch (Exception ex)
            {
                dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(null, false, false, true);
                _unitOfWork.Logger.WriteError(ex);
            }

            return dtoOutcome;
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 TraceRequestQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem)
        {
            return TraceQueueReceivedMessage(message, consumeResult, errorMessage, externalSystem, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Request);
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 TraceResponseQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem)
        {
            return TraceQueueReceivedMessage(message, consumeResult, errorMessage, externalSystem, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Response);
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 TracePublishQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem)
        {
            return TraceQueueReceivedMessage(message, consumeResult, errorMessage, externalSystem, MdmCommunicationsTraceCommunicationTypeForQueueTechnology.Publish);
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 TraceQueueReceivedMessage(IQueueTextMessageV1 message, QueueMessageConsumeResult consumeResult, string errorMessage, MdmCommunicationsTraceExternalSystem externalSystem, MdmCommunicationsTraceCommunicationTypeForQueueTechnology communicationType)
        {
            InternalCommunicationsTraceBufferedOutcomeV1 dtoOutcome;

            try
            {
                var communicationStatus = consumeResult == QueueMessageConsumeResult.Consumed ? MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred : MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed;

                var direction = MdmCommunicationsTraceDirection.Incoming;

                var additionalContent = new InternalCommunicationsTraceBufferedAdditionalContentForQueueTechnologyV1()
                {
                    Outcome = consumeResult.ToString(),
                    ErrorMessage = errorMessage,
                };

                var address = !message.Address.IsNullOrEmpty() ? message.Address.Split(new string[] { TrnSeparators.ValuesSeparator }, StringSplitOptions.None)[0] : string.Empty;

                dtoOutcome = BufferForQueueTechnology(externalSystem, message.Timestamp, communicationType, direction, communicationStatus, message.QueueName, address, message.CompanyInternalId, message.Value, additionalContent);
            }
            catch (Exception ex)
            {
                dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(null, false, false, true);
                _unitOfWork.Logger.WriteError(ex);
            }

            return dtoOutcome;
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 BufferForQueueTechnology(MdmCommunicationsTraceExternalSystem externalSystem, DateTime timestamp, MdmCommunicationsTraceCommunicationTypeForQueueTechnology communicationType, MdmCommunicationsTraceDirection direction, MdmCommunicationsTraceCommunicationStatus communicationStatus, string queueName, string url, string companyId, string value, InternalCommunicationsTraceBufferedAdditionalContentForQueueTechnologyV1 additionalContent)
        {
            InternalCommunicationsTraceBufferedOutcomeV1 dtoOutcome;
            InternalCommunicationsTraceBufferedV1 dto = null;

            try
            {
                var contentType = MapMdmCommunicationsTraceContentTypeForQueueTechnology(queueName);

                dto = new InternalCommunicationsTraceBufferedV1()
                {
                    CommunicationTimestamp = timestamp,
                    ExternalSystem = externalSystem,
                    Technology = MdmCommunicationsTraceTechnology.Queue,
                    CommunicationType = communicationType,
                    Direction = direction,
                    ContentType = contentType,
                    CommunicationStatus = communicationStatus,
                    CommunicationStatusDetails = null,
                    CompanyId = companyId,
                    Address = queueName,
                    Url = url,
                    RawValue = value,
                    AdditionalContent = additionalContent,
                };

                dtoOutcome = Enqueue(dto);
            }
            catch (Exception ex)
            {
                dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(dto, false, false, true);
                _unitOfWork.Logger.WriteError(ex);
            }

            return dtoOutcome;
        }

        public InternalCommunicationsTraceBufferedOutcomeV1 TraceWebServiceSentMessage(MdmCommunicationsTraceExternalSystem? externalSystem, bool outcome, string errorMessage, MdmCommunicationsTraceContentType contentType, string url, string methodName, string companyId, string rawRequest, string rawResponse)
        {
            InternalCommunicationsTraceBufferedOutcomeV1 dtoOutcome;
            InternalCommunicationsTraceBufferedV1 dto = null;

            try
            {
                var communicationStatus = outcome ? MdmCommunicationsTraceCommunicationStatus.CommunicationOccurred : MdmCommunicationsTraceCommunicationStatus.CommunicationAttemptFailed;

                var additionalContent = new InternalCommunicationsTraceBufferedAdditionalContentForWebServiceTechnologyV1()
                {
                    Outcome = outcome.ToString(),
                    ErrorMessage = errorMessage,
                    RawResponse = rawResponse,
                };

                dto = new InternalCommunicationsTraceBufferedV1()
                {
                    CommunicationTimestamp = DateTime.Now,
                    ExternalSystem = externalSystem.HasValue ? externalSystem.Value : MdmCommunicationsTraceExternalSystem.Unknown,
                    Technology = MdmCommunicationsTraceTechnology.WebService,
                    CommunicationType = null,
                    Direction = MdmCommunicationsTraceDirection.Outcoming,
                    ContentType = contentType,
                    CommunicationStatus = communicationStatus,
                    CommunicationStatusDetails = null,
                    CompanyId = companyId,
                    Address = methodName,
                    Url = url,
                    RawValue = rawRequest,
                    AdditionalContent = additionalContent,
                };

                dtoOutcome = Enqueue(dto);
            }
            catch (Exception ex)
            {
                dtoOutcome = new InternalCommunicationsTraceBufferedOutcomeV1(dto, false, false, true);
                _unitOfWork.Logger.WriteError(ex);
            }

            return dtoOutcome;
        }

        public static MdmCommunicationsTraceContentType MapMdmCommunicationsTraceContentTypeForQueueTechnology(string queueName)
        {
            var queueNameToBeMapped = GetQueueNameForQueueTechnology(queueName);

            MdmCommunicationsTraceContentType contentType;

            switch (queueNameToBeMapped)
            {
                case StandardHesIntegrationConstants.PublishLoadProfileQueueName:
                case JMSEnelTwoBeatContants.EnterLpRequestQueueName:
                case JMSEnelTwoBeatContants.EnterLpResponseQueueName:
                case JMSEnelTwoBeatContants.PublishLpEventQueueName:
                    contentType = MdmCommunicationsTraceContentType.LoadProfile;
                    break;

                case StandardHesIntegrationConstants.PublishReadingsQueueName:
                case JMSEnelTwoBeatContants.PublishDCEventQueueName:
                    contentType = MdmCommunicationsTraceContentType.Reading;
                    break;

                case StandardHesIntegrationConstants.PublishCommissioningQueueName:
                case JMSEnelTwoBeatContants.PublishCommissioningEventQueueName:
                    contentType = MdmCommunicationsTraceContentType.Commissioning;
                    break;

                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName:
                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                case JMSEnelTwoBeatContants.EnterLvnRequestQueueName:
                case JMSEnelTwoBeatContants.EnterLvnResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.LowVoltageNetwork;
                    break;

                case StandardHesIntegrationConstants.SupplyPointRequestQueueName:
                case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.MasterfilesSupplyPoint;
                    break;

                case StandardHesIntegrationConstants.MeterRequestQueueName:
                case StandardHesIntegrationConstants.MeterResponseQueueName:
                case JMSEnelTwoBeatContants.EnterMeterRequestQueueName:
                case JMSEnelTwoBeatContants.EnterMeterResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.MasterfilesDevice;
                    break;

                case StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName:
                case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.MastefilesSupplyPointDevice;
                    break;

                case StandardHesIntegrationConstants.OperatorRequestQueueName:
                case StandardHesIntegrationConstants.OperatorResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.MasterfilesOperator;
                    break;

                case StandardHesIntegrationConstants.OperationalUnitRequestQueueName:
                case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.MasterfilesOperationalUnit;
                    break;

                case StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName:
                case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                case StandardHesIntegrationConstants.CustomerManagementOrderPublishQueueName:
                case JMSEnelTwoBeatContants.EnterCmoRequestQueueName:
                case JMSEnelTwoBeatContants.EnterCmoResponseQueueName:
                case JMSEnelTwoBeatContants.PublishCmoQueueName:
                    contentType = MdmCommunicationsTraceContentType.CustomerManagementOrder;
                    break;

                case StandardHesIntegrationConstants.ReadingOrderRequestQueueName:
                case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                case StandardHesIntegrationConstants.ReadingOrderPublishQueueName:
                case JMSEnelTwoBeatContants.EnterRegisterReadingOrderRequestQueueName:
                case JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName:
                case JMSEnelTwoBeatContants.PublishRegisterReadingOrderEventQueueName:
                    contentType = MdmCommunicationsTraceContentType.ReadingOrder;
                    break;

                case JMSEnelTwoBeatContants.EnterViroRequestQueueName:
                case JMSEnelTwoBeatContants.EnterViroResponseQueueName:
                case JMSEnelTwoBeatContants.PublishViroQueueName:
                    contentType = MdmCommunicationsTraceContentType.VoltageInterruption;
                    break;

                case JMSEnelTwoBeatContants.EnterVvroRequestQueueName:
                case JMSEnelTwoBeatContants.EnterVvroResponseQueueName:
                case JMSEnelTwoBeatContants.PublishVvroQueueName:
                    contentType = MdmCommunicationsTraceContentType.VoltageVariation;
                    break;

                case StandardHesIntegrationConstants.UnplannedOrderRequestQueueName:
                case StandardHesIntegrationConstants.UnplannedOrderResponseQueueName:
                    contentType = MdmCommunicationsTraceContentType.UnplannedWorkOrder;
                    break;

                default:
                    contentType = MdmCommunicationsTraceContentType.Other;
                    break;
            }

            return contentType;
        }

        private static string GetQueueNameForQueueTechnology(string queueName)
        {
            var standardHesIntegrationConstantsItems = StandardHesIntegrationConstants.QueueInfos.Select(x => x.QueueName).ToList();

            var standardHesIntegrationFound = standardHesIntegrationConstantsItems.Find(x => queueName == x || queueName.EndsWith(x));

            if (!standardHesIntegrationFound.IsNullOrEmpty())
                return standardHesIntegrationFound;
            else
                return queueName;
        }
    }
}
