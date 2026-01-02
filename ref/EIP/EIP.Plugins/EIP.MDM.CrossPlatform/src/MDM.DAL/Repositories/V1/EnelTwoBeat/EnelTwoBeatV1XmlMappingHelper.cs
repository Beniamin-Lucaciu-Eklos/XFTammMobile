using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1XmlMappingHelper
    {
        public const string CommissioningMeterStatusReacheable = "RAG";
        public const string CommissioningMeterStatusUnreacheable = "IRR";
        public const string CommissioningMeterStatusInstalled = "INS";
        public const string CommissioningMeterStatusRemoved = "RIM";

        private static int _defaultSampleFrequency = 15;
        private static DateTime _loadProfileEndDateMaxValue = new DateTime(2099, 1, 1);

        public static string MapXmlRequestMessage(InternalCommandHesV1 request, EnelTwoBeatQueueKind messageVersion, ITrnContext context)
        {
            switch (request.Service)
            {
                case MdmServiceKind.Electric:
                    return MapXmlRequestMessageElectric(request, messageVersion, context);
            }

            throw new TrnNotSupportedException($"Command ({request.CleanId}) for Work Order {request.WorkOrderCode} and Service {request.Service} not mapped yet!");
        }

        public static string MapXmlRequestMessageGrouped(List<InternalCommandHesV1> requests, Guid hesTicketForGroup, EnelTwoBeatQueueKind messageVersion, ITrnContext context)
        {
            switch (requests.First().Service)
            {
                case MdmServiceKind.Electric:
                    return MapXmlRequestMessageElectricGrouped(requests, hesTicketForGroup, messageVersion, context);
            }

            throw new TrnNotSupportedException($"Commands Grouped for Work Order {requests.First().WorkOrderCode} and Service {requests.First().Service} not supported");
        }

        public static string BuildRequestIdentifier(InternalCommandHesV1 requestCommand)
        {
            var requestIdentifier = requestCommand.HesTicket?.ToString() ?? requestCommand.WorkOrder?.RequestId;

            return requestIdentifier;
        }

        public static long BuildNumericRequestIdentifier()
        {
            long requestIdentifier = TrnRandom.Next();
            return requestIdentifier;
        }

        public static string MapXmlRequestMessageElectricGrouped(List<InternalCommandHesV1> commands, Guid hesTicketForGroup, EnelTwoBeatQueueKind messageVersion, ITrnContext context)
        {
            string message = null;
            string code = commands.First().Code;

            switch (code)
            {
                case MdmCommandCode.TotalizersReading:
                case MdmCommandCode.DataReadingTotalizers:
                    switch (messageVersion)
                    {
                        case EnelTwoBeatQueueKind.EnterRRORequest_1_0:
                        default:
                            message = GetEnterRRO_RequestGrouped(commands, hesTicketForGroup, context);
                            break;
                    }
                    break;
                default:
                    throw new TrnNotSupportedException($"Commands Grouped for Work Order {commands.First().WorkOrderCode} and Service {commands.First().Service} not supported");
            }

            return message;
        }

        public static string MapXmlRequestMessageElectric(InternalCommandHesV1 command, EnelTwoBeatQueueKind messageVersion, ITrnContext context)
        {
            string message = null;

            switch (command.Code)
            {
                case MdmCommandCode.AddDeviceToHes:
                    {
                        AddDeviceToHesElectricCommandContentExtendedV1 addRequest = command.Content.DeserializeJson<AddDeviceToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_4:
                                message = GetEnterMeter_Install_Request1_4(command, addRequest);
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_3:
                                message = GetEnterMeter_Install_Request1_3(command, addRequest);
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_0:
                            default:
                                message = GetEnterMeter_Install_Request(command, addRequest);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateDeviceToHes:
                    {
                        UpdateDeviceToHesElectricCommandContentExtendedV1 updateRequest = command.Content.DeserializeJson<UpdateDeviceToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_4:
                                message = GetEnterMeter_Update_Request1_4(command, updateRequest);
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_3:
                                message = GetEnterMeter_Update_Request1_3(command, updateRequest);
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_0:
                            default:
                                message = GetEnterMeter_Update_Request(command, updateRequest);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveDeviceFromHes:
                    {
                        RemoveDeviceFromHesElectricCommandContentExtendedV1 dismissRequest = command.Content.DeserializeJson<RemoveDeviceFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_4:
                                message = GetEnterMeter_Dismiss_Request1_4(command, dismissRequest);
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_3:
                                message = GetEnterMeter_Dismiss_Request1_3(command, dismissRequest);
                                break;
                            case EnelTwoBeatQueueKind.EnterMeterRequest_1_0:
                            default:
                                message = GetEnterMeter_Dismiss_Request(command, dismissRequest);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.ContractDataVariations:
                    {
                        WorkOrderContractDataVariationsElectricContentExtendedV1 vdc = command.Content.DeserializeJson<WorkOrderContractDataVariationsElectricContentExtendedV1>(context);
                        switch (vdc.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_VDC_Request(command, vdc);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_VDC_Request_2G(command, vdc);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AccountTransfer:
                    {
                        WorkOrderAccountTransferElectricContentExtendedV1 vol = command.Content.DeserializeJson<WorkOrderAccountTransferElectricContentExtendedV1>(context);
                        switch (vol.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_VOL_Request(command, vol);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_VOL_Request_2G(command, vol);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.TotalizersReading:
                case MdmCommandCode.DataReadingTotalizers:
                    {
                        if (command.WorkOrderCode == MdmInternalWorkOrderCode.DeviceDataReading)
                        {
                            var dataReading = command.Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);
                            switch (dataReading.Code)
                            {
                                case MdmDataReadingCode.Totalizers:
                                    {
                                        if (dataReading.Criteria == MdmDataReadingFilterMode.Current)
                                        {
                                            switch (dataReading.ExecutionStrategyCode)
                                            {
                                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                                                default:
                                                    message = GetEnterCMO_LPC_Request_2G(command, dataReading);
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            switch (dataReading.ExecutionStrategyCode)
                                            {
                                                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                                                default:
                                                    message = GetEnterCMO_LPP_Request_2G(command, dataReading);
                                                    break;
                                            }
                                        }
                                    }
                                    break;

                                default:
                                    throw new TrnNotSupportedException($"Command ({command.CleanId}) with Code {command.Code} - Work Order Code {command.WorkOrderCode} - Specialized Code {dataReading.Code} for Service {command.Service} not mapped yet!");

                            }
                        }
                        else
                        {
                            var dataReading = command.Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);
                            switch (messageVersion)
                            {
                                case EnelTwoBeatQueueKind.EnterRRORequest_1_0:
                                default:
                                    message = GetEnterRRO_Request(command, dataReading, context);
                                    break;
                            }
                        }
                    }
                    break;

                case MdmCommandCode.LoadProfileReprogramming:
                    {
                        LoadProfileReprogrammingElectricCommandContentExtendedV1 loadCommand = command.Content.DeserializeJson<LoadProfileReprogrammingElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLPRequest_1_0:
                            default:
                                message = GetEnter_LoadProfile_Request(command, loadCommand);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.MeasurementReprogramming:
                    {
                        MeasurementReprogrammingElectricCommandContentExtendedV1 measurementsCommand = command.Content.DeserializeJson<MeasurementReprogrammingElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLPRequest_1_0:
                            default:
                                message = GetEnter_LoadProfile_and_DailyClosure_Request(command, measurementsCommand);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.DeviceReprogramming:
                    {
                        DeviceReprogrammingElectricCommandContentExtendedV1 rip = command.Content.DeserializeJson<DeviceReprogrammingElectricCommandContentExtendedV1>(context);
                        switch (rip.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_RIP_Request(command, rip);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_RIP_Request_2G(command, rip);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyActivation:
                    {
                        WorkOrderSupplyActivationElectricContentExtendedV1 att = command.Content.DeserializeJson<WorkOrderSupplyActivationElectricContentExtendedV1>(context);
                        switch (att.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_ATT_Request(command, att);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_ATT_Request_2G(command, att);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyActivationPostArrearage:
                    {
                        WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 apm = command.Content.DeserializeJson<WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1>(context);
                        switch (apm.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_APM_Request(command, apm);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_APM_Request_2G(command, apm);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyDisconnection:
                    {
                        WorkOrderSupplyDisconnectionElectricContentExtendedV1 dis = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentExtendedV1>(context);
                        switch (dis.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_DIS_Request(command, dis);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_DIS_Request_2G(command, dis);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyDisconnectionForArrearage:
                    {
                        WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 dpm = command.Content.DeserializeJson<WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1>(context);
                        switch (dpm.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_DPM_Request(command, dpm);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_DPM_Request_2G(command, dpm);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.SupplyReductionForArrearage:
                    {
                        WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 rpm = command.Content.DeserializeJson<WorkOrderSupplyReductionForArrearageElectricContentExtendedV1>(context);
                        switch (rpm.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_RPM_Request(command, rpm);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_RPM_Request_2G(command, rpm);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                    {
                        DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 rcl = command.Content.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1>(context);
                        switch (rcl.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_RCL_Request(command, rcl);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_RCL_Request_2G(command, rcl);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.DeviceDisplayReprogramming:
                    {
                        DeviceDisplayReprogrammingElectricCommandContentExtendedV1 rcd = command.Content.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentExtendedV1>(context);
                        switch (rcd.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                                message = GetEnterCMO_RCD_Request(command, rcd);
                                break;

                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_RCD_Request_2G(command, rcd);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AddSubstationToHes:
                    {
                        var addLvs = command.Content.DeserializeJson<AddSubstationToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Insert_Lvs_Request1_2(command, addLvs);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Insert_Lvs_Request(command, addLvs);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.UpdateSubstationToHes:
                    {
                        var updLvs = command.Content.DeserializeJson<UpdateSubstationToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Update_Lvs_Request1_2(command, updLvs);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Update_Lvs_Request(command, updLvs);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveSubstationFromHes:
                    {
                        var remLvs = command.Content.DeserializeJson<RemoveSubstationFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Remove_Lvs_Request1_2(command, remLvs);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Remove_Lvs_Request(command, remLvs);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AddTransformerToHes:
                    {
                        var addLvt = command.Content.DeserializeJson<AddTransformerToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Insert_Lvt_Request1_2(command, addLvt);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Insert_Lvt_Request(command, addLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveTransformerFromHes:
                    {
                        var remLvt = command.Content.DeserializeJson<RemoveTransformerFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Remove_Lvt_Request1_2(command, remLvt);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Remove_Lvt_Request(command, remLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                    {
                        var addSpLvt = command.Content.DeserializeJson<AddSupplyPointToTransformerLinkToHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Insert_SupplyPoint_Lvt_Request1_2(command, addSpLvt);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Insert_SupplyPoint_Lvt_Request(command, addSpLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                    {
                        var remSpLvt = command.Content.DeserializeJson<RemoveSupplyPointToTransformerLinkFromHesElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_2:
                                message = GetEnterLVN_Remove_SupplyPoint_Lvt_Request1_2(command, remSpLvt);
                                break;
                            case EnelTwoBeatQueueKind.EnterLVNRequest_1_1:
                            default:
                                message = GetEnterLVN_Remove_SupplyPoint_Lvt_Request(command, remSpLvt);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.InterruptionsReading:
                    {
                        var interRea = command.Content.DeserializeJson<InterruptionsReadingElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterViroRequest_1_0:
                            default:
                                message = GetEnterViro_Request(command, interRea);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.VoltageVariationsReading:
                    {
                        var vvarRea = command.Content.DeserializeJson<VoltageVariationsReadingElectricCommandContentExtendedV1>(context);
                        switch (messageVersion)
                        {
                            case EnelTwoBeatQueueKind.EnterVvroRequest_1_2:
                                message = GetEnterVvro_Request1_2(command, vvarRea);
                                break;
                            case EnelTwoBeatQueueKind.EnterVvroRequest_1_0:
                                message = GetEnterVvro_Request(command, vvarRea);
                                break;
                            case EnelTwoBeatQueueKind.EnterVvroRequest_1_1:
                            default:
                                message = GetEnterVvro_Request1_1(command, vvarRea);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.Cancellation:
                    {
                        var canc = command.Content.DeserializeJson<CancellationCommandContentExtendedV1>(context);
                        message = GetEnterCMO_Cancellation_Request_2G(command, canc);
                    }
                    break;

                case MdmCommandCode.TariffReprogramming:
                    {
                        var rct = command.Content.DeserializeJson<TariffReprogrammingElectricCommandContentExtendedV1>(context);
                        switch (rct.ExecutionStrategyCode)
                        {
                            case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                            default:
                                message = GetEnterCMO_RCT_Request_2G(command, rct);
                                break;
                        }
                    }
                    break;

                case MdmCommandCode.EndDeviceConfiguration:
                    {
                        var edc = command.Content.DeserializeJson<WorkOrderEndDeviceConfigurationElectricContentExtendedV1>(context);
                        message = GetWriteMeterRegisters(command, edc);
                    }
                    break;

                default:
                    throw new TrnNotSupportedException($"Command ({command.CleanId}) with Code {command.Code} for Service {command.Service} not mapped yet!");
            }

            return message;
        }

        public static List<InternalQuarterHourLoadProfileRawDataV1> MapPublishLp(publishLpListPublishLp publishLp, TrnTimeZone timeZone)
        {
            var timeZoneInfo = TrnDateTimeHelper.GetTimeZoneInfo(timeZone);

            List<InternalQuarterHourLoadProfileRawDataV1> loadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();

            // TODO(Gabriele): fields to be mapped...currently not mapped
            // publishLp.dataValidation
            // publishLp.meterLastSampleDate
            // publishLp.result
            // publishLp.ssSnapshotSpecified && publishLp.ssSnapshot

            foreach (publishLpListPublishLpPublishLpSamples lpSample in publishLp.publishLpSamples)
            {
                // sample data:
                // sample separator: dollar char "$"
                // values separator: pipe char "|", divides quarterly-hour samples with control bit (0=ok, 1=sample not valid, others to be mapped)
                // 133|0$121|0$120|0$126|0$133|0$122|0$122|0$134|0$123|0$123|0$129|0$134|0$123|0$125|0$136|0$124|0$125|0$128|0$129|0$123|0$122|0$133|0$121|0$121|0$124|0$129|0$120|0$119|0$239|0$152|0$47|0$15|0$12|0$35|0$8|0$50|0$4|0$4|0$15|0$3|0$4|0$13|0$4|0$4|0$11|0$7|0$4|0$8|0$10|0$3|0$5|0$14|0$3|0$3|0$16|0$3|0$3|0$12|0$7|0$3|0$24|0$35|0$25|0$45|0$29|0$22|0$66|0$43|0$20|0$10|0$99|0$5|0$10|0$14|0$30|0$33|0$44|0$31|0$8|0$15|0$4|0$3|0$7|0$13|0$9|0$13|0$18|0$30|0$85|0$194|0$146|0$143|0$139|0$119|0$122|0$157|0

                InternalQuarterHourLoadProfileRawDataV1 loadProfile = new InternalQuarterHourLoadProfileRawDataV1()
                {
                    Timestamp = lpSample.sampleDate,
                    Values = MapLoadProfileSamplesForValues(lpSample, lpSample.sampleDate, timeZoneInfo),
                    Checks = MapLoadProfileSamplesForChecks(lpSample, lpSample.sampleDate, timeZoneInfo)
                };

                loadProfiles.Add(loadProfile);
            }

            loadProfiles.ForEach(l =>
            {
                l.DeviceSerialNumber = publishLp.meterSerialNumber;
                l.Source = MdmExternalDataSource.Hes;
                l.PhysicalQuantity = MamMdmQuarterHourLoadProfileMeasureType(publishLp.energyType);
                l.TimeZone = timeZone;
                l.ReceivingDate = DateTime.Now; //publishLp.readDate;
            });

            return loadProfiles;
        }

        private static double?[] MapLoadProfileSamplesForValues(publishLpListPublishLpPublishLpSamples lpSample, DateTime samplesDate, TimeZoneInfo timeZoneInfo)
        {
            bool isDaylightSavingsTransitionStartDay = samplesDate.IsDaylightSavingsTransitionStartDay(timeZoneInfo);

            bool isDaylightSavingsTransitionEndDay = samplesDate.IsDaylightSavingsTransitionEndDay(timeZoneInfo);

            string[] lpSampleItems = lpSample.sampleValues.Split('$');

            double?[] items = new double?[lpSampleItems.Length];

            for (int i = 0; i < lpSampleItems.Length; i++)
            {
                string[] lpSampleValidityAndValue = lpSampleItems[i].Split('|');
                double tmpSampleValue;
                items[i] = double.TryParse(lpSampleValidityAndValue[0], out tmpSampleValue) ? tmpSampleValue : (double?)null;
            }

            if (isDaylightSavingsTransitionStartDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionStartDay(items);
            else if (isDaylightSavingsTransitionEndDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionEndDay(items);

            return items;
        }

        private static double?[] ApplySamplesShiftForDaylightSavingsTransitionStartDay(double?[] items)
        {
            double?[] shiftedItems = new double?[items.Length + 4];

            for (int i = 0; i < items.Length; i++)
            {
                int indexForShift = i;

                if (i >= 8)
                    indexForShift += 4;

                shiftedItems[indexForShift] = items[i];
            }

            return shiftedItems;
        }

        private static double?[] ApplySamplesShiftForDaylightSavingsTransitionEndDay(double?[] items)
        {
            double?[] shiftedItems = new double?[items.Length];
            double?[] itemsOf25thHour = new double?[4];

            for (int i = 0; i < 12; i++)
            {
                shiftedItems[i] = items[i];
            }

            // repeated hour between 02:00 AM and 03:00 AM shifted at 25th hour
            itemsOf25thHour[0] = items[12];
            itemsOf25thHour[1] = items[13];
            itemsOf25thHour[2] = items[14];
            itemsOf25thHour[3] = items[15];

            for (int i = 12; i < 96; i++)
            {
                shiftedItems[i] = items[i + 4];
            }

            shiftedItems[96] = itemsOf25thHour[0];
            shiftedItems[97] = itemsOf25thHour[1];
            shiftedItems[98] = itemsOf25thHour[2];
            shiftedItems[99] = itemsOf25thHour[3];

            return shiftedItems;
        }

        private static MdmLoadProfileValidityRawData?[] MapLoadProfileSamplesForChecks(publishLpListPublishLpPublishLpSamples lpSample, DateTime samplesDate, TimeZoneInfo timeZoneInfo)
        {
            bool isDaylightSavingsTransitionStartDay = samplesDate.IsDaylightSavingsTransitionStartDay(timeZoneInfo);

            bool isDaylightSavingsTransitionEndDay = samplesDate.IsDaylightSavingsTransitionEndDay(timeZoneInfo);

            string[] lpSampleItems = lpSample.sampleValues.Split('$');

            MdmLoadProfileValidityRawData?[] items = new MdmLoadProfileValidityRawData?[lpSampleItems.Length];

            for (int i = 0; i < lpSampleItems.Length; i++)
            {
                string[] lpSampleValidityAndValue = lpSampleItems[i].Split('|');
                items[i] = MapLpSampleValidity(lpSampleValidityAndValue[1]);
            }

            if (isDaylightSavingsTransitionStartDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionStartDay(items);
            else if (isDaylightSavingsTransitionEndDay)
                items = ApplySamplesShiftForDaylightSavingsTransitionEndDay(items);

            return items;
        }

        private static MdmLoadProfileValidityRawData?[] ApplySamplesShiftForDaylightSavingsTransitionStartDay(MdmLoadProfileValidityRawData?[] items)
        {
            MdmLoadProfileValidityRawData?[] shiftedItems = new MdmLoadProfileValidityRawData?[items.Length + 4];

            for (int i = 0; i < items.Length; i++)
            {
                int indexForShift = i;

                // samples between 02:00 AM and 03:00 AM
                if (i >= 8 && i <= 11)
                    shiftedItems[i] = MdmLoadProfileValidityRawData.Null;

                if (i >= 8)
                    indexForShift += 4;

                shiftedItems[indexForShift] = items[i];
            }

            return shiftedItems;
        }

        private static MdmLoadProfileValidityRawData?[] ApplySamplesShiftForDaylightSavingsTransitionEndDay(MdmLoadProfileValidityRawData?[] items)
        {
            MdmLoadProfileValidityRawData?[] shiftedItems = new MdmLoadProfileValidityRawData?[items.Length];
            MdmLoadProfileValidityRawData?[] itemsOf25thHour = new MdmLoadProfileValidityRawData?[4];

            for (int i = 0; i < 12; i++)
            {
                shiftedItems[i] = items[i];
            }

            // repeated hour between 02:00 AM and 03:00 AM shifted at 25th hour
            itemsOf25thHour[0] = items[12];
            itemsOf25thHour[1] = items[13];
            itemsOf25thHour[2] = items[14];
            itemsOf25thHour[3] = items[15];

            for (int i = 12; i < 96; i++)
            {
                shiftedItems[i] = items[i + 4];
            }

            shiftedItems[96] = itemsOf25thHour[0];
            shiftedItems[97] = itemsOf25thHour[1];
            shiftedItems[98] = itemsOf25thHour[2];
            shiftedItems[99] = itemsOf25thHour[3];

            return shiftedItems;
        }

        /// <remarks>
        /// ref: "CONFIGURAZIONE CORRETTA BIT DI CONTROLLO CURVE DI CARICO", 11/12/2019 13:21
        /// 0 : tutto ok
        /// 1: interruzione inferiore a 1 minuto
        /// 2: interruzione superiore a 1 minuto
        /// 3: campione non valido
        /// </remarks>
        public static MdmLoadProfileValidityRawData MapLpSampleValidity(string lpSampleValidity)
        {
            switch (lpSampleValidity)
            {
                case "0":
                    return MdmLoadProfileValidityRawData.Ok;
                case "1":
                    return MdmLoadProfileValidityRawData.OutageOfLessThan1Minute;
                case "2":
                    return MdmLoadProfileValidityRawData.OutageLongerThan1Minute;
                case "3":
                    return MdmLoadProfileValidityRawData.Invalid;
                default:
                    return MdmLoadProfileValidityRawData.Null;
            }
        }

        private static MdmQuarterHourLoadProfileMeasureType MamMdmQuarterHourLoadProfileMeasureType(publishLpListPublishLpEnergyType energyType)
        {
            switch (energyType)
            {
                case publishLpListPublishLpEnergyType.A1:
                    return MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import;
                case publishLpListPublishLpEnergyType.A2:
                    return MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export;
                case publishLpListPublishLpEnergyType.R1:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import;
                case publishLpListPublishLpEnergyType.R2:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export;
                case publishLpListPublishLpEnergyType.R3:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import;
                case publishLpListPublishLpEnergyType.R4:
                    return MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export;
                default:
                    throw new TrnNotSupportedException($"Load Profile Energy Type {energyType} not supported");
            }
        }

        public static List<InternalReadingRawDataV1> MapRroBillingData(string deviceSerialNumber, DateTime samplingDate, publishRroListPublishRroBillingData rroBillingData)
        {
            List<InternalReadingRawDataV1> items = new List<InternalReadingRawDataV1>();

            if (rroBillingData.importedActive != null && (rroBillingData.importedActive.t1Specified || rroBillingData.importedActive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Wit,
                    ValueRate1 = rroBillingData.importedActive.t1 * 1000,
                    ValueRate2 = rroBillingData.importedActive.t2 * 1000,
                    ValueRate3 = rroBillingData.importedActive.t3 * 1000,
                    ValueRate4 = rroBillingData.importedActive.t4 * 1000,
                    ValueRate5 = rroBillingData.importedActive.t5 * 1000,
                    ValueRate6 = rroBillingData.importedActive.t6 * 1000,
                    Value = rroBillingData.importedActive.total * 1000,
                });
            };

            if (rroBillingData.importedReactiveCapacitive != null && (rroBillingData.importedReactiveCapacitive.t1Specified || rroBillingData.importedReactiveCapacitive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_CapReactiveEn_Wit,
                    ValueRate1 = rroBillingData.importedReactiveCapacitive.t1 * 1000,
                    ValueRate2 = rroBillingData.importedReactiveCapacitive.t2 * 1000,
                    ValueRate3 = rroBillingData.importedReactiveCapacitive.t3 * 1000,
                    ValueRate4 = rroBillingData.importedReactiveCapacitive.t4 * 1000,
                    ValueRate5 = rroBillingData.importedReactiveCapacitive.t5 * 1000,
                    ValueRate6 = rroBillingData.importedReactiveCapacitive.t6 * 1000,
                    Value = rroBillingData.importedReactiveCapacitive.total * 1000,
                });
            };

            if (rroBillingData.importedReactiveInductive != null && (rroBillingData.importedReactiveInductive.t1Specified || rroBillingData.importedReactiveInductive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                    ValueRate1 = rroBillingData.importedReactiveInductive.t1 * 1000,
                    ValueRate2 = rroBillingData.importedReactiveInductive.t2 * 1000,
                    ValueRate3 = rroBillingData.importedReactiveInductive.t3 * 1000,
                    ValueRate4 = rroBillingData.importedReactiveInductive.t4 * 1000,
                    ValueRate5 = rroBillingData.importedReactiveInductive.t5 * 1000,
                    ValueRate6 = rroBillingData.importedReactiveInductive.t6 * 1000,
                    Value = rroBillingData.importedReactiveInductive.total * 1000,
                });
            };

            if (rroBillingData.exportedActive != null && (rroBillingData.exportedActive.t1Specified || rroBillingData.exportedActive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_EnActive_Exc,
                    ValueRate1 = rroBillingData.exportedActive.t1 * 1000,
                    ValueRate2 = rroBillingData.exportedActive.t2 * 1000,
                    ValueRate3 = rroBillingData.exportedActive.t3 * 1000,
                    ValueRate4 = rroBillingData.exportedActive.t4 * 1000,
                    ValueRate5 = rroBillingData.exportedActive.t5 * 1000,
                    ValueRate6 = rroBillingData.exportedActive.t6 * 1000,
                    Value = rroBillingData.exportedActive.total * 1000,
                });
            };

            if (rroBillingData.exportedReactiveCapacitive != null && (rroBillingData.exportedReactiveCapacitive.t1Specified || rroBillingData.exportedReactiveCapacitive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_CapReactiveEn_Exc,
                    ValueRate1 = rroBillingData.exportedReactiveCapacitive.t1 * 1000,
                    ValueRate2 = rroBillingData.exportedReactiveCapacitive.t2 * 1000,
                    ValueRate3 = rroBillingData.exportedReactiveCapacitive.t3 * 1000,
                    ValueRate4 = rroBillingData.exportedReactiveCapacitive.t4 * 1000,
                    ValueRate5 = rroBillingData.exportedReactiveCapacitive.t5 * 1000,
                    ValueRate6 = rroBillingData.exportedReactiveCapacitive.t6 * 1000,
                    Value = rroBillingData.exportedReactiveCapacitive.total * 1000,
                });
            };

            if (rroBillingData.exportedReactiveInductive != null && (rroBillingData.exportedReactiveInductive.t1Specified || rroBillingData.exportedReactiveInductive.totalSpecified))
            {
                items.Add(new InternalReadingRawDataV1()
                {
                    PhysicalQuantity = MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                    ValueRate1 = rroBillingData.exportedReactiveInductive.t1 * 1000,
                    ValueRate2 = rroBillingData.exportedReactiveInductive.t2 * 1000,
                    ValueRate3 = rroBillingData.exportedReactiveInductive.t3 * 1000,
                    ValueRate4 = rroBillingData.exportedReactiveInductive.t4 * 1000,
                    ValueRate5 = rroBillingData.exportedReactiveInductive.t5 * 1000,
                    ValueRate6 = rroBillingData.exportedReactiveInductive.t6 * 1000,
                    Value = rroBillingData.exportedReactiveInductive.total * 1000,
                });
            };

            if (rroBillingData.importedMaxPower != null)
            {
                if (rroBillingData.importedMaxPower.t1Specified || rroBillingData.importedMaxPower.t2Specified || rroBillingData.importedMaxPower.t3Specified || rroBillingData.importedMaxPower.t4Specified || rroBillingData.importedMaxPower.t5Specified || rroBillingData.importedMaxPower.t6Specified || rroBillingData.importedMaxPower.maxSpecified)
                {
                    var item = new InternalReadingRawDataV1()
                    {
                        PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Wit,
                        ValueRate1 = rroBillingData.importedMaxPower.t1 * 1000,
                        ValueRate2 = rroBillingData.importedMaxPower.t2 * 1000,
                        ValueRate3 = rroBillingData.importedMaxPower.t3 * 1000,
                        ValueRate4 = rroBillingData.importedMaxPower.t4 * 1000,
                        ValueRate5 = rroBillingData.importedMaxPower.t5 * 1000,
                        ValueRate6 = rroBillingData.importedMaxPower.t6 * 1000,
                        Value = rroBillingData.importedMaxPower.max * 1000,
                    };
                    if (item.Value == 0)
                        item.Value = ReadingsExtensions.ComputeMaxValue(item.ValueRate1, item.ValueRate2, item.ValueRate3, item.ValueRate4, item.ValueRate5, item.ValueRate6);

                    items.Add(item);
                }
            }

            if (rroBillingData.exportedMaxPower != null)
            {
                if (rroBillingData.exportedMaxPower.t1Specified || rroBillingData.exportedMaxPower.t2Specified || rroBillingData.exportedMaxPower.t3Specified || rroBillingData.exportedMaxPower.t4Specified || rroBillingData.exportedMaxPower.t5Specified || rroBillingData.exportedMaxPower.t6Specified || rroBillingData.exportedMaxPower.maxSpecified)
                {
                    var item = new InternalReadingRawDataV1()
                    {
                        PhysicalQuantity = MdmReadingMeasureType.PeakPower_Active_Exc,
                        ValueRate1 = rroBillingData.exportedMaxPower.t1 * 1000,
                        ValueRate2 = rroBillingData.exportedMaxPower.t2 * 1000,
                        ValueRate3 = rroBillingData.exportedMaxPower.t3 * 1000,
                        ValueRate4 = rroBillingData.exportedMaxPower.t4 * 1000,
                        ValueRate5 = rroBillingData.exportedMaxPower.t5 * 1000,
                        ValueRate6 = rroBillingData.exportedMaxPower.t6 * 1000,
                        Value = rroBillingData.exportedMaxPower.max * 1000,
                    };
                    if (item.Value == 0)
                        item.Value = ReadingsExtensions.ComputeMaxValue(item.ValueRate1, item.ValueRate2, item.ValueRate3, item.ValueRate4, item.ValueRate5, item.ValueRate6);

                    items.Add(item);
                }
            }

            items.ForEach(i =>
            {
                i.DeviceSerialNumber = deviceSerialNumber;
                i.RemoteReadingId = MdmConstants.DefaultRemoteReadingId;
                i.Source = MdmExternalDataSource.Hes;
                i.ValidationStatus = MdmReadingValidity.Ok;
                i.ReadingType = MdmReadingType.BillingPeriod;
                i.Origin = MdmReadingOrigin.DataReading;
                i.Timestamp = rroBillingData.billingDate;
            });

            return items;
        }

        private static MdmReadingValidity MapRroValidationStatus(bool dataValidationSpecified, publishRroListPublishRroBillingDataDataValidation dataValidation)
        {
            // if not specified, assuming Rro Billing Data valid
            if (dataValidationSpecified == false)
                return MdmReadingValidity.Ok;

            switch (dataValidation)
            {
                case publishRroListPublishRroBillingDataDataValidation.A:
                    return MdmReadingValidity.Ok;
                case publishRroListPublishRroBillingDataDataValidation.L:
                case publishRroListPublishRroBillingDataDataValidation.N:
                case publishRroListPublishRroBillingDataDataValidation.P:
                    return MdmReadingValidity.Invalid;
                default:
                    throw new TrnNotSupportedException($"publishRroListPublishRroBillingDataDataValidation \"{dataValidation}\" not supported");
            }
        }

        public static InternalCommandV1 MapPublishRroOutcome(publishRroListPublishRro publishRroItem, publishRroList publishRroContent)
        {
            Guid tempHesTkt;

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishRroItem.replyId, out tempHesTkt) ? Guid.Parse(publishRroItem.replyId) : (Guid?)null,
                ExecutionDate = publishRroItem.timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishRRO,
                    Raw = publishRroContent.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishRroItem.result, publishRroItem.status)
            };

            if (!publishRroItem.errorCode.IsNullOrWhiteSpace() || !publishRroItem.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishRroItem.errorCode, publishRroItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        public static InternalCommandRawDataV1 MapPublishRroOutcomeForInternalCommandRawData(publishRroListPublishRro publishRroItem, publishRroList publishRroContent)
        {
            Guid tempHesTkt;

            InternalCommandRawDataV1 item = new InternalCommandRawDataV1()
            {
                HesTicket = Guid.Parse(publishRroItem.replyId),
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishRRO,
                    Raw = publishRroContent.SerializeAsXml(Encoding.UTF8),
                },
                HesTicketForGroup = Guid.TryParse(publishRroContent.responseListIdentifier, out tempHesTkt) ? Guid.Parse(publishRroContent.responseListIdentifier) : (Guid?)null,
            };

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(publishRroListPublishRroResult result, publishRroListPublishRroStatus status)
        {
            switch (result)
            {
                case publishRroListPublishRroResult.OK:
                    switch (status)
                    {
                        case publishRroListPublishRroStatus.EXE:
                            return MdmCommandStatus.Completed;
                        case publishRroListPublishRroStatus.ERR:
                            return MdmCommandStatus.Failed;
                        default:
                            throw new TrnNotSupportedException($"publishRroListPublishRroStatus \"{result}\" not supported");
                    }

                case publishRroListPublishRroResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"publishRroListPublishRroResult \"{result}\" not supported");
            }
        }

        public static InternalCommandV1 MapPublishCommissioningOutcome(publishCommissioningListPublishCommissioning publishCommissioningItem, publishCommissioningList publishCommissioningContent)
        {
            Guid tempHesTkt;

            // Gabriele: create Work Order Log item only for RAG (feedback for Enter Meter)
            if (MapCommissioningMeterStatusToMdmSupplyPointCommissioningStatus(publishCommissioningItem.meterStatus) != MdmSupplyPointCommissioningStatus.Reachable)
            {
                return null;
            }

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishCommissioningItem.replyId, out tempHesTkt) ? Guid.Parse(publishCommissioningItem.replyId) : (Guid?)null,
                ExecutionDate = publishCommissioningItem.timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCommissioning,
                    Raw = publishCommissioningContent.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishCommissioningItem.result)
            };

            if (!publishCommissioningItem.errorCode.IsNullOrWhiteSpace() || !publishCommissioningItem.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishCommissioningItem.errorCode, publishCommissioningItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        public static InternalCommandV1 MapPublishCommissioningOutcome(publishCommissioningListPublishCommissioning1 publishCommissioningItem, publishCommissioningList1 publishCommissioningContent)
        {
            Guid tempHesTkt;

            // Gabriele: create Work Order Log item only for RAG (feedback for Enter Meter)
            if (MapCommissioningMeterStatusToMdmSupplyPointCommissioningStatus(publishCommissioningItem.meterStatus) != MdmSupplyPointCommissioningStatus.Reachable)
            {
                return null;
            }

            InternalCommandV1 item = new InternalCommandV1()
            {
                HesTicket = Guid.TryParse(publishCommissioningItem.replyId, out tempHesTkt) ? Guid.Parse(publishCommissioningItem.replyId) : (Guid?)null,
                ExecutionDate = publishCommissioningItem.timestamp,
                OutcomeDate = DateTime.Now,
                OutcomeContent = new CommandOutcomeContentV1()
                {
                    Source = MdmCommandOutcomeSource.EnelTwoBeatPublishCommissioning,
                    Raw = publishCommissioningContent.SerializeAsXml(Encoding.UTF8),
                },
                Status = MapMdmCommandStatus(publishCommissioningItem.result)
            };

            if (!publishCommissioningItem.errorCode.IsNullOrWhiteSpace() || !publishCommissioningItem.errorReason.IsNullOrWhiteSpace())
            {
                item.FailureInfo = new CommandFailureInfoV1()
                {
                    Code = MdmCommandErrorCode.GenericError,
                    Message = new string[] { publishCommissioningItem.errorCode, publishCommissioningItem.errorReason }.SafeJoin(TrnSeparators.ValuesSeparator)
                };
            }

            return item;
        }

        private static MdmCommandStatus MapMdmCommandStatus(publishCommissioningListPublishCommissioningResult result)
        {
            switch (result)
            {
                case publishCommissioningListPublishCommissioningResult.OK:
                    return MdmCommandStatus.Completed;
                case publishCommissioningListPublishCommissioningResult.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"publishCommissioningListPublishCommissioningResult \"{result}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(publishCommissioningListPublishCommissioningResult1 result)
        {
            switch (result)
            {
                case publishCommissioningListPublishCommissioningResult1.OK:
                    return MdmCommandStatus.Completed;
                case publishCommissioningListPublishCommissioningResult1.FAILED:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"publishCommissioningListPublishCommissioningResult1_1 \"{result}\" not supported");
            }
        }

        private static string GetEnterMeter_Install_Request(InternalCommandHesV1 command, AddDeviceToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterInsReq = new installMeterRequest();

            enterMeterInsReq.requestId = requestIdentifier;
            enterMeterInsReq.company = requestContent.CompanyCode;
            enterMeterInsReq.meterSerialNumber = requestContent.DeviceSerialNumber ?? command.DeviceSerialNumber;
            enterMeterInsReq.supplyPointId = command.SupplyPointCode;
            enterMeterInsReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterInsReq.adMeter = requestContent.DeviceId;
            enterMeterInsReq.normalStatusWord = requestContent.StatusWord;
            enterMeterInsReq.extendedStatusWord = requestContent.ExtendedStatusWord;
            enterMeterInsReq.tariffCode = requestContent.TariffCode;
            enterMeterInsReq.hwVersion = requestContent.HwVersion;
            enterMeterInsReq.swVersion = requestContent.SwVersion;
            enterMeterInsReq.fixedSwVersion = requestContent.FixedSwVersion;
            enterMeterInsReq.sampleFrequency = (int?)requestContent.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            enterMeterInsReq.calendarCode = requestContent.CalendarCode;
            enterMeterInsReq.interruptibleSpecified = requestContent.DisconnectableSupply.HasValue;
            enterMeterInsReq.interruptible = requestContent.DisconnectableSupply ?? false;
            enterMeterInsReq.meterReadingDay = (int?)requestContent.ReadingDay ?? _defaultMeterReadingDay;
            enterMeterInsReq.meterReadingMonth = (int?)requestContent.ReadingMonth ?? _defaultMeterReadingMonth;
            enterMeterInsReq.meterReadingRecurrence = (int?)requestContent.ReadingRecurrence ?? _defaultMeterReadingRecurrence;
            enterMeterInsReq.bidirectionalFlagSpecified = requestContent.BidirectionalSupply.HasValue;
            enterMeterInsReq.bidirectionalFlag = requestContent.BidirectionalSupply ?? false;
            enterMeterInsReq.geographicalAreaCode = requestContent.GeographicalAreaCode;

            return enterMeterInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Install_Request1_3(InternalCommandHesV1 command, AddDeviceToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterInsReq = new installMeterRequest1_3();

            string meterSerialNumber = requestContent.DeviceSerialNumber.IfNullOrEmpty(() => command.DeviceSerialNumber);

            enterMeterInsReq.requestId = requestIdentifier;
            enterMeterInsReq.company = requestContent.CompanyCode;
            enterMeterInsReq.meterSerialNumber = meterSerialNumber;
            enterMeterInsReq.supplyPointId = command.SupplyPointCode;
            enterMeterInsReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterInsReq.adMeter = requestContent.DeviceId;
            enterMeterInsReq.normalStatusWord = requestContent.StatusWord;

            var extendedStatusWord = $"{requestContent.ExtendedStatusWord}{requestContent.ExtendedStatusWord2}{requestContent.ExtendedStatusWord3}";
            if (!extendedStatusWord.IsNullOrEmpty())
                enterMeterInsReq.extendedStatusWord = extendedStatusWord;

            enterMeterInsReq.tariffCode = requestContent.TariffCode;
            enterMeterInsReq.hwVersion = requestContent.HwVersion;
            enterMeterInsReq.swVersion = requestContent.SwVersion;
            enterMeterInsReq.applicative2SwVersion = requestContent.SwVersion2;
            enterMeterInsReq.fixedSwVersion = requestContent.FixedSwVersion;
            enterMeterInsReq.sampleFrequency = (int?)requestContent.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            enterMeterInsReq.calendarCode = requestContent.CalendarCode;
            enterMeterInsReq.interruptibleSpecified = requestContent.DisconnectableSupply.HasValue;
            enterMeterInsReq.interruptible = requestContent.DisconnectableSupply ?? false;
            enterMeterInsReq.meterReadingDay = (int?)requestContent.ReadingDay ?? _defaultMeterReadingDay;
            enterMeterInsReq.meterReadingMonth = (int?)requestContent.ReadingMonth ?? _defaultMeterReadingMonth;
            enterMeterInsReq.meterReadingRecurrence = (int?)requestContent.ReadingRecurrence ?? _defaultMeterReadingRecurrence;
            enterMeterInsReq.bidirectionalFlagSpecified = requestContent.BidirectionalSupply.HasValue;
            enterMeterInsReq.bidirectionalFlag = requestContent.BidirectionalSupply ?? false;
            enterMeterInsReq.geographicalAreaCode = requestContent.GeographicalAreaCode;

            if (!requestContent.TechnologyCode.IsNullOrWhiteSpace())
            {
                enterMeterInsReq.technologySpecified = true;
                enterMeterInsReq.technology = MapTechnology1_3(requestContent.TechnologyCode);
            }
            else
            {
                enterMeterInsReq.technologySpecified = false;
            }

            if (requestContent.NetworkConnectionKind.HasValue && meterSerialNumber.IsThreePhaseEnelDevice())
                enterMeterInsReq.installationType = MapInstallationType(requestContent.NetworkConnectionKind.Value, requestContent.NetworkVoltageKind);

            return enterMeterInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Install_Request1_4(InternalCommandHesV1 command, AddDeviceToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterInsReq = new installMeterRequest1_4();

            string meterSerialNumber = requestContent.DeviceSerialNumber.IfNullOrEmpty(() => command.DeviceSerialNumber);

            enterMeterInsReq.requestId = requestIdentifier;
            enterMeterInsReq.company = requestContent.CompanyCode;
            enterMeterInsReq.meterSerialNumber = meterSerialNumber;
            enterMeterInsReq.supplyPointId = command.SupplyPointCode;
            enterMeterInsReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterInsReq.adMeter = requestContent.DeviceId;
            enterMeterInsReq.normalStatusWord = requestContent.StatusWord;

            var extendedStatusWord = $"{requestContent.ExtendedStatusWord}{requestContent.ExtendedStatusWord2}{requestContent.ExtendedStatusWord3}";
            if (!extendedStatusWord.IsNullOrEmpty())
                enterMeterInsReq.extendedStatusWord = extendedStatusWord;

            enterMeterInsReq.tariffCode = requestContent.TariffCode;
            enterMeterInsReq.hwVersion = requestContent.HwVersion;
            enterMeterInsReq.swVersion = requestContent.SwVersion;
            enterMeterInsReq.applicative2SwVersion = requestContent.SwVersion2;
            enterMeterInsReq.fixedSwVersion = requestContent.FixedSwVersion;
            enterMeterInsReq.sampleFrequency = (int?)requestContent.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            enterMeterInsReq.calendarCode = requestContent.CalendarCode;
            enterMeterInsReq.interruptibleSpecified = requestContent.DisconnectableSupply.HasValue;
            enterMeterInsReq.interruptible = requestContent.DisconnectableSupply ?? false;
            enterMeterInsReq.meterReadingDay = (int?)requestContent.ReadingDay ?? _defaultMeterReadingDay;
            enterMeterInsReq.meterReadingMonth = (int?)requestContent.ReadingMonth ?? _defaultMeterReadingMonth;
            enterMeterInsReq.meterReadingRecurrence = (int?)requestContent.ReadingRecurrence ?? _defaultMeterReadingRecurrence;
            enterMeterInsReq.bidirectionalFlagSpecified = requestContent.BidirectionalSupply.HasValue;
            enterMeterInsReq.bidirectionalFlag = requestContent.BidirectionalSupply ?? false;
            enterMeterInsReq.geographicalAreaCode = requestContent.GeographicalAreaCode;

            if (!requestContent.TechnologyCode.IsNullOrWhiteSpace())
            {
                enterMeterInsReq.technologySpecified = true;
                enterMeterInsReq.technology = MapTechnology1_4(requestContent.TechnologyCode);
            }
            else
            {
                enterMeterInsReq.technologySpecified = false;
            }

            if (requestContent.NetworkConnectionKind.HasValue && meterSerialNumber.IsThreePhaseEnelDevice())
                enterMeterInsReq.installationType = MapInstallationType(requestContent.NetworkConnectionKind.Value, requestContent.NetworkVoltageKind);

            return enterMeterInsReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Update_Request(InternalCommandHesV1 command, UpdateDeviceToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterUpdReq = new updateMeterRequest();

            enterMeterUpdReq.requestId = requestIdentifier;
            enterMeterUpdReq.company = requestContent.CompanyCode;
            enterMeterUpdReq.meterSerialNumber = command.DeviceSerialNumber;
            enterMeterUpdReq.supplyPointId = command.SupplyPointCode;
            enterMeterUpdReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterUpdReq.normalStatusWord = requestContent.StatusWord;
            enterMeterUpdReq.extendedStatusWord = requestContent.ExtendedStatusWord;
            enterMeterUpdReq.tariffCode = requestContent.TariffCode;
            enterMeterUpdReq.hwVersion = requestContent.HwVersion;
            enterMeterUpdReq.swVersion = requestContent.SwVersion;
            enterMeterUpdReq.fixedSwVersion = requestContent.FixedSwVersion;
            enterMeterUpdReq.sampleFrequency = (int?)requestContent.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            enterMeterUpdReq.calendarCode = requestContent.CalendarCode;
            enterMeterUpdReq.interruptibleSpecified = requestContent.DisconnectableSupply.HasValue;
            enterMeterUpdReq.interruptible = requestContent.DisconnectableSupply ?? false;
            enterMeterUpdReq.meterReadingDay = (int?)requestContent.ReadingDay ?? _defaultMeterReadingDay;
            enterMeterUpdReq.meterReadingMonth = (int?)requestContent.ReadingMonth ?? _defaultMeterReadingMonth;
            enterMeterUpdReq.meterReadingRecurrence = (int?)requestContent.ReadingRecurrence ?? _defaultMeterReadingRecurrence;
            enterMeterUpdReq.bidirectionalFlagSpecified = requestContent.BidirectionalSupply.HasValue;
            enterMeterUpdReq.bidirectionalFlag = requestContent.BidirectionalSupply ?? false;

            return enterMeterUpdReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Update_Request1_3(InternalCommandHesV1 command, UpdateDeviceToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterUpdReq = new updateMeterRequest1_3();

            enterMeterUpdReq.requestId = requestIdentifier;
            enterMeterUpdReq.company = requestContent.CompanyCode;
            enterMeterUpdReq.meterSerialNumber = command.DeviceSerialNumber;
            enterMeterUpdReq.supplyPointId = command.SupplyPointCode;
            enterMeterUpdReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterUpdReq.normalStatusWord = requestContent.StatusWord;

            var extendedStatusWord = $"{requestContent.ExtendedStatusWord}{requestContent.ExtendedStatusWord2}{requestContent.ExtendedStatusWord3}";
            if (!extendedStatusWord.IsNullOrEmpty())
                enterMeterUpdReq.extendedStatusWord = extendedStatusWord;

            enterMeterUpdReq.tariffCode = requestContent.TariffCode;
            enterMeterUpdReq.hwVersion = requestContent.HwVersion;
            enterMeterUpdReq.swVersion = requestContent.SwVersion;
            enterMeterUpdReq.applicative2SwVersion = requestContent.SwVersion2;
            enterMeterUpdReq.fixedSwVersion = requestContent.FixedSwVersion;
            enterMeterUpdReq.sampleFrequency = (int?)requestContent.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            enterMeterUpdReq.calendarCode = requestContent.CalendarCode;
            enterMeterUpdReq.interruptibleSpecified = requestContent.DisconnectableSupply.HasValue;
            enterMeterUpdReq.interruptible = requestContent.DisconnectableSupply ?? false;
            enterMeterUpdReq.meterReadingDay = (int?)requestContent.ReadingDay ?? _defaultMeterReadingDay;
            enterMeterUpdReq.meterReadingMonth = (int?)requestContent.ReadingMonth ?? _defaultMeterReadingMonth;
            enterMeterUpdReq.meterReadingRecurrence = (int?)requestContent.ReadingRecurrence ?? _defaultMeterReadingRecurrence;
            enterMeterUpdReq.bidirectionalFlagSpecified = requestContent.BidirectionalSupply.HasValue;
            enterMeterUpdReq.bidirectionalFlag = requestContent.BidirectionalSupply ?? false;

            if (!requestContent.TechnologyCode.IsNullOrWhiteSpace())
            {
                enterMeterUpdReq.technologySpecified = true;
                enterMeterUpdReq.technology = MapTechnology1_3(requestContent.TechnologyCode);
            }
            else
            {
                enterMeterUpdReq.technologySpecified = false;
            }

            return enterMeterUpdReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Update_Request1_4(InternalCommandHesV1 command, UpdateDeviceToHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterUpdReq = new updateMeterRequest1_4();

            enterMeterUpdReq.requestId = requestIdentifier;
            enterMeterUpdReq.company = requestContent.CompanyCode;
            enterMeterUpdReq.meterSerialNumber = command.DeviceSerialNumber;
            enterMeterUpdReq.supplyPointId = command.SupplyPointCode;
            enterMeterUpdReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterUpdReq.normalStatusWord = requestContent.StatusWord;

            var extendedStatusWord = $"{requestContent.ExtendedStatusWord}{requestContent.ExtendedStatusWord2}{requestContent.ExtendedStatusWord3}";
            if (!extendedStatusWord.IsNullOrEmpty())
                enterMeterUpdReq.extendedStatusWord = extendedStatusWord;

            enterMeterUpdReq.tariffCode = requestContent.TariffCode;
            enterMeterUpdReq.hwVersion = requestContent.HwVersion;
            enterMeterUpdReq.swVersion = requestContent.SwVersion;
            enterMeterUpdReq.applicative2SwVersion = requestContent.SwVersion2;
            enterMeterUpdReq.fixedSwVersion = requestContent.FixedSwVersion;
            enterMeterUpdReq.sampleFrequency = (int?)requestContent.LoadProfileSamplingFrequency ?? _defaultSampleFrequency;
            enterMeterUpdReq.calendarCode = requestContent.CalendarCode;
            enterMeterUpdReq.interruptibleSpecified = requestContent.DisconnectableSupply.HasValue;
            enterMeterUpdReq.interruptible = requestContent.DisconnectableSupply ?? false;
            enterMeterUpdReq.meterReadingDay = (int?)requestContent.ReadingDay ?? _defaultMeterReadingDay;
            enterMeterUpdReq.meterReadingMonth = (int?)requestContent.ReadingMonth ?? _defaultMeterReadingMonth;
            enterMeterUpdReq.meterReadingRecurrence = (int?)requestContent.ReadingRecurrence ?? _defaultMeterReadingRecurrence;
            enterMeterUpdReq.bidirectionalFlagSpecified = requestContent.BidirectionalSupply.HasValue;
            enterMeterUpdReq.bidirectionalFlag = requestContent.BidirectionalSupply ?? false;

            if (!requestContent.TechnologyCode.IsNullOrWhiteSpace())
            {
                enterMeterUpdReq.technologySpecified = true;
                enterMeterUpdReq.technology = MapTechnology1_4(requestContent.TechnologyCode);
            }
            else
            {
                enterMeterUpdReq.technologySpecified = false;
            }

            return enterMeterUpdReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Dismiss_Request(InternalCommandHesV1 command, RemoveDeviceFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterDismissiReq = new removeMeterRequest();

            enterMeterDismissiReq.requestId = requestIdentifier;
            enterMeterDismissiReq.meterSerialNumber = requestContent.DeviceSerialNumber ?? command.DeviceSerialNumber;
            enterMeterDismissiReq.supplyPointId = command.SupplyPointCode;
            enterMeterDismissiReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterDismissiReq.company = requestContent.CompanyCode;

            return enterMeterDismissiReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Dismiss_Request1_3(InternalCommandHesV1 command, RemoveDeviceFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterDismissiReq = new removeMeterRequest1_3();

            enterMeterDismissiReq.requestId = requestIdentifier;
            enterMeterDismissiReq.meterSerialNumber = requestContent.DeviceSerialNumber ?? command.DeviceSerialNumber;
            enterMeterDismissiReq.supplyPointId = command.SupplyPointCode;
            enterMeterDismissiReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterDismissiReq.company = requestContent.CompanyCode;

            return enterMeterDismissiReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterMeter_Dismiss_Request1_4(InternalCommandHesV1 command, RemoveDeviceFromHesElectricCommandContentExtendedV1 requestContent)
        {
            var requestIdentifier = BuildRequestIdentifier(command);

            var enterMeterDismissiReq = new removeMeterRequest1_4();

            enterMeterDismissiReq.requestId = requestIdentifier;
            enterMeterDismissiReq.meterSerialNumber = requestContent.DeviceSerialNumber ?? command.DeviceSerialNumber;
            enterMeterDismissiReq.supplyPointId = command.SupplyPointCode;
            enterMeterDismissiReq.executionDate = requestContent.WorkForceExecutionTimestamp.HasValue ? requestContent.WorkForceExecutionTimestamp.Value : DateTime.Now;
            enterMeterDismissiReq.company = requestContent.CompanyCode;

            enterMeterDismissiReq.normalStatusWord = requestContent.StatusWord;

            var extendedStatusWord = $"{requestContent.ExtendedStatusWord}{requestContent.ExtendedStatusWord2}{requestContent.ExtendedStatusWord3}";
            if (!extendedStatusWord.IsNullOrEmpty())
                enterMeterDismissiReq.extendedStatusWord = extendedStatusWord;

            return enterMeterDismissiReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterRRO_RequestGrouped(List<InternalCommandHesV1> requests, Guid hesTicketForGroup, ITrnContext context)
        {
            enterRroRequestList rroReqList = new enterRroRequestList()
            {
                requestListIdentifier = hesTicketForGroup.ToString(),
            };

            rroReqList.enterRroRequest = new enterRroRequestListEnterRroRequest[requests.Count];

            for (int i = 0; i < requests.Count; i++)
            {
                WorkOrderDataReadingElectricContentExtendedV1 woDrReq = requests[i].Content.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);

                if (rroReqList.company.IsNullOrEmpty() && !woDrReq.CompanyCode.IsNullOrEmpty())
                    rroReqList.company = woDrReq.CompanyCode;

                rroReqList.enterRroRequest[i] = new enterRroRequestListEnterRroRequest()
                {
                    requestId = requests[i].HesTicket?.ToString() ?? requests[i].WorkOrder?.RequestId,
                    itemId = i,
                    supplyPointId = requests[i].SupplyPointCode,
                    meterSerialNumber = requests[i].DeviceSerialNumber,
                    bidirectionalFlagSpecified = true,
                    bidirectionalFlag = MapRroBidirectionalFlag(woDrReq.Sign),
                    startDateSpecified = true,
                    startDate = requests[i].StartDate ?? DateTime.Now,
                    endDate = requests[i].DueDate,
                    readingPeriod = MapRroReadingPeriod(woDrReq, context)
                };
            }

            return rroReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterRRO_Request(InternalCommandHesV1 request, WorkOrderDataReadingElectricContentExtendedV1 woDrReq, ITrnContext context)
        {
            enterRroRequestList rroReqList = new enterRroRequestList()
            {
                company = woDrReq.CompanyCode,
                requestListIdentifier = request.HesTicket?.ToString() ?? request.WorkOrder?.RequestId,
            };

            rroReqList.enterRroRequest = new enterRroRequestListEnterRroRequest[1];

            rroReqList.enterRroRequest[0] = new enterRroRequestListEnterRroRequest()
            {
                requestId = request.HesTicket?.ToString() ?? request.WorkOrder?.RequestId,
                itemId = 0,
                supplyPointId = request.SupplyPointCode,
                meterSerialNumber = request.DeviceSerialNumber,
                bidirectionalFlagSpecified = true,
                bidirectionalFlag = MapRroBidirectionalFlag(woDrReq.Sign),
                startDateSpecified = true,
                startDate = request.StartDate ?? DateTime.Now,
                endDate = request.DueDate,
                readingPeriod = MapRroReadingPeriod(woDrReq, context)
            };

            return rroReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static enterRroRequestListEnterRroRequestReadingPeriod MapRroReadingPeriod(WorkOrderDataReadingElectricContentV1 woDrReq, ITrnContext context)
        {
            switch (woDrReq.Criteria.Value)
            {
                case MdmDataReadingFilterMode.Equal:
                    // Gabriele: currently (1G meters) only 1st day of current month is supported
                    if (woDrReq.Day.Value.Year == DateTime.Now.Year && woDrReq.Day.Value.Month == DateTime.Now.Month && woDrReq.Day.Value.Day == 1)
                    {
                        return enterRroRequestListEnterRroRequestReadingPeriod.Item1;
                    }
                    else
                    {
                        throw new TrnWrongParameterException(context.Resources, MdmProperty.Day.ToKvp(woDrReq.Day.Value));
                    }
                case MdmDataReadingFilterMode.Billing:
                    if (woDrReq.BillingPeriod.HasValue && woDrReq.BillingPeriod.Value == MdmDataReadingBillingPeriod.Last)
                    {
                        return enterRroRequestListEnterRroRequestReadingPeriod.Item1;
                    }
                    else if (woDrReq.BillingPeriod.HasValue && woDrReq.BillingPeriod.Value == MdmDataReadingBillingPeriod.Previous)
                    {
                        return enterRroRequestListEnterRroRequestReadingPeriod.Item2;
                    }
                    else
                    {
                        throw new TrnWrongParameterException(context.Resources, MdmProperty.BillingPeriod.ToKvp(woDrReq.BillingPeriod.Value));
                    }
                default:
                    throw new TrnWrongParameterException(context.Resources, MdmProperty.Criteria.ToKvp(woDrReq.Criteria.Value));
            }
        }

        private static bool MapRroBidirectionalFlag(MdmElectricReadingSign? sign)
        {
            if (!sign.HasValue)
                return true;

            switch (sign.Value)
            {
                case MdmElectricReadingSign.Input:
                    return false;
                case MdmElectricReadingSign.Output:
                default:
                    return true;
            }
        }

        private static string GetEnter_LoadProfile_Request(InternalCommandHesV1 request, LoadProfileReprogrammingElectricCommandContentExtendedV1 woLpReq)
        {
            var requestIdentifier = request.HesTicket?.ToString() ?? request.WorkOrder?.RequestId;

            enterLpRequestList lpReqList = new enterLpRequestList()
            {
                company = woLpReq.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            lpReqList.enterLpRequest = new enterLpRequestListEnterLpRequest[1];

            lpReqList.enterLpRequest[0] = new enterLpRequestListEnterLpRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                supplyPointId = request.SupplyPointCode,
                startDate = woLpReq.StartDate ?? DateTime.Now,
                endDate = woLpReq.EndDate ?? _loadProfileEndDateMaxValue,
                energyType = MapLPRequestEnergyType(woLpReq.Measures).ToArray()
            };

            return lpReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static readonly Dictionary<MdmQuarterHourLoadProfileMeasureType, enterLpRequestListEnterLpRequestEnergyTypeType> LoadProfileMeasureMap = new Dictionary<MdmQuarterHourLoadProfileMeasureType, enterLpRequestListEnterLpRequestEnergyTypeType>()
        {
            { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import, enterLpRequestListEnterLpRequestEnergyTypeType.A1 },
            { MdmQuarterHourLoadProfileMeasureType.Active_Energy_Export, enterLpRequestListEnterLpRequestEnergyTypeType.A2 },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import, enterLpRequestListEnterLpRequestEnergyTypeType.R1 },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Export, enterLpRequestListEnterLpRequestEnergyTypeType.R2 },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import, enterLpRequestListEnterLpRequestEnergyTypeType.R3 },
            { MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Export, enterLpRequestListEnterLpRequestEnergyTypeType.R4 },
        };

        private static readonly Dictionary<MdmReadingMeasureType, enterLpRequestListEnterLpRequestEnergyTypeType> DailyClosureMeasureMap = new Dictionary<MdmReadingMeasureType, enterLpRequestListEnterLpRequestEnergyTypeType>()
        {
            { MdmReadingMeasureType.Tot_EnActive_Wit, enterLpRequestListEnterLpRequestEnergyTypeType.D1 },
            { MdmReadingMeasureType.Tot_IndReactiveEn_Wit, enterLpRequestListEnterLpRequestEnergyTypeType.D2 },
            { MdmReadingMeasureType.Tot_EnActive_Exc, enterLpRequestListEnterLpRequestEnergyTypeType.D3 },
            { MdmReadingMeasureType.Tot_CapReactiveEn_Wit, enterLpRequestListEnterLpRequestEnergyTypeType.D4 },
            { MdmReadingMeasureType.Tot_CapReactiveEn_Exc, enterLpRequestListEnterLpRequestEnergyTypeType.D5 },
            { MdmReadingMeasureType.Tot_IndReactiveEn_Exc, enterLpRequestListEnterLpRequestEnergyTypeType.D6 },
        };

        public static enterLpRequestListEnterLpRequestEnergyTypeType? MapMdmMeasureTypeToLPRequestEnergyType(MdmQuarterHourLoadProfileMeasureType measureType)
        {
            var lpEnergyType = LoadProfileMeasureMap.ContainsKey(measureType) ? LoadProfileMeasureMap[measureType] : (enterLpRequestListEnterLpRequestEnergyTypeType?)null;
            return lpEnergyType;
        }

        public static enterLpRequestListEnterLpRequestEnergyTypeType? MapMdmMeasureTypeToDCRequestEnergyType(MdmReadingMeasureType measureType)
        {
            var dcEnergyType = DailyClosureMeasureMap.ContainsKey(measureType) ? DailyClosureMeasureMap[measureType] : (enterLpRequestListEnterLpRequestEnergyTypeType?)null;
            return dcEnergyType;
        }

        private static IEnumerable<enterLpRequestListEnterLpRequestEnergyType> MapDCRequestEnergyType(List<MdmReadingMeasureType> measures)
        {

            IEnumerable<MdmReadingMeasureType> valuesToMap = (measures == null || measures.Count == 0) ? Enum.GetValues(typeof(MdmReadingMeasureType)).Cast<MdmReadingMeasureType>() : measures;

            var mappedTypes = new List<enterLpRequestListEnterLpRequestEnergyType>();

            valuesToMap.Each(x =>
            {
                var mappedType = MapMdmMeasureTypeToDCRequestEnergyType(x);
                if (mappedType.HasValue)
                    mappedTypes.Add(new enterLpRequestListEnterLpRequestEnergyType() { type = mappedType.Value });
            });

            return mappedTypes;
        }

        private static IEnumerable<enterLpRequestListEnterLpRequestEnergyType> MapLPRequestEnergyType(List<MdmQuarterHourLoadProfileMeasureType> measures)
        {

            IEnumerable<MdmQuarterHourLoadProfileMeasureType> valuesToMap = (measures == null || measures.Count == 0) ? Enum.GetValues(typeof(MdmQuarterHourLoadProfileMeasureType)).Cast<MdmQuarterHourLoadProfileMeasureType>() : measures;

            var mappedTypes = new List<enterLpRequestListEnterLpRequestEnergyType>();

            valuesToMap.Each(x =>
            {
                var mappedType = MapMdmMeasureTypeToLPRequestEnergyType(x);
                if (mappedType.HasValue)
                    mappedTypes.Add(new enterLpRequestListEnterLpRequestEnergyType() { type = mappedType.Value });
            });

            return mappedTypes;
        }

        private static string GetEnter_LoadProfile_and_DailyClosure_Request(InternalCommandHesV1 request, MeasurementReprogrammingElectricCommandContentExtendedV1 woReq)
        {
            var requestIdentifier = request.HesTicket?.ToString() ?? request.WorkOrder?.RequestId;

            enterLpRequestList lpDcReqList = new enterLpRequestList()
            {
                company = woReq.CompanyCode,
                requestListIdentifier = requestIdentifier,
            };

            lpDcReqList.enterLpRequest = new enterLpRequestListEnterLpRequest[1];

            lpDcReqList.enterLpRequest[0] = new enterLpRequestListEnterLpRequest()
            {
                requestId = requestIdentifier,
                itemId = 0,
                supplyPointId = request.SupplyPointCode,
                startDate = MapLpDcStartDate(woReq),
                endDate = MapLpDcEndDate(woReq),
                energyType = MapLpDcRequestEnergyType(woReq).ToArray()
            };

            return lpDcReqList.SerializeAsXml(Encoding.UTF8);
        }

        private static DateTime MapLpDcStartDate(MeasurementReprogrammingElectricCommandContentV1 woReq)
        {
            DateTime startDate = DateTime.Now;

            List<DateTime> startDateItemsFromRequest = new List<DateTime>();

            if (woReq.Kind.Contains(MdmMeasurementReprogrammingKind.LoadProfile) && woReq.LoadProfileReprogramming != null && woReq.LoadProfileReprogramming.StartDate.HasValue)
            {
                startDateItemsFromRequest.Add(woReq.LoadProfileReprogramming.StartDate.Value);
            }

            if (woReq.Kind.Contains(MdmMeasurementReprogrammingKind.DailyClosure) && woReq.DailyClosureReprogramming != null && woReq.DailyClosureReprogramming.StartDate.HasValue)
            {
                startDateItemsFromRequest.Add(woReq.DailyClosureReprogramming.StartDate.Value);
            }

            if (startDateItemsFromRequest.Count > 0)
            {
                startDate = startDateItemsFromRequest.Min();
            }

            return startDate;
        }

        private static DateTime MapLpDcEndDate(MeasurementReprogrammingElectricCommandContentV1 woReq)
        {
            DateTime maxEndDate = _loadProfileEndDateMaxValue;

            List<DateTime> endDateItemsFromRequest = new List<DateTime>();

            if (woReq.Kind.Contains(MdmMeasurementReprogrammingKind.LoadProfile) && woReq.LoadProfileReprogramming != null && woReq.LoadProfileReprogramming.EndDate.HasValue)
            {
                endDateItemsFromRequest.Add(woReq.LoadProfileReprogramming.EndDate.Value);
            }

            if (woReq.Kind.Contains(MdmMeasurementReprogrammingKind.DailyClosure) && woReq.DailyClosureReprogramming != null && woReq.DailyClosureReprogramming.EndDate.HasValue)
            {
                endDateItemsFromRequest.Add(woReq.DailyClosureReprogramming.EndDate.Value);
            }

            if (endDateItemsFromRequest.Count > 0)
            {
                var maxEndDateFromRequest = endDateItemsFromRequest.Max();
                if (maxEndDateFromRequest < maxEndDate)
                    maxEndDate = maxEndDateFromRequest;
            }

            return maxEndDate;
        }

        private static List<enterLpRequestListEnterLpRequestEnergyType> MapLpDcRequestEnergyType(MeasurementReprogrammingElectricCommandContentV1 woReq)
        {
            List<enterLpRequestListEnterLpRequestEnergyType> energyTypeItems = new List<enterLpRequestListEnterLpRequestEnergyType>();

            if (woReq.Kind.Contains(MdmMeasurementReprogrammingKind.LoadProfile) && woReq.LoadProfileReprogramming.Measures?.Count > 0)
            {
                IEnumerable<enterLpRequestListEnterLpRequestEnergyType> energyTypeItemsForLP = MapLPRequestEnergyType(woReq.LoadProfileReprogramming.Measures);
                energyTypeItems.AddRange(energyTypeItemsForLP);
            }

            if (woReq.Kind.Contains(MdmMeasurementReprogrammingKind.DailyClosure) && woReq.DailyClosureReprogramming.Measures?.Count > 0)
            {
                IEnumerable<enterLpRequestListEnterLpRequestEnergyType> energyTypeItemsForDC = MapDCRequestEnergyType(woReq.DailyClosureReprogramming.Measures);
                energyTypeItems.AddRange(energyTypeItemsForDC);
            }

            return energyTypeItems;
        }

        public static DeviceRawDataV1 MapCommissioningDataForDeviceData(publishCommissioningListPublishCommissioning publishCommissioning)
        {
            // rif: "XML PublishCommissioning: campo "Result"" di martedì 14 gennaio 2020 15:34
            // Nella tabella dei parametri salviamo tutti i cambiamenti di stato (RAG, INS, etc) con result OK, i FAILED vengono ignorati

            if (publishCommissioning.result == publishCommissioningListPublishCommissioningResult.FAILED)
                return null;

            DeviceRawDataV1 item = new DeviceRawDataV1()
            {
                RemoteReadingId = "######",
                DeviceSerialNumber = publishCommissioning.meterSerialNumber,
                SupplyPointCode = publishCommissioning.supplyPointId,
                DeviceCommunicationDate = publishCommissioning.timestamp,
                AcquisitionDate = publishCommissioning.commissioningDate,
                Kind = MapCommissioningMeterStatusToDeviceRawDataKind(publishCommissioning.meterStatus),
                RawValue = DeviceRawDataV1MappingHelper.BuildRawReachabilityOrInstallationStatusInfoValue(publishCommissioning.meterStatus, publishCommissioning.commissioningDate, null, null, null),
            };

            return item;
        }

        public static DeviceRawDataV1 MapCommissioning1_1DataForDeviceData(publishCommissioningListPublishCommissioning1 publishCommissioning)
        {
            // rif: "XML PublishCommissioning: campo "Result"" di martedì 14 gennaio 2020 15:34
            // Nella tabella dei parametri salviamo tutti i cambiamenti di stato (RAG, INS, etc) con result OK, i FAILED vengono ignorati

            if (publishCommissioning.result == publishCommissioningListPublishCommissioningResult1.FAILED)
                return null;

            var invertedPhaseFlag = publishCommissioning.invertedPhaseFlagSpecified ? publishCommissioning.invertedPhaseFlag.ToString() : string.Empty;

            DeviceRawDataV1 item = new DeviceRawDataV1()
            {
                RemoteReadingId = "######",
                DeviceSerialNumber = publishCommissioning.meterSerialNumber,
                SupplyPointCode = publishCommissioning.supplyPointId,
                DeviceCommunicationDate = publishCommissioning.timestamp,
                AcquisitionDate = publishCommissioning.commissioningDate,
                Kind = MapCommissioningMeterStatusToDeviceRawDataKind(publishCommissioning.meterStatus),
                RawValue = DeviceRawDataV1MappingHelper.BuildRawReachabilityOrInstallationStatusInfoValue(publishCommissioning.meterStatus, publishCommissioning.commissioningDate, publishCommissioning.lineOfCommunication, invertedPhaseFlag, publishCommissioning.sourceOfCommissioning.ToString()),
            };

            return item;
        }

        private static MdmDeviceRawDataKind MapCommissioningMeterStatusToDeviceRawDataKind(string meterStatus)
        {
            switch (meterStatus)
            {
                case CommissioningMeterStatusInstalled:
                case CommissioningMeterStatusRemoved:
                    return MdmDeviceRawDataKind.InstallationStatus;
                case CommissioningMeterStatusReacheable:
                case CommissioningMeterStatusUnreacheable:
                    return MdmDeviceRawDataKind.ReachabilityStatus;
                default:
                    throw new TrnNotSupportedException($"Enel TB Commissioning meter status {meterStatus} not supported");
            }
        }

        /*
        9.4.1. Meter Inventory Processes
        - INS (Installed)
        - RIM (Removed) 
        - RAG (Reacheable)
        - IRR (Unreacheable)
        */
        private static MdmSupplyPointCommissioningStatus? MapCommissioningMeterStatusToMdmSupplyPointCommissioningStatus(string meterStatus)
        {
            switch (meterStatus)
            {
                case "INS":
                    return MdmSupplyPointCommissioningStatus.Installed;
                case "RIM":
                    return MdmSupplyPointCommissioningStatus.Removed;
                case "RAG":
                    return MdmSupplyPointCommissioningStatus.Reachable;
                case "IRR":
                    return MdmSupplyPointCommissioningStatus.Unreachable;
                default:
                    return null;
            }
        }

        public static List<InternalReadingRawDataV1> MapPublishDC(publishDailyClosureListPublishDailyClosure publishDC)
        {
            List<InternalReadingRawDataV1> items = new List<InternalReadingRawDataV1>();

            foreach (publishDailyClosureListPublishDailyClosureSamples sample in publishDC.samples)
            {
                InternalReadingRawDataV1 reading = MapPublishDCSample(sample, publishDC.energyType);
                items.Add(reading);

                if (sample.idpmdDateSpecified && sample.idpmdSpecified)
                {
                    InternalReadingRawDataV1 maxPower = MapPublishDCForMaxPower(sample, publishDC.energyType);
                    items.Add(maxPower);

                    if (!sample.adpmd.IsNullOrWhiteSpace())
                    {
                        InternalReadingRawDataV1 averageDailyMaxPower = MapPublishDCForAverageMaxPower(sample, publishDC.energyType);
                        items.Add(averageDailyMaxPower);
                    }
                }
            }

            items.ForEach(x =>
            {
                x.DeviceSerialNumber = publishDC.meterSerialNumber;
                x.RemoteReadingId = MdmConstants.DefaultRemoteReadingId;
                x.ReadingType = MdmReadingType.Daily;
                x.Origin = MdmReadingOrigin.Spontaneous;
                x.Source = MdmExternalDataSource.Hes;
                x.ValidationStatus = MapDCValidationStatus(publishDC.dataValidation);
            });

            return items;
        }

        private static MdmReadingValidity MapDCValidationStatus(publishDailyClosureListPublishDailyClosureDataValidation dataValidation)
        {
            switch (dataValidation)
            {
                case publishDailyClosureListPublishDailyClosureDataValidation.A:
                    return MdmReadingValidity.Ok;
                case publishDailyClosureListPublishDailyClosureDataValidation.P:
                case publishDailyClosureListPublishDailyClosureDataValidation.N:
                    return MdmReadingValidity.Invalid;
                default:
                    throw new TrnNotSupportedException($"publishDailyClosureListPublishDailyClosureDataValidation \"{dataValidation}\" not supported");
            }
        }

        private static DateTime NormalizeDailyClosureTimestamp(DateTime rawTimestamp) => rawTimestamp.AddDays(1);

        private static InternalReadingRawDataV1 MapPublishDCSample(publishDailyClosureListPublishDailyClosureSamples sample, publishDailyClosureListPublishDailyClosureEnergyType energyType)
        {
            InternalReadingRawDataV1 reading = new InternalReadingRawDataV1();

            reading.Timestamp = NormalizeDailyClosureTimestamp(sample.sampleDate);

            reading.PhysicalQuantity = MapDCEnergyTypeToReadingMeasureType(energyType);

            string[] sampleValues = sample.sampleValues.Split('$');
            reading.Value = Convert.ToDouble(sampleValues[0], CultureInfo.InvariantCulture);
            reading.ValueRate1 = Convert.ToDouble(sampleValues[1], CultureInfo.InvariantCulture);
            reading.ValueRate2 = Convert.ToDouble(sampleValues[2], CultureInfo.InvariantCulture);
            reading.ValueRate3 = Convert.ToDouble(sampleValues[3], CultureInfo.InvariantCulture);
            reading.ValueRate4 = Convert.ToDouble(sampleValues[4], CultureInfo.InvariantCulture);
            reading.ValueRate5 = Convert.ToDouble(sampleValues[5], CultureInfo.InvariantCulture);
            reading.ValueRate6 = Convert.ToDouble(sampleValues[6], CultureInfo.InvariantCulture);

            return reading;
        }

        private static InternalReadingRawDataV1 MapPublishDCForMaxPower(publishDailyClosureListPublishDailyClosureSamples sample, publishDailyClosureListPublishDailyClosureEnergyType energyType)
        {
            InternalReadingRawDataV1 reading = new InternalReadingRawDataV1();

            reading.Timestamp = sample.idpmdDate;

            reading.PhysicalQuantity = MapDCEnergyTypeToReadingMeasureTypeForMaxPower(energyType);

            reading.Value = sample.idpmd;

            return reading;
        }

        private static InternalReadingRawDataV1 MapPublishDCForAverageMaxPower(publishDailyClosureListPublishDailyClosureSamples sample, publishDailyClosureListPublishDailyClosureEnergyType energyType)
        {
            InternalReadingRawDataV1 reading = new InternalReadingRawDataV1();

            reading.Timestamp = NormalizeDailyClosureTimestamp(sample.sampleDate);

            reading.PhysicalQuantity = MapDCEnergyTypeToReadingMeasureTypeForAverageMaxPower(energyType);

            string[] adpmdValues = sample.adpmd.Split('$');
            reading.ValueRate1 = Convert.ToDouble(adpmdValues[0], CultureInfo.InvariantCulture);
            reading.ValueRate2 = Convert.ToDouble(adpmdValues[1], CultureInfo.InvariantCulture);
            reading.ValueRate3 = Convert.ToDouble(adpmdValues[2], CultureInfo.InvariantCulture);
            reading.ValueRate4 = Convert.ToDouble(adpmdValues[3], CultureInfo.InvariantCulture);
            reading.ValueRate5 = Convert.ToDouble(adpmdValues[4], CultureInfo.InvariantCulture);
            reading.ValueRate6 = Convert.ToDouble(adpmdValues[5], CultureInfo.InvariantCulture);

            List<double?> valuesForTot = new List<double?>() { reading.ValueRate1, reading.ValueRate2, reading.ValueRate3, reading.ValueRate4, reading.ValueRate5, reading.ValueRate6 };

            reading.Value = valuesForTot.Max().Value;

            return reading;
        }

        private static MdmReadingMeasureType MapDCEnergyTypeToReadingMeasureType(publishDailyClosureListPublishDailyClosureEnergyType energyType)
        {
            switch (energyType)
            {
                case publishDailyClosureListPublishDailyClosureEnergyType.D1:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D2:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D3:
                    return MdmReadingMeasureType.Tot_EnActive_Exc;

                case publishDailyClosureListPublishDailyClosureEnergyType.D4:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D5:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc;

                case publishDailyClosureListPublishDailyClosureEnergyType.D6:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc;

                default:
                    throw new TrnNotSupportedException($"publishDailyClosureListPublishDailyClosureEnergyType \"{energyType}\" not supported");
            }
        }

        private static MdmReadingMeasureType MapDCEnergyTypeToReadingMeasureTypeForMaxPower(publishDailyClosureListPublishDailyClosureEnergyType energyType)
        {
            switch (energyType)
            {
                case publishDailyClosureListPublishDailyClosureEnergyType.D1:
                    return MdmReadingMeasureType.PeakPower_Active_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D2:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D3:
                    return MdmReadingMeasureType.PeakPower_Active_Exc;

                case publishDailyClosureListPublishDailyClosureEnergyType.D4:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D5:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Exc;

                case publishDailyClosureListPublishDailyClosureEnergyType.D6:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Exc;

                default:
                    throw new NotImplementedException($"publishDailyClosureListPublishDailyClosureEnergyType \"{energyType}\" for Max Power not mapped yet!");
            }
        }

        private static MdmReadingMeasureType MapDCEnergyTypeToReadingMeasureTypeForAverageMaxPower(publishDailyClosureListPublishDailyClosureEnergyType energyType)
        {
            switch (energyType)
            {
                case publishDailyClosureListPublishDailyClosureEnergyType.D1:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Wit;

                case publishDailyClosureListPublishDailyClosureEnergyType.D3:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Exc;

                default:
                    throw new TrnNotSupportedException($"publishDailyClosureListPublishDailyClosureEnergyType \"{energyType}\" for Max Average Power not supported");
            }
        }

        public static string ExtractSingleRequestFromRRORequestGrouped(string xmlMessage, string requestId, ITrnContext context)
        {
            string result = null;

            if (!xmlMessage.IsNullOrEmpty() && !requestId.IsNullOrEmpty())
            {
                try
                {
                    enterRroRequestList rroReqList = xmlMessage.DeserializeXml<enterRroRequestList>();
                    if (rroReqList != null && rroReqList.enterRroRequest != null)
                    {
                        var enterRroRequest = rroReqList.enterRroRequest.SingleOrDefault(x => x.requestId == requestId);
                        if (enterRroRequest != null)
                        {
                            rroReqList.enterRroRequest = new enterRroRequestListEnterRroRequest[] { enterRroRequest };
                            result = rroReqList.SerializeAsXml(Encoding.UTF8);
                        }
                    }
                }
                catch (Exception ex)
                {
                    context.Logger.WriteError(ex, $"Unable to extract RRO request id {requestId} from RRO grouped");
                    result = null;
                }
            }

            return result;
        }

        public static MdmNetworkVoltageKind MapDefaultNetworkVoltage(MdmNetworkConnectionKind connection)
        {
            switch (connection)
            {
                case MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork:
                    return MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork;

                case MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged:
                    return MdmNetworkVoltageKind.ThreePhase127VWithoutNeutralNetwork;

                case MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged:
                    return MdmNetworkVoltageKind.ThreePhase127VWithoutNeutralNetwork;

                case MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork:
                    return MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork;

                default:
                    throw new NotSupportedException($"MdmNetworkConnectionKind {connection} for default Network Voltage not mapped yet!");
            }
        }

        public static installMeterRequestTechnology1_3 MapTechnology1_3(string technologyCode)
        {
            switch (technologyCode)
            {
                case "ST":
                    return installMeterRequestTechnology1_3.ST;

                case "LT":
                    return installMeterRequestTechnology1_3.LT;

                case "MM":
                    return installMeterRequestTechnology1_3.MM;

                default:
                    throw new NotSupportedException($"Technology code {technologyCode} for installMeterRequestTechnology1_3  not mapped yet!");
            }
        }

        public static installMeterRequestTechnology1_4 MapTechnology1_4(string technologyCode)
        {
            switch (technologyCode)
            {
                case "ST":
                    return installMeterRequestTechnology1_4.ST;

                case "LT":
                    return installMeterRequestTechnology1_4.LT;

                case "MM":
                    return installMeterRequestTechnology1_4.MM;

                default:
                    throw new NotSupportedException($"Technology code {technologyCode} for installMeterRequestTechnology1_4  not mapped yet!");
            }
        }

        public static string MapInstallationType(MdmNetworkConnectionKind connection, MdmNetworkVoltageKind? voltage)
        {
            string strConn;
            string strVol;

            switch (connection)
            {
                case MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork:
                    strConn = "1";
                    break;

                case MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged:
                    strConn = "2";
                    break;

                case MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged:
                    strConn = "3";
                    break;

                case MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork:
                    strConn = "4";
                    break;

                default:
                    throw new NotSupportedException($"MdmNetworkConnectionKind {connection} for InstallationType  not mapped yet!");
            }

            if (!voltage.HasValue)
                voltage = MapDefaultNetworkVoltage(connection);

            switch (voltage.Value)
            {
                case MdmNetworkVoltageKind.ThreePhase127VWithNeutralNetwork:
                    strVol = "N";
                    break;

                case MdmNetworkVoltageKind.ThreePhase230VWithNeutralNetwork:
                    strVol = "Q";
                    break;

                case MdmNetworkVoltageKind.ThreePhase127VWithoutNeutralNetwork:
                    strVol = "C";
                    break;

                default:
                    throw new NotSupportedException($"MdmNetworkVoltageKind {voltage.Value} for InstallationType  not mapped yet!");
            }

            return $"{strConn}{strVol}";
        }
    }
}

