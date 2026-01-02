using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1XmlMappingHelper
    {
        private static string GetUnplannedOrder_Response(InternalCommandHesV1 command, WorkOrderResponseV1 content)
        {
            var outcome = content.Result ? OutcomeType.Success : OutcomeType.Failed;

            string errorCode = null;
            string errorMessage = null;

            if (outcome == OutcomeType.Failed && content.FailureInfo != null)
            {
                errorCode = content.FailureInfo.Code;
                errorMessage = content.FailureInfo.Message;
            }

            var unplannedOrderResponse = new UnplannedOrderResponse()
            {
                MessageId = content.ResponseId.IfNullOrWhiteSpace(() => Guid.NewGuid().ToString()),
                MessageTimestamp = DateTime.Now.AsUnspecified(),
                RequestId = content.RequestId,
                Outcome = outcome,
                CompanyCode = content.CompanyCode,
                ErrorCode = errorCode,
                ErrorMessage = errorMessage,
            };

            return unplannedOrderResponse.SerializeAsXml(Encoding.UTF8);
        }

        public static QueueRequestInfoV1 FillUnplannedOrderRequestInfo(QueueRequestInfoV1 item, UnplannedOrderRequest request)
        {
            if (item != null && request != null)
            {
                item.RequestId = request.RequestId;
                item.RequestTimestamp = request.RequestTimestamp;
                item.RequestContent = new CommandRequestContentV1()
                {
                    Target = MdmCommandRequestTarget.Tamm,
                    Raw = request.SerializeAsXml(Encoding.UTF8),
                };
                item.CompanyCode = request.CompanyCode;
                item.ActionCode = request.Action.ToString();

                switch (request.Action)
                {
                    default:
                    case UnplannedOrderRequestAction.Create:
                        {
                            if (request.Create != null)
                            {
                                item.RequestResult = request.Create.Outcome == OutcomeType.Success;

                                if (request.Create.Outcome == OutcomeType.Failed)
                                {
                                    item.RequestErrorInfo = new FailureInfoV1()
                                    {
                                        Code = request.Create.ErrorCode,
                                        Message = request.Create.ErrorMessage,
                                    };
                                }
                            }
                        }
                        break;
                }
            }

            return item;
        }

        public static List<InternalReadingRawDataV1> ParseUnplannedOrderRequestDataForReadings(UnplannedOrderRequest request)
        {
            var readings = new List<InternalReadingRawDataV1>();

            if (request.Create?.Readings != null)
            {
                string primarySerialNumber = null;

                switch (request.Create.WorkOrderCode)
                {
                    case WorkOrderCode.EmergencyInstallation:
                        primarySerialNumber = request.Create.EmergencyInstallation?.MeterSerialNumber;
                        break;
                    case WorkOrderCode.EmergencySubstitution:
                        primarySerialNumber = request.Create.EmergencySubstitution?.MeterSerialNumber;
                        break;
                    case WorkOrderCode.EmergencyRemoval:
                        primarySerialNumber = request.Create.EmergencyRemoval?.MeterSerialNumber;
                        break;
                }

                foreach (var reading in request.Create.Readings)
                {
                    InternalReadingRawDataV1 internalReading = MapUnplannedOrderRequestDataForReadings(primarySerialNumber, request.Create.WorkOrderCode, reading);

                    readings.Add(internalReading);
                }
            }

            return readings;
        }

        public static InternalReadingRawDataV1 MapUnplannedOrderRequestDataForReadings(string primarySerialNumber, WorkOrderCode workOrderCode, UnplannedOrderRequestCreateReading reading)
        {
            var item = new InternalReadingRawDataV1()
            {
                DeviceSerialNumber = reading.MeterSerialNumber,
                Timestamp = reading.Timestamp,
                Source = MdmExternalDataSource.Hes,
                RemoteReadingId = MdmConstants.DefaultRemoteReadingId,
            };

            item.ReadingType = MapMdmReadingType(reading.Type);
            item.Origin = MapMdmReadingOriginForUnplannedOrder(primarySerialNumber, reading.MeterSerialNumber, workOrderCode);
            item.PhysicalQuantity = MapMdmReadingMeasureType(reading.PhysicalQuantity);
            item.ValidationStatus = MapMdmReadingValidity(reading.Validity);

            FillValues(item, reading.Values);

            return item;
        }

        private static MdmReadingValidity MapMdmReadingValidity(ValidityType validity)
        {
            switch (validity)
            {
                case ValidityType.Valid:
                    return MdmReadingValidity.Ok;
                case ValidityType.Partial:
                case ValidityType.Invalid:
                    return MdmReadingValidity.Invalid;
                default:
                    throw new TrnNotSupportedException($"ValidityType \"{validity}\" not supported");
            }
        }

        private static MdmReadingMeasureType MapMdmReadingMeasureType(PhysicalQuantityType physicalQuantity)
        {
            switch (physicalQuantity)
            {
                case PhysicalQuantityType.ImportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Wit;
                case PhysicalQuantityType.ExportedActiveEnergy:
                    return MdmReadingMeasureType.Tot_EnActive_Exc;
                case PhysicalQuantityType.ImportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Wit;
                case PhysicalQuantityType.ExportedReactiveInductiveEnergy:
                    return MdmReadingMeasureType.Tot_IndReactiveEn_Exc;
                case PhysicalQuantityType.ImportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Wit;
                case PhysicalQuantityType.ExportedReactiveCapacitiveEnergy:
                    return MdmReadingMeasureType.Tot_CapReactiveEn_Exc;
                case PhysicalQuantityType.ImportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Wit;
                case PhysicalQuantityType.ExportedActivePeakPower:
                    return MdmReadingMeasureType.PeakPower_Active_Exc;
                case PhysicalQuantityType.ImportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Wit;
                case PhysicalQuantityType.ExportedReactiveInductivePeakPower:
                    return MdmReadingMeasureType.PeakPower_IndReactive_Exc;
                case PhysicalQuantityType.ImportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Wit;
                case PhysicalQuantityType.ExportedReactiveCapacitivePeakPower:
                    return MdmReadingMeasureType.PeakPower_CapReactive_Exc;
                case PhysicalQuantityType.ImportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Wit;
                case PhysicalQuantityType.ExportedActivePeakPowerAverage:
                    return MdmReadingMeasureType.PeakPower_Average_Active_Exc;
                default:
                    throw new TrnNotSupportedException($"PhysicalQuantityType \"{physicalQuantity}\" not supported");
            }
        }

        private static MdmReadingOrigin? MapMdmReadingOriginForUnplannedOrder(string meterSerialNumberFromRequest, string meterSerialNumberFromReading, WorkOrderCode workOrderCode)
        {
            switch (workOrderCode)
            {
                case WorkOrderCode.EmergencyInstallation:
                    return MdmReadingOrigin.Installation;
                case WorkOrderCode.EmergencyRemoval:
                    return MdmReadingOrigin.Removal;
                case WorkOrderCode.EmergencySubstitution:
                    {
                        if (meterSerialNumberFromRequest != meterSerialNumberFromReading)
                            return MdmReadingOrigin.Removal;
                        else
                            return MdmReadingOrigin.Installation;
                    }

                default:
                    return null;

            }
        }

        private static MdmReadingType MapMdmReadingType(ReadingType readingType)
        {
            switch (readingType)
            {
                case ReadingType.Daily:
                    return MdmReadingType.Daily;
                case ReadingType.Instantaneous:
                    return MdmReadingType.Instantaneous;
                case ReadingType.LastBillingPeriod:
                case ReadingType.PreviousBillingPeriod:
                    return MdmReadingType.BillingPeriod;
                default:
                    throw new TrnNotSupportedException($"ReadingType \"{readingType}\" not supported");
            }
        }

        private static MdmCommandStatus MapMdmCommandStatus(OutcomeType outcome)
        {
            switch (outcome)
            {
                case OutcomeType.Success:
                    return MdmCommandStatus.Completed;
                case OutcomeType.Failed:
                    return MdmCommandStatus.Failed;
                default:
                    throw new TrnNotSupportedException($"OutcomeType \"{outcome}\" not supported");
            }
        }

        private static string MapWorkOrderCode(WorkOrderCode workOrderCode)
        {
            switch (workOrderCode)
            {
                case WorkOrderCode.EmergencySubstitution:
                    return MdmWorkOrderCode.EmergencySubstitution;

                case WorkOrderCode.EmergencyInstallation:
                    return MdmWorkOrderCode.EmergencyInstallation;

                case WorkOrderCode.EmergencyRemoval:
                    return MdmWorkOrderCode.Removal;

                default:
                    throw new TrnNotSupportedException($"WorkOrderCode \"{workOrderCode}\" not supported");
            }
        }

        private static MdmWorkOrderExecutionMode MapExecutionMode(ExecutionModeType executionMode)
        {
            switch (executionMode)
            {
                case ExecutionModeType.WorkForce:
                    return MdmWorkOrderExecutionMode.WorkForce;

                default:
                    throw new TrnNotSupportedException($"ExecutionModeType \"{executionMode}\" not supported");
            }
        }

        private static string MapMeterCode(MeterType type)
        {
            switch (type)
            {
                case MeterType.GISM:
                    return MdmElectricMeterCode.GISM;
                case MeterType.GIST:
                    return MdmElectricMeterCode.GIST;
                case MeterType.GISS:
                    return MdmElectricMeterCode.GISS;
                case MeterType.GEMIS:
                    return MdmElectricMeterCode.GEMIS;
                case MeterType.GETIS:
                    return MdmElectricMeterCode.GETIS;
                case MeterType.GESIS:
                    return MdmElectricMeterCode.GESIS;


                default:
                    throw new TrnNotSupportedException($"MeterType \"{type}\" not supported");
            }
        }

        private static MdmDeviceStatusKind MapMeterInventoryStatus(MeterInventoryStatusType status)
        {
            switch (status)
            {
                case MeterInventoryStatusType.Available:
                    return MdmDeviceStatusKind.Available;
                case MeterInventoryStatusType.Dismissed:
                    return MdmDeviceStatusKind.Removed;
                case MeterInventoryStatusType.Verification:
                    return MdmDeviceStatusKind.Verify;
                case MeterInventoryStatusType.Installed:
                    return MdmDeviceStatusKind.Installed;
                default:
                    throw new TrnNotSupportedException($"MeterInventoryStatusType {status} not supported");
            }
        }

        public static UnplannedWorkOrderRequestV1 MapUnplannedOrderRequest(UnplannedOrderRequest request)
        {
            if (request == null || request.Create == null) return null;

            var item = new UnplannedWorkOrderRequestV1();

            item.RequestId = request.RequestId;
            item.RequestTimestamp = request.RequestTimestamp;
            item.RequestAction = request.Action.ToString();
            item.ReceivedTimestamp = DateTime.Now;
            item.ExternalCompanyCode = request.CompanyCode;
            FillExecutionMainInfo(item, request);
            item.WorkForceExecutionInfo = ParseWorkForceExecutionInfo(request);
            item.ExecutionParameters = ParseExecutionParameters(request);
            item.Readings = ParseUnplannedOrderRequestDataForReadings(request);
            item.Attachments = ParseUnplannedOrderRequestDataForAttachments(request);

            return item;
        }

        private static List<WorkForceAttachmentInfoV1> ParseUnplannedOrderRequestDataForAttachments(UnplannedOrderRequest request)
        {
            var attachments = new List<WorkForceAttachmentInfoV1>();

            if (request?.Create?.Attachments != null)
            {

                foreach (var attachment in request.Create.Attachments)
                {
                    attachments.Add(new WorkForceAttachmentInfoV1()
                    {
                        Id = attachment.Id,
                        FileName = attachment.FileName,
                        Folder = attachment.Folder,
                        Category = MapAttachmentCategory(attachment.Type),
                    });
                }
            }

            return attachments;
        }

        private static MdmFileCategory MapAttachmentCategory(AttachmentType type)
        {
            switch (type)
            {
                case AttachmentType.Audio: return MdmFileCategory.Audio;
                case AttachmentType.Video: return MdmFileCategory.Video;
                case AttachmentType.Image: return MdmFileCategory.Image;
                default: return MdmFileCategory.Undefined;
            }
        }

        public static WorkForceCommandOutcomeContentV1 MapUnplannedOrderRequestForWorkForceOutcome(UnplannedOrderRequest request)
        {
            if (request.Create == null)
                return null;

            var item = new WorkForceCommandOutcomeContentV1();

            var data = MapUnplannedOrderRequest(request);

            if (data != null)
            {
                item.Attachments = data.Attachments;
                item.DeviceInstallationDate = data.DeviceInstallationDate;
                item.DeviceRemovalDate = data.DeviceRemovalDate;
                item.ExecutionDate = data.ExecutionDate;
                item.ExecutionInfo = data.WorkForceExecutionInfo;
                item.ExecutionParameters = data.ExecutionParameters;
                item.Note = data.WorkForceExecutionInfo?.OperatorNotes;
                item.Readings = data.Readings;
                item.RemovalCause = data.RemovalCause;
                item.RemovedDeviceStatus = data.RemovedDeviceStatus;
                item.Result = data.Result;
                item.SerialNumber = data.DeviceSerialNumber;
                item.RemovedSerialNumber = data.RemovedDeviceSerialNumber;
            };

            return item;
        }

        private static void FillExecutionMainInfo(UnplannedWorkOrderRequestV1 item, UnplannedOrderRequest request)
        {
            if (item == null || request == null || request.Create == null) return;

            item.Result = request.Create.Outcome == OutcomeType.Success;

            if (request.Create.Outcome == OutcomeType.Failed)
            {
                item.FailureInfo = new WorkOrderFailureInfoV1()
                {
                    Code = MdmWorkOrderErrorCode.ExecutionMacroPhaseFailed,
                    Message = BuildFailureInfoMessageFromXmlErrorInfo(request.Create.ErrorCode, request.Create.ErrorMessage)
                };
            }

            item.Code = MapWorkOrderCode(request.Create.WorkOrderCode);
            item.SupplyPointCode = request.Create.SupplyPointCode;
            item.SupplyPointGroup = request.Create.SupplyPointGroup;
            item.ExternalId = request.Create.ExternalId;
            item.ExecutionMode = MapExecutionMode(request.Create.ExecutionMode);
            item.ExecutionDate = request.Create.ExecutionTimestamp;

            switch (request.Create.WorkOrderCode)
            {
                case WorkOrderCode.EmergencyInstallation:
                    {
                        var woContent = request.Create.EmergencyInstallation;

                        if (woContent != null)
                        {
                            item.DeviceSerialNumber = woContent.MeterSerialNumber;
                            item.InstalledMeterCode = MapMeterCode(woContent.InstalledMeterType);
                            item.DeviceInstallationDate = woContent.MeterInstallationDate;
                        }
                    }
                    break;

                case WorkOrderCode.EmergencySubstitution:
                    {
                        var woContent = request.Create.EmergencySubstitution;

                        if (woContent != null)
                        {
                            item.DeviceSerialNumber = woContent.MeterSerialNumber;
                            item.InstalledMeterCode = MapMeterCode(woContent.InstalledMeterType);
                            item.DeviceInstallationDate = woContent.MeterInstallationDate;
                            item.RemovedDeviceSerialNumber = woContent.RemovedMeterSerialNumber;
                            item.DeviceRemovalDate = woContent.MeterRemovalDate;
                            item.RemovalCause = woContent.MeterRemovalCause;
                            item.RemovedDeviceStatus = MapMeterInventoryStatus(woContent.RemovedMeterInventoryStatus);
                        }
                    }
                    break;

                case WorkOrderCode.EmergencyRemoval:
                    {
                        var woContent = request.Create.EmergencyRemoval;

                        if (woContent != null)
                        {
                            item.DeviceSerialNumber = item.RemovedDeviceSerialNumber = woContent.MeterSerialNumber;
                            item.DeviceRemovalDate = woContent.MeterRemovalDate;
                            item.RemovalCause = woContent.MeterRemovalCause;
                            item.RemovedDeviceStatus = MapMeterInventoryStatus(woContent.MeterInventoryStatus);
                        }
                    }
                    break;
            }
        }

        private static WorkForceExecutionInfoV1 ParseWorkForceExecutionInfo(UnplannedOrderRequest request)
        {
            var info = new WorkForceExecutionInfoV1();

            info.PositionAddress = request?.Create?.WorkForceInfo?.PositionAddress;
            info.PositionMunicipality = request?.Create?.WorkForceInfo?.PositionMunicipality;
            info.OperationalUnitExternalId = request?.Create?.WorkForceInfo?.OperationalUnitId;
            info.OperatorExternalId = request?.Create?.WorkForceInfo?.OperatorId;
            info.OperatorNotes = request?.Create?.WorkForceInfo?.OperatorExecutionNotes;

            return info;
        }

        private static WorkOrderExecutionParametersV1 ParseExecutionParameters(UnplannedOrderRequest request)
        {
           var parameters = new WorkOrderExecutionParametersV1();

            Func<string, uint?> convertToReductionfactor = (strValue) =>
            {
                uint reductionFactor;
                if (uint.TryParse(strValue, out reductionFactor))
                    return reductionFactor;

                return null;
            };

            switch (request?.Create?.WorkOrderCode)
            {
                case WorkOrderCode.EmergencyInstallation:
                    {
                        var woParams = request?.Create?.EmergencyInstallation?.Parameters;

                        if (woParams != null)
                        {
                            parameters.ReductionFactor = convertToReductionfactor(woParams.ReductionFactor);
                            parameters.TariffCode = woParams.Tariffs?.TariffCode;

                            if (woParams.PrimaryElementRatioTransformerSpecified)
                                parameters.PrimaryElementRatioTransformer = woParams.PrimaryElementRatioTransformer;

                            if (woParams.SecondaryElementRatioTransformerSpecified)
                                parameters.SecondaryElementRatioTransformer = woParams.SecondaryElementRatioTransformer;
                        }
                    }
                    break;

                case WorkOrderCode.EmergencySubstitution:
                    {
                        var woParams = request?.Create?.EmergencySubstitution?.Parameters;

                        if (woParams != null)
                        {
                            parameters.ReductionFactor = convertToReductionfactor(woParams.ReductionFactor);
                            parameters.TariffCode = woParams.Tariffs?.TariffCode;

                            if (woParams.PrimaryElementRatioTransformerSpecified)
                                parameters.PrimaryElementRatioTransformer = woParams.PrimaryElementRatioTransformer;

                            if (woParams.SecondaryElementRatioTransformerSpecified)
                                parameters.SecondaryElementRatioTransformer = woParams.SecondaryElementRatioTransformer;
                        }
                    }
                    break;

                case WorkOrderCode.EmergencyRemoval:
                    {
                        //Nothing to do yet
                    }
                    break;
            }

            return parameters;
        }
    }
}
