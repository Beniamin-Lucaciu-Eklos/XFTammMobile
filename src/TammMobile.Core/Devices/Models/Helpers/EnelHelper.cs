using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TammMobile.Core.Data;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;

namespace TammMobile.Core.Devices
{
    public static class EnelHelper
    {
        private const uint DefaultAvailablePowerForGISMAndGEMIS = 11000;
        private const uint DefaultAvailablePowerForGISTAndGETIS = 33000;
        private const uint DefaultAvailablePowerForGISSAndGESIS = 655000;

        private const uint DefaultContractualPowerForGISMAndGEMIS = 10000;
        private const uint DefaultContractualPowerForGISTAndGETIS = 30000;
        private const uint DefaultContractualPowerForGISSAndGESIS = 500000;

        private const uint DefaultAllowancePowerForGISMAndGEMIS = 11000;
        private const uint DefaultAllowancePowerForGISTAndGETIS = 33000;
        private const uint DefaultAllowancePowerForSemidirect = 655000;

        private const uint DefaultReductionFactor = 100;

        private const MdmNetworkConnectionKind DefaultNetworkConnectionKind = MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork;

        public const string EnelManufacturer = "ENEL";
        public const int SerialNumberLength = 17;

        private const string DefaultPegiCode = "ND";

        private const string DefaultCalendarCode = "it_cal";

        private const uint DefaultSampleFrequency = 15;

        private const uint DefaultBillingPeriodicity = 1;

        private const uint DefaultTsen = 1;

        private const string EdynaBidirectionalTariffCode = "EDYB3FM";
        private const string EdynaUnidirectionalTariffCode = "EDYM3FM";

        private const string DefaultDisplayCode = "EDY2GB_1";

        public const string DefaultMessage1 = null;
        public const string DefaultMessage2 = null;
        public const string DefaultMessage3 = null;
        public const string DefaultMessage4 = null;
        public const string DefaultMessage5 = null;
        public const string DefaultTraderDescription = null;
        public const string DefaultTraderPhone = null;
        public const string DefaultCustomerCode = null;
        public static DateTime? DefaultSupplyContractStartDate = null;

        private const string DefaultMessage1IfAtLeastOneTraderPropertyIsPresent = "No Msg 1";
        private const string DefaultMessage2IfAtLeastOneTraderPropertyIsPresent = "No Msg 2";
        private const string DefaultMessage3IfAtLeastOneTraderPropertyIsPresent = "No Msg 3";
        private const string DefaultMessage4IfAtLeastOneTraderPropertyIsPresent = "No Msg 4";
        private const string DefaultMessage5IfAtLeastOneTraderPropertyIsPresent = "No Msg 5";
        private const string DefaultTraderDescriptionIfAtLeastOneTraderPropertyIsPresent = "No Name";
        private const string DefaultTraderPhoneIfAtLeastOneTraderPropertyIsPresent = "No Phone";
        private const string DefaultCustomerCodeIfAtLeastOneTraderPropertyIsPresent = "No Customer";
        private static DateTime? DefaultSupplyContractStartDateIfAtLeastOneTraderPropertyIsPresent = null;

        public static DeviceSecurityKeysV1WfmFilters GetSecurityKeyFilters(string serialNumber)
        {
            var filters = new DeviceSecurityKeysV1WfmFilters
            {
                ForceDefaultKeys = new TrnBooleanFilter(false)
            };

            filters.DeviceSerialNumber = new TrnStringFilter(serialNumber);
            filters.Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer,
                                                                        MdmSecurityKeyKind.K1,
                                                                        MdmSecurityKeyKind.K2,
                                                                        MdmSecurityKeyKind.Token);

            return filters;
        }

        public static MdmSupplyStatus ComputeSupplyStatusByReductionFactor(uint reductionFactor)
        {
            return reductionFactor > 0 ? MdmSupplyStatus.Activated : MdmSupplyStatus.Disconnected;
        }

        public static DateTime? GetDefaultSupplyStart(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderSupplyStartDate)?.Value;
            DateTime? dtValue = null;
            if (!value.IsNullOrWhiteSpace())
                dtValue = value.TryUnPackDateTimeddMMyyHHmmss();

            return dtValue;
        }

        public static DateTime? GetDefaultSupplyEnd(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderSupplyEndDate)?.Value;
            DateTime? dtValue = null;
            if (!value.IsNullOrWhiteSpace())
                dtValue = value.TryUnPackDateTimeddMMyyHHmmss();

            return dtValue;
        }

        public static string GetDefaultDisplayCode(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCode)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultDisplayCode);
        }

        public static string GetDefaultPegiCode(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderPegiCode)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultPegiCode);
        }

        public static string GetDefaultCalendarCode(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderCalendarCode)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultCalendarCode);
        }

        public static uint GetDefaultBillingPeriodicity(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderBillingPeriodicity)?.Value;
            uint? defaultValue = value.TryParseAsUInt(CultureInfo.InvariantCulture);

            return defaultValue ?? DefaultBillingPeriodicity;
        }

        public static uint GetDefaultTsen(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderTsen)?.Value;
            uint? defaultValue = value.TryParseAsUInt(CultureInfo.InvariantCulture);

            return defaultValue ?? DefaultTsen;
        }

        public static uint GetDefaultSampleFrequency(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderLoadProfileSamplingFrequency)?.Value;
            uint? defaultValue = value.TryParseAsUInt(CultureInfo.InvariantCulture);

            return defaultValue ?? DefaultSampleFrequency;
        }

        public static DateTime? GetDefaultSupplyContractStartDateIfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplaySupplyContractStartDate)?.Value;
            DateTime? dtValue = null;
            if (!value.IsNullOrWhiteSpace())
                dtValue = value.TryUnPackDateTimeddMMyyHHmmss();

            return dtValue ?? DefaultSupplyContractStartDateIfAtLeastOneTraderPropertyIsPresent;
        }

        public static string GetDefaultTraderDescriptionIfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderDescription)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultTraderDescriptionIfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultTraderPhoneIfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayTraderPhoneNumber)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultTraderPhoneIfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultCustomerCodeIfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomerCode)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultCustomerCodeIfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultMessage1IfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage1)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultMessage1IfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultMessage2IfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage2)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultMessage2IfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultMessage3IfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage3)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultMessage3IfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultMessage4IfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage4)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultMessage4IfAtLeastOneTraderPropertyIsPresent);
        }

        public static string GetDefaultMessage5IfAtLeastOneTraderPropertyIsPresent(List<DbSwSetting> swSettings)
        {
            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDeviceDisplayCustomMessage5)?.Value;
            return value.IfNullOrWhiteSpace(() => DefaultMessage5IfAtLeastOneTraderPropertyIsPresent);
        }

        public static TMDevice CreateDeviceFromModelKind(DeviceModelKind? modelKind, ITrnLogger logger)
        {
            var model = modelKind.GetModelFromName();
            var device = new TMDevice(nameof(EnelHelper), model, logger);
            return device;
        }

        public static TMDevice CreateDeviceFromSerialNumber(string serialNumber, bool asGroupedModel, ITrnLogger logger)
        {
            var model = GetDeviceModelFromSerialNumber(serialNumber, asGroupedModel);
            var device = new TMDevice(nameof(EnelHelper), model, logger);
            device.SerialNumber.SetValue(serialNumber);
            return device;
        }

        public static string ComposeSerialNumber(string ceCode, string ceSerialNumber) => $"{ceCode}{ceSerialNumber}";

        public static string ExtractCECode(string serialNumber) => serialNumber.SubstringSafe(0, 9);

        public static string ExtractCESerialNumber(string serialNumber) => serialNumber.SubstringSafe(9, 8);

        public static DeviceModelKind GetDeviceModelKindFromSerialNumber(string serialNumber, bool asGroupedModel)
        {
            DeviceModel model = GetDeviceModelFromSerialNumber(serialNumber, asGroupedModel);
            return model.Kind;
        }

        public static DeviceModel GetDeviceModelFromSerialNumber(string serialNumber, bool asGroupedModel)
        {
            string meterCode = serialNumber.GetEnelDeviceMeterCode(asGroupedModel);
            DeviceModelKind? modelKind = meterCode.GetModelKindFromMeterCode();

            switch (modelKind)
            {
                case DeviceModelKind.EnelGism:
                    return new TMEnelGismDeviceModel();

                case DeviceModelKind.EnelGist:
                    return new TMEnelGistDeviceModel();

                case DeviceModelKind.EnelGiss:
                    return new TMEnelGissDeviceModel();

                case DeviceModelKind.EnelGemis:
                    return new TMEnelGemisDeviceModel();

                case DeviceModelKind.EnelGetis:
                    return new TMEnelGetisDeviceModel();

                case DeviceModelKind.EnelGesis:
                    return new TMEnelGesisDeviceModel();

                case DeviceModelKind.EnelDirect:
                    return new TMEnelDirectDeviceModel();

                case DeviceModelKind.EnelSemiDirect:
                    return new TMEnelSemiDirectDeviceModel();

                default:
                    return new DeviceModel();
            }
        }

        public static DeviceModelKind GetDeviceModelKindByPowers(params uint?[] powers)
        {
            var maxAvailablePower = powers.Max();

            if (!maxAvailablePower.HasValue)
                return DeviceModelKind.Undefined;

            DeviceModelKind model = maxAvailablePower > 33000
                                                ? DeviceModelKind.EnelSemiDirect
                                                : DeviceModelKind.EnelDirect;

            return model;
        }

        public static uint? GetDefaultKAPI(DeviceModelKind? model, List<DbSwSetting> swSettings)
        {
            if (!model.IsKapiKasiSupported())
                return null;

            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderPrimaryElementRatioTransformer)?.Value;
            uint? kapi = value.TryParseAsUInt(CultureInfo.InvariantCulture);

            return kapi ?? (uint?)125;
        }

        public static uint? GetDefaultKASI(DeviceModelKind? model, List<DbSwSetting> swSettings)
        {
            if (!model.IsKapiKasiSupported())
                return null;

            string value = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderSecondaryElementRatioTransformer)?.Value;
            uint? kasi = value.TryParseAsUInt(CultureInfo.InvariantCulture);

            return kasi ?? (uint?)5;
        }

        public static bool IsKapiKasiSupported(this DeviceModelKind model)
        {
            return IsKapiKasiSupportedCore(model);
        }

        public static bool IsKapiKasiSupported(this DeviceModelKind? model)
        {
            return IsKapiKasiSupportedCore(model);
        }

        private static bool IsKapiKasiSupportedCore(DeviceModelKind? model)
        {
            string meterCode = model.GetMeterCode();
            return meterCode.GetDeviceElectricConnectionKindByMeterCode() == TammMobileDeviceElectricConnectionKind.SemiDirect;
        }

        public static bool IsDisconnectableSupplySupported(this DeviceModelKind model)
        {
            return IsDisconnectableSupplySupportedCore(model);
        }

        public static bool IsDisconnectableSupplySupported(this DeviceModelKind? model)
        {
            return IsDisconnectableSupplySupportedCore(model);
        }

        private static bool IsDisconnectableSupplySupportedCore(DeviceModelKind? model)
        {
            bool isSupported = model == DeviceModelKind.EnelGism
                            || model == DeviceModelKind.EnelGist
                            || model == DeviceModelKind.EnelGemis
                            || model == DeviceModelKind.EnelGetis
                            || model == DeviceModelKind.EnelDirect;
            return isSupported;
        }

        public static string GetDefaultTariffCode(DeviceElectricSupplyKind? supplyType, List<DbSwSetting> swSettings)
        {
            string settingsParam;
            string fallout;

            if (supplyType is not null)
            {
                settingsParam = supplyType == DeviceElectricSupplyKind.Bidirectional
                                ? MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode
                                : MdmSwSettingConstants.ParamCodeForWorkOrderUnidirectionalSupplyTariffCode;

                fallout = supplyType.Value == DeviceElectricSupplyKind.Bidirectional ? EdynaBidirectionalTariffCode : EdynaUnidirectionalTariffCode;
            }
            else
            {
                settingsParam = MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupplyTariffCode;

                fallout = EdynaBidirectionalTariffCode;
            }

            string paramValue = swSettings.FirstOrDefault(x => x.Key == settingsParam)?.Value;
            return paramValue.IfNullOrWhiteSpace(() => fallout);
        }

        public static DeviceElectricSupplyKind GetDefaultSupplyKind(List<DbSwSetting> swSettings)
        {
            string dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderBidirectionalSupply)?.Value;

            bool paramValue = dbValue.TryParseAsBoolean() ?? true;

            return paramValue ? DeviceElectricSupplyKind.Bidirectional : DeviceElectricSupplyKind.Unidirectional;
        }

        public static uint? GetDefaultAvailablePower(DeviceModelKind? model, List<DbSwSetting> swSettings)
        {
            string dbValue;

            switch (model)
            {
                case DeviceModelKind.EnelGism:
                case DeviceModelKind.EnelGemis:
                    dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceAvailablePower)?.Value;
                    return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultAvailablePowerForGISMAndGEMIS;

                case DeviceModelKind.EnelGist:
                case DeviceModelKind.EnelGetis:
                    dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceAvailablePower)?.Value;
                    return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultAvailablePowerForGISTAndGETIS;

                case DeviceModelKind.EnelGiss:
                case DeviceModelKind.EnelGesis:
                    dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceAvailablePower)?.Value;
                    return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultAvailablePowerForGISSAndGESIS;

                default:
                    return null;
            }
        }

        public static uint? GetDefaultContractualPower(DeviceModelKind? model, List<DbSwSetting> swSettings)
        {
            string dbValue;

            switch (model)
            {
                case DeviceModelKind.EnelGism:
                case DeviceModelKind.EnelGemis:
                    dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderMonoPhaseDeviceEngagedPower)?.Value;
                    return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultContractualPowerForGISMAndGEMIS;

                case DeviceModelKind.EnelGist:
                case DeviceModelKind.EnelGetis:
                    dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderThreePhaseDeviceEngagedPower)?.Value;
                    return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultContractualPowerForGISTAndGETIS;

                case DeviceModelKind.EnelGiss:
                case DeviceModelKind.EnelGesis:
                    dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderSemiDirectDeviceEngagedPower)?.Value;
                    return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultContractualPowerForGISSAndGESIS;

                default:
                    return null;
            }
        }

        public static uint GetDefaultReductionFactor(List<DbSwSetting> swSettings)
        {
            var dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderReductionFactor)?.Value;
            return dbValue.TryParseAsUInt(CultureInfo.InvariantCulture) ?? DefaultReductionFactor;
        }

        public static MdmNetworkConnectionKind GetDefaultNetworkConnectionKind(List<DbSwSetting> swSettings)
        {
            var dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderNetworkConnectionKind)?.Value;
            return dbValue.TryParseAsEnum<MdmNetworkConnectionKind>() ?? DefaultNetworkConnectionKind;
        }

        public static string GetDefaultAlternativeSupplyPointCode(List<DbSwSetting> swSettings)
        {
            var dbValue = swSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderAlternativeSupplyPointCode)?.Value;
            return dbValue;
        }

        public static uint? GetDefaultAllowancePower(DeviceModelKind? model, List<uint?> availablesPowers)
        {
            switch (model)
            {
                case DeviceModelKind.EnelGism:
                case DeviceModelKind.EnelGemis:
                    return DefaultAllowancePowerForGISMAndGEMIS;

                case DeviceModelKind.EnelGist:
                case DeviceModelKind.EnelGetis:
                    return DefaultAllowancePowerForGISTAndGETIS;

                case DeviceModelKind.EnelSemiDirect:
                case DeviceModelKind.EnelGiss:
                case DeviceModelKind.EnelGesis:
                    return DefaultAllowancePowerForSemidirect;

                case DeviceModelKind.EnelDirect:
                    var defaultPower = GetDefaultAllowancePowerForDirectDevices(availablesPowers);
                    return defaultPower;

                default:
                    return null;
            }
        }

        private static uint? GetDefaultAllowancePowerForDirectDevices(List<uint?> availables)
        {
            if (availables is not null)
            {
                uint? maxAvailablePower = availables.Max();

                if (maxAvailablePower <= DefaultAllowancePowerForGISMAndGEMIS)
                    return DefaultAllowancePowerForGISMAndGEMIS;
                else
                    return DefaultAllowancePowerForGISTAndGETIS;
            }
            else
                return null;
        }

        public static DateTime ComputeExecutionDateOrDefault(DateTime? dtExecution)
        {
            var computed = dtExecution ?? DateTime.Now;
            return computed;
        }

        public static DateTime ComputePreviousReadingsTimestamp(DateTime? dtPreviousReadings)
        {
            if (dtPreviousReadings is null)
            {
                var dtNow = DateTime.Now;
                dtPreviousReadings = new DateTime(dtNow.Year, dtNow.Month, 1, 0, 0, 0);
            }

            return dtPreviousReadings.Value;
        }

        public static bool IsDefaultPegiCode(string pegiCode)
        {
            return pegiCode.SafeEqualsIgnoreCase(DefaultPegiCode);
        }
    }
}