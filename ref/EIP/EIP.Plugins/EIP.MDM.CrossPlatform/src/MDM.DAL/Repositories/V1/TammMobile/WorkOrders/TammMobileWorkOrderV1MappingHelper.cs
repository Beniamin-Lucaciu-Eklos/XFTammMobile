using Jose;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders
{
    public static class TammMobileWorkOrderV1MappingHelper
    {
        public static string MapMdmWorkOrderCodeToTammMobileWorkOrderCode(string mdmWorkOrderCode)
        {
            switch (mdmWorkOrderCode)
            {
                case MdmWorkOrderCode.UnplannedSubstitution:
                    return MdmWorkOrderCode.Substitution;

                case MdmWorkOrderCode.DeviceDataReading:
                    return MdmWorkOrderCode.DataReading;

                default:
                    return mdmWorkOrderCode;
            }
        }

        public static string MapDeviceCommunicationRawValuesToMdmRawValue(IEnumerable<string> deviceCommunicationRawValues, ITrnContext context)
        {
            var mdmRawValue = deviceCommunicationRawValues != null && deviceCommunicationRawValues.Count() > 0 ? (deviceCommunicationRawValues.Count() > 1 ? deviceCommunicationRawValues.ToList().TrySerializeAsJson(context) : deviceCommunicationRawValues.First()) : null;
            return mdmRawValue;
        }

        public static void FillDeviceData(TammMobileWorkOrderDeviceV1 tammMobileDevice, TammMobileDeviceV1 device)
        {
            if (device != null)
            {
                tammMobileDevice.HesProtocolCode = device.HesProtocolCode;
                tammMobileDevice.RemoteReadingId = device.RemoteReadingId;
            }
        }

        public static void FillDeviceKeysData(TammMobileDeviceSecurityKeysV1 tammMobileDeviceKeys, DeviceSecurityKeysV1 deviceKeys)
        {
            if (deviceKeys != null)
            {
                tammMobileDeviceKeys.InstallerKey = deviceKeys.SecurityKeys.Where(x => x.Kind == MdmSecurityKeyKind.Installer).FirstOrDefault()?.Value;
                tammMobileDeviceKeys.ManagementKey = deviceKeys.SecurityKeys.Where(x => x.Kind == MdmSecurityKeyKind.Management).FirstOrDefault()?.Value;
                tammMobileDeviceKeys.Password = deviceKeys.SecurityKeys.Where(x => x.Kind == MdmSecurityKeyKind.Password).FirstOrDefault()?.Value;
                tammMobileDeviceKeys.Token = deviceKeys.SecurityKeys.Where(x => x.Kind == MdmSecurityKeyKind.Token).FirstOrDefault()?.Value;
                tammMobileDeviceKeys.K1 = deviceKeys.SecurityKeys.Where(x => x.Kind == MdmSecurityKeyKind.K1).FirstOrDefault()?.Value;
                tammMobileDeviceKeys.K2 = deviceKeys.SecurityKeys.Where(x => x.Kind == MdmSecurityKeyKind.K2).FirstOrDefault()?.Value;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyActivationElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.AllowancePower = specializedContent.AllowancePower;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyDisconnectionElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderContractDataVariationsElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {  
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.AllowancePower = specializedContent.AllowancePower;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderAccountTransferElectricContentExtendedV1 specializedContent)
        {
            //Nothing to do yet
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceReprogrammingElectricCommandContentExtendedV1 specializedCommandContent)
        {
            switch (specializedCommandContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.AllowancePower = specializedContent.AllowancePower;
                        parameters.PrimaryElementRatioTransformer = specializedCommandContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedCommandContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedCommandContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedCommandContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedCommandContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedCommandContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedCommandContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedCommandContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedCommandContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedCommandContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedCommandContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedCommandContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedCommandContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedCommandContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedCommandContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedCommandContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedCommandContent.ReductionFactor;
                        parameters.TariffCode = specializedCommandContent.TariffCode;
                        parameters.MaximumProducedPower = specializedCommandContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                case MdmWorkOrderExecutionStrategyCode.SecondGenerationMeasurementReprogrammingForFirstGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedCommandContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedCommandContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedCommandContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedCommandContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedCommandContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedCommandContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedCommandContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedCommandContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedCommandContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedCommandContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedCommandContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedCommandContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedCommandContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedCommandContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedCommandContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedCommandContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedCommandContent.ReductionFactor;
                        parameters.TariffCode = specializedCommandContent.TariffCode;
                        parameters.MaximumProducedPower = specializedCommandContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedCommandContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedCommandContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedCommandContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedCommandContent.SupplyStatus;
                        parameters.BillingStartDate = specializedCommandContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedCommandContent.BillingPeriodicity;
                        parameters.Tsen = specializedCommandContent.Tsen;
                        parameters.CalendarCode = specializedCommandContent.CalendarCode;
                        parameters.PegiCode = specializedCommandContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedCommandContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedCommandContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedCommandContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedCommandContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedCommandContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedCommandContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedCommandContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedCommandContent.AlternativeSupplyPointCode;
                    }
                    break;               
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 specializedCommandContent)
        {
            switch (specializedCommandContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedCommandContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedCommandContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedCommandContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedCommandContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedCommandContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedCommandContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedCommandContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedCommandContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedCommandContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedCommandContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedCommandContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedCommandContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedCommandContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedCommandContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedCommandContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedCommandContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedCommandContent.ReductionFactor;
                        parameters.TariffCode = specializedCommandContent.TariffCode;
                        parameters.MaximumProducedPower = specializedCommandContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedCommandContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedCommandContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedCommandContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedCommandContent.SupplyStatus;
                        parameters.BillingStartDate = specializedCommandContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedCommandContent.BillingPeriodicity;
                        parameters.Tsen = specializedCommandContent.Tsen;
                        parameters.CalendarCode = specializedCommandContent.CalendarCode;
                        parameters.PegiCode = specializedCommandContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedCommandContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedCommandContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedCommandContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedCommandContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedCommandContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedCommandContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedCommandContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedCommandContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 specializedCommandContent)
        {
            switch (specializedCommandContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedCommandContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedCommandContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedCommandContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedCommandContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedCommandContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedCommandContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedCommandContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedCommandContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedCommandContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedCommandContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedCommandContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedCommandContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedCommandContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedCommandContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedCommandContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedCommandContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedCommandContent.ReductionFactor;
                        parameters.TariffCode = specializedCommandContent.TariffCode;
                        parameters.MaximumProducedPower = specializedCommandContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedCommandContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedCommandContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedCommandContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedCommandContent.SupplyStatus;
                        parameters.BillingStartDate = specializedCommandContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedCommandContent.BillingPeriodicity;
                        parameters.Tsen = specializedCommandContent.Tsen;
                        parameters.CalendarCode = specializedCommandContent.CalendarCode;
                        parameters.PegiCode = specializedCommandContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedCommandContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedCommandContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedCommandContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedCommandContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedCommandContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedCommandContent.DeviceDisplayCustomMessages;
                        parameters.DeviceDisplayLanguage = specializedCommandContent.DeviceDisplayLanguage;
                        parameters.AlternativeSupplyPointCode = specializedCommandContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, TariffReprogrammingElectricCommandContentExtendedV1 specializedCommandContent)
        {
            switch (specializedCommandContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedCommandContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedCommandContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedCommandContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedCommandContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedCommandContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedCommandContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedCommandContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedCommandContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedCommandContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedCommandContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedCommandContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedCommandContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedCommandContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedCommandContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedCommandContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedCommandContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedCommandContent.ReductionFactor;
                        parameters.TariffCode = specializedCommandContent.TariffCode;
                        parameters.MaximumProducedPower = specializedCommandContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedCommandContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedCommandContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedCommandContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedCommandContent.SupplyStatus;
                        parameters.BillingStartDate = specializedCommandContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedCommandContent.BillingPeriodicity;
                        parameters.Tsen = specializedCommandContent.Tsen;
                        parameters.CalendarCode = specializedCommandContent.CalendarCode;
                        parameters.PegiCode = specializedCommandContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedCommandContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedCommandContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedCommandContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedCommandContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedCommandContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedCommandContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedCommandContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedCommandContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DiagnosticsResetElectricCommandContentExtendedV1 specializedCommandContent)
        {
            parameters.PrimaryElementRatioTransformer = specializedCommandContent.PrimaryElementRatioTransformer;
            parameters.SecondaryElementRatioTransformer = specializedCommandContent.SecondaryElementRatioTransformer;
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderInstallationElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.AllowancePower = specializedContent.AllowancePower;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        parameters.SupplyPointCode = request.SupplyPointCode;
                        parameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        parameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        parameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        parameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        parameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        parameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        parameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        parameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        parameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        parameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        parameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        parameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        parameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        parameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        parameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        parameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        parameters.ReductionFactor = specializedContent.ReductionFactor;
                        parameters.TariffCode = specializedContent.TariffCode;
                        parameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        parameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        parameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        parameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        parameters.SupplyStatus = specializedContent.SupplyStatus;
                        parameters.BillingStartDate = specializedContent.BillingStartDate;
                        parameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        parameters.Tsen = specializedContent.Tsen;
                        parameters.CalendarCode = specializedContent.CalendarCode;
                        parameters.PegiCode = specializedContent.PegiCode;
                        parameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        parameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        parameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        parameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        parameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        parameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        parameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        parameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                        parameters.NetworkConnectionKind = specializedContent.NetworkConnectionKind;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 parameters, WorkOrderRequestBaseInfoV1 request, WorkOrderRemovalElectricContentExtendedV1 specializedContent)
        {
            //Nothing to do yet
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 installationParameters, WorkOrderRequestBaseInfoV1 request, WorkOrderShiftingElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        installationParameters.SupplyPointCode = request.SupplyPointCode;
                        installationParameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        installationParameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        installationParameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        installationParameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        installationParameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        installationParameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        installationParameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        installationParameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        installationParameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        installationParameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        installationParameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        installationParameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        installationParameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        installationParameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        installationParameters.AllowancePower = specializedContent.AllowancePower;
                        installationParameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        installationParameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        installationParameters.ReductionFactor = specializedContent.ReductionFactor;
                        installationParameters.TariffCode = specializedContent.TariffCode;
                        installationParameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        installationParameters.SupplyPointCode = request.SupplyPointCode;
                        installationParameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        installationParameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        installationParameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        installationParameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        installationParameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        installationParameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        installationParameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        installationParameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        installationParameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        installationParameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        installationParameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        installationParameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        installationParameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        installationParameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        installationParameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        installationParameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        installationParameters.ReductionFactor = specializedContent.ReductionFactor;
                        installationParameters.TariffCode = specializedContent.TariffCode;
                        installationParameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        installationParameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        installationParameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        installationParameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        installationParameters.SupplyStatus = specializedContent.SupplyStatus;
                        installationParameters.BillingStartDate = specializedContent.BillingStartDate;
                        installationParameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        installationParameters.Tsen = specializedContent.Tsen;
                        installationParameters.CalendarCode = specializedContent.CalendarCode;
                        installationParameters.PegiCode = specializedContent.PegiCode;
                        installationParameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        installationParameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        installationParameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        installationParameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        installationParameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        installationParameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        installationParameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        installationParameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                        installationParameters.NetworkConnectionKind = specializedContent.NetworkConnectionKind;
                    }
                    break;
            }
        }

        public static void FillProgrammingParametersFromRequest(TammMobileWorkOrderProgrammingParametersV1 installationParameters, WorkOrderRequestBaseInfoV1 request, IWorkOrderSubstitutionElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.ExecutionStrategyCode)
            {
                case MdmWorkOrderExecutionStrategyCode.FirstGenerationElectricDevice:
                    {
                        installationParameters.SupplyPointCode = request.SupplyPointCode;
                        installationParameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        installationParameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        installationParameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        installationParameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        installationParameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        installationParameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        installationParameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        installationParameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        installationParameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        installationParameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        installationParameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        installationParameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        installationParameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        installationParameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        installationParameters.AllowancePower = specializedContent.AllowancePower;
                        installationParameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        installationParameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        installationParameters.ReductionFactor = specializedContent.ReductionFactor;
                        installationParameters.TariffCode = specializedContent.TariffCode;
                        installationParameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                    }
                    break;

                case MdmWorkOrderExecutionStrategyCode.SecondGenerationElectricDevice:
                default:
                    {
                        installationParameters.SupplyPointCode = request.SupplyPointCode;
                        installationParameters.PrimaryElementRatioTransformer = specializedContent.PrimaryElementRatioTransformer;
                        installationParameters.SecondaryElementRatioTransformer = specializedContent.SecondaryElementRatioTransformer;
                        installationParameters.EngagedPowerT1 = specializedContent.EngagedPowerT1;
                        installationParameters.EngagedPowerT2 = specializedContent.EngagedPowerT2;
                        installationParameters.EngagedPowerT3 = specializedContent.EngagedPowerT3;
                        installationParameters.EngagedPowerT4 = specializedContent.EngagedPowerT4;
                        installationParameters.EngagedPowerT5 = specializedContent.EngagedPowerT5;
                        installationParameters.EngagedPowerT6 = specializedContent.EngagedPowerT6;
                        installationParameters.AvailablePowerT1 = specializedContent.AvailablePowerT1;
                        installationParameters.AvailablePowerT2 = specializedContent.AvailablePowerT2;
                        installationParameters.AvailablePowerT3 = specializedContent.AvailablePowerT3;
                        installationParameters.AvailablePowerT4 = specializedContent.AvailablePowerT4;
                        installationParameters.AvailablePowerT5 = specializedContent.AvailablePowerT5;
                        installationParameters.AvailablePowerT6 = specializedContent.AvailablePowerT6;
                        installationParameters.DisconnectableSupply = specializedContent.DisconnectableSupply;
                        installationParameters.BidirectionalSupply = specializedContent.BidirectionalSupply;
                        installationParameters.ReductionFactor = specializedContent.ReductionFactor;
                        installationParameters.TariffCode = specializedContent.TariffCode;
                        installationParameters.MaximumProducedPower = specializedContent.MaximumProducedPower;
                        installationParameters.LoadProfileSamplingFrequency = specializedContent.LoadProfileSamplingFrequency;
                        installationParameters.SupplyStartDate = specializedContent.SupplyStartDate;
                        installationParameters.SupplyEndDate = specializedContent.SupplyEndDate;
                        installationParameters.SupplyStatus = specializedContent.SupplyStatus;
                        installationParameters.BillingStartDate = specializedContent.BillingStartDate;
                        installationParameters.BillingPeriodicity = specializedContent.BillingPeriodicity;
                        installationParameters.Tsen = specializedContent.Tsen;
                        installationParameters.CalendarCode = specializedContent.CalendarCode;
                        installationParameters.PegiCode = specializedContent.PegiCode;
                        installationParameters.DeviceDisplayCode = specializedContent.DeviceDisplayCode;
                        installationParameters.DeviceDisplayTraderDescription = specializedContent.DeviceDisplayTraderDescription;
                        installationParameters.DeviceDisplayTraderPhoneNumber = specializedContent.DeviceDisplayTraderPhoneNumber;
                        installationParameters.DeviceDisplayCustomerCode = specializedContent.DeviceDisplayCustomerCode;
                        installationParameters.DeviceDisplaySupplyContractStartDate = specializedContent.DeviceDisplaySupplyContractStartDate;
                        installationParameters.DeviceDisplayCustomMessages = specializedContent.DeviceDisplayCustomMessages;
                        installationParameters.TariffConfigurations = specializedContent.TariffConfigurations;
                        installationParameters.AlternativeSupplyPointCode = specializedContent.AlternativeSupplyPointCode;
                        installationParameters.NetworkConnectionKind = specializedContent.NetworkConnectionKind;
                    }
                    break;
            }
        }

        [Obsolete]
        public static List<ReadingV1> MapToReadingV1(TammMobileActivityOutcomeV1 activityOutcome, DateTime? receivingDate, ITrnContext context)
        {

            Func<DateTime?, MdmReadingMeasureType, MdmReadingOrigin, MdmReadingType, MdmUnitOfMeasurement, double?, double?, double?, double?, double?, double?, double?, ITrnContext, ReadingV1> buildReadingsBaSeInfo = (timestamp, physicalQuantity, origin, type, um, val, val1, val2, val3, val4, val5, val6, ctx) =>
            {

                if (!timestamp.HasValue || (!val.HasValue && !val1.HasValue && !val2.HasValue && !val3.HasValue && !val4.HasValue && !val5.HasValue && !val6.HasValue))
                    return null;

                var item = new ReadingV1
                {
                    Origin = origin.Wrap(context),
                    ReadingType = type.Wrap(context),
                    PhysicalQuantity = physicalQuantity.Wrap(context),
                    Timestamp = timestamp.Value,
                    UnitOfMeasurement = um.Wrap(context),
                    Value = val.IfNull(() => ReadingsExtensions.ComputeTotalValue(val1, val2, val3, val4, val5, val6)),
                    ValueRate1 = val1,
                    ValueRate2 = val2,
                    ValueRate3 = val3,
                    ValueRate4 = val4,
                    ValueRate5 = val5,
                    ValueRate6 = val6,
                };

                return item;
            };


            Func<TammMobileDeviceReadingsV1, MdmReadingType, MdmReadingOrigin, TammMobileActivityOutcomeV1, ITrnContext, List<ReadingV1>> buildReadings = (mobreading, type, origin, outcome, ctx) =>
            {

                var items = new List<ReadingV1>();

                if (mobreading != null)
                {
                    string companyId = outcome?.WorkOrder?.CompanyId;
                    string deviceSerialNumber = activityOutcome?.DeviceData?.Parameters?.SerialNumber;
                    string supplyPointCode = activityOutcome?.DeviceData?.Parameters?.SupplyPointCode ?? activityOutcome?.WorkOrder?.SupplyPointCode;

                    var item1 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_EnActive_Wit,
                        origin,
                        type,
                        MdmUnitOfMeasurement.Wh,
                        mobreading.ActiveEnergy,
                        mobreading.ActiveEnergyT1,
                        mobreading.ActiveEnergyT2,
                        mobreading.ActiveEnergyT3,
                        mobreading.ActiveEnergyT4,
                        mobreading.ActiveEnergyT5,
                        mobreading.ActiveEnergyT6,
                        ctx);
                    if (item1 != null)
                        items.Add(item1);


                    var item2 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_EnActive_Exc,
                        origin,
                        type,
                        MdmUnitOfMeasurement.Wh,
                        mobreading.ActiveEnergyOutput,
                        mobreading.ActiveEnergyOutputT1,
                        mobreading.ActiveEnergyOutputT2,
                        mobreading.ActiveEnergyOutputT3,
                        mobreading.ActiveEnergyOutputT4,
                        mobreading.ActiveEnergyOutputT5,
                        mobreading.ActiveEnergyOutputT6,
                        ctx);
                    if (item2 != null)
                        items.Add(item2);

                    var item3 = buildReadingsBaSeInfo(
                        mobreading.Timestamp,
                        MdmReadingMeasureType.Tot_IndReactiveEn_Wit,
                       origin,
                        type,
                        MdmUnitOfMeasurement.Varh,
                        mobreading.ReactiveEnergy,
                        mobreading.ReactiveEnergyT1,
                        mobreading.ReactiveEnergyT2,
                        mobreading.ReactiveEnergyT3,
                        mobreading.ReactiveEnergyT4,
                        mobreading.ReactiveEnergyT5,
                        mobreading.ReactiveEnergyT6,
                        ctx);
                    if (item3 != null)
                        items.Add(item3);

                    var item4 = buildReadingsBaSeInfo(
                       mobreading.Timestamp,
                       MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                       origin,
                       type,
                       MdmUnitOfMeasurement.Varh,
                       mobreading.ReactiveEnergyOutput,
                       mobreading.ReactiveEnergyOutputT1,
                       mobreading.ReactiveEnergyOutputT2,
                       mobreading.ReactiveEnergyOutputT3,
                       mobreading.ReactiveEnergyOutputT4,
                       mobreading.ReactiveEnergyOutputT5,
                       mobreading.ReactiveEnergyOutputT6,
                       ctx);
                    if (item4 != null)
                        items.Add(item4);

                    var item5 = buildReadingsBaSeInfo(
                        mobreading.ActivePeakPowerTimestamp,
                        MdmReadingMeasureType.PeakPower_Active_Wit,
                        origin,
                        type,
                        MdmUnitOfMeasurement.W,
                        mobreading.ActivePeakPower,
                        mobreading.ActivePeakPowerT1,
                        mobreading.ActivePeakPowerT2,
                        mobreading.ActivePeakPowerT3,
                        mobreading.ActivePeakPowerT4,
                        mobreading.ActivePeakPowerT5,
                        mobreading.ActivePeakPowerT6,
                        ctx);
                    if (item5 != null)
                        items.Add(item5);

                    var item6 = buildReadingsBaSeInfo(
                        mobreading.ActivePeakPowerOutputTimestamp,
                        MdmReadingMeasureType.PeakPower_Active_Exc,
                        origin,
                        type,
                        MdmUnitOfMeasurement.W,
                        mobreading.ActivePeakPowerOutput,
                        mobreading.ActivePeakPowerOutputT1,
                        mobreading.ActivePeakPowerOutputT2,
                        mobreading.ActivePeakPowerOutputT3,
                        mobreading.ActivePeakPowerOutputT4,
                        mobreading.ActivePeakPowerOutputT5,
                        mobreading.ActivePeakPowerOutputT6,
                        ctx);
                    if (item6 != null)
                        items.Add(item6);

                    items.ForEach(x =>
                    {
                        x.Company = new CompanyMainInfoV1 { Id = companyId };
                        x.DeviceSerialNumber = deviceSerialNumber;
                        x.SupplyPointCode = supplyPointCode;
                        x.Source = MdmExternalDataSource.Mobile.Wrap(context);
                        x.ReceivingDate = receivingDate ?? DateTime.Now;
                        x.ValidationStatus = MdmReadingValidity.Ok.Wrap(context);
                    });
                }

                return items;
            };

            var readings = new List<ReadingV1>();

            if (activityOutcome != null)
            {
                var readingInfo = activityOutcome.ActivityCode.ComputeDefaultReadingsInfoByCommandCode();

                var currentReadings = buildReadings(activityOutcome.DeviceData?.Data?.CurrentReadings, MdmReadingType.Instantaneous, readingInfo.Item2, activityOutcome, context);

                if (currentReadings != null && currentReadings.Count > 0)
                    readings.AddRange(currentReadings);

                var lastBillingReadings = buildReadings(activityOutcome.DeviceData?.Data?.LastBillingReadings, MdmReadingType.BillingPeriod, readingInfo.Item2, activityOutcome, context);

                if (lastBillingReadings != null && lastBillingReadings.Count > 0)
                    readings.AddRange(lastBillingReadings);
            }

            return readings;
        }

    }
}
