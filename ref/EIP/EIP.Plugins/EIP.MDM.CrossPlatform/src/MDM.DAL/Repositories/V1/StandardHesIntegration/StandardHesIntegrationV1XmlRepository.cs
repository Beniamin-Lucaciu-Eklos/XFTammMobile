using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Commissioning;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.LowVoltageNetwork.Inventory;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Meters;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Measures.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Measures.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public class StandardHesIntegrationV1XmlRepository : MdmV1Repository<IMdmUnitOfWork>, IStandardHesIntegrationCommandV1Repository
    {
        public QueueRequestInfoV1 ParseRequest(string queueName, string xmlMessage)
        {
            try
            {
                var requestInfo = new QueueRequestInfoV1() { QueueName = queueName };

                switch (queueName)
                {
                    case StandardHesIntegrationConstants.UnplannedOrderRequestQueueName:
                        {
                            var unplannedOrderRequest = xmlMessage.DeserializeXml<UnplannedOrderRequest>();
                            requestInfo = StandardHesIntegrationV1XmlMappingHelper.FillUnplannedOrderRequestInfo(requestInfo, unplannedOrderRequest);
                            requestInfo = FillWithValidationInfo(requestInfo, xmlMessage);
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{queueName}\" not supported");
                }

                return requestInfo;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"StandardHesIntegrationV1XmlRepository::ParseRequest: error while parsing Xml message for error {ex.Message}:{Environment.NewLine}{xmlMessage}");
                throw;
            }
        }

        private QueueRequestInfoV1 FillWithValidationInfo(QueueRequestInfoV1 requestInfo, string xmlMessage)
        {
            if (requestInfo != null)
            {
                try
                {
                    var xmlValidationInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);
                    requestInfo.ValidationResult = true;
                }
                catch (Exception ex)
                {
                    var ge01 = StandardHesIntegrationV1GenericErrors.GE01Info;

                    requestInfo.ValidationResult = false;
                    requestInfo.ValidationErrorInfo = new FailureInfoV1
                    {
                        Code = ge01.Item1,
                        Message = $"{ge01.Item2}: {ex.Message}",
                    };
                }
            }

            return requestInfo;
        }

        public InternalCommandV1 ParseResponse(string queueName, string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var xmlValidationInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                StandardHesIntegrationQueueInfo queueInfo = StandardHesIntegrationConstants.QueueInfos.Where(q => q.QueueName == queueName).FirstOrDefault();

                switch (queueInfo.QueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                        var customerManagementOrderResponse = xmlMessage.DeserializeXml<CustomerManagementOrderResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapCustomerManagementOrderResponse(customerManagementOrderResponse);
                        break;

                    case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                        var readingOrderResponse = xmlMessage.DeserializeXml<ReadingOrderResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapReadingOrderResponse(readingOrderResponse);
                        break;

                    case StandardHesIntegrationConstants.MeterResponseQueueName:
                        var meterResponse = xmlMessage.DeserializeXml<MeterResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapMeterResponse(meterResponse);
                        break;

                    case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                        var supplyPointResponse = xmlMessage.DeserializeXml<SupplyPointResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapSupplyPointResponse(supplyPointResponse);
                        break;

                    case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                        var supplyPointMeterInventoryResponse = xmlMessage.DeserializeXml<SupplyPointMeterInventoryResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapSupplyPointMeterInventoryResponse(supplyPointMeterInventoryResponse);
                        break;

                    case StandardHesIntegrationConstants.OperatorResponseQueueName:
                        var operatorResponse = xmlMessage.DeserializeXml<OperatorResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapOperatorResponse(operatorResponse);
                        break;

                    case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                        var operationalUnitResponse = xmlMessage.DeserializeXml<OperationalUnitResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapOperationalUnitResponse(operationalUnitResponse);
                        break;

                    case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                        var lowVoltageNetworkInventoryResponse = xmlMessage.DeserializeXml<LowVoltageNetworkInventoryResponse>();
                        item = StandardHesIntegrationV1XmlMappingHelper.MapLowVoltageNetworkInventoryResponse(lowVoltageNetworkInventoryResponse);
                        break;

                    default:
                        throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{queueInfo.QueueName}\" not supported");
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"StandardHesIntegrationV1XmlRepository::ParseResponse: error while parsing Xml message for error {ex.Message}:{Environment.NewLine}{xmlMessage}");
                throw;
            }
        }

        public InternalCommandV1 ParseReadingOrderResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.ReadingOrderResponse_1_0:
                    default:
                        {
                            var response = xmlMessage.DeserializeXml<ReadingOrderResponse>();

                            item = StandardHesIntegrationV1XmlMappingHelper.MapReadingOrderResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public CommandOutcomeContentV1 ParseResponseForCancellationOutcomeContent(string queueName, string xmlMessage)
        {
            try
            {
                CommandOutcomeContentV1 outcome = null;

                StandardHesIntegrationQueueInfo queueInfo = StandardHesIntegrationConstants.QueueInfos.Where(q => q.QueueName == queueName).FirstOrDefault();

                switch (queueInfo.QueueName)
                {
                    case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                        {
                            outcome = new CommandOutcomeContentV1()
                            {
                                Raw = xmlMessage,
                                Source = Abstractions.MdmCommandOutcomeSource.StandardXmlHesIntegrationCustomerManagementOrderResponse,
                            };
                        }
                        break;

                    case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                        outcome = new CommandOutcomeContentV1()
                        {
                            Raw = xmlMessage,
                            Source = Abstractions.MdmCommandOutcomeSource.StandardXmlHesIntegrationReadingOrderResponse,
                        };
                        break;

                    default:
                        throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{queueInfo.QueueName}\" not supported");
                }

                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"StandardHesIntegrationV1XmlRepository::ParseResponseForCancellationOutcomeContent: error while parsing Xml message for error {ex.Message}:{Environment.NewLine}{xmlMessage}");
                throw;
            }
        }

        public List<InternalQuarterHourLoadProfileRawDataV1> ParsePublishLoadProfile(string xmlMessage)
        {
            try
            {
                // assume EnelTwoBeat in Italy only
                TrnTimeZone timeZone = TrnTimeZone.WestEuropeStandardTime;

                var internalLoadProfileItems = new List<InternalQuarterHourLoadProfileRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                LoadProfilePublish loadProfilePublishItems = null;
                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.PublishLoadProfiles_1_0:
                        loadProfilePublishItems = xmlMessage.DeserializeXml<LoadProfilePublish>();
                        break;
                }

                if (loadProfilePublishItems == null)
                {
                    UnitOfWork.Logger.WriteWarning($"StandardHesIntegrationV1XmlRepository::ParsePublishLoadProfile: received Publish Load Profile that cannot be deserialized for queue kind: {queueInfo.Kind}. Xml message received:{Environment.NewLine}{xmlMessage}");

                    return null;
                }

                if (loadProfilePublishItems.Outcome != Queues.StandardIntegration.Electric.Measures.LoadProfiles.OutcomeType.Success)
                {
                    UnitOfWork.Logger.WriteWarning($"StandardHesIntegrationV1XmlRepository::ParsePublishLoadProfile: received Publish Load Profile with Outcome {loadProfilePublishItems.Outcome} (errorCode: \"{loadProfilePublishItems.ErrorCode}\", errorMessage: \"{loadProfilePublishItems.ErrorMessage}\"). Xml message received:{Environment.NewLine}{xmlMessage}");

                    return null;
                }

                foreach (LoadProfilePublishLoadProfile loadProfilePublishItem in loadProfilePublishItems?.LoadProfiles)
                {
                    if (loadProfilePublishItem.Samples != null && loadProfilePublishItem.Samples.Length > 0)
                    {
                        InternalQuarterHourLoadProfileRawDataV1 loadProfile = StandardHesIntegrationV1XmlMappingHelper.MapPublishLoadProfile(loadProfilePublishItem, timeZone);
                        internalLoadProfileItems.Add(loadProfile);
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteWarning($"No data for the LoadProfilePublishLoadProfile item: {loadProfilePublishItems.SerializeAsJson(UnitOfWork.Context)}");
                    }
                }

                return internalLoadProfileItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParsePublishReading(string xmlMessage)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.PublishReadings_1_0:
                    default:
                        ReadingPublish publishReadings = xmlMessage.DeserializeXml<ReadingPublish>();

                        if (publishReadings.Outcome != Queues.StandardIntegration.Electric.Measures.Readings.OutcomeType.Success)
                        {
                            UnitOfWork.Logger.WriteWarning($"StandardHesIntegrationV1XmlRepository::ParsePublishReading: received Publish Reading with Outcome {publishReadings.Outcome} (errorCode: \"{publishReadings.ErrorCode}\", errorMessage: \"{publishReadings.ErrorMessage}\"). Xml message received:{Environment.NewLine}{xmlMessage}");

                            return null;
                        }

                        foreach (ReadingPublishReading publishReading in publishReadings.Readings)
                        {
                            InternalReadingRawDataV1 parsedReadingItem = StandardHesIntegrationV1XmlMappingHelper.MapPublishReading(publishReading);

                            readings.Add(parsedReadingItem);
                        }
                        break;
                }

                return readings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParsePublishCommissioningForInternalCommand(string xmlMessage)
        {
            try
            {
                var publishCommissioning = xmlMessage.DeserializeXml<CommissioningPublish>();

                InternalCommandV1 item = StandardHesIntegrationV1XmlMappingHelper.MapPublishCommissioningOutcome(publishCommissioning);

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceRawDataV1> ParsePublishCommissioningForDeviceData(string xmlMessage)
        {
            try
            {
                List<DeviceRawDataV1> items = new List<DeviceRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.PublishCommissioning_1_0:
                    default:
                        CommissioningPublish publishCommissioning = xmlMessage.DeserializeXml<CommissioningPublish>();

                        var item = StandardHesIntegrationV1XmlMappingHelper.MapCommissioningForDeviceData(publishCommissioning);

                        if (item != null)
                            items.Add(item);

                        break;
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParsePublishCustomerManagementOrderForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.CustomerManagementOrderPublish_1_0:
                    default:
                        {
                            CustomerManagementOrderPublish publish = xmlMessage.DeserializeXml<CustomerManagementOrderPublish>();

                            item = StandardHesIntegrationV1XmlMappingHelper.MapCustomerManagementOrderPublishOutcome(publish);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseCustomerManagementOrderResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.CustomerManagementOrderResponse_1_0:
                    default:
                        {
                            CustomerManagementOrderResponse response = xmlMessage.DeserializeXml<CustomerManagementOrderResponse>();

                            item = StandardHesIntegrationV1XmlMappingHelper.MapCustomerManagementOrderResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WorkForceCommandOutcomeContentV1 ParsePublishCustomerManagementOrderForWorkForceOutcome(string xmlMessage)
        {
            try
            {
                WorkForceCommandOutcomeContentV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.CustomerManagementOrderPublish_1_0:
                    default:
                        {
                            CustomerManagementOrderPublish publish = xmlMessage.DeserializeXml<CustomerManagementOrderPublish>();

                            item = StandardHesIntegrationV1XmlMappingHelper.MapCustomerManagementOrderPublishForWorkForceOutcome(publish);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseLowVoltageNetworkInventoryResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.LowVoltageNetworkInventoryResponse_1_0:
                    default:
                        {
                            LowVoltageNetworkInventoryResponse response = xmlMessage.DeserializeXml<LowVoltageNetworkInventoryResponse>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapLowVoltageNetworkInventoryResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParsePublishReadingOrderForReadings(string xmlMessage)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.ReadingOrderPublish_1_0:
                    default:
                        ReadingOrderPublish publishItem = xmlMessage.DeserializeXml<ReadingOrderPublish>();

                        if (publishItem.Execution != null && publishItem.Execution.Readings != null)
                        {
                            foreach (ReadingOrderPublishExecutionReading reading in publishItem.Execution.Readings.ToList())
                            {
                                var internalReading = StandardHesIntegrationV1XmlMappingHelper.MapReadingOrderPublishData(publishItem.ReadingOrderInfo, reading);

                                readings.Add(internalReading);
                            }
                        }
                        break;
                }

                return readings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParsePublishCustomerManagementOrderForReadings(string xmlMessage)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.CustomerManagementOrderPublish_1_0:
                    default:
                        {
                            CustomerManagementOrderPublish publishItem = xmlMessage.DeserializeXml<CustomerManagementOrderPublish>();
                            readings = StandardHesIntegrationV1XmlMappingHelper.ParseCustomerManagementOrderPublishDataForReadings(publishItem);
                        }
                        break;
                }

                return readings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalQuarterHourLoadProfileRawDataV1> ParsePublishCustomerManagementOrderForLoadProfiles(string xmlMessage)
        {
            try
            {
                var loadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.CustomerManagementOrderPublish_1_0:
                    default:
                        {
                            CustomerManagementOrderPublish publishItem = xmlMessage.DeserializeXml<CustomerManagementOrderPublish>();
                            loadProfiles = StandardHesIntegrationV1XmlMappingHelper.ParseCustomerManagementOrderPublishDataForLoadProfiles(publishItem);
                        }
                        break;
                }

                return loadProfiles;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParsePublishReadingOrderForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.ReadingOrderPublish_1_0:
                    default:
                        {
                            ReadingOrderPublish publishItem = xmlMessage.DeserializeXml<ReadingOrderPublish>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapPublishReadingOrderOutcome(publishItem);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandRawDataV1 ParsePublishReadingOrderForInternalCommandRawData(string xmlMessage)
        {
            try
            {
                InternalCommandRawDataV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.ReadingOrderPublish_1_0:
                    default:
                        {
                            ReadingOrderPublish publishItem = xmlMessage.DeserializeXml<ReadingOrderPublish>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapPublishReadingOrderForInternalCommandRawData(publishItem);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseMeterResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.MeterResponse_1_0:
                    default:
                        MeterResponse response = xmlMessage.DeserializeXml<MeterResponse>();
                        {
                            item = StandardHesIntegrationV1XmlMappingHelper.MapMeterResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseSupplyPointResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.SupplyPointResponse_1_0:
                    default:
                        {
                            SupplyPointResponse response = xmlMessage.DeserializeXml<SupplyPointResponse>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapSupplyPointResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseSupplyPointMeterInventoryResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.SupplyPointMeterInventoryResponse_1_0:
                    default:
                        {
                            SupplyPointMeterInventoryResponse response = xmlMessage.DeserializeXml<SupplyPointMeterInventoryResponse>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapSupplyPointMeterInventoryResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseOperatorResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.OperatorResponse_1_0:
                    default:
                        {
                            OperatorResponse response = xmlMessage.DeserializeXml<OperatorResponse>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapOperatorResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalCommandV1 ParseOperationalUnitResponseForInternalCommand(string xmlMessage)
        {
            try
            {
                InternalCommandV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.OperationalUnitResponse_1_0:
                    default:
                        {
                            OperationalUnitResponse response = xmlMessage.DeserializeXml<OperationalUnitResponse>();
                            item = StandardHesIntegrationV1XmlMappingHelper.MapOperationalUnitResponse(response);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParseUnplannedOrderRequestForReadings(string xmlMessage)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.UnplannedOrderRequest_1_0:
                    default:
                        {
                            var unplannedOrderRequest = xmlMessage.DeserializeXml<UnplannedOrderRequest>();
                            readings = StandardHesIntegrationV1XmlMappingHelper.ParseUnplannedOrderRequestDataForReadings(unplannedOrderRequest);
                        }
                        break;
                }

                return readings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public WorkForceCommandOutcomeContentV1 ParseUnplannedOrderRequestForWorkForceOutcome(string xmlMessage)
        {
            try
            {
                WorkForceCommandOutcomeContentV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.UnplannedOrderRequest_1_0:
                    default:
                        {
                            var unplannedOrderRequest = xmlMessage.DeserializeXml<UnplannedOrderRequest>();

                            item = StandardHesIntegrationV1XmlMappingHelper.MapUnplannedOrderRequestForWorkForceOutcome(unplannedOrderRequest);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UnplannedWorkOrderRequestV1 ParseUnplannedOrderRequest(string xmlMessage)
        {
            try
            {
                UnplannedWorkOrderRequestV1 item = null;

                var queueInfo = StandardHesIntegrationV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case StandardHesIntegrationQueueKind.UnplannedOrderRequest_1_0:
                    default:
                        {
                            var unplannedOrderRequest = xmlMessage.DeserializeXml<UnplannedOrderRequest>();

                            item = StandardHesIntegrationV1XmlMappingHelper.MapUnplannedOrderRequest(unplannedOrderRequest);
                        }
                        break;
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}