using System;
using System.Collections.Generic;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TammMobile.Core.Mdm
{
    public static class MdmExtensions
    {
        //TODO [BEN] add to TammMobileActivityOutcomeV1
        public static TammMobileActivityOutcomeV1 Assign(this TammMobileActivityOutcomeV1 source, TammMobileActivityResult result,
                                                            DateTime? dtDevice, string executionStrategyCode, ITMContext context)
        {
            if (source is not null)
            {
                source.Result = (int)result;
                source.ExecutionTimestamp = dtDevice ?? DateTime.Now;
                source.ExecutionStrategyCode = executionStrategyCode;
                source.ApplicationInfo = MdmWebApiMappingHelper.GetApplicationInfo(context);
            }

            return source;
        }

        //TODO [BEN] add to TammMobileActivityOutcomeV1
        public static TammMobileActivityOutcomeV1 Assign(this TammMobileActivityOutcomeV1 source, TammMobileWorkOrderV1 workOrder, ITMContext context)
        {
            if (source is not null)
            {
                source.WorkOrder = source.WorkOrder ?? new TammMobileWorkOrderReducedV1();

                source.WorkOrder.Id = workOrder?.Id;
                source.WorkOrder.CompanyId = workOrder?.CompanyId;
                source.WorkOrder.ExternalCompanyCode = workOrder?.ExternalCompanyCode;
                source.WorkOrder.ExternalId = workOrder?.ExternalId;
                source.WorkOrder.ExternalActivityCode = workOrder?.ExternalActivityCode;
                source.WorkOrder.Code = workOrder?.Code;
                source.WorkOrder.SupplyPointCode = workOrder?.SupplyPointCode;
                source.WorkOrder.Service = workOrder?.Service;
                source.ApplicationInfo = MdmWebApiMappingHelper.GetApplicationInfo(context);
            }

            return source;
        }

        public static TammMobileActivityOutcomeV1 Assign(this TammMobileActivityOutcomeV1 source, ITMDevice device, IDeviceValues programmingValues)
        {
            if (source is not null)
            {
                source.DeviceData = device.ToActivityDeviceData();

                source.ProgrammingParameters = programmingValues.ToActivityProgrammingParameters();

                if (device?.Model?.Protocol is not null)
                {
                    source.DeviceCommunicationSession = source.DeviceCommunicationSession ?? new TammMobileDeviceCommunicationSessionV1();
                    source.DeviceCommunicationSession.Protocol = device.Model.Protocol;
                }
            }

            return source;
        }

        public static TammMobileActivityOutcomeV1 AssignIfNotNull(this TammMobileActivityOutcomeV1 source, TammMobileDeviceCommunicationV1 communication)
        {
            if (source is not null && communication is not null)
            {
                source.DeviceCommunicationSession = source.DeviceCommunicationSession ?? new TammMobileDeviceCommunicationSessionV1();
                source.DeviceCommunicationSession.DeviceCommunications = source.DeviceCommunicationSession.DeviceCommunications ?? new List<TammMobileDeviceCommunicationV1>();
                source.DeviceCommunicationSession.DeviceCommunications.Add(communication);
            }

            return source;
        }

        public static TammMobileDeviceParametersV1 ToDeviceParameters(this ITMDevice device)
        {
            if (device is null)
                return null;

            return new TammMobileDeviceParametersV1
            {
                SerialNumber = device.SerialNumber.Value,
                SupplyPointCode = device.SupplyPointCode.Value,
                DeviceId = device.DeviceId.Value,
                StatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = device.Model.Kind.GetStatusWordFormat(),
                    Value = device.StatusWord
                },
                ExtendedStatusWord = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = device.Model.Kind.GetStatusWordFormat(),
                    Value = device.ExtendedStatusWord
                },
                ExtendedStatusWord2 = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = device.Model.Kind.GetStatusWordFormat(),
                    Value = device.ExtendedStatusWord2
                },
                ExtendedStatusWord3 = new TammMobileStatusWordStringRawContentV1()
                {
                    Format = device.Model.Kind.GetStatusWordFormat(),
                    Value = device.ExtendedStatusWord3
                },
                HwVersion = device.HwVersion,
                SwVersion = device.SwVersion,
                SwVersion2 = device.SwVersion2,
                FixedSwVersion = device.FixedSwVersion,
                DisconnectableSupply = device.DisconnectableSupply,
                BidirectionalSupply = device.BidirectionalSupply
            };
        }

        public static TammMobileActivityDeviceDataV1 ToActivityDeviceData(this ITMDevice device)
        {
            if (device is null)
                return null;

            return new TammMobileActivityDeviceDataV1
            {
                ModelCode = device.Model.Code,
                HesProtocolCode = device.Model.HesProtocolCode,
                Manufacturer = device.Model.Manufacturer,
                Model = device.Model.Description,
                Parameters = device.ToDeviceParameters(),
                Data = new TammMobileDeviceDataV1
                {
                    CurrentReadings = new TammMobileDeviceCurrentReadingsV1().Acquire(device.Readings),
                    LastBillingReadings = new TammMobileDeviceBillingReadingsV1().Acquire(device.AdditionalReadings),
                }
            };
        }

        public static TammMobileActivityProgrammingParametersV1 ToActivityProgrammingParameters(this IDeviceValues programmingParameters)
        {
            if (programmingParameters is null)
                return null;

            return new TammMobileActivityProgrammingParametersV1
            {
                SupplyPointCode = programmingParameters?.SupplyPointCode.Value,
                PrimaryElementRatioTransformer = programmingParameters?.PrimaryElementRatioTransformer,
                SecondaryElementRatioTransformer = programmingParameters?.SecondaryElementRatioTransformer,
                AvailablePowerT1 = programmingParameters?.AvailablePowerT1,
                AvailablePowerT2 = programmingParameters?.AvailablePowerT2,
                AvailablePowerT3 = programmingParameters?.AvailablePowerT3,
                AvailablePowerT4 = programmingParameters?.AvailablePowerT4,
                AvailablePowerT5 = programmingParameters?.AvailablePowerT5,
                AvailablePowerT6 = programmingParameters?.AvailablePowerT6,
                EngagedPowerT1 = programmingParameters?.EngagedPowerT1,
                EngagedPowerT2 = programmingParameters?.EngagedPowerT2,
                EngagedPowerT3 = programmingParameters?.EngagedPowerT3,
                EngagedPowerT4 = programmingParameters?.EngagedPowerT4,
                EngagedPowerT5 = programmingParameters?.EngagedPowerT5,
                EngagedPowerT6 = programmingParameters?.EngagedPowerT6,
                AllowancePower = programmingParameters?.AllowancePower,
                ReductionFactor = programmingParameters?.ReductionFactor,
                AutomaticSupplyBreak = programmingParameters?.DisconnectableSupply,
                TariffCode = programmingParameters?.TariffCode,
                BidirectionalSupply = programmingParameters?.BidirectionalSupply,
            };
        }
    }
}