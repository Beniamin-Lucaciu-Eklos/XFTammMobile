using System;
using System.Collections.ObjectModel;
using System.Linq;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Water.Configurator.Communication;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Views;
using ValidationBaseHelper = TammMobile.ViewModels.ValidationExtensions;

namespace TammMobile.ViewModels.Devices.Water.Configurator
{
    public static class WaterValidationExtensions
    {
        private static string NotInRangeMaskFormat = "NotInRangeMask".GetClientResource();

        public static void AddValidationForValveDecalitersLimit(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<int?> getValveDecalitersLimit,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveDecalitersLimitWaterSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getValveDecalitersLimit() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getValveDecalitersLimit() is not null && !(getValveDecalitersLimit() >= 1 && getValveDecalitersLimit() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.ValveDecalitersLimit.IsValid)
                {
                    var selectedValue = getValveDecalitersLimit();
                    isMismatch = selectedValue != fDevice().Water.ValveDecalitersLimit.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationForValveRemainingDaysLimit(this TrnValidationRuleCollection rules,
                   string viewModelPropertyName,
                   Func<int?> getValveRemainingDaysLimit,
                   Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveRemainingDaysLimitWaterSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getValveRemainingDaysLimit() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getValveRemainingDaysLimit() is not null && !(getValveRemainingDaysLimit() >= 1 && getValveRemainingDaysLimit() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.ValveRemainingDaysLimit.IsValid)
                {
                    var selectedValue = getValveRemainingDaysLimit();
                    isMismatch = selectedValue != fDevice().Water.ValveRemainingDaysLimit.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationForLeakageThreshold(this TrnValidationRuleCollection rules,
                   string viewModelPropertyName,
                   Func<byte?> getLeakageThreshold,
                   Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLeakageThresholdWaterSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getLeakageThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getLeakageThreshold() is not null && !(getLeakageThreshold() >= 1 && getLeakageThreshold() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.LeakageThreshold.IsValid)
                {
                    var selectedValue = getLeakageThreshold();
                    isMismatch = selectedValue != fDevice().Water.LeakageThreshold.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationForInverseFluxThreshold(this TrnValidationRuleCollection rules,
                  string viewModelPropertyName,
                  Func<byte?> getFluxThreshold,
                  Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsInverseFluxThresholdWaterSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getFluxThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getFluxThreshold() is not null && !(getFluxThreshold() >= 1 && getFluxThreshold() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.InverseFluxThreshold.IsValid)
                {
                    var selectedValue = getFluxThreshold();
                    isMismatch = selectedValue != fDevice().Water.InverseFluxThreshold.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForFreezingThreshold(this TrnValidationRuleCollection rules,
          string viewModelPropertyName,
          Func<byte?> getFreezingThreshold,
          Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsFreezingThresholdSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getFreezingThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getFreezingThreshold() is not null && !(getFreezingThreshold() >= 1 && getFreezingThreshold() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.FreezingThreshold.IsValid)
                {
                    var selectedValue = getFreezingThreshold();
                    isMismatch = selectedValue != fDevice().Water.FreezingThreshold.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationForWaterSacCommunicationTestWithCommunicationParameters(this TrnValidationRuleCollection rules,
            WaterSacCommunicationTestWithCommunicationParametersDialogViewModel vm)
        {
            var selectedManualCommunicationPushIndexfatalRule =
                ValidationBaseHelper.CreateFatalValidationRule(nameof(vm.SelectedManualCommunicationPushIndex),
                () => vm.SelectedManualCommunicationPushIndex?.Value is null);
            rules.Add(selectedManualCommunicationPushIndexfatalRule);
        }

        public static void AddValidationRulesForNightConsumptionThreshold(this TrnValidationRuleCollection rules,
          string viewModelPropertyName,
          Func<byte?> getThreshold,
          Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsNightConsumptionThresholdSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getThreshold() is not null && !(getThreshold() >= 1 && getThreshold() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.NightConsumptionThreshold.IsValid)
                {
                    var selectedValue = getThreshold();
                    isMismatch = selectedValue != fDevice().Water.NightConsumptionThreshold.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForNightConsumptionStartHour(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<byte?> getHourOfTheDay,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsNightConsumptionStartHourSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getHourOfTheDay() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getHourOfTheDay() is not null && !(getHourOfTheDay() >= 0 && getHourOfTheDay() <= 23),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, 23),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.NightConsumptionStartHour.IsValid)
                {
                    var selectedValue = getHourOfTheDay();
                    isMismatch = selectedValue != fDevice().Water.NightConsumptionStartHour.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForNightConsumptionEndHour(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<byte?> getHourOfTheDay,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsNightConsumptionStartHourSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getHourOfTheDay() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getHourOfTheDay() is not null && !(getHourOfTheDay() >= 0 && getHourOfTheDay() <= 23),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, 23),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.NightConsumptionEndHour.IsValid)
                {
                    var selectedValue = getHourOfTheDay();
                    isMismatch = selectedValue != fDevice().Water.NightConsumptionEndHour.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForNightConsumptionRemainingDaysOfLimitation(this TrnValidationRuleCollection rules,
              string viewModelPropertyName,
              Func<byte?> getRemainingDays,
              Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsNightConsumptionRemainingDaysOfLimitationSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getRemainingDays() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getRemainingDays() is not null && !(getRemainingDays() >= 0 && getRemainingDays() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.NightConsumptionRemainingDaysOfLimitation.IsValid)
                {
                    var selectedValue = getRemainingDays();
                    isMismatch = selectedValue != fDevice().Water.NightConsumptionRemainingDaysOfLimitation.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForIpAddress(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<string> getIpAddress,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsClient1Supported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getIpAddress().IsNullOrEmpty(), isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().IPAddress.IsValid)
                {
                    var selectedValue = getIpAddress();
                    isMismatch = selectedValue != fDevice().IPAddress.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForIpPort(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<string> getIpPort,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsClient1Supported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getIpPort().IsNullOrEmpty(), isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Port.IsValid)
                {
                    var selectedValue = getIpPort();
                    isMismatch = selectedValue != fDevice().Port.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForGmtOffset(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<short?> getGmtOffset,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsGmtOffsetSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getGmtOffset() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getGmtOffset() is not null && !(getGmtOffset() >= 0 && getGmtOffset() <= short.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, short.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.GmtOffset.IsValid)
                {
                    var selectedValue = getGmtOffset();
                    isMismatch = selectedValue != fDevice().Water.GmtOffset.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForDstOffset(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<byte?> getDstOffset,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsDstOffsetSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getDstOffset() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getDstOffset() is not null && !(getDstOffset() >= 0 && getDstOffset() <= byte.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, byte.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.DstOffset.IsValid)
                {
                    var selectedValue = getDstOffset();
                    isMismatch = selectedValue != fDevice().Water.DstOffset.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForHourlyConsumptionThreshold(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<ushort?> getHourlyConsumptionThreshold,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsHourlyConsumptionThresholdSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getHourlyConsumptionThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getHourlyConsumptionThreshold() is not null && !(getHourlyConsumptionThreshold() >= 0 && getHourlyConsumptionThreshold() <= ushort.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, ushort.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.HourlyConsumptionThreshold.IsValid)
                {
                    var selectedValue = getHourlyConsumptionThreshold();
                    isMismatch = selectedValue != fDevice().Water.HourlyConsumptionThreshold.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForZeroConsumptionThreshold(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<ushort?> getZeroConsumptionThreshold,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsZeroConsumptionThresholdSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getZeroConsumptionThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getZeroConsumptionThreshold() is not null && !(getZeroConsumptionThreshold() >= 0 && getZeroConsumptionThreshold() <= ushort.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, ushort.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.ZeroConsumptionThreshold.IsValid)
                {
                    var selectedValue = getZeroConsumptionThreshold();
                    isMismatch = selectedValue != fDevice().Water.ZeroConsumptionThreshold.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForZeroConsumptionDays(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<ushort?> getZeroConsumptionThreshold,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsZeroConsumptionDaysSupported(fDevice().Model);

            var missingValueFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getZeroConsumptionThreshold() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = ValidationBaseHelper.CreateFatalValidationRule(viewModelPropertyName,
                () => getZeroConsumptionThreshold() is not null && !(getZeroConsumptionThreshold() >= 0 && getZeroConsumptionThreshold() <= ushort.MaxValue),
                fatalMessage: string.Format(NotInRangeMaskFormat, 0, ushort.MaxValue),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().Water.ZeroConsumptionDays.IsValid)
                {
                    var selectedValue = getZeroConsumptionThreshold();
                    isMismatch = selectedValue != fDevice().Water.ZeroConsumptionDays.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForLoRaRadioModuleEnabled(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getLoRaRadioModuleEnabled,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLoraRadioSignalSupported(fDevice().Model);
            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().Water.LoRaRadioModuleEnabled.IsValid && getLoRaRadioModuleEnabled() != fDevice().Water.LoRaRadioModuleEnabled.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForLoRaSpreadingFactorEnabled(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getLoRaSpreadingFactorEnabled,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLoraSpreadingFactorSupported(fDevice().Model);
            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().Water.LoraSpreadingFactorEnabled.IsValid && getLoRaSpreadingFactorEnabled() != fDevice().Water.LoraSpreadingFactorEnabled.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForLoRaHourlyDataTransmissionEnabled(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getLoRaHourlyDataTransmissionEnabled,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLoraHourlyDataTransmissionSupported(fDevice().Model);
            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().Water.LoraHourlyDataTransmissionEnabled.IsValid && getLoRaHourlyDataTransmissionEnabled() != fDevice().Water.LoraHourlyDataTransmissionEnabled.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForLoRaDailyTransmissionsMode(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<ObservableCollection<TrnCheckableItem>> getLoRaDailyTransmissionsMode,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLoraDailyTransmissionsSupported(fDevice().Model);

            var deviceValue = fDevice().Water.LoraDailyTransmission;

            var mismatchRule = ValidationBaseHelper.CreateMismatchValidationRule(
                viewModelPropertyName,
                () => deviceValue.IsValid && CheckIfTransmissionDayHasChanged(getLoRaDailyTransmissionsMode(), deviceValue.Value), 
                isExceptFromValidation);
            
            rules.Add(mismatchRule);
        }

        private static bool CheckIfTransmissionDayHasChanged(ObservableCollection<TrnCheckableItem> items, int previousDay)
        {
            return items.FirstOrDefault(e => e.IsChecked)?.Id == previousDay;
        }
    }
}
