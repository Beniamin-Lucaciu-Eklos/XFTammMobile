using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.ElectricContents;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public static class WorkOrderContentV1Extensions
    {
        private const uint DefaultReductionFactorForActivatedSupply = 100;
        private const uint DefaultReductionFactorForReducedSupply = 15;
        private const uint DefaultReductionFactorForDisconnectedSupply = 0;

        public static MdmSupplyStatus? ComputeSupplyStatusFromReductionFactor(this uint? reductionFactor)
        {
            if (!reductionFactor.HasValue)
                return null;

            return reductionFactor.Value > 0 ? MdmSupplyStatus.Activated : MdmSupplyStatus.Disconnected;
        }

        public static string GetTariffCodeOrDefault(this string requestedTariffCode, bool? bidirectionalSupply, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!requestedTariffCode.IsNullOrWhiteSpace())
                return requestedTariffCode;

            var isBidirectional = bidirectionalSupply ?? defaultWoSettings.BidirectionalSupply ?? true;

            return isBidirectional ? defaultWoSettings.BidirectionalSupplyTariffCode : defaultWoSettings.UnidirectionalSupplyTariffCode;
        }

        public static DateTime? GetSupplyStartDateOrDefault(this DateTime? supplyStartDate, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return supplyStartDate ?? defaultWoSettings.SupplyStartDate;
        }

        public static DateTime? GetSupplyEndDateOrDefault(this DateTime? supplyEndDate, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return supplyEndDate ?? defaultWoSettings.SupplyEndDate;
        }

        public static uint? GetTsenOrDefault(this uint? tsen, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return tsen ?? defaultWoSettings.Tsen;
        }

        public static uint? GetDefaultLoadProfileSamplingFrequencyOrDefault(this uint? value, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return value ?? defaultWoSettings.LoadProfileSamplingFrequency;
        }

        public static uint? GetBillingPeriodicityOrDefault(this uint? value, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return value ?? defaultWoSettings.BillingPeriodicity;
        }

        public static uint? GetReadingDayOrDefault(this uint? value, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return value ?? defaultWoSettings.ReadingDay;
        }

        public static uint? GetReadingMonthOrDefault(this uint? value, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return value ?? defaultWoSettings.ReadingMonth;
        }

        public static uint? GetReadingRecurrenceOrDefault(this uint? value, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return value ?? defaultWoSettings.ReadingRecurrence;
        }

        public static string GetPegiCodeOrDefault(this string requestedPegiCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return requestedPegiCode.IfNullOrEmpty(() => defaultWoSettings.PegiCode);
        }

        public static string GetAlternativeSupplyPointCodeOrDefault(this string requestedAlternativeSupplyPointCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return requestedAlternativeSupplyPointCode.IfNullOrEmpty(() => defaultWoSettings.AlternativeSupplyPointCode);
        }

        public static MdmNetworkConnectionKind? GetNetworkConnectionKindOrDefault(this MdmNetworkConnectionKind? requestedNetworkConnectionKind, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return requestedNetworkConnectionKind ?? defaultWoSettings.NetworkConnectionKind;
        }

        public static DeviceDisplayPropertiesV1 GetDeviceDisplayPropertiesOrDefault(List<string> deviceDisplayCustomMessages, string deviceDisplayTraderDescription, string deviceDisplayTraderPhoneNumber, string deviceDisplayCustomerCode, DateTime? deviceDisplaySupplyContractStartDate, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            string message1 = deviceDisplayCustomMessages?.FirstOrDefault();
            string message2 = deviceDisplayCustomMessages?.Skip(1).FirstOrDefault();
            string message3 = deviceDisplayCustomMessages?.Skip(2).FirstOrDefault();
            string message4 = deviceDisplayCustomMessages?.Skip(3).FirstOrDefault();
            string message5 = deviceDisplayCustomMessages?.Skip(4).FirstOrDefault();

            bool atLeastOnDisplayTraderPropertyIsPresent = !message1.IsNullOrWhiteSpace() ||
                     !message2.IsNullOrWhiteSpace() ||
                     !message3.IsNullOrWhiteSpace() ||
                     !message4.IsNullOrWhiteSpace() ||
                     !message5.IsNullOrWhiteSpace() ||
                     !deviceDisplayTraderDescription.IsNullOrWhiteSpace() ||
                     !deviceDisplayTraderPhoneNumber.IsNullOrWhiteSpace() ||
                     !deviceDisplayCustomerCode.IsNullOrWhiteSpace() ||
                     deviceDisplaySupplyContractStartDate.HasValue;

            if (atLeastOnDisplayTraderPropertyIsPresent)
            {
                if (message1.IsNullOrWhiteSpace())
                    message1 = defaultWoSettings.DeviceDisplayCustomMessage1;

                if (message2.IsNullOrWhiteSpace())
                    message2 = defaultWoSettings.DeviceDisplayCustomMessage2;

                if (message3.IsNullOrWhiteSpace())
                    message3 = defaultWoSettings.DeviceDisplayCustomMessage3;

                if (message4.IsNullOrWhiteSpace())
                    message4 = defaultWoSettings.DeviceDisplayCustomMessage4;

                if (message5.IsNullOrWhiteSpace())
                    message5 = defaultWoSettings.DeviceDisplayCustomMessage5;

                if (deviceDisplayTraderDescription.IsNullOrWhiteSpace())
                    deviceDisplayTraderDescription = defaultWoSettings.DeviceDisplayTraderDescription;

                if (deviceDisplayTraderPhoneNumber.IsNullOrWhiteSpace())
                    deviceDisplayTraderPhoneNumber = defaultWoSettings.DeviceDisplayTraderPhoneNumber;

                if (deviceDisplayCustomerCode.IsNullOrWhiteSpace())
                    deviceDisplayCustomerCode = defaultWoSettings.DeviceDisplayCustomerCode;

                if (!deviceDisplaySupplyContractStartDate.HasValue)
                    deviceDisplaySupplyContractStartDate = defaultWoSettings.DeviceDisplaySupplyContractStartDate;
            }

            return new DeviceDisplayPropertiesV1()
            {
                DeviceDisplayCustomMessages = new string[] { message1, message2, message3, message4, message5 }.ToList(),
                DeviceDisplayCustomerCode = deviceDisplayCustomerCode,
                DeviceDisplaySupplyContractStartDate = deviceDisplaySupplyContractStartDate,
                DeviceDisplayTraderDescription = deviceDisplayTraderDescription,
                DeviceDisplayTraderPhoneNumber = deviceDisplayTraderPhoneNumber,
            };
        }

        public static string GetCalendarCodeOrDefault(this string requestedCalendarCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!requestedCalendarCode.IsNullOrWhiteSpace())
                return requestedCalendarCode;

            return defaultWoSettings.CalendarCode;
        }

        public static string GetTechnologyCodeOrDefault(this string requestedTechnologyCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!requestedTechnologyCode.IsNullOrWhiteSpace())
                return requestedTechnologyCode;

            return defaultWoSettings.TechnologyCode;
        }

        public static DateTime? GetBillingStartDateOrDefault(this DateTime? requestedBillingStartDate, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (requestedBillingStartDate.HasValue)
                return requestedBillingStartDate.Value;

            return defaultWoSettings.BillingStartDate;
        }

        public static MdmDeviceDisplayMessageMode? GetDeviceDisplayMessageModeOrDefault(this MdmDeviceDisplayMessageMode? requestedDeviceDisplayMessageMode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (requestedDeviceDisplayMessageMode.HasValue)
                return requestedDeviceDisplayMessageMode.Value;

            return defaultWoSettings.DeviceDisplayMessageMode;
        }

        public static uint? GetLoadProfilesDepthDaysOrDefault(this uint? value, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            return value ?? defaultWoSettings.LoadProfilesDepthDays;
        }


        public static void FillSpecializedContentWithDefaultData(this WorkOrderSupplyActivationElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.ReductionFactor = DefaultReductionFactorForActivatedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.SupplyActivation.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderContractDataVariationsElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.ReductionFactor = DefaultReductionFactorForActivatedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.ContractDataVariations.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderSupplyDisconnectionElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.ReductionFactor = DefaultReductionFactorForDisconnectedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.SupplyDisconnection.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderAccountTransferElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!specializedContent.ReductionFactor.HasValue)
                specializedContent.ReductionFactor = DefaultReductionFactorForActivatedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.CompanyCode = MdmCommandCode.AccountTransfer.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this DeviceReprogrammingElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            if (!specializedContent.SupplyStatus.HasValue)
                specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.DeviceReprogramming.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            if (!specializedContent.SupplyStatus.HasValue)
                specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.DeviceDisplayLanguageReprogramming.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this DeviceDisplayReprogrammingElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            if (!specializedContent.SupplyStatus.HasValue)
                specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.DeviceDisplayReprogramming.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this TariffReprogrammingElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            if (!specializedContent.SupplyStatus.HasValue)
                specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.TariffReprogramming.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this DiagnosticsResetElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = MdmCommandCode.DiagnosticsReset.GetDefaultCompanyCode(defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!specializedContent.ReductionFactor.HasValue)
                specializedContent.ReductionFactor = DefaultReductionFactorForReducedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.SupplyReductionForArrearage.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.ReductionFactor = DefaultReductionFactorForDisconnectedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.SupplyDisconnectionForArrearage.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.ReductionFactor = DefaultReductionFactorForActivatedSupply;
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.SupplyActivationPostArrearage.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderInstallationElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.NetworkConnectionKind = GetNetworkConnectionKindOrDefault(specializedContent.NetworkConnectionKind, defaultWoSettings);
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.Installation.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderEmergencyInstallationElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.NetworkConnectionKind = GetNetworkConnectionKindOrDefault(specializedContent.NetworkConnectionKind, defaultWoSettings);
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.EmergencyInstallation.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderRemovalElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = MdmCommandCode.Removal.GetDefaultCompanyCode(defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderShiftingElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.NetworkConnectionKind = GetNetworkConnectionKindOrDefault(specializedContent.NetworkConnectionKind, defaultWoSettings);
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.Shifting.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this IWorkOrderSubstitutionElectricContentExtendedV1 specializedContent, string commandCode, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.NetworkConnectionKind = GetNetworkConnectionKindOrDefault(specializedContent.NetworkConnectionKind, defaultWoSettings);
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.CompanyCode = commandCode.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderEmergencySubstitutionElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.NetworkConnectionKind = GetNetworkConnectionKindOrDefault(specializedContent.NetworkConnectionKind, defaultWoSettings);
            specializedContent.CompanyCode = MdmCommandCode.EmergencySubstitution.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);
        }


        public static void FillSpecializedContentWithDefaultData(this WorkOrderDataReadingElectricContentExtendedV1 specializedContent, InternalWorkOrderV1 iwo, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.FillSpecializedContentWithDefaultData(iwo.RequestedStartDate, iwo.StartDate, iwo.DueDate);
            string commandCode = ComputePrimaryDataReadingCommandCode(specializedContent);
            specializedContent.CompanyCode = commandCode.GetDefaultCompanyCode(defaultWoSettings);
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderDataReadingElectricContentExtendedV1 specializedContent, DateTime? requestedStartDate, DateTime? startDate, DateTime? dueDate)
        {
            if (specializedContent.Criteria == MdmDataReadingFilterMode.First || specializedContent.Criteria == MdmDataReadingFilterMode.Last)
            {
                if (!specializedContent.FromPeriod.HasValue)
                {
                    specializedContent.FromPeriod = startDate ?? (requestedStartDate ?? DateTime.Now);
                }

                if (!specializedContent.ToPeriod.HasValue)
                {
                    specializedContent.ToPeriod = dueDate;
                }
            }
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderDeviceDataReadingElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            string commandCode = ComputePrimaryDeviceDataReadingCommandCode(specializedContent);

            specializedContent.CompanyCode = commandCode.GetDefaultCompanyCode(defaultWoSettings);
            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);
            if (!specializedContent.SupplyStatus.HasValue)
                specializedContent.SupplyStatus = ComputeSupplyStatusFromReductionFactor(specializedContent.ReductionFactor);
            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);
            specializedContent.PegiCode = GetPegiCodeOrDefault(specializedContent.PegiCode, defaultWoSettings);
            var deviceDisplayProperties = GetDeviceDisplayPropertiesOrDefault(specializedContent.DeviceDisplayCustomMessages, specializedContent.DeviceDisplayTraderDescription, specializedContent.DeviceDisplayTraderPhoneNumber, specializedContent.DeviceDisplayCustomerCode, specializedContent.DeviceDisplaySupplyContractStartDate, defaultWoSettings);
            specializedContent.DeviceDisplayCustomMessages = deviceDisplayProperties.DeviceDisplayCustomMessages;
            specializedContent.DeviceDisplayTraderDescription = deviceDisplayProperties.DeviceDisplayTraderDescription;
            specializedContent.DeviceDisplayTraderPhoneNumber = deviceDisplayProperties.DeviceDisplayTraderPhoneNumber;
            specializedContent.DeviceDisplayCustomerCode = deviceDisplayProperties.DeviceDisplayCustomerCode;
            specializedContent.DeviceDisplaySupplyContractStartDate = deviceDisplayProperties.DeviceDisplaySupplyContractStartDate;
            specializedContent.BillingStartDate = GetBillingStartDateOrDefault(specializedContent.BillingStartDate, defaultWoSettings);
            specializedContent.BillingPeriodicity = GetBillingPeriodicityOrDefault(specializedContent.BillingPeriodicity, defaultWoSettings);
            specializedContent.Tsen = GetTsenOrDefault(specializedContent.Tsen, defaultWoSettings);
            specializedContent.SupplyStartDate = GetSupplyStartDateOrDefault(specializedContent.SupplyStartDate, defaultWoSettings);
            specializedContent.SupplyEndDate = GetSupplyEndDateOrDefault(specializedContent.SupplyEndDate, defaultWoSettings);
            specializedContent.DeviceDisplayMessageMode = GetDeviceDisplayMessageModeOrDefault(specializedContent.DeviceDisplayMessageMode, defaultWoSettings);
            specializedContent.AlternativeSupplyPointCode = GetAlternativeSupplyPointCodeOrDefault(specializedContent.AlternativeSupplyPointCode, defaultWoSettings);
            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);
            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);
            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);

            if (commandCode == MdmCommandCode.LoadProfilesReading)
            {
                if (!specializedContent.FromPeriod.HasValue || !specializedContent.ToPeriod.HasValue)
                    specializedContent.DepthDays = GetLoadProfilesDepthDaysOrDefault(specializedContent.DepthDays, defaultWoSettings);
            }
        }

        public static void FillSpecializedContentWithDefaultData(this WorkOrderEndDeviceConfigurationElectricContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(MdmCommandCode.EndDeviceConfiguration, defaultWoSettings);
        }

        public static void FillCommandContentWithDefaultDataIfNeeded(this AddDeviceToHesElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CalendarCode = GetCalendarCodeOrDefault(specializedContent.CalendarCode, defaultWoSettings);

            specializedContent.LoadProfileSamplingFrequency = GetDefaultLoadProfileSamplingFrequencyOrDefault(specializedContent.LoadProfileSamplingFrequency, defaultWoSettings);

            specializedContent.ReadingDay = GetReadingDayOrDefault(specializedContent.ReadingDay, defaultWoSettings);

            specializedContent.ReadingMonth = GetReadingMonthOrDefault(specializedContent.ReadingMonth, defaultWoSettings);

            specializedContent.ReadingRecurrence = GetReadingRecurrenceOrDefault(specializedContent.ReadingRecurrence, defaultWoSettings);

            if (!specializedContent.WorkForceExecutionTimestamp.HasValue)
                specializedContent.WorkForceExecutionTimestamp = DateTime.Now;

            specializedContent.GeographicalAreaCode = specializedContent.GeographicalAreaCode.GetGeographicalAreaCodeOrDefault(defaultWoSettings);

            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(MdmCommandCode.AddDeviceToHes, defaultWoSettings);

            specializedContent.TariffCode = GetTariffCodeOrDefault(specializedContent.TariffCode, specializedContent.BidirectionalSupply, defaultWoSettings);

            specializedContent.NetworkConnectionKind = GetNetworkConnectionKindOrDefault(specializedContent.NetworkConnectionKind, defaultWoSettings);

            specializedContent.TechnologyCode = GetTechnologyCodeOrDefault(specializedContent.TechnologyCode, defaultWoSettings);
        }

        public static void FillCommandContentWithRequestData(this AddDeviceToHesElectricCommandContentExtendedV1 content, InternalWorkOrderBaseInfoV1 wo, ITrnContext context)
        {
            object workOrderContent = DeserializeWorkOrderContent(wo.Service, wo.Code, wo.RequestContent, context);

            switch (wo.Code)
            {
                case MdmWorkOrderCode.Installation:
                    {
                        var requestContent = (WorkOrderInstallationElectricContentExtendedV1)workOrderContent;

                        content.BidirectionalSupply = requestContent.BidirectionalSupply;
                        content.CalendarCode = requestContent.CalendarCode;
                        content.LoadProfileSamplingFrequency = requestContent.LoadProfileSamplingFrequency;
                        content.ReadingDay = requestContent.ReadingDay;
                        content.ReadingMonth = requestContent.ReadingMonth;
                        content.ReadingRecurrence = requestContent.ReadingRecurrence;
                        content.TariffCode = requestContent.TariffCode;
                        content.DisconnectableSupply = requestContent.DisconnectableSupply;
                        content.NetworkConnectionKind = requestContent.NetworkConnectionKind;
                        content.GeographicalAreaCode = requestContent.GeographicalAreaCode;
                    }
                    break;

                case MdmWorkOrderCode.EmergencyInstallation:
                    {
                        var requestContent = (WorkOrderEmergencyInstallationElectricContentExtendedV1)workOrderContent;

                        content.BidirectionalSupply = requestContent.BidirectionalSupply;
                        content.CalendarCode = requestContent.CalendarCode;
                        content.LoadProfileSamplingFrequency = requestContent.LoadProfileSamplingFrequency;
                        content.ReadingDay = requestContent.ReadingDay;
                        content.ReadingMonth = requestContent.ReadingMonth;
                        content.ReadingRecurrence = requestContent.ReadingRecurrence;
                        content.TariffCode = requestContent.TariffCode;
                        content.DisconnectableSupply = requestContent.DisconnectableSupply;
                        content.NetworkConnectionKind = requestContent.NetworkConnectionKind;
                        content.GeographicalAreaCode = requestContent.GeographicalAreaCode;
                    }
                    break;

                case MdmWorkOrderCode.EmergencySubstitution:
                    {
                        var requestContent = (WorkOrderEmergencySubstitutionElectricContentExtendedV1)workOrderContent;

                        content.BidirectionalSupply = requestContent.BidirectionalSupply;
                        content.CalendarCode = requestContent.CalendarCode;
                        content.LoadProfileSamplingFrequency = requestContent.LoadProfileSamplingFrequency;
                        content.ReadingDay = requestContent.ReadingDay;
                        content.ReadingMonth = requestContent.ReadingMonth;
                        content.ReadingRecurrence = requestContent.ReadingRecurrence;
                        content.TariffCode = requestContent.TariffCode;
                        content.DisconnectableSupply = requestContent.DisconnectableSupply;
                        content.NetworkConnectionKind = requestContent.NetworkConnectionKind;
                        content.GeographicalAreaCode = requestContent.GeographicalAreaCode;
                    }
                    break;

                case MdmWorkOrderCode.Shifting:
                    {
                        var requestContent = (WorkOrderShiftingElectricContentExtendedV1)workOrderContent;

                        content.BidirectionalSupply = requestContent.BidirectionalSupply;
                        content.CalendarCode = requestContent.CalendarCode;
                        content.LoadProfileSamplingFrequency = requestContent.LoadProfileSamplingFrequency;
                        content.TariffCode = requestContent.TariffCode;
                        content.DisconnectableSupply = requestContent.DisconnectableSupply;
                        content.NetworkConnectionKind = requestContent.NetworkConnectionKind;
                        content.GeographicalAreaCode = requestContent.GeographicalAreaCode;
                    }
                    break;

                case MdmWorkOrderCode.Substitution:
                case MdmWorkOrderCode.UnplannedSubstitution:
                case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                    {
                        var requestContent = (IWorkOrderSubstitutionElectricContentExtendedV1)workOrderContent;

                        content.BidirectionalSupply = requestContent.BidirectionalSupply;
                        content.CalendarCode = requestContent.CalendarCode;
                        content.LoadProfileSamplingFrequency = requestContent.LoadProfileSamplingFrequency;
                        content.ReadingDay = requestContent.ReadingDay;
                        content.ReadingMonth = requestContent.ReadingMonth;
                        content.ReadingRecurrence = requestContent.ReadingRecurrence;
                        content.TariffCode = requestContent.TariffCode;
                        content.DisconnectableSupply = requestContent.DisconnectableSupply;
                        content.NetworkConnectionKind = requestContent.NetworkConnectionKind;
                        content.GeographicalAreaCode = requestContent.GeographicalAreaCode;
                    }
                    break;
            }
        }

        public static void FillCommandContentWithDefaultDataIfNeeded(this CancellationCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (specializedContent.CompanyCode.IsNullOrEmpty())
                specializedContent.CompanyCode = defaultWoSettings?.CompanyCode;
        }

        public static object DeserializeWorkOrderContent(MdmServiceKind service, string code, WorkOrderContentV1 content, ITrnContext context)
        {
            switch (service)
            {
                case MdmServiceKind.Electric:
                    {
                        switch (code)
                        {
                            case MdmWorkOrderCode.ContractDataVariations:
                                return content.Raw.DeserializeJson<WorkOrderContractDataVariationsElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.AccountTransfer:
                                return content.Raw.DeserializeJson<WorkOrderAccountTransferElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.DataReading:
                                return content.Raw.DeserializeJson<WorkOrderDataReadingElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.DeviceDataReading:
                                return content.Raw.DeserializeJson<WorkOrderDeviceDataReadingElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.DeviceReprogramming:
                                return content.Raw.DeserializeJson<WorkOrderDeviceReprogrammingElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.EmergencySubstitution:
                                return content.Raw.DeserializeJson<WorkOrderEmergencySubstitutionElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.Installation:
                                return content.Raw.DeserializeJson<WorkOrderInstallationElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.EmergencyInstallation:
                                return content.Raw.DeserializeJson<WorkOrderEmergencyInstallationElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.Removal:
                                return content.Raw.DeserializeJson<WorkOrderRemovalElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.EmergencyRemoval:
                                return content.Raw.DeserializeJson<WorkOrderEmergencyRemovalElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.Shifting:
                                return content.Raw.DeserializeJson<WorkOrderShiftingElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.Substitution:
                                return content.Raw.DeserializeJson<WorkOrderSubstitutionElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.UnplannedSubstitution:
                                return content.Raw.DeserializeJson<WorkOrderUnplannedSubstitutionElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                                return content.Raw.DeserializeJson<WorkOrderSubstitutionWithoutReprogrammingElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.SupplyActivation:
                                return content.Raw.DeserializeJson<WorkOrderSupplyActivationElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.SupplyActivationPostArrearage:
                                return content.Raw.DeserializeJson<WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.SupplyDisconnection:
                                return content.Raw.DeserializeJson<WorkOrderSupplyDisconnectionElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                                return content.Raw.DeserializeJson<WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.SupplyReductionForArrearage:
                                return content.Raw.DeserializeJson<WorkOrderSupplyReductionForArrearageElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.HesUpdate:
                                return content.Raw.DeserializeJson<WorkOrderHesUpdateElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.OutboundCallingSlotsConfiguration:
                                return content.Raw.DeserializeJson<WorkOrderOutboundCallingSlotsConfigurationElectricContentExtendedV1>(context);
                            case MdmWorkOrderCode.EndDeviceConfiguration:
                                return content.Raw.DeserializeJson<WorkOrderEndDeviceConfigurationElectricContentExtendedV1>(context);
                            default:
                                throw new TrnNotSupportedException($"Work Order Code {code} for Service {service} not supported");
                        }
                    }
                case MdmServiceKind.Gas:
                    {
                        switch (code)
                        {
                            case MdmWorkOrderCode.DeviceReprogramming:
                                return content.Raw.DeserializeJson<WorkOrderDeviceReprogrammingGasContentExtendedV1>(context);
                            case MdmWorkOrderCode.DeviceReprogrammingCustom:
                                return content.Raw.DeserializeJson<WorkOrderDeviceReprogrammingGasContentExtendedV1>(context);
                            case MdmWorkOrderCode.DataReading:
                                return content.Raw.DeserializeJson<WorkOrderDataReadingGasContentExtendedV1>(context);
                            case MdmWorkOrderCode.ValveClosing:
                                return content.Raw.DeserializeJson<WorkOrderValveClosingGasContentExtendedV1>(context);
                            case MdmWorkOrderCode.ValveOpeningAuthorization:
                                return content.Raw.DeserializeJson<WorkOrderValveOpeningAuthorizationGasContentExtendedV1>(context);
                            case MdmWorkOrderCode.TotalizersReading269:
                                return content.Raw.DeserializeJson<WorkOrderTotalizersReading269GasContentExtendedV1>(context);

                            default:
                                throw new TrnNotSupportedException($"Work Order Code {code} for Service {service} not implemented yet!");
                        }
                    }
                default:
                    throw new TrnNotSupportedException($"Work Order Code {code} for Service {service} not supported");
            }
        }


        public static void FillCommandContentWithWorkForceData(this AddDeviceToHesElectricCommandContentExtendedV1 content, TammMobileActivityOutcomeV1 tammMobileOutcome, DateTime? erpInstallationDate)
        {
            if (tammMobileOutcome != null)
            {
                content.DeviceId = tammMobileOutcome.DeviceData?.Parameters?.DeviceId;
                content.ExtendedStatusWord = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord?.Value;
                content.ExtendedStatusWord2 = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord2?.Value;
                content.ExtendedStatusWord3 = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord3?.Value;
                content.StatusWord = tammMobileOutcome.DeviceData?.Parameters?.StatusWord.Value;
                content.SwVersion = tammMobileOutcome.DeviceData?.Parameters?.SwVersion;
                content.SwVersion2 = tammMobileOutcome.DeviceData?.Parameters?.SwVersion2;
                content.HwVersion = tammMobileOutcome.DeviceData?.Parameters?.HwVersion;
                content.FixedSwVersion = tammMobileOutcome.DeviceData?.Parameters?.FixedSwVersion;
                if (!content.NetworkConnectionKind.HasValue)
                    content.NetworkConnectionKind = tammMobileOutcome.ProgrammingParameters?.NetworkConnectionKind;
                content.NetworkVoltageKind = tammMobileOutcome.DeviceData?.Parameters?.NetworkVoltageKind;
            }

            content.WorkForceExecutionTimestamp = erpInstallationDate ?? tammMobileOutcome?.ExecutionTimestamp ?? DateTime.Now;
        }

        public static void FillCommandContentWithWorkForceData(this UpdateDeviceToHesElectricCommandContentExtendedV1 content, TammMobileActivityOutcomeV1 tammMobileOutcome, DateTime? erpFinalizeDate)
        {
            if (tammMobileOutcome != null)
            {
                content.ExtendedStatusWord = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord?.Value;
                content.ExtendedStatusWord2 = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord2?.Value;
                content.ExtendedStatusWord3 = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord3?.Value;
                content.StatusWord = tammMobileOutcome.DeviceData?.Parameters?.StatusWord.Value;
                content.SwVersion = tammMobileOutcome.DeviceData?.Parameters?.SwVersion;
                content.SwVersion2 = tammMobileOutcome.DeviceData?.Parameters?.SwVersion2;
                content.HwVersion = tammMobileOutcome.DeviceData?.Parameters?.HwVersion;
                content.FixedSwVersion = tammMobileOutcome.DeviceData?.Parameters?.FixedSwVersion;
                content.WorkForceExecutionTimestamp = tammMobileOutcome.ExecutionTimestamp;
            }

            if (!content.WorkForceExecutionTimestamp.HasValue)
            {
                content.WorkForceExecutionTimestamp = erpFinalizeDate ?? DateTime.Now;
            }
        }

        public static void FillCommandContentWithWorkForceData(this RemoveDeviceFromHesElectricCommandContentExtendedV1 content, TammMobileActivityOutcomeV1 tammMobileOutcome, DateTime? erpRemovalDate)
        {
            if (tammMobileOutcome != null)
            {
                content.ExtendedStatusWord = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord?.Value;
                content.ExtendedStatusWord2 = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord2?.Value;
                content.ExtendedStatusWord3 = tammMobileOutcome.DeviceData?.Parameters?.ExtendedStatusWord3?.Value;
                content.StatusWord = tammMobileOutcome.DeviceData?.Parameters?.StatusWord?.Value;
            }

            content.WorkForceExecutionTimestamp = erpRemovalDate ?? tammMobileOutcome?.ExecutionTimestamp ?? DateTime.Today;
        }

        public static void FillCommandContentWithDefaultDataIfNeeded(this UpdateDeviceToHesElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!specializedContent.WorkForceExecutionTimestamp.HasValue)
                specializedContent.WorkForceExecutionTimestamp = DateTime.Now;

            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(MdmCommandCode.UpdateDeviceToHes, defaultWoSettings);
            specializedContent.TechnologyCode = GetTechnologyCodeOrDefault(specializedContent.TechnologyCode, defaultWoSettings);
        }

        public static void FillCommandContentWithDefaultDataIfNeeded(this RemoveDeviceFromHesElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            if (!specializedContent.WorkForceExecutionTimestamp.HasValue)
                specializedContent.WorkForceExecutionTimestamp = DateTime.Now;

            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(MdmCommandCode.RemoveDeviceFromHes, defaultWoSettings);
        }


        public static void FillCommandContentWithDefaultDataIfNeeded(this MeasurementReprogrammingElectricCommandContentExtendedV1 specializedContent, DefaultWorkOrderCommandSettingsV1 defaultWoSettings)
        {
            specializedContent.CompanyCode = specializedContent.CompanyCode.GetCompanyCodeOrDefault(MdmCommandCode.MeasurementReprogramming, defaultWoSettings);
        }

        public static string ComputePrimaryCommandCode(MdmServiceKind service, string workOrderCode, WorkOrderContentV1 content, ITrnContext context)
        {
            var workOrderContent = DeserializeWorkOrderContent(service, workOrderCode, content, context);
            switch (service)
            {
                case MdmServiceKind.Electric:
                    {
                        switch (workOrderCode)
                        {
                            case MdmWorkOrderCode.ContractDataVariations:
                                return MdmCommandCode.ContractDataVariations;
                            case MdmWorkOrderCode.AccountTransfer:
                                return MdmCommandCode.AccountTransfer;
                            case MdmWorkOrderCode.DataReading:
                                {
                                    var specializedContent = (WorkOrderDataReadingElectricContentExtendedV1)workOrderContent;
                                    return ComputePrimaryDataReadingCommandCode(specializedContent);
                                }
                            case MdmWorkOrderCode.DeviceDataReading:
                                {
                                    var specializedContent = (WorkOrderDeviceDataReadingElectricContentExtendedV1)workOrderContent;
                                    return ComputePrimaryDeviceDataReadingCommandCode(specializedContent);
                                }
                            case MdmWorkOrderCode.DeviceReprogramming:
                                {
                                    var primaryCommand = ((WorkOrderDeviceReprogrammingElectricContentExtendedV1)workOrderContent).Commands.FirstOrDefault();
                                    return primaryCommand?.Code;
                                }
                            case MdmWorkOrderCode.EmergencySubstitution:
                            case MdmWorkOrderCode.Installation:
                            case MdmWorkOrderCode.EmergencyInstallation:
                                return MdmCommandCode.Installation;
                            case MdmWorkOrderCode.Removal:
                                return MdmCommandCode.Removal;
                            case MdmWorkOrderCode.Shifting:
                            case MdmWorkOrderCode.Substitution:
                            case MdmWorkOrderCode.UnplannedSubstitution:
                            case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                                return MdmCommandCode.Removal;
                            case MdmWorkOrderCode.SupplyActivation:
                                return MdmCommandCode.SupplyActivation;
                            case MdmWorkOrderCode.SupplyActivationPostArrearage:
                                return MdmCommandCode.SupplyActivationPostArrearage;
                            case MdmWorkOrderCode.SupplyDisconnection:
                                return MdmCommandCode.SupplyDisconnection;
                            case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                                return MdmCommandCode.SupplyDisconnectionForArrearage;
                            case MdmWorkOrderCode.SupplyReductionForArrearage:
                                return MdmCommandCode.SupplyReductionForArrearage;
                            case MdmWorkOrderCode.HesUpdate:
                                {
                                    var primaryCommand = ((WorkOrderHesUpdateElectricContentExtendedV1)workOrderContent).Command;
                                    return primaryCommand?.Code;
                                }
                            case MdmWorkOrderCode.OutboundCallingSlotsConfiguration:
                                return MdmCommandCode.OutboundCallingSlotsConfiguration;
                            case MdmWorkOrderCode.EndDeviceConfiguration:
                                return MdmCommandCode.EndDeviceConfiguration;
                            default:
                                throw new TrnNotSupportedException($"Work Order Code {workOrderCode} for Service {service} not supported");
                        }
                    }

                default:
                    return null;
            }
        }

        public static string ComputePrimaryDataReadingCommandCode(this WorkOrderDataReadingElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.Code)
            {
                case MdmDataReadingCode.LoadProfiles:
                    return MdmCommandCode.LoadProfilesReading;

                case MdmDataReadingCode.Totalizers:
                    return MdmCommandCode.TotalizersReading;

                case MdmDataReadingCode.CompleteMeasures:
                    return MdmCommandCode.CompleteMeasuresReading;

                default:
                    return null;
            }
        }

        public static string ComputePrimaryDeviceDataReadingCommandCode(this WorkOrderDeviceDataReadingElectricContentExtendedV1 specializedContent)
        {
            switch (specializedContent.Code)
            {
                case MdmDataReadingCode.LoadProfiles:
                    return MdmCommandCode.LoadProfilesReading;

                case MdmDataReadingCode.Totalizers:
                    return MdmCommandCode.TotalizersReading;

                case MdmDataReadingCode.CompleteMeasures:
                    return MdmCommandCode.CompleteMeasuresReading;

                default:
                    return null;
            }
        }

        public static List<TammMobileActivityOutcomeV1> GetTammMobileWorkOrderOutcome(this WorkOrderFinalizeActionContentV1 content, ITrnContext context)
        {
            if (content == null || content.WorkForceResult == null)
                return null;

            List<TammMobileActivityOutcomeV1> outcome = content.WorkForceResult.ExtractTammMobileWorkOrder(context);

            return outcome;
        }

        public static List<TammMobileActivityOutcomeV1> GetTammMobileWorkOrderOutcome(this WorkForceOrderFinalizeActionContentV1 content, ITrnContext context)
        {
            if (content.WorkForceResult == null)
                return null;

            List<TammMobileActivityOutcomeV1> outcome = content.WorkForceResult.ExtractTammMobileWorkOrder(context);

            return outcome;
        }

        public static TammMobileActivityOutcomeV1 GetTammMobileActivityOutcomeOrDefault(this WorkOrderFinalizeActionContentV1 content, string activityCode, ITrnContext context)
        {
            TammMobileActivityOutcomeV1 tammOutcome = null;
            try
            {
                var outcome = content.GetTammMobileWorkOrderOutcome(context);

                if (outcome != null)
                    tammOutcome = outcome.Where(X => X.ActivityCode == activityCode).FirstOrDefault();
            }
            catch (Exception ex)
            {
                context.Logger.WriteError($"Unable to retrieve TammMobile outcome from finalize content: {content.TrySerializeAsJson(TrnJsonSettings.ForLog, context.Logger)} . Error: {ex.Message}");
            }

            return tammOutcome;
        }

        public static TammMobileActivityOutcomeV1 GetTammMobileFirstActivityOutcomeOrDefault(this WorkOrderFinalizeActionContentV1 content, ITrnContext context)
        {
            TammMobileActivityOutcomeV1 tammOutcome = null;
            try
            {
                var outcome = content.GetTammMobileWorkOrderOutcome(context);

                if (outcome != null && outcome.Count > 0)
                    tammOutcome = outcome.First();
            }
            catch (Exception ex)
            {
                context.Logger.WriteError($"Unable to retrieve first TammMobile outcome from finalize content: {content.TrySerializeAsJson(TrnJsonSettings.ForLog, context.Logger)} . Error: {ex.Message}");
            }

            return tammOutcome;
        }

        public static TammMobileActivityOutcomeV1 GetTammMobileActivityOutcomeOrDefault(this WorkForceOrderFinalizeActionContentV1 content, string activityCode, ITrnContext context)
        {
            TammMobileActivityOutcomeV1 tammOutcome = null;
            try
            {
                var outcome = content.GetTammMobileWorkOrderOutcome(context);

                if (outcome != null && !activityCode.IsNullOrWhiteSpace())
                    tammOutcome = outcome.Where(X => X.ActivityCode == activityCode).FirstOrDefault();

                if (tammOutcome == null && outcome != null)
                    tammOutcome = outcome.FirstOrDefault();
            }
            catch (Exception ex)
            {
                context.Logger.WriteError($"Unable to retrieve TammMobile outcome from finalize content: {content.TrySerializeAsJson(TrnJsonSettings.ForLog, context.Logger)} . Error: {ex.Message}");
            }

            return tammOutcome;
        }

        public static InternalWorkOrderElectricContentExtendedV1 ExtractElectricContent(this WorkOrderContentV1 content, string workOrderCode, ITrnContext context)
        {
            if (content == null || workOrderCode.IsNullOrEmpty())
                return null;

            string raw = null;

            switch (workOrderCode)
            {
                case MdmWorkOrderCode.DeviceReprogramming:
                    {
                        var specializedContent = content?.Raw?.TryDeserializeJson<WorkOrderDeviceReprogrammingElectricContentExtendedV1>(context);
                        raw = specializedContent?.Commands?.FirstOrDefault()?.Raw;
                    }
                    break;
                default:
                    {
                        raw = content?.Raw;
                    }
                    break;
            }

            return raw.TryDeserializeJson<InternalWorkOrderElectricContentExtendedV1>(context);
        }
    }
}
