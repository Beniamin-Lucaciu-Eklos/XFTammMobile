using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static partial class EnelTwoBeatV1XmlMappingHelper
    {
        private static string _defaultSource = "MDM";
        private static string _defaultTarget = "TwoBeat";
        private static string _defaultRevisionVersion = "1.0";
        private static string _deviceDisplayCustomerCodeKey = "EID_CUSTOMER";
        private static string _deviceDisplayTraderNameKey = "TRADER_NAME";
        private static string _deviceDisplayTraderPhoneKey = "TRADER_PHONE";
        private static string _deviceDisplayContractStartDateKey = "CONTRACT_START_DATE";
        private static string _deviceDisplayCustomMessage1Key = "MESSAGE_1";
        private static string _deviceDisplayCustomMessage2Key = "MESSAGE_2";
        private static string _deviceDisplayCustomMessage3Key = "MESSAGE_3";
        private static string _deviceDisplayCustomMessage4Key = "MESSAGE_4";
        private static string _deviceDisplayCustomMessage5Key = "MESSAGE_5";
        private static bool _defaultEnableNotCommissionedMeterRetry = true;
        private static bool _defaultDisableVerificationCheck = true;
        private static bool _defaultEnableErrorBaseRetry = true;
        private static int _defaultMaximumProducedPower = 0;
        private static uint _defaultReductionFactorForSupplyActivation = 100;
        private static uint _defaultReductionFactorForSupplyReduction = 15;
        private static uint _defaultReductionFactorForSupplyDisconnection = 0;
        private static MdmSupplyStatus _defaultCurrentSupplyStatusForSupplyActivation = MdmSupplyStatus.Disconnected;
        private static MdmSupplyStatus _defaultCurrentSupplyStatusForSupplyReduction = MdmSupplyStatus.Activated;
        private static MdmSupplyStatus _defaultCurrentSupplyStatusForSupplyDisconnection = MdmSupplyStatus.Activated;
        private static MdmSupplyStatus _defaultCurrentSupplyStatusForDeviceReprogramming = MdmSupplyStatus.Activated;
        private static MdmSupplyStatus _defaultCurrentSupplyStatusForAccountTransfer = MdmSupplyStatus.Activated;
        private static bool _defaultCurrentBidirectionalSupply = false;
        private static bool _defaultBidirectionalSupply = false;
        private static bool _defaultDisconnectableSupply = true;
        private static int _defaultBillingPeriodicity = 1;
        private static string _defaultCalendarCode = "it_cal";
        private static MdmDeviceLanguage _defaultDeviceLanguageForDeviceLanguageReprogramming = MdmDeviceLanguage.it_IT;
        private static string _defaultRatioTransformerValue = "1";
        private static DateTime _defaultSupplyStartDate = new DateTime(2001, 1, 1);
        private static DateTime _defaultSupplyEndDate = new DateTime(2099, 12, 31);
        private static string _deviceDisplaySupplyContractStartDateFormat = "dd/MM/yy";
        private static string ANNUALTOU_FIXED_END_DAY = "31";
        private static string ANNUALTOU_FIXED_END_MONTH = "12";
        private static string ANNUALTOU_FIXED_WEEKLY_TOU_ID = "1";

        private static string GetEnterCMO_ATT_Request_2G(InternalCommandHesV1 request, WorkOrderSupplyActivationElectricContentExtendedV1 att)
        {
            var workOrderType = WorkOrderType.ATT.GetDbValue();

            var cmoAttReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, att.CompanyCode, workOrderType);

            cmoAttReq.Payload[0].Modulation = BuildModulation(att.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoAttReq.Payload[0].SupplyContract = BuildSupplyContract(att.PegiCode);

            cmoAttReq.Payload[0].CurrentSupply = BuildCurrentSupply(att.CurrentSupplyStatus, att.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForSupplyActivation);

            uint reductionFactor = att.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoAttReq.Payload[0].RequestedSupply = BuildRequestedSupply(att.SupplyStatus, att.BidirectionalSupply, att.DisconnectableSupply, att.MaximumProducedPower, att.SupplyStartDate, att.SupplyEndDate, reductionFactor);

            cmoAttReq.Payload[0].Billing = BuildBilling(att.BillingStartDate, att.BillingPeriodicity, att.LoadProfileSamplingFrequency);

            cmoAttReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(att.DeviceDisplayCode, att.DeviceDisplayLanguage, att.DeviceDisplayCustomerCode, att.DeviceDisplayTraderDescription, att.DeviceDisplayTraderPhoneNumber, att.DeviceDisplaySupplyContractStartDate, att.DeviceDisplayCustomMessages, att.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(att.Tsen, att.PrimaryElementRatioTransformer, att.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(att.TariffCode, att.BidirectionalSupply, att.CalendarCode, att.AvailablePowerT1, att.AvailablePowerT2, att.AvailablePowerT3, att.AvailablePowerT4, att.AvailablePowerT5, att.AvailablePowerT6, att.EngagedPowerT1, att.EngagedPowerT2, att.EngagedPowerT3, att.EngagedPowerT4, att.EngagedPowerT5, att.EngagedPowerT6, att.TariffConfigurations)
            };

            return cmoAttReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_DIS_Request_2G(InternalCommandHesV1 request, WorkOrderSupplyDisconnectionElectricContentExtendedV1 dis)
        {
            var workOrderType = WorkOrderType.DIS.GetDbValue();

            var cmoDisReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, dis.CompanyCode, workOrderType);

            cmoDisReq.Payload[0].Modulation = BuildModulation(dis.ReductionFactor, _defaultReductionFactorForSupplyDisconnection);

            cmoDisReq.Payload[0].SupplyContract = BuildSupplyContract(dis.PegiCode);

            cmoDisReq.Payload[0].CurrentSupply = BuildCurrentSupply(dis.CurrentSupplyStatus, dis.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForSupplyDisconnection);

            uint reductionFactor = dis.ReductionFactor ?? _defaultReductionFactorForSupplyDisconnection;
            cmoDisReq.Payload[0].RequestedSupply = BuildRequestedSupply(dis.SupplyStatus, dis.BidirectionalSupply, dis.DisconnectableSupply, dis.MaximumProducedPower, dis.SupplyStartDate, dis.SupplyEndDate, reductionFactor);

            cmoDisReq.Payload[0].Billing = BuildBilling(dis.BillingStartDate, dis.BillingPeriodicity, dis.LoadProfileSamplingFrequency);

            cmoDisReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(dis.DeviceDisplayCode, dis.DeviceDisplayLanguage, dis.DeviceDisplayCustomerCode, dis.DeviceDisplayTraderDescription, dis.DeviceDisplayTraderPhoneNumber, dis.DeviceDisplaySupplyContractStartDate, dis.DeviceDisplayCustomMessages, dis.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(dis.Tsen, dis.PrimaryElementRatioTransformer, dis.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(dis.TariffCode, dis.BidirectionalSupply, dis.CalendarCode, dis.AvailablePowerT1, dis.AvailablePowerT2, dis.AvailablePowerT3, dis.AvailablePowerT4, dis.AvailablePowerT5, dis.AvailablePowerT6, dis.EngagedPowerT1, dis.EngagedPowerT2, dis.EngagedPowerT3, dis.EngagedPowerT4, dis.EngagedPowerT5, dis.EngagedPowerT6, dis.TariffConfigurations)
            };

            return cmoDisReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_APM_Request_2G(InternalCommandHesV1 request, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 apm)
        {
            var workOrderType = WorkOrderType.APM.GetDbValue();

            var cmoApmReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, apm.CompanyCode, workOrderType);

            cmoApmReq.Payload[0].Modulation = BuildModulation(apm.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoApmReq.Payload[0].SupplyContract = BuildSupplyContract(apm.PegiCode);

            cmoApmReq.Payload[0].CurrentSupply = BuildCurrentSupply(apm.CurrentSupplyStatus, apm.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForSupplyActivation);

            uint reductionFactor = apm.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoApmReq.Payload[0].RequestedSupply = BuildRequestedSupply(apm.SupplyStatus, apm.BidirectionalSupply, apm.DisconnectableSupply, apm.MaximumProducedPower, apm.SupplyStartDate, apm.SupplyEndDate, reductionFactor);

            cmoApmReq.Payload[0].Billing = BuildBilling(apm.BillingStartDate, apm.BillingPeriodicity, apm.LoadProfileSamplingFrequency);

            cmoApmReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(apm.DeviceDisplayCode, apm.DeviceDisplayLanguage, apm.DeviceDisplayCustomerCode, apm.DeviceDisplayTraderDescription, apm.DeviceDisplayTraderPhoneNumber, apm.DeviceDisplaySupplyContractStartDate, apm.DeviceDisplayCustomMessages, apm.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(apm.Tsen, apm.PrimaryElementRatioTransformer, apm.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(apm.TariffCode, apm.BidirectionalSupply, apm.CalendarCode, apm.AvailablePowerT1, apm.AvailablePowerT2, apm.AvailablePowerT3, apm.AvailablePowerT4, apm.AvailablePowerT5, apm.AvailablePowerT6, apm.EngagedPowerT1, apm.EngagedPowerT2, apm.EngagedPowerT3, apm.EngagedPowerT4, apm.EngagedPowerT5, apm.EngagedPowerT6, apm.TariffConfigurations)
            };

            return cmoApmReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_DPM_Request_2G(InternalCommandHesV1 request, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 dpm)
        {
            var workOrderType = WorkOrderType.DPM.GetDbValue();

            var cmoDpmReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, dpm.CompanyCode, workOrderType);

            cmoDpmReq.Payload[0].Modulation = BuildModulation(dpm.ReductionFactor, _defaultReductionFactorForSupplyDisconnection);

            cmoDpmReq.Payload[0].SupplyContract = BuildSupplyContract(dpm.PegiCode);

            cmoDpmReq.Payload[0].CurrentSupply = BuildCurrentSupply(dpm.CurrentSupplyStatus, dpm.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForSupplyDisconnection);

            uint reductionFactor = dpm.ReductionFactor ?? _defaultReductionFactorForSupplyDisconnection;
            cmoDpmReq.Payload[0].RequestedSupply = BuildRequestedSupply(dpm.SupplyStatus, dpm.BidirectionalSupply, dpm.DisconnectableSupply, dpm.MaximumProducedPower, dpm.SupplyStartDate, dpm.SupplyEndDate, reductionFactor);

            cmoDpmReq.Payload[0].Billing = BuildBilling(dpm.BillingStartDate, dpm.BillingPeriodicity, dpm.LoadProfileSamplingFrequency);

            cmoDpmReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(dpm.DeviceDisplayCode, dpm.DeviceDisplayLanguage, dpm.DeviceDisplayCustomerCode, dpm.DeviceDisplayTraderDescription, dpm.DeviceDisplayTraderPhoneNumber, dpm.DeviceDisplaySupplyContractStartDate, dpm.DeviceDisplayCustomMessages, dpm.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(dpm.Tsen, dpm.PrimaryElementRatioTransformer, dpm.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(dpm.TariffCode, dpm.BidirectionalSupply, dpm.CalendarCode, dpm.AvailablePowerT1, dpm.AvailablePowerT2, dpm.AvailablePowerT3, dpm.AvailablePowerT4, dpm.AvailablePowerT5, dpm.AvailablePowerT6, dpm.EngagedPowerT1, dpm.EngagedPowerT2, dpm.EngagedPowerT3, dpm.EngagedPowerT4, dpm.EngagedPowerT5, dpm.EngagedPowerT6, dpm.TariffConfigurations)
            };

            return cmoDpmReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_VDC_Request_2G(InternalCommandHesV1 request, WorkOrderContractDataVariationsElectricContentExtendedV1 vdc)
        {
            var workOrderType = WorkOrderType.VDC.GetDbValue();

            var cmoVdcReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, vdc.CompanyCode, workOrderType);

            cmoVdcReq.Payload[0].Modulation = BuildModulation(vdc.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoVdcReq.Payload[0].SupplyContract = BuildSupplyContract(vdc.PegiCode);

            cmoVdcReq.Payload[0].CurrentSupply = BuildCurrentSupply(vdc.CurrentSupplyStatus, vdc.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = vdc.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoVdcReq.Payload[0].RequestedSupply = BuildRequestedSupply(vdc.SupplyStatus, vdc.BidirectionalSupply, vdc.DisconnectableSupply, vdc.MaximumProducedPower, vdc.SupplyStartDate, vdc.SupplyEndDate, reductionFactor);

            cmoVdcReq.Payload[0].Billing = BuildBilling(vdc.BillingStartDate, vdc.BillingPeriodicity, vdc.LoadProfileSamplingFrequency);

            cmoVdcReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(vdc.DeviceDisplayCode, vdc.DeviceDisplayLanguage, vdc.DeviceDisplayCustomerCode, vdc.DeviceDisplayTraderDescription, vdc.DeviceDisplayTraderPhoneNumber, vdc.DeviceDisplaySupplyContractStartDate, vdc.DeviceDisplayCustomMessages, vdc.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(vdc.Tsen, vdc.PrimaryElementRatioTransformer, vdc.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(vdc.TariffCode, vdc.BidirectionalSupply, vdc.CalendarCode, vdc.AvailablePowerT1, vdc.AvailablePowerT2, vdc.AvailablePowerT3, vdc.AvailablePowerT4, vdc.AvailablePowerT5, vdc.AvailablePowerT6, vdc.EngagedPowerT1, vdc.EngagedPowerT2, vdc.EngagedPowerT3, vdc.EngagedPowerT4, vdc.EngagedPowerT5, vdc.EngagedPowerT6, vdc.TariffConfigurations)
            };

            return cmoVdcReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_VOL_Request_2G(InternalCommandHesV1 request, WorkOrderAccountTransferElectricContentExtendedV1 vol)
        {
            var workOrderType = WorkOrderType.VOL.GetDbValue();

            var cmoVolReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, vol.CompanyCode, workOrderType);

            cmoVolReq.Payload[0].Modulation = BuildModulation(vol.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoVolReq.Payload[0].SupplyContract = BuildSupplyContract(vol.PegiCode);

            cmoVolReq.Payload[0].CurrentSupply = BuildCurrentSupply(vol.CurrentSupplyStatus, vol.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForAccountTransfer);

            uint reductionFactor = vol.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoVolReq.Payload[0].RequestedSupply = BuildRequestedSupply(vol.SupplyStatus, vol.BidirectionalSupply, vol.DisconnectableSupply, vol.MaximumProducedPower, null, null, reductionFactor);

            cmoVolReq.Payload[0].Billing = BuildBilling(vol.BillingStartDate, vol.BillingPeriodicity, vol.LoadProfileSamplingFrequency);

            cmoVolReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(vol.DeviceDisplayCode, vol.DeviceDisplayLanguage, vol.DeviceDisplayCustomerCode, vol.DeviceDisplayTraderDescription, vol.DeviceDisplayTraderPhoneNumber, vol.DeviceDisplaySupplyContractStartDate, vol.DeviceDisplayCustomMessages, vol.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(null, vol.PrimaryElementRatioTransformer, vol.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(vol.TariffCode, vol.BidirectionalSupply, vol.CalendarCode, vol.AvailablePowerT1, vol.AvailablePowerT2, vol.AvailablePowerT3, vol.AvailablePowerT4, vol.AvailablePowerT5, vol.AvailablePowerT6, vol.EngagedPowerT1, vol.EngagedPowerT2, vol.EngagedPowerT3, vol.EngagedPowerT4, vol.EngagedPowerT5, vol.EngagedPowerT6, vol.TariffConfigurations)
            };

            return cmoVolReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_RIP_Request_2G(InternalCommandHesV1 request, DeviceReprogrammingElectricCommandContentExtendedV1 rip)
        {
            var workOrderType = WorkOrderType.RIP.GetDbValue();

            var cmoRipReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, rip.CompanyCode, workOrderType);

            cmoRipReq.Payload[0].Modulation = BuildModulation(rip.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoRipReq.Payload[0].SupplyContract = BuildSupplyContract(rip.PegiCode);

            cmoRipReq.Payload[0].CurrentSupply = BuildCurrentSupply(rip.CurrentSupplyStatus, rip.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = rip.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoRipReq.Payload[0].RequestedSupply = BuildRequestedSupply(rip.SupplyStatus, rip.BidirectionalSupply, rip.DisconnectableSupply, rip.MaximumProducedPower, rip.SupplyStartDate, rip.SupplyEndDate, reductionFactor);

            cmoRipReq.Payload[0].Billing = BuildBilling(rip.BillingStartDate, rip.BillingPeriodicity, rip.LoadProfileSamplingFrequency);

            cmoRipReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(rip.DeviceDisplayCode, rip.DeviceDisplayLanguage, rip.DeviceDisplayCustomerCode, rip.DeviceDisplayTraderDescription, rip.DeviceDisplayTraderPhoneNumber, rip.DeviceDisplaySupplyContractStartDate, rip.DeviceDisplayCustomMessages, rip.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(rip.Tsen, rip.PrimaryElementRatioTransformer, rip.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(rip.TariffCode, rip.BidirectionalSupply, rip.CalendarCode, rip.AvailablePowerT1, rip.AvailablePowerT2, rip.AvailablePowerT3, rip.AvailablePowerT4, rip.AvailablePowerT5, rip.AvailablePowerT6, rip.EngagedPowerT1, rip.EngagedPowerT2, rip.EngagedPowerT3, rip.EngagedPowerT4, rip.EngagedPowerT5, rip.EngagedPowerT6, rip.TariffConfigurations)
            };

            return cmoRipReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_RPM_Request_2G(InternalCommandHesV1 request, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 rpm)
        {
            var workOrderType = WorkOrderType.RPM.GetDbValue();

            var cmoRpmReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, rpm.CompanyCode, workOrderType);

            cmoRpmReq.Payload[0].Modulation = BuildModulation(rpm.ReductionFactor, _defaultReductionFactorForSupplyReduction);

            cmoRpmReq.Payload[0].SupplyContract = BuildSupplyContract(rpm.PegiCode);

            cmoRpmReq.Payload[0].CurrentSupply = BuildCurrentSupply(rpm.CurrentSupplyStatus, rpm.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForSupplyReduction);

            uint reductionFactor = rpm.ReductionFactor ?? _defaultReductionFactorForSupplyReduction;
            cmoRpmReq.Payload[0].RequestedSupply = BuildRequestedSupply(rpm.SupplyStatus, rpm.BidirectionalSupply, rpm.DisconnectableSupply, rpm.MaximumProducedPower, rpm.SupplyStartDate, rpm.SupplyEndDate, reductionFactor);

            cmoRpmReq.Payload[0].Billing = BuildBilling(rpm.BillingStartDate, rpm.BillingPeriodicity, rpm.LoadProfileSamplingFrequency);

            cmoRpmReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(rpm.DeviceDisplayCode, rpm.DeviceDisplayLanguage, rpm.DeviceDisplayCustomerCode, rpm.DeviceDisplayTraderDescription, rpm.DeviceDisplayTraderPhoneNumber, rpm.DeviceDisplaySupplyContractStartDate, rpm.DeviceDisplayCustomMessages, rpm.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(rpm.Tsen, rpm.PrimaryElementRatioTransformer, rpm.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(rpm.TariffCode, rpm.BidirectionalSupply, rpm.CalendarCode, rpm.AvailablePowerT1, rpm.AvailablePowerT2, rpm.AvailablePowerT3, rpm.AvailablePowerT4, rpm.AvailablePowerT5, rpm.AvailablePowerT6, rpm.EngagedPowerT1, rpm.EngagedPowerT2, rpm.EngagedPowerT3, rpm.EngagedPowerT4, rpm.EngagedPowerT5, rpm.EngagedPowerT6, rpm.TariffConfigurations)
            };

            return cmoRpmReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_RCL_Request_2G(InternalCommandHesV1 request, DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 rcl)
        {
            var workOrderType = WorkOrderType.RCL.GetDbValue();

            var cmoRclReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, rcl.CompanyCode, workOrderType);

            cmoRclReq.Payload[0].Modulation = BuildModulation(rcl.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoRclReq.Payload[0].SupplyContract = BuildSupplyContract(rcl.PegiCode);

            cmoRclReq.Payload[0].CurrentSupply = BuildCurrentSupply(rcl.CurrentSupplyStatus, rcl.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = rcl.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoRclReq.Payload[0].RequestedSupply = BuildRequestedSupply(rcl.SupplyStatus, rcl.BidirectionalSupply, rcl.DisconnectableSupply, rcl.MaximumProducedPower, rcl.SupplyStartDate, rcl.SupplyEndDate, reductionFactor);

            cmoRclReq.Payload[0].Billing = BuildBilling(rcl.BillingStartDate, rcl.BillingPeriodicity, rcl.LoadProfileSamplingFrequency);

            MdmDeviceLanguage language = rcl.DeviceDisplayLanguage.GetValueOrDefault(_defaultDeviceLanguageForDeviceLanguageReprogramming);
            cmoRclReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(rcl.DeviceDisplayCode, language, rcl.DeviceDisplayCustomerCode, rcl.DeviceDisplayTraderDescription, rcl.DeviceDisplayTraderPhoneNumber, rcl.DeviceDisplaySupplyContractStartDate, rcl.DeviceDisplayCustomMessages, rcl.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(rcl.Tsen, rcl.PrimaryElementRatioTransformer, rcl.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(rcl.TariffCode, rcl.BidirectionalSupply, rcl.CalendarCode, rcl.AvailablePowerT1, rcl.AvailablePowerT2, rcl.AvailablePowerT3, rcl.AvailablePowerT4, rcl.AvailablePowerT5, rcl.AvailablePowerT6, rcl.EngagedPowerT1, rcl.EngagedPowerT2, rcl.EngagedPowerT3, rcl.EngagedPowerT4, rcl.EngagedPowerT5, rcl.EngagedPowerT6, rcl.TariffConfigurations)
            };

            return cmoRclReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_RCD_Request_2G(InternalCommandHesV1 request, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 rcd)
        {
            var workOrderType = WorkOrderType.RCD.GetDbValue();

            var cmoRcdReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, rcd.CompanyCode, workOrderType);

            cmoRcdReq.Payload[0].Modulation = BuildModulation(rcd.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoRcdReq.Payload[0].SupplyContract = BuildSupplyContract(rcd.PegiCode);

            cmoRcdReq.Payload[0].CurrentSupply = BuildCurrentSupply(rcd.CurrentSupplyStatus, rcd.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = rcd.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoRcdReq.Payload[0].RequestedSupply = BuildRequestedSupply(rcd.SupplyStatus, rcd.BidirectionalSupply, rcd.DisconnectableSupply, rcd.MaximumProducedPower, rcd.SupplyStartDate, rcd.SupplyEndDate, reductionFactor);

            cmoRcdReq.Payload[0].Billing = BuildBilling(rcd.BillingStartDate, rcd.BillingPeriodicity, rcd.LoadProfileSamplingFrequency);

            MdmDeviceLanguage language = rcd.DeviceDisplayLanguage.GetValueOrDefault(_defaultDeviceLanguageForDeviceLanguageReprogramming);
            cmoRcdReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(rcd.DeviceDisplayCode, language, rcd.DeviceDisplayCustomerCode, rcd.DeviceDisplayTraderDescription, rcd.DeviceDisplayTraderPhoneNumber, rcd.DeviceDisplaySupplyContractStartDate, rcd.DeviceDisplayCustomMessages, rcd.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(rcd.Tsen, rcd.PrimaryElementRatioTransformer, rcd.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(rcd.TariffCode, rcd.BidirectionalSupply, rcd.CalendarCode, rcd.AvailablePowerT1, rcd.AvailablePowerT2, rcd.AvailablePowerT3, rcd.AvailablePowerT4, rcd.AvailablePowerT5, rcd.AvailablePowerT6, rcd.EngagedPowerT1, rcd.EngagedPowerT2, rcd.EngagedPowerT3, rcd.EngagedPowerT4, rcd.EngagedPowerT5, rcd.EngagedPowerT6, rcd.TariffConfigurations)
            };

            return cmoRcdReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_Cancellation_Request_2G(InternalCommandHesV1 request, CancellationCommandContentExtendedV1 canc)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            WorkOrderActivityCancellationRequest1 cmoCancReq = new WorkOrderActivityCancellationRequest1()
            {
                Header = new WorkOrderActivityCancellationRequest1.HeaderRequest()
                {
                    MessageID = requestIdentifier,
                    CorrelationID = requestIdentifier,
                    Verb = Verb.Create,
                    Noun = Noun.WorkOrderActivityCancellationRequest,
                    Source = _defaultSource,
                    Target = _defaultTarget,
                    Revision = _defaultRevisionVersion,
                    Timestamp = DateTime.Now,
                },
                Payload = new Payload
                {
                    WorkOrderActivityCancellationRequest = new WorkOrderActivityCancellationRequest()
                    {
                        RequestId = canc.RequestIdToCancel,
                        WorkOrder = new CancellationRequestWorkOrder()
                        {
                            ActivityId = canc.RequestIdToCancel,
                        }
                    }
                }
            };

            if (!canc.CompanyCode.IsNullOrEmpty())
            {
                cmoCancReq.Header.User = new User1()
                {
                    Organization = canc.CompanyCode,
                };
            }

            return cmoCancReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_RCT_Request_2G(InternalCommandHesV1 request, TariffReprogrammingElectricCommandContentExtendedV1 rct)
        {
            var workOrderType = WorkOrderType.RCT.GetDbValue();

            var cmoRctReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, rct.CompanyCode, workOrderType);

            cmoRctReq.Payload[0].Modulation = BuildModulation(rct.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoRctReq.Payload[0].SupplyContract = BuildSupplyContract(rct.PegiCode);

            cmoRctReq.Payload[0].CurrentSupply = BuildCurrentSupply(rct.CurrentSupplyStatus, rct.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = rct.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoRctReq.Payload[0].RequestedSupply = BuildRequestedSupply(rct.SupplyStatus, rct.BidirectionalSupply, rct.DisconnectableSupply, rct.MaximumProducedPower, rct.SupplyStartDate, rct.SupplyEndDate, reductionFactor);

            cmoRctReq.Payload[0].Billing = BuildBilling(rct.BillingStartDate, rct.BillingPeriodicity, rct.LoadProfileSamplingFrequency);

            cmoRctReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(rct.DeviceDisplayCode, rct.DeviceDisplayLanguage, rct.DeviceDisplayCustomerCode, rct.DeviceDisplayTraderDescription, rct.DeviceDisplayTraderPhoneNumber, rct.DeviceDisplaySupplyContractStartDate, rct.DeviceDisplayCustomMessages, rct.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(rct.Tsen, rct.PrimaryElementRatioTransformer, rct.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(rct.TariffCode, rct.BidirectionalSupply, rct.CalendarCode, rct.AvailablePowerT1, rct.AvailablePowerT2, rct.AvailablePowerT3, rct.AvailablePowerT4, rct.AvailablePowerT5, rct.AvailablePowerT6, rct.EngagedPowerT1, rct.EngagedPowerT2, rct.EngagedPowerT3, rct.EngagedPowerT4, rct.EngagedPowerT5, rct.EngagedPowerT6, rct.TariffConfigurations)
            };

            return cmoRctReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_LPC_Request_2G(InternalCommandHesV1 request, WorkOrderDataReadingElectricContentExtendedV1 ddr)
        {
            var workOrderType = WorkOrderType.LPC.GetDbValue();

            var cmoLpcReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, ddr.CompanyCode, workOrderType);

            cmoLpcReq.Payload[0].Modulation = BuildModulation(ddr.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoLpcReq.Payload[0].SupplyContract = BuildSupplyContract(ddr.PegiCode);

            cmoLpcReq.Payload[0].CurrentSupply = BuildCurrentSupply(ddr.CurrentSupplyStatus, ddr.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = ddr.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoLpcReq.Payload[0].RequestedSupply = BuildRequestedSupply(ddr.SupplyStatus, ddr.BidirectionalSupply, ddr.DisconnectableSupply, ddr.MaximumProducedPower, ddr.SupplyStartDate, ddr.SupplyEndDate, reductionFactor);

            cmoLpcReq.Payload[0].Billing = BuildBilling(ddr.BillingStartDate, ddr.BillingPeriodicity, ddr.LoadProfileSamplingFrequency);

            cmoLpcReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(ddr.DeviceDisplayCode, ddr.DeviceDisplayLanguage, ddr.DeviceDisplayCustomerCode, ddr.DeviceDisplayTraderDescription, ddr.DeviceDisplayTraderPhoneNumber, ddr.DeviceDisplaySupplyContractStartDate, ddr.DeviceDisplayCustomMessages, ddr.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(ddr.Tsen, ddr.PrimaryElementRatioTransformer, ddr.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(ddr.TariffCode, ddr.BidirectionalSupply, ddr.CalendarCode, ddr.AvailablePowerT1, ddr.AvailablePowerT2, ddr.AvailablePowerT3, ddr.AvailablePowerT4, ddr.AvailablePowerT5, ddr.AvailablePowerT6, ddr.EngagedPowerT1, ddr.EngagedPowerT2, ddr.EngagedPowerT3, ddr.EngagedPowerT4, ddr.EngagedPowerT5, ddr.EngagedPowerT6, ddr.TariffConfigurations)
            };

            return cmoLpcReq.SerializeAsXml(Encoding.UTF8);
        }

        private static string GetEnterCMO_LPP_Request_2G(InternalCommandHesV1 request, WorkOrderDataReadingElectricContentExtendedV1 ddr)
        {
            var workOrderType = WorkOrderType.LPP.GetDbValue();

            var cmoLpcReq = CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(request, ddr.CompanyCode, workOrderType);

            cmoLpcReq.Payload[0].Modulation = BuildModulation(ddr.ReductionFactor, _defaultReductionFactorForSupplyActivation);

            cmoLpcReq.Payload[0].SupplyContract = BuildSupplyContract(ddr.PegiCode);

            cmoLpcReq.Payload[0].CurrentSupply = BuildCurrentSupply(ddr.CurrentSupplyStatus, ddr.CurrentBidirectionalSupply, _defaultCurrentSupplyStatusForDeviceReprogramming);

            uint reductionFactor = ddr.ReductionFactor ?? _defaultReductionFactorForSupplyActivation;
            cmoLpcReq.Payload[0].RequestedSupply = BuildRequestedSupply(ddr.SupplyStatus, ddr.BidirectionalSupply, ddr.DisconnectableSupply, ddr.MaximumProducedPower, ddr.SupplyStartDate, ddr.SupplyEndDate, reductionFactor);

            cmoLpcReq.Payload[0].Billing = BuildBilling(ddr.BillingStartDate, ddr.BillingPeriodicity, ddr.LoadProfileSamplingFrequency);

            cmoLpcReq.Payload[0].MeterConfiguration = new MeterConfiguration()
            {
                Display = BuildMeterConfigurationDeviceDisplay(ddr.DeviceDisplayCode, ddr.DeviceDisplayLanguage, ddr.DeviceDisplayCustomerCode, ddr.DeviceDisplayTraderDescription, ddr.DeviceDisplayTraderPhoneNumber, ddr.DeviceDisplaySupplyContractStartDate, ddr.DeviceDisplayCustomMessages, ddr.DeviceDisplayMessageMode),

                TechnicalConfiguration = BuildMeterConfigurationTechnicalConfiguration(ddr.Tsen, ddr.PrimaryElementRatioTransformer, ddr.SecondaryElementRatioTransformer),

                MeasureProfile = BuildMeasureProfile(ddr.TariffCode, ddr.BidirectionalSupply, ddr.CalendarCode, ddr.AvailablePowerT1, ddr.AvailablePowerT2, ddr.AvailablePowerT3, ddr.AvailablePowerT4, ddr.AvailablePowerT5, ddr.AvailablePowerT6, ddr.EngagedPowerT1, ddr.EngagedPowerT2, ddr.EngagedPowerT3, ddr.EngagedPowerT4, ddr.EngagedPowerT5, ddr.EngagedPowerT6, ddr.TariffConfigurations)
            };

            return cmoLpcReq.SerializeAsXml(Encoding.UTF8);
        }

        private static WorkOrderActivityExecutionRequest CreateWorkOrderActivityExecutionRequestWithHeaderAndBaseValues(InternalCommandHesV1 request, string companyCode, string workOrderActivityType)
        {
            var requestIdentifier = BuildRequestIdentifier(request);

            WorkOrderActivityExecutionRequest workOrder = new WorkOrderActivityExecutionRequest()
            {
                Header = new WorkOrderActivityExecutionRequest.HeaderRequest()
                {
                    MessageID = requestIdentifier,
                    Verb = Verb.Create,
                    Noun = Noun.WorkOrderActivityRequest,
                    Source = _defaultSource,
                    Target = _defaultTarget,
                    Revision = _defaultRevisionVersion,
                    Timestamp = DateTime.Now,
                },
                Payload = new WorkOrderActivityRequest[1]
            };

            if (!companyCode.IsNullOrEmpty())
            {
                workOrder.Header.User = new User()
                {
                    Organization = companyCode
                };
            }

            workOrder.Payload[0] = new WorkOrderActivityRequest()
            {
                RequestId = requestIdentifier,
                ActivityId = requestIdentifier,
                ActivityType = workOrderActivityType,
                Meter = new Meter()
                {
                    PodId = request.SupplyPointCode,
                    SerialNumber = request.DeviceSerialNumber
                },
                Schedule = new Schedule()
                {
                    Start = request.StartDate ?? DateTime.Now,
                    End = request.DueDate,
                    EnableNotCommissionedMeterRetrySpecified = true,
                    EnableNotCommissionedMeterRetry = _defaultEnableNotCommissionedMeterRetry,
                    DisableVerificationCheckSpecified = true,
                    DisableVerificationCheck = _defaultDisableVerificationCheck,
                    EnableErrorBaseRetrySpecified = true,
                    EnableErrorBaseRetry = _defaultEnableErrorBaseRetry
                }
            };

            return workOrder;
        }

        private static Modulation BuildModulation(uint? reductionFactor, uint defaultReductionFactor)
        {
            var modulation = new Modulation()
            {
                ReductionFactor = reductionFactor.HasValue ? reductionFactor.Value.ToString() : defaultReductionFactor.ToString(),
            };

            return modulation;
        }

        private static MeasureProfile BuildMeasureProfile(string tariffCode, bool? bidirectionalSupply, string calendarCode, uint? availablePowerT1, uint? availablePowerT2, uint? availablePowerT3, uint? availablePowerT4, uint? availablePowerT5, uint? availablePowerT6, uint? engagedPowerT1, uint? engagedPowerT2, uint? engagedPowerT3, uint? engagedPowerT4, uint? engagedPowerT5, uint? engagedPowerT6, List<DayTariffConfigurationV1> tariffConfigurations)
        {
            var measureProfile = new MeasureProfile()
            {
                TOUProfile = new TOUProfile()
                {
                    Code = tariffCode ?? MapTariffCode(bidirectionalSupply),
                    Power = new Power()
                    {
                        VariablePower = new VariablePower[1]
                        {
                            new VariablePower()
                            {
                                Band1 = new PowerStructure()
                                {
                                    PowerAvailable = availablePowerT1.GetWattOrDefaultForForSecondGenerationExecutionStrategy(),
                                    PowerContractual = engagedPowerT1.GetWattOrDefaultForForSecondGenerationExecutionStrategy()
                                },
                                Band2 = new PowerStructure()
                                {
                                    PowerAvailable = availablePowerT2.GetWattOrDefaultForForSecondGenerationExecutionStrategy(),
                                    PowerContractual = engagedPowerT2.GetWattOrDefaultForForSecondGenerationExecutionStrategy()
                                },
                                Band3 = new PowerStructure()
                                {
                                    PowerAvailable = availablePowerT3.GetWattOrDefaultForForSecondGenerationExecutionStrategy(),
                                    PowerContractual = engagedPowerT3.GetWattOrDefaultForForSecondGenerationExecutionStrategy()
                                },
                                Band4 = new PowerStructure()
                                {
                                    PowerAvailable = availablePowerT4.GetWattOrDefaultForForSecondGenerationExecutionStrategy(),
                                    PowerContractual = engagedPowerT4.GetWattOrDefaultForForSecondGenerationExecutionStrategy()
                                },
                                Band5 = new PowerStructure()
                                {
                                    PowerAvailable = availablePowerT5.GetWattOrDefaultForForSecondGenerationExecutionStrategy(),
                                    PowerContractual = engagedPowerT5.GetWattOrDefaultForForSecondGenerationExecutionStrategy()
                                },
                                Band6 = new PowerStructure()
                                {
                                    PowerAvailable = availablePowerT6.GetWattOrDefaultForForSecondGenerationExecutionStrategy(),
                                    PowerContractual = engagedPowerT6.GetWattOrDefaultForForSecondGenerationExecutionStrategy()
                                },
                            }
                        }
                    },
                    TOU = new TOU()
                    {
                        Code = null, // rif: "R: Configurazione Tariffe", 06/10/2021 12:40
                    }
                },
                Holidays = new Holidays()
                {
                    CalendarCode = !calendarCode.IsNullOrWhiteSpace() ? calendarCode : _defaultCalendarCode
                }
            };

            if (tariffConfigurations != null && tariffConfigurations.Count > 0)
            {
                measureProfile.TOUProfile.TOU.WeeklyTOU = new WeeklyTOU[1];

                measureProfile.TOUProfile.TOU.WeeklyTOU[0] = new WeeklyTOU();
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Monday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Monday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Tuesday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Tuesday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Wednesday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Wednesday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Thursday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Thursday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Friday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Friday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Saturday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Saturday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Sunday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Sunday).FirstOrDefault());
                measureProfile.TOUProfile.TOU.WeeklyTOU[0].Holiday = MapTariffsForDay(tariffConfigurations.Where(x => x.Day == MdmTariffDay.Holiday).FirstOrDefault());

                measureProfile.TOUProfile.TOU.AnnualTOU = new AnnualTOU[1]
                {
                    new AnnualTOU()
                    {
                        Code = null,
                        EndDay = ANNUALTOU_FIXED_END_DAY,
                        EndMonth = ANNUALTOU_FIXED_END_MONTH,
                        WeeklyTOUId = ANNUALTOU_FIXED_WEEKLY_TOU_ID,
                    }
                };
            }

            return measureProfile;
        }

        private static DayTier[] MapTariffsForDay(DayTariffConfigurationV1 mdmDayTariffConfiguration)
        {
            if (mdmDayTariffConfiguration == null || mdmDayTariffConfiguration.Configurations.IsNullOrEmpty())
                return null;

            mdmDayTariffConfiguration.Configurations = mdmDayTariffConfiguration.Configurations.OrderBy(x => x.EndTime).ToList();

            var mdmTiersCount = mdmDayTariffConfiguration.Configurations.Count();
            var dayTiers = new DayTier[mdmTiersCount];

            for (int i = 0; i < mdmTiersCount; i++)
            {
                var mdmDayTier = mdmDayTariffConfiguration.Configurations.ElementAt(i);

                int tmpIdTou;
                if (!int.TryParse(mdmDayTier.Code, out tmpIdTou))
                    throw new OperationCanceledException($"Could not parse DayTariffConfigurationV1.Code \"{mdmDayTier.Code}\" to a IdTOU (not a number?)");

                var dayTier = new DayTier()
                {
                    IdTOU = tmpIdTou
                };

                if (i < mdmTiersCount - 1)
                {
                    dayTier.Hour = mdmDayTier.EndTime.Value.Hours;
                    dayTier.Minutes = mdmDayTier.EndTime.Value.Minutes;
                }
                else
                {
                    dayTier.Hour = 0;
                    dayTier.Minutes = 0;
                }

                dayTiers[i] = dayTier;
            }

            return dayTiers;
        }

        private static Billing BuildBilling(DateTime? startDate, uint? periodicity, uint? samplingFrequency)
        {
            DateTime today = DateTime.Today;
            DateTime defaultBillingInitialDate = new DateTime(today.Year, today.Month, 1, 0, 0, 0);

            var billing = new Billing()
            {
                InitialDate = startDate.GetValueOrDefault(defaultBillingInitialDate),
                Periodicity = periodicity.HasValue ? periodicity.Value.ToString() : _defaultBillingPeriodicity.ToString(),
                SampleFrequency = samplingFrequency.HasValue ? samplingFrequency.ToString() : _defaultSampleFrequency.ToString()
            };

            return billing;
        }

        private static CurrentSupply BuildCurrentSupply(MdmSupplyStatus? currentSupplyStatus, bool? currentBidirectionalSupply, MdmSupplyStatus defaultSupplyStatus)
        {
            var currentSupply = new CurrentSupply()
            {
                ActiveSupply = currentSupplyStatus.GetValueOrDefault(defaultSupplyStatus) == MdmSupplyStatus.Activated,
                BidirectionalSupply = currentBidirectionalSupply.GetValueOrDefault(_defaultCurrentBidirectionalSupply),
            };

            return currentSupply;
        }

        private static RequestedSupply BuildRequestedSupply(MdmSupplyStatus? supplyStatus, bool? bidirectionalSupply, bool? disconnectableSupply, uint? maximumProducedPower, DateTime? supplyStartDate, DateTime? supplyEndDate, uint reductionFactor)
        {
            MdmSupplyStatus defaultSupplyStatus = reductionFactor > 0 ? MdmSupplyStatus.Activated : MdmSupplyStatus.Disconnected;

            var requestedSupply = new RequestedSupply()
            {
                ActiveSupply = supplyStatus.GetValueOrDefault(defaultSupplyStatus) == MdmSupplyStatus.Activated,
                BidirectionalSupply = bidirectionalSupply.GetValueOrDefault(_defaultBidirectionalSupply),
                BoundedSupply = disconnectableSupply.GetValueOrDefault(_defaultDisconnectableSupply),
                MaximumProducedPower = maximumProducedPower.HasValue ? maximumProducedPower.Value.ToString() : _defaultMaximumProducedPower.ToString(),
                SupplyStartSpecified = true,
                SupplyStart = supplyStartDate.GetValueOrDefault(_defaultSupplyStartDate),
                SupplyEndSpecified = true,
                SupplyEnd = supplyEndDate.GetValueOrDefault(_defaultSupplyEndDate)
            };

            return requestedSupply;
        }

        private static SupplyContract BuildSupplyContract(string pegiCode)
        {
            int tempPegiCode;
            bool pegiCodeSpecified = int.TryParse(pegiCode, out tempPegiCode);

            var supplyContract = new SupplyContract()
            {
                RetailerContractStartDateSpecified = false,
                PegiSpecified = pegiCodeSpecified,
                Pegi = tempPegiCode
            };

            return supplyContract;
        }

        private static Display BuildMeterConfigurationDeviceDisplay(string code, MdmDeviceLanguage? language, string customerCode, string traderDescription, string traderPhone, DateTime? supplyContractStartDate, List<string> customMessages, MdmDeviceDisplayMessageMode? displayMessageMode)
        {
            var displayMessages = new List<DisplayMessage>();

            bool displayMessagesEnabled = MapDeviceDisplayMessageMode(displayMessageMode);

            if (!customerCode.IsNullOrWhiteSpace())
            {
                displayMessages.AddDisplayMessageItem(new DisplayMessage()
                {
                    Key = _deviceDisplayCustomerCodeKey,
                    Value = customerCode,
                    Enabled = displayMessagesEnabled,
                });
            }

            if (!traderDescription.IsNullOrWhiteSpace())
            {
                displayMessages.AddDisplayMessageItem(new DisplayMessage()
                {
                    Key = _deviceDisplayTraderNameKey,
                    Value = traderDescription,
                    Enabled = displayMessagesEnabled,
                });
            }

            if (!traderPhone.IsNullOrWhiteSpace())
            {
                displayMessages.AddDisplayMessageItem(new DisplayMessage()
                {
                    Key = _deviceDisplayTraderPhoneKey,
                    Value = traderPhone,
                    Enabled = displayMessagesEnabled,
                });
            }

            if (supplyContractStartDate.HasValue)
            {
                displayMessages.AddDisplayMessageItem(new DisplayMessage()
                {
                    Key = _deviceDisplayContractStartDateKey,
                    Value = supplyContractStartDate?.ToString(_deviceDisplaySupplyContractStartDateFormat, CultureInfo.InvariantCulture),
                    Enabled = displayMessagesEnabled,
                });
            }

            if (customMessages != null && customMessages.Count > 0)
            {
                var deviceDisplayCustomMessageKeyItems = new Dictionary<int, string>()
                {
                    { 1, _deviceDisplayCustomMessage1Key },
                    { 2, _deviceDisplayCustomMessage2Key },
                    { 3, _deviceDisplayCustomMessage3Key },
                    { 4, _deviceDisplayCustomMessage4Key },
                    { 5, _deviceDisplayCustomMessage5Key }
                };

                for (int i = 1; i <= deviceDisplayCustomMessageKeyItems.Count; i++)
                {
                    if (AddCustomMessageValueForDeviceDisplay(customMessages, i))
                    {
                        displayMessages.AddDisplayMessageItem(new DisplayMessage()
                        {
                            Key = deviceDisplayCustomMessageKeyItems[i],
                            Value = customMessages[i - 1],
                            Enabled = displayMessagesEnabled,
                        });
                    }
                }
            }

            var display = new Display()
            {
                Code = code,
                Language = language.HasValue ? language.ToString() : _defaultDeviceLanguageForDeviceLanguageReprogramming.ToString(),
                DisplayMessage = displayMessages?.ToArray(),
            };

            return display;
        }

        private static TechnicalConfiguration BuildMeterConfigurationTechnicalConfiguration(uint? tsen, uint? primaryElementRatioTransformer, uint? secondaryElementRatioTransformer)
        {
            var technicalConfiguration = new TechnicalConfiguration()
            {
                Tsen = tsen.HasValue ? tsen.Value.ToString() : _defaultTsen.ToString(),
                PowerOverVoltageProtectionEnabledSpecified = false,
                RatioTransformerConfiguration = new RatioTransformerConfiguration()
                {
                    Primary = primaryElementRatioTransformer.HasValue ? primaryElementRatioTransformer.Value.ToString() : _defaultRatioTransformerValue,
                    Secondary = secondaryElementRatioTransformer.HasValue ? secondaryElementRatioTransformer.Value.ToString() : _defaultRatioTransformerValue,
                }
            };

            return technicalConfiguration;
        }

        private static bool AddCustomMessageValueForDeviceDisplay(List<string> customMessages, int index)
        {
            if (customMessages == null)
                return false;

            if (customMessages.Count < index)
                return false;

            if (customMessages[index - 1].IsNullOrEmpty())
                return false;

            return true;
        }

        private static bool MapDeviceDisplayMessageMode(MdmDeviceDisplayMessageMode? mode)
        {
            // set default value
            if (!mode.HasValue)
                mode = MdmDeviceDisplayMessageMode.Visualization;

            switch (mode.Value)
            {
                case MdmDeviceDisplayMessageMode.Configuration:
                    return false;
                case MdmDeviceDisplayMessageMode.Visualization:
                default:
                    return true;
            }
        }
    }
}