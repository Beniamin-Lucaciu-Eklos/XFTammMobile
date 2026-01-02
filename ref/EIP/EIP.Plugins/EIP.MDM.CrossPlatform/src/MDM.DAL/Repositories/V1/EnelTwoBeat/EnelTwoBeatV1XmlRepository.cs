using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using System.Text;
using WriteMeterRegistersService1_0;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public class EnelTwoBeatV1XmlRepository : MdmV1Repository<IMdmUnitOfWork>, IEnelTwoBeatCommandV1Repository
    {
        public List<InternalCommandV1> ParseEnterResponse(string queueName, string xmlMessage)
        {
            try
            {
                List<InternalCommandV1> items = null;

                var xmlValidationInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                JMSEnelTwoBeatQueueInfo queueInfo = JMSEnelTwoBeatContants.QueueInfos.Where(q => q.QueueName == queueName).FirstOrDefault();

                switch (queueInfo.QueueName)
                {
                    case JMSEnelTwoBeatContants.EnterLpResponseQueueName:

                        switch (xmlValidationInfo.Kind)
                        {
                            case EnelTwoBeatQueueKind.EnterLPResponse_1_0:
                            default:
                                var enterLoadProfileResponse = xmlMessage.DeserializeXml<enterLpResponseList>();
                                items = EnelTwoBeatV1MappingHelper.MapLoadProfileResponse(enterLoadProfileResponse);
                                break;
                        }
                        break;

                    case JMSEnelTwoBeatContants.EnterMeterResponseQueueName:

                        enterMeterResponse enterMeterResponse;

                        switch (xmlValidationInfo.Kind)
                        {
                            case EnelTwoBeatQueueKind.EnterMeterResponse_1_4:
                                enterMeterResponse = xmlMessage.DeserializeXml<enterMeterResponse1_4>();
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterResponse_1_3:
                                enterMeterResponse = xmlMessage.DeserializeXml<enterMeterResponse1_3>();
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterResponse_1_0:
                            default:
                                enterMeterResponse = xmlMessage.DeserializeXml<enterMeterResponse>();
                                break;
                        }
                        items = EnelTwoBeatV1MappingHelper.MapEnterMeterResponse(enterMeterResponse, xmlMessage);

                        break;

                    case JMSEnelTwoBeatContants.EnterCmoResponseQueueName:

                        switch (xmlValidationInfo.Kind)
                        {
                            case EnelTwoBeatQueueKind.EnterCmoResponse1_1:
                                var enterCmoResponse = xmlMessage.DeserializeXml<enterCmoResponseList>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterCmoResponse(enterCmoResponse);
                                break;

                            case EnelTwoBeatQueueKind.WorkOrderActivityCancellationRequestReply2018_03_06:
                                var workOrderActivityCancellationReply = xmlMessage.DeserializeXml<WorkOrderActivityCancellationRequestReply1>();
                                items = EnelTwoBeatV1MappingHelper.MapCmoCancellationResponse(workOrderActivityCancellationReply);
                                break;

                            case EnelTwoBeatQueueKind.WorkOrderActivityExecutionRequestReply2018_03_06:
                            default:
                                var workOrderActivityRequestReply = xmlMessage.DeserializeXml<WorkOrderActivityExecutionRequestReply1>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterCmoResponse_2G(workOrderActivityRequestReply);
                                break;
                        }
                        break;

                    case JMSEnelTwoBeatContants.EnterRegisterReadingOrderResponseQueueName:

                        switch (xmlValidationInfo.Kind)
                        {
                            case EnelTwoBeatQueueKind.EnterRROResponse_1_0:
                            default:
                                var enterRroResponse = xmlMessage.DeserializeXml<enterRroResponseList>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterRroResponse(enterRroResponse);
                                break;
                        }
                        break;

                    case JMSEnelTwoBeatContants.EnterLvnResponseQueueName:

                        switch (xmlValidationInfo.Kind)
                        {

                            case EnelTwoBeatQueueKind.EnterLVNResponse_1_2:
                                var enterLvnResponse1_2 = xmlMessage.DeserializeXml<enterLvnResponseList1_2>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterLvnResponse(enterLvnResponse1_2);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNResponse_1_1:
                            default:
                                var enterLvnResponse = xmlMessage.DeserializeXml<enterLvnResponseList>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterLvnResponse(enterLvnResponse);
                                break;
                        }
                        break;

                    case JMSEnelTwoBeatContants.EnterViroResponseQueueName:

                        switch (xmlValidationInfo.Kind)
                        {
                            case EnelTwoBeatQueueKind.EnterViroResponse_1_0:
                            default:
                                var enterViroResponse = xmlMessage.DeserializeXml<enterViroResponseList>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterViroResponse(enterViroResponse);
                                break;
                        }
                        break;

                    case JMSEnelTwoBeatContants.EnterVvroResponseQueueName:

                        switch (xmlValidationInfo.Kind)
                        {
                            case EnelTwoBeatQueueKind.EnterVvroResponse_1_2:
                                var enterVvroResponse1_2 = xmlMessage.DeserializeXml<enterVvroResponseList1_2>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterVvroResponse1_2(enterVvroResponse1_2);
                                break;
                            case EnelTwoBeatQueueKind.EnterVvroResponse_1_1:
                                var enterVvroResponse1_1 = xmlMessage.DeserializeXml<enterVvroResponseList1_1>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterVvroResponse1_1(enterVvroResponse1_1);
                                break;
                            case EnelTwoBeatQueueKind.EnterVvroResponse_1_0:
                            default:
                                var enterVvroResponse = xmlMessage.DeserializeXml<enterVvroResponseList>();
                                items = EnelTwoBeatV1MappingHelper.MapEnterVvroResponse(enterVvroResponse);
                                break;
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Parsing of XML messages from queue \"{queueInfo.QueueName}\" not supported");
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex, $"EnelTwoBeatV1XmlRepository::ParseEnterResponse: error while parsing Xml message for error {ex.Message}:{Environment.NewLine}{xmlMessage}");
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParsePublishCmoForReadings(string xmlMessage, bool isCommandForBillingReadings)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                publishCmoList publishCmoItems;

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishCmo_1_1:
                        publishCmoItems = xmlMessage.DeserializeXml<publishCmoList1_1>();
                        break;
                    case EnelTwoBeatQueueKind.PublishCmo_1_0:
                    default:
                        publishCmoItems = xmlMessage.DeserializeXml<publishCmoList>();
                        break;
                }

                foreach (publishCmoListPublishCmo publishCmo in publishCmoItems.publishCmo)
                {
                    if (publishCmo.billingData != null)
                    {
                        List<InternalReadingRawDataV1> items = EnelTwoBeatV1XmlMappingHelper.MapCmoBillingData(publishCmo.meterSerialNumber, publishCmo.timestamp, publishCmo.billingData, isCommandForBillingReadings);

                        readings.AddRange(items);
                    }
                }

                return readings;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> ParsePublishCmoForInternalCommands(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                publishCmoList publishCmo;

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishCmo_1_1:
                        publishCmo = xmlMessage.DeserializeXml<publishCmoList1_1>();
                        break;
                    case EnelTwoBeatQueueKind.PublishCmo_1_0:
                    default:
                        publishCmo = xmlMessage.DeserializeXml<publishCmoList>();
                        break;
                }

                foreach (publishCmoListPublishCmo publishCmoItem in publishCmo.publishCmo)
                {
                    InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishCmoOutcome(publishCmoItem, xmlMessage);
                    items.Add(item);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> ParseCancellationCmoResponseForInternalCommands(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                WorkOrderActivityCancellationRequestReply1 cancellationResponse;

                switch (queueInfo.Kind)
                {
                    default:
                    case EnelTwoBeatQueueKind.WorkOrderActivityCancellationRequestReply2018_03_06:
                        cancellationResponse = xmlMessage.DeserializeXml<WorkOrderActivityCancellationRequestReply1>();
                        break;
                }

                items = EnelTwoBeatV1MappingHelper.MapCmoCancellationResponse(cancellationResponse);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalQuarterHourLoadProfileRawDataV1> ParsePublishLoadProfile(string xmlMessage)
        {
            try
            {
                // assume EnelTwoBeat in Italy only
                TrnTimeZone timeZone = TrnTimeZone.WestEuropeStandardTime;

                var loadProfileItems = new List<InternalQuarterHourLoadProfileRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                publishLpList publishLpItems;
                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishLP_1_1:
                        publishLpItems = xmlMessage.DeserializeXml<publishLpList1_1>();
                        break;
                    case EnelTwoBeatQueueKind.PublishLP_1_0:
                    default:
                        publishLpItems = xmlMessage.DeserializeXml<publishLpList>();
                        break;
                }

                foreach (publishLpListPublishLp publishLp in publishLpItems.publishLp)
                {
                    if (publishLp.publishLpSamples != null && publishLp.publishLpSamples.Length > 0)
                    {
                        List<InternalQuarterHourLoadProfileRawDataV1> loadProfiles = EnelTwoBeatV1XmlMappingHelper.MapPublishLp(publishLp, timeZone);
                        loadProfileItems.AddRange(loadProfiles);
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteWarning($"No data for the publishLpListPublishLp item: {publishLp.SerializeAsJson(UnitOfWork.Context)}");
                    }
                }

                return loadProfileItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParsePublishRroForReadings(string xmlMessage)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishRRO_1_0:
                    default:
                        publishRroList publishRroItems = xmlMessage.DeserializeXml<publishRroList>();
                        foreach (publishRroListPublishRro publishRro in publishRroItems.publishRro)
                        {
                            if (publishRro.billingData != null)
                            {
                                List<InternalReadingRawDataV1> items = EnelTwoBeatV1XmlMappingHelper.MapRroBillingData(publishRro.meterSerialNumber, publishRro.timestamp, publishRro.billingData);

                                readings.AddRange(items);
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

        public List<InternalCommandV1> ParsePublishRroForInternalCommands(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishRRO_1_0:
                    default:
                        publishRroList publishRro = xmlMessage.DeserializeXml<publishRroList>();
                        foreach (publishRroListPublishRro publishRroItem in publishRro.publishRro)
                        {
                            InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishRroOutcome(publishRroItem, publishRro);
                            items.Add(item);
                        }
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

        public List<InternalCommandRawDataV1> ParsePublishRroForInternalCommandsRawData(string xmlMessage)
        {
            try
            {
                List<InternalCommandRawDataV1> items = new List<InternalCommandRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishRRO_1_0:
                    default:
                        publishRroList publishRro = xmlMessage.DeserializeXml<publishRroList>();
                        foreach (publishRroListPublishRro publishRroItem in publishRro.publishRro)
                        {
                            InternalCommandRawDataV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishRroOutcomeForInternalCommandRawData(publishRroItem, publishRro);
                            items.Add(item);
                        }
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

        public List<InternalCommandV1> ParsePublishCommissioningForInternalCommands(string xmlMessage)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishCommissioning_1_1:
                        items = ParsePublishCommissioning1_1ForInternalCommands(xmlMessage);
                        break;
                    default:
                    case EnelTwoBeatQueueKind.PublishCommissioning_1_0:
                        items = ParsePublishCommissioning1_0ForInternalCommands(xmlMessage);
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

        public List<InternalCommandV1> ParsePublishCommissioning1_0ForInternalCommands(string xmlMessage)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                publishCommissioningList publishCommissioning = xmlMessage.DeserializeXml<publishCommissioningList>();

                foreach (publishCommissioningListPublishCommissioning publishCommissioningItem in publishCommissioning.publishCommissioning)
                {
                    InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishCommissioningOutcome(publishCommissioningItem, publishCommissioning);

                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> ParsePublishCommissioning1_1ForInternalCommands(string xmlMessage)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                publishCommissioningList1 publishCommissioning = xmlMessage.DeserializeXml<publishCommissioningList1>();

                foreach (publishCommissioningListPublishCommissioning1 publishCommissioningItem in publishCommissioning.publishCommissioning)
                {
                    InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishCommissioningOutcome(publishCommissioningItem, publishCommissioning);

                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                return items;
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

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishCommissioning_1_1:
                        items = ParsePublishCommissioning1_1ForDeviceData(xmlMessage);
                        break;
                    default:
                    case EnelTwoBeatQueueKind.PublishCommissioning_1_0:
                        items = ParsePublishCommissioning1_0ForDeviceData(xmlMessage);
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

        public List<DeviceRawDataV1> ParsePublishCommissioning1_0ForDeviceData(string xmlMessage)
        {
            try
            {
                List<DeviceRawDataV1> items = new List<DeviceRawDataV1>();

                publishCommissioningList publishCommissioningList = xmlMessage.DeserializeXml<publishCommissioningList>();

                foreach (publishCommissioningListPublishCommissioning publishCommissioning in publishCommissioningList.publishCommissioning)
                {
                    var item = EnelTwoBeatV1XmlMappingHelper.MapCommissioningDataForDeviceData(publishCommissioning);

                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<DeviceRawDataV1> ParsePublishCommissioning1_1ForDeviceData(string xmlMessage)
        {
            try
            {
                List<DeviceRawDataV1> items = new List<DeviceRawDataV1>();

                publishCommissioningList1 publishCommissioningList = xmlMessage.DeserializeXml<publishCommissioningList1>();

                foreach (publishCommissioningListPublishCommissioning1 publishCommissioning in publishCommissioningList.publishCommissioning)
                {
                    var item = EnelTwoBeatV1XmlMappingHelper.MapCommissioning1_1DataForDeviceData(publishCommissioning);

                    if (item != null)
                    {
                        items.Add(item);
                    }
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalReadingRawDataV1> ParsePublishDailyClosureForReadings(string xmlMessage)
        {
            try
            {
                var readings = new List<InternalReadingRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishDC_1_0:
                    default:
                        publishDailyClosureList publishDcItems = xmlMessage.DeserializeXml<publishDailyClosureList>();

                        foreach (publishDailyClosureListPublishDailyClosure publishDc in publishDcItems.publishDailyClosure)
                        {
                            if (publishDc.result == publishDailyClosureListPublishDailyClosureResult.OK)
                            {
                                List<InternalReadingRawDataV1> parsedDCItems = EnelTwoBeatV1XmlMappingHelper.MapPublishDC(publishDc);

                                readings.AddRange(parsedDCItems);
                            }
                            else
                            {
                                UnitOfWork.Logger.WriteWarning($"EnelTwoBeatV1XmlRepository::ParsePublishDailyClosureForReadings: received Publish Daily Closure with result {publishDc.result} (errorCode: \"{publishDc.errorCode}\", errorReason: \"{publishDc.errorReason}\"). Xml message received:{Environment.NewLine}{xmlMessage}");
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

        public List<InternalCommandV1> ParseEnterMeterResponse(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                enterMeterResponse enterMeterResponse;

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.EnterMeterResponse_1_4:
                        enterMeterResponse = xmlMessage.DeserializeXml<enterMeterResponse1_4>();
                        break;
                    case EnelTwoBeatQueueKind.EnterMeterResponse_1_3:
                        enterMeterResponse = xmlMessage.DeserializeXml<enterMeterResponse1_3>();
                        break;
                    case EnelTwoBeatQueueKind.EnterMeterResponse_1_0:
                    default:
                        enterMeterResponse = xmlMessage.DeserializeXml<enterMeterResponse>();
                        break;
                }

                items = EnelTwoBeatV1MappingHelper.MapEnterMeterResponse(enterMeterResponse, xmlMessage);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> ParseEnterLvnResponse(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.EnterLVNResponse_1_2:
                        var enterLvnResponse1_2 = xmlMessage.DeserializeXml<enterLvnResponseList1_2>();
                        items = EnelTwoBeatV1MappingHelper.MapEnterLvnResponse(enterLvnResponse1_2);
                        break;
                    case EnelTwoBeatQueueKind.EnterLVNResponse_1_1:
                    default:
                        var enterLvnResponse = xmlMessage.DeserializeXml<enterLvnResponseList>();
                        items = EnelTwoBeatV1MappingHelper.MapEnterLvnResponse(enterLvnResponse);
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

        public List<InternalCommandV1> ParseEnterLpResponse(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.EnterLPResponse_1_0:
                    default:
                        var enterLoadProfileResponse = xmlMessage.DeserializeXml<enterLpResponseList>();
                        items = EnelTwoBeatV1MappingHelper.MapLoadProfileResponse(enterLoadProfileResponse);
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

        public List<InternalCommandV1> ParsePublishViroForInternalCommands(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                publishViroList publishViro;

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishViro_1_1:
                        publishViro = xmlMessage.DeserializeXml<publishViroList1_1>();
                        break;
                    case EnelTwoBeatQueueKind.PublishViro_1_0:
                    default:
                        publishViro = xmlMessage.DeserializeXml<publishViroList>();
                        break;
                }

                foreach (publishViroListPublishViro publishViroItem in publishViro.publishViro)
                {
                    InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishViroOutcome(publishViroItem, xmlMessage);
                    items.Add(item);
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<ElectricInterruptionRawDataV1> ParsePublishViroForInterruptions(string xmlMessage)
        {
            try
            {
                var interruptionItems = new List<ElectricInterruptionRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                publishViroList publishViro;

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishViro_1_1:
                        publishViro = xmlMessage.DeserializeXml<publishViroList1_1>();
                        break;
                    case EnelTwoBeatQueueKind.PublishViro_1_0:
                    default:
                        publishViro = xmlMessage.DeserializeXml<publishViroList>();
                        break;
                }

                if (!publishViro.publishViro.IsNullOrEmpty())
                {
                    foreach (publishViroListPublishViro publishViroItem in publishViro.publishViro)
                    {
                        if (publishViroItem != null)
                        {
                            var items = EnelTwoBeatV1XmlMappingHelper.MapPublishViroData(publishViroItem);
                            interruptionItems.AddRange(items);
                        }
                    }
                }

                return interruptionItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> ParsePublishVvroForInternalCommands(string xmlMessage)
        {
            try
            {
                List<InternalCommandV1> items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishVvro_1_1:
                        publishVvroList1_1 publishVvro1_1 = xmlMessage.DeserializeXml<publishVvroList1_1>();
                        foreach (publishVvroListPublishVvro1_1 publishVvroItem in publishVvro1_1.publishVvro)
                        {
                            InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishVvroOutcome(publishVvroItem, publishVvro1_1);
                            items.Add(item);
                        }
                        break;
                    case EnelTwoBeatQueueKind.PublishVvro_1_0:
                    default:
                        publishVvroList publishVvro = xmlMessage.DeserializeXml<publishVvroList>();
                        foreach (publishVvroListPublishVvro publishVvroItem in publishVvro.publishVvro)
                        {
                            InternalCommandV1 item = EnelTwoBeatV1XmlMappingHelper.MapPublishVvroOutcome(publishVvroItem, publishVvro);
                            items.Add(item);
                        }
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

        public List<ElectricVoltageVariationRawDataV1> ParsePublishVvroForVoltageVariations(string xmlMessage)
        {
            try
            {
                var voltageVariationItems = new List<ElectricVoltageVariationRawDataV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.PublishVvro_1_1:
                        publishVvroList1_1 publishVvro1_1 = xmlMessage.DeserializeXml<publishVvroList1_1>();
                        if (!publishVvro1_1.publishVvro.IsNullOrEmpty())
                        {
                            foreach (publishVvroListPublishVvro1_1 publishVvroItem1_1 in publishVvro1_1.publishVvro)
                            {
                                if (publishVvroItem1_1 != null)
                                {
                                    var items = EnelTwoBeatV1XmlMappingHelper.MapPublishVvroData(publishVvroItem1_1);
                                    voltageVariationItems.AddRange(items);
                                }
                            }
                        }
                        break;
                    case EnelTwoBeatQueueKind.PublishVvro_1_0:
                    default:
                        publishVvroList publishVvro = xmlMessage.DeserializeXml<publishVvroList>();
                        if (!publishVvro.publishVvro.IsNullOrEmpty())
                        {
                            foreach (publishVvroListPublishVvro publishVvroItem in publishVvro.publishVvro)
                            {
                                if (publishVvroItem != null)
                                {
                                    var items = EnelTwoBeatV1XmlMappingHelper.MapPublishVvroData(publishVvroItem);
                                    voltageVariationItems.AddRange(items);
                                }
                            }
                        }
                        break;
                }

                return voltageVariationItems;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalCommandV1> ParseWriteMeterRegistersResponse(string xmlMessage)
        {
            try
            {
                var items = new List<InternalCommandV1>();

                var queueInfo = EnelTwoBeatV1XmlUtils.ValidateReceivedXml(xmlMessage);

                switch (queueInfo.Kind)
                {
                    case EnelTwoBeatQueueKind.WriteMeterRegisters_1_0:
                    default:
                        var writeMeterRegistersResponseData = xmlMessage.DeserializeXml<WriteMeterRegistersResponseData>();
                        items = EnelTwoBeatV1MappingHelper.MapWriteMeterRegistersResponse(writeMeterRegistersResponseData, xmlMessage);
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
    }
}