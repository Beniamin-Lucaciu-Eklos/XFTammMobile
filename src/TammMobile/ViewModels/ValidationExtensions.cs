using System;
using System.Collections.Generic;
using System.Net;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Attributes;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values;
using TammMobile.Resources;
using TammMobile.ViewModels.Devices.Electric.GME;
using TammMobile.ViewModels.Devices.Gas;
using TammMobile.ViewModels.Devices.Gas.Communication;
using TammMobile.ViewModels.Devices.Gas.WakeUp;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Xamarin.Forms;

namespace TammMobile.ViewModels
{
    public static class ValidationExtensions
    {
        private static string WarningMessage = "WARNINGTheValueEnteredIsDifferentFromThatSeenInTheDevice".GetClientResource();
        private static string FatalMessage = "General_UIMessage_ThisFiedIsRequired".GetClientResource();
        private static string FieldHasLengthConstraintFormat = "UIMessage_ThisFieldHasLengthConstraint".GetClientResource();
        private static string IpAddressMandatoryMessage = "IpAddressMandatory".GetClientResource();
        private static string NotInRangeMaskFormat = "NotInRangeMask".GetClientResource();
        private static string UIMessage_WarningSACCommunicationDisabledMessage = "UIMessage_WarningSACCommunicationDisabled".GetClientResource();
        private static string UIMessage_WarningGatewayCommunicationDisabledMessage = "UIMessage_WarningGatewayCommunicationDisabled".GetClientResource();

        private static TMValidationResult OkValidationResult = new TMValidationResult(TrnValidationStatus.Ok, null);
        private static Func<string, TMValidationResult> _getFatalValidationResult = message => new TMValidationResult(TrnValidationStatus.Mandatory, message);
        private static Func<string, TMValidationResult> _getWarningValidationResult = message => new TMValidationResult(TrnValidationStatus.Warning, message);
        private static Func<string, TMValidationResult> _getMismatchValidationResult = message => new TMValidationResult(TrnValidationStatus.Different, message);
        private static Func<int, TMValidationResult> _getLengthConstraintValidationResult = maxLengthConstraint =>
                       new TMValidationResult(TrnValidationStatus.Mandatory, string.Format(FieldHasLengthConstraintFormat, maxLengthConstraint), $"{maxLengthConstraint}");

        public static TrnValidationRule CreateMismatchValidationRule(string viewModelPropertyName, Func<bool> isMismatch)
        {
            var rule = CreateMismatchValidationRule(viewModelPropertyName, isMismatch, () => false, WarningMessage);
            return rule;
        }

        public static TrnValidationRule CreateMismatchValidationRule(string viewModelPropertyName, Func<bool> isMismatch, Func<bool> isExceptFromValidation)
        {
            var rule = CreateMismatchValidationRule(viewModelPropertyName, isMismatch, isExceptFromValidation, WarningMessage);
            return rule;
        }

        public static TrnValidationRule CreateMismatchValidationRule(string viewModelPropertyName, Func<bool> isMismatch, Func<bool> isExceptFromValidation, string warningMessage)
        {
            var rule = new TrnValidationRule(viewModelPropertyName, () => isExceptFromValidation() ? OkValidationResult :
                                                            isMismatch() ? _getMismatchValidationResult(warningMessage) : OkValidationResult);

            return rule;
        }

        private static TrnValidationRule CreateWarningValidationRule(string viewModelPropertyName, Func<bool> isMismatch)
        {
            var rule = CreateWarningValidationRule(viewModelPropertyName, isMismatch, () => false, WarningMessage);
            return rule;
        }

        private static TrnValidationRule CreateWarningValidationRule(string viewModelPropertyName, Func<bool> isMismatch, Func<bool> isExceptFromValidation)
        {
            var rule = CreateWarningValidationRule(viewModelPropertyName, isMismatch, isExceptFromValidation, WarningMessage);
            return rule;
        }

        private static TrnValidationRule CreateWarningValidationRule(string viewModelPropertyName, Func<bool> isMismatch, Func<bool> isExceptFromValidation, string warningMessage)
        {
            var rule = new TrnValidationRule(viewModelPropertyName, () => isExceptFromValidation() ? OkValidationResult :
                                                            isMismatch() ? _getWarningValidationResult(warningMessage) : OkValidationResult);

            return rule;
        }

        public static TrnValidationRule CreateFatalValidationRule(string viewModelPropertyName, Func<bool> isFatal)
        {
            var rule = CreateFatalValidationRule(viewModelPropertyName, isFatal, FatalMessage, () => false);
            return rule;
        }

        public static TrnValidationRule CreateFatalValidationRule(string viewModelPropertyName, Func<bool> isFatal, Func<bool> isExceptFromValidation)
        {
            var rule = CreateFatalValidationRule(viewModelPropertyName, isFatal, FatalMessage, isExceptFromValidation);
            return rule;
        }

        public static TrnValidationRule CreateFatalValidationRule(string viewModelPropertyName, Func<bool> isFatal, string fatalMessage, Func<bool> isExceptFromValidation)
        {
            var rule = new TrnValidationRule(viewModelPropertyName, () =>
            {
                var validationResult = isExceptFromValidation() ? OkValidationResult :
                             isFatal() ? _getFatalValidationResult(fatalMessage) : OkValidationResult;
                return validationResult;
            });
            return rule;
        }

        private static TrnValidationRule CreateLengthConstraintValidationRule(string viewModelPropertyName, Func<string> getProperty, int constraintLength, Func<bool> isExceptFromValidation)
        {
            var rule = new TrnValidationRule(viewModelPropertyName, () =>
            {
                var validationResult = isExceptFromValidation() ? OkValidationResult :
                                        getProperty()?.Length != constraintLength ? _getLengthConstraintValidationResult(constraintLength) : OkValidationResult;
                return validationResult;
            });
            return rule;
        }

        public static void AddValidationRulesForSupplyPointCode(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getSupplyPointCode,
            Func<string> deviceSupplyPointCode,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsSupplyPointCodeSupported(fDevice().Model);

            var deviceIdentity = new DeviceIdentity(null, null, KnownDeviceModels.Instance.GetUndefinedDeviceModel(), fDevice().Logger);

            int maxLength = fDevice().Model.Service != MdmServiceKind.Electric
                ? deviceIdentity.GetPdrMaxLength(x => x.SupplyPointCode)
                : deviceIdentity.GetPodMaxLength(x => x.SupplyPointCode);

            if (fDevice().Model.Service != MdmServiceKind.Electric)
            {
                var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getSupplyPointCode().IsNullOrWhiteSpace(), isExceptFromValidation);
                rules.Add(fatalRule);

                var maxLengthRule = CreateLengthConstraintValidationRule(viewModelPropertyName, getSupplyPointCode, maxLength,
                    () => isExceptFromValidation() || getSupplyPointCode().IsNullOrWhiteSpace());
                rules.Add(maxLengthRule);
            }

            var rule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().SupplyPointCode.IsValid ? getSupplyPointCode() != deviceSupplyPointCode() : false, isExceptFromValidation);
            rules.Add(rule);
        }

        public static void AddValidationRulesForDisco(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getDisco,
            Func<ITMDevice> fDevice,
            Func<bool> isExceptFromValidation)
        {
            var rule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().Disco.IsValid ? getDisco() != fDevice().Disco.Value : false, isExceptFromValidation);
            rules.Add(rule);
        }

        public static void AddValidationRulesForAssociatedMeterSerialNumber(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getAssociatedMeterSerialNumber,
            Func<ITMDevice> fDevice,
            Func<bool> isExceptFromValidation)
        {
            var rule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AssociatedMeterSerialNumber.IsValid ? getAssociatedMeterSerialNumber() != fDevice().AssociatedMeterSerialNumber.Value : false, isExceptFromValidation);
            rules.Add(rule);
        }

        public static void AddValidationRulesForDaylightSavingsEnabled(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<bool> getDaylightSavingsEnabled,
            Func<ITMDevice> fDevice,
            Func<bool> isExceptFromValidation)
        {
            var rule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().DaylightSavingsEnabled.IsValid ? getDaylightSavingsEnabled() != fDevice().DaylightSavingsEnabled.Value : false, isExceptFromValidation);
            rules.Add(rule);
        }

        public static void AddValidationRulesForSelectedPM1AffiliationModality(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<PM1AffiliationModality?>> selectedModality,
            Func<ITMDevice> fDevice,
            Func<bool> isExceptFromValidation)
        {
            var rule = CreateFatalValidationRule(viewModelPropertyName, () => selectedModality()?.Value is null, isExceptFromValidation);
            rules.Add(rule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().PM1AffiliationModality.IsValid ? selectedModality()?.Value != fDevice().PM1AffiliationModality.Value : false, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForSelectedDeviceAssociationKindModality(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<DeviceAssociationKind?>> selectedModality,
            Func<ITMDevice> fDevice,
            Func<bool> isExceptFromValidation)
        {
            var rule = CreateFatalValidationRule(viewModelPropertyName, () => selectedModality()?.Value is null, isExceptFromValidation);
            rules.Add(rule);
        }

        public static void AddValidationRulesForTimezone(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<KnownTimeZoneValue?>> getTimeZone,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAtLeastTimeZoneFeaturesSupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getTimeZone()?.Value is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().TimeZone.IsValid ? getTimeZone()?.Value != fDevice().TimeZone.Value : false,
                () => isExceptFromValidation() || fDevice().TimeZone.Value is null);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartOfConventionalGasDay(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<TimeSpan?>> getStartOfConventionalGasDay,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsStartOfConventionalGasDaySupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getStartOfConventionalGasDay()?.Value is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().StartOfConventionalGasDay.IsValid ? getStartOfConventionalGasDay()?.Value != fDevice().StartOfConventionalGasDay.Value : false
                , isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForIsSimOnChip(this TrnValidationRuleCollection rules,
            string simOnChipPropertyName,
            string simICCIDPropertyName,
            Func<bool> getIsSimOnChip,
            Func<string> getSimICCID,
            bool useSimICCIDAsMandatory,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () =>
            {
                var model = fDevice().Model;
                return !(UIDeviceRules.IsSimICCIDSupported(model) && UIDeviceRules.IsSimOnChipSupported(model));
            };

            var mismatchRuleForSimOnChip = CreateMismatchValidationRule(simOnChipPropertyName,
                () => fDevice().IsSimOnChip.IsValid ? getIsSimOnChip() != fDevice().IsSimOnChip.Value : false, isExceptFromValidation);
            rules.Add(mismatchRuleForSimOnChip);

            if (useSimICCIDAsMandatory)
            {
                var fatalRuleForSimICCID = CreateFatalValidationRule(simICCIDPropertyName, () => getSimICCID().IsNullOrWhiteSpace(), isExceptFromValidation);
                rules.Add(fatalRuleForSimICCID);
            }

            var mismatchRuleForSimICCID = CreateMismatchValidationRule(simICCIDPropertyName,
                () =>
                {
                    bool mismatch = false;

                    if (!fDevice().IsSimOnChip.Value)
                    {
                        if (fDevice().ICCIDExternalSim.IsValid)
                            mismatch = getSimICCID() != fDevice().ICCIDExternalSim.Value;
                    }

                    return mismatch;
                }, isExceptFromValidation);
            rules.Add(mismatchRuleForSimICCID);
        }

        public static void AddValidationRulesForSimTelephoneNumber(this TrnValidationRuleCollection rules, string viewModelPropertyName,
           Func<string> getSimTelephonenumber,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsSimTelephoneSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().SimTelephoneNumber.IsValid ? getSimTelephonenumber() != fDevice().SimTelephoneNumber.Value : false, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForPin(
           this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<string> getPin,
           Func<string> devicePin,
           IDeviceValue deviceValue,
           Func<bool> fUseAsMandatory,
           Func<IDeviceModel> fdeviceModel)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsPinSupported(fdeviceModel());
            rules.AddValidationRulesForPin(viewModelPropertyName, getPin, devicePin, deviceValue, fUseAsMandatory, fdeviceModel, isExceptFromValidation);
        }

        public static void AddValidationRulesForPin(
            this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<string> getPin,
            Func<string> devicePin,
            IDeviceValue deviceValue,
            Func<bool> fUseAsMandatory,
            Func<IDeviceModel> fdeviceModel,
            Func<bool> isExceptFromValidation)
        {
            int maxLength = new OrganizerRows().GetIValueInfoMaxLength(x => x.SimPin);

            var maxLengthRule = CreateLengthConstraintValidationRule(viewModelPropertyName, getPin, maxLength,
                () => isExceptFromValidation() || getPin().IsNullOrWhiteSpace());
            rules.Add(maxLengthRule);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getPin().IsNullOrWhiteSpace(),
                                                                                 () => isExceptFromValidation() || !fUseAsMandatory());
            rules.Add(fatalRule);

            var rule = CreateMismatchValidationRule(viewModelPropertyName,
                () => deviceValue.IsValid ? getPin().FormatAsMinimumFourDigitsPin() != devicePin().FormatAsMinimumFourDigitsPin() : false, isExceptFromValidation);
            rules.Add(rule);
        }

        public static void AddValidationRulesForAPN(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getApn,
            bool addValidationForFatal,
            Func<ITMDevice> fDevice)
        {
            //apn.MaxLength = organizerRows.GetMaxLength(x => x.Apn); 100
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAPNSupported(fDevice().Model);

            if (addValidationForFatal)
            {
                var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getApn().IsNullOrWhiteSpace(), isExceptFromValidation);
                rules.Add(fatalRule);
            }

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().Apn.IsValid ? getApn() != fDevice().Apn.Value : false, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForPPPUsernameAndPassword(this TrnValidationRuleCollection rules, string viewModelUsernamePropertyName,
            string viewModelPasswordPropertyName,
            Func<string> getUsername,
            Func<string> getPassword,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsApnUserNameSupported(fDevice().Model)
            || !UIDeviceRules.IsApnPasswordSupported(fDevice().Model);

            var usernameFatalRule = CreateFatalValidationRule(viewModelUsernamePropertyName,
                () => getUsername().IsNullOrWhiteSpace() && !getPassword().IsNullOrWhiteSpace(),
                isExceptFromValidation);

            rules.Add(usernameFatalRule);

            var usernameMismatchRule = CreateMismatchValidationRule(viewModelUsernamePropertyName,
                () => fDevice().Username.IsValid ? getUsername().NullIfEmpty() != fDevice().Username.Value.NullIfEmpty() : false,
                isExceptFromValidation);
            rules.Add(usernameMismatchRule);

            var passwordMismatchRule = CreateMismatchValidationRule(viewModelPasswordPropertyName,
                () => fDevice().Password.IsValid ? getPassword().NullIfEmpty() != fDevice().Password.Value.NullIfEmpty() : false,
                isExceptFromValidation);
            rules.Add(passwordMismatchRule);
        }

        public static void AddValidationRulesForPP4CommunicationNBIoTModality(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<NBIoTMode>> getPP4CommunicationNBIoTModality,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsNBIoTModeSupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getPP4CommunicationNBIoTModality()?.Value is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().NBIoTMode.IsValid ? getPP4CommunicationNBIoTModality()?.Value != fDevice().NBIoTMode.Value : false
                , isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForPairingCommunicationModule(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<PairingCommunicationModuleWriting>> getPairingCommunicationModule,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsCommunicationModulePairingSupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getPairingCommunicationModule()?.Value is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().CurrentPairingCommunicationModule.IsValid ? getPairingCommunicationModule()?.Value != fDevice().CurrentPairingCommunicationModule.ToPairingCommunicationModuleWriting() : false
                , isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        private static bool IsHostValid(string ipAddress, int? port)
        {
            bool isValid;

            try
            {
                IPEndPoint endpoint = new IPEndPoint(IPAddress.Parse(ipAddress), port.Value);
                isValid = true;
            }
            catch
            {
                isValid = Uri.CheckHostName(ipAddress) != UriHostNameType.Unknown;
            }

            return isValid;
        }

        public static void AddValidationRulesForHostAddress(this TrnValidationRuleCollection rules, string viewModelIPAddressPropertyName,
            string viewModelPortPropertyName,
            Func<string> getIPAddress,
            Func<int?> getPort,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsHostAddressSupported(fDevice().Model);

            var ipAddressFatalRule = CreateFatalValidationRule(viewModelIPAddressPropertyName,
                () => !IsHostValid(getIPAddress(), getPort()),
                IpAddressMandatoryMessage,
                isExceptFromValidation);

            rules.Add(ipAddressFatalRule);

            var ipAddressMismatchRule = CreateMismatchValidationRule(viewModelIPAddressPropertyName,
                () => fDevice().IPAddress.IsValid ? getIPAddress() != fDevice().IPAddress.Value : false,
                isExceptFromValidation);
            rules.Add(ipAddressMismatchRule);

            var portFatalRule = CreateFatalValidationRule(viewModelPortPropertyName,
                isFatal: () =>
                 {
                     var port = getPort() ?? 0;
                     return port <= 0 || port > ushort.MaxValue;
                 },
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, ushort.MaxValue),
                isExceptFromValidation);
            rules.Add(portFatalRule);

            var portMismatchRule = CreateMismatchValidationRule(viewModelPortPropertyName,
                () => fDevice().Port.IsValid ? getPort() != fDevice().Port.Value?.TryParseAsInt() : false,
                isExceptFromValidation);
            rules.Add(portMismatchRule);
        }

        public static void AddValidationRulesForWakeUpDurationMinutes(this TrnValidationRuleCollection rules, string viewModelWakeUpDurationMinutesPropertyName,
            Func<int?> getWakeUpDurationMinutes,
            int minValue,
            int maxValue,
            Func<ITMDevice> fDevice)
        {
            rules.AddValidationRulesForWakeUpDurationMinutes(viewModelWakeUpDurationMinutesPropertyName, getWakeUpDurationMinutes, minValue, maxValue, null, fDevice);
        }

        public static void AddValidationRulesForWakeUpDurationMinutes(this TrnValidationRuleCollection rules, string viewModelWakeUpDurationMinutesPropertyName,
            Func<int?> getWakeUpDurationMinutes,
            int minValue,
            int maxValue,
            Func<bool> fSACCommunicationEnabled,
            Func<ITMDevice> fDevice)
        {
            Func<bool> exceptWhenSacCommunicationEnabled = () => fSACCommunicationEnabled is not null ? !fSACCommunicationEnabled() : false;
            Func<bool> isExceptWakeUpDurationFromValidation = () => !UIDeviceRules.IsWakeUpDurationSupported(fDevice().Model)
                        || exceptWhenSacCommunicationEnabled();

            Func<bool> isFatalWhenNotInRange = () =>
            {
                var wakeUpDurationMinutes = getWakeUpDurationMinutes() ?? 0;
                bool isInRange = wakeUpDurationMinutes >= minValue && wakeUpDurationMinutes <= maxValue;
                return !isInRange;
            };

            var wakeUpDurationMinutesFatalRule = CreateFatalValidationRule(viewModelWakeUpDurationMinutesPropertyName,
                isFatalWhenNotInRange,
                string.Format(NotInRangeMaskFormat, minValue, maxValue),
                isExceptWakeUpDurationFromValidation);
            rules.Add(wakeUpDurationMinutesFatalRule);

            var wakeUpDurationMinutesMismatchRule = CreateMismatchValidationRule(viewModelWakeUpDurationMinutesPropertyName,
              () => fDevice().WakeUpDurationMinutes.IsValid ? getWakeUpDurationMinutes() != fDevice().WakeUpDurationMinutes.Value : false,
              isExceptWakeUpDurationFromValidation);
            rules.Add(wakeUpDurationMinutesMismatchRule);
        }

        public static void AddMandatoryRuleForWakeUp1(this TrnValidationRuleCollection rules, string vmWakeUpPropertyName,
            Func<TimeSpan?> getWakeUp1,
            Func<ITMDevice> fDevice)
        {
            var awakeningTimeChangeFatalRule = CreateFatalValidationRule(vmWakeUpPropertyName,
                () => UIDeviceRules.IsWakeUp1Supported(fDevice().Model) && getWakeUp1() is null);
            rules.Add(awakeningTimeChangeFatalRule);
        }

        public static void AddMismatchRuleForWakeUp(this TrnValidationRuleCollection rules, string vmWakeUpPropertyName,
            bool isWakeSupported,
            IDeviceValue<TimeSpan?> deviceWakeUp,
            Func<TimeSpan?> getWakeUp)
        {
            var wakeUpMismatchRule = CreateMismatchValidationRule(vmWakeUpPropertyName,
                () => isWakeSupported && deviceWakeUp.IsValid
                      && getWakeUp() != deviceWakeUp.Value);
            rules.Add(wakeUpMismatchRule);
        }

        public static void AddValidationRulesForClientItemSelectedCommunicationType(this TrnValidationRuleCollection rules,
            GasClientItemViewModel vm,
            string viewModelPropertyName,
            TMDeviceValue<RemoteClient> originalValue,
            bool isSupported)
        {
            Func<bool> isExceptFromValidation = () => !isSupported;

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => vm.SelectedCommunicationType is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => originalValue.IsValid ? vm.SelectedCommunicationType?.Value != originalValue.Value?.Type : false,
                () => isExceptFromValidation() || vm.SelectedCommunicationType is null);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForClientItemIPAddress(this TrnValidationRuleCollection rules,
            GasClientItemViewModel vm,
            string viewModelPropertyName,
            TMDeviceValue<RemoteClient> originalValue,
            bool isSupported)
        {
            Func<bool> isExceptFromValidation = () => !isSupported;

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => vm.ShowGprsView && vm.IPAddress.IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;

                if (vm.ShowGprsView && originalValue.IsValid)
                    isMismatch = vm.IPAddress != originalValue.Value?.IPAddress;
                else if (vm.ShowGprsView)
                    isMismatch = true;

                return isMismatch;
            }, () => isExceptFromValidation() || vm.SelectedCommunicationType is null);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForClientItemPort(this TrnValidationRuleCollection rules,
            GasClientItemViewModel vm,
            string viewModelPropertyName,
            TMDeviceValue<RemoteClient> originalValue,
            bool isSupported)
        {
            Func<bool> isExceptFromValidation = () => !isSupported;

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => vm.ShowGprsView && vm.Port.IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;

                if (vm.ShowGprsView && originalValue.IsValid)
                    isMismatch = vm.Port != originalValue.Value?.Port;
                else if (vm.ShowGprsView)
                    isMismatch = true;

                return isMismatch;
            }, () => isExceptFromValidation() || vm.SelectedCommunicationType is null);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForClientItemTelephone(this TrnValidationRuleCollection rules,
            GasClientItemViewModel vm,
            string viewModelPropertyName,
             TMDeviceValue<RemoteClient> originalValue,
             bool isSupported)
        {
            Func<bool> isExceptFromValidation = () => !isSupported;

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => vm.ShowGsmView && vm.Telephone.IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;

                if (vm.ShowGsmView && originalValue.IsValid)
                    isMismatch = vm.Telephone != originalValue.Value?.Telephone;
                else if (vm.ShowGsmView)
                    isMismatch = true;

                return isMismatch;
            }, () => isExceptFromValidation() || vm.SelectedCommunicationType is null);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForSACCommunicationEnabled(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<bool> getSACCommunicationEnabled,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsEnableSACCommunicationSupported(fDevice().Model);

            var warningRule = CreateWarningValidationRule(viewModelPropertyName, () => !getSACCommunicationEnabled(), isExceptFromValidation, UIMessage_WarningSACCommunicationDisabledMessage);
            rules.Add(warningRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().IsSacCommunicationEnabled.IsValid ? getSACCommunicationEnabled() != fDevice().IsSacCommunicationEnabled.Value : false, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesPhysicalChannelInformationPlanForChannel(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<PhysicalChannelBaudRate?>> getChannelValue,
            PhysicalChannel channelType,
            IDeviceValue<PhysicalChannelInformationPlan> devicePhysicalChannelInformationPlan,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsPhysicalChannelInformationPlanSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;

                if (devicePhysicalChannelInformationPlan.IsValid)
                {
                    TrnUIValue<PhysicalChannelBaudRate?> baudRate = getChannelValue();
                    isMismatch = baudRate?.Value != devicePhysicalChannelInformationPlan.Value?.GetChannelBaudRate(channelType);
                }
                return isMismatch;

            }, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForRFChannel(this TrnValidationRuleCollection rules, string viewModelPropertyName,
             Func<TrnUIValue<PhysicalChannel?>> getChannelValue,
             Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsPM1ChannelSupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getChannelValue().Value.IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
                {
                    bool isMismatch = false;
                    if (fDevice().RFChannel.IsValid)
                    {
                        TrnUIValue<PhysicalChannel?> physicalChannel = getChannelValue();
                        isMismatch = physicalChannel?.Value != fDevice().RFChannel.Value;
                    }
                    return isMismatch;
                }, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForPM1RFMode(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<bool> getPM1RFMode,
            Func<ITMDevice> fDevice)
        {
            if (UIDeviceRules.IsRadioModuleSupported(fDevice().Model))
            {
                //[TMBL-EMA] this warningRule doesn't work...
                //var warningRule = CreateWarningValidationRule(viewModelPropertyName, () => !getPM1RFMode(), () => false, UIMessage_WarningGatewayCommunicationDisabledMessage);
                //rules.Add(warningRule);

                var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                    () => fDevice().PM1NetworkStatus.IsValid ? getPM1RFMode() != fDevice().PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) : false, () => false);
                rules.Add(mismatchRule);
            }
            else if (UIDeviceRules.IsRadioModuleMetersitSupported(fDevice().Model))
            {
                var missingValueFatalRule = CreateFatalValidationRule(viewModelPropertyName, () => !getPM1RFMode());
                rules.Add(missingValueFatalRule);

                var mismatchRule = CreateFatalValidationRule(viewModelPropertyName,
                    () => fDevice().PM1NetworkStatus.IsValid ? getPM1RFMode() != fDevice().PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) : false, () => false);
                rules.Add(mismatchRule);
            }
        }

        public static void AddValidationRulesForPM1IsAffiliated(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<bool> getPM1IsAffiliated,
            Func<ITMDevice> fDevice,
            Func<bool> isExceptFromValidation)
        {
            if (UIDeviceRules.IsPM1AffiliationMetersitSupported(fDevice().Model) || isExceptFromValidation())
            {
                var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                    () => fDevice().PM1NetworkStatus.IsValid ? getPM1IsAffiliated() != fDevice().PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) : false, () => false);
                rules.Add(mismatchRule);
            }
        }

        public static void AddValidationRulesForPLMN(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<uint?> getPLMN,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsPLMNSupported(fDevice().Model)
                                                      && !UIDeviceRules.IsPLMNUniTS12OrLatestSupported(fDevice().Model);

            var missingValueFatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getPLMN().IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            TrnValidationRule notInRangeFatalRule;

            if (UIDeviceRules.IsPLMNUniTS12OrLatestSupported(fDevice().Model))
            {
                notInRangeFatalRule = CreateFatalValidationRule(viewModelPropertyName,
                    () => !(
                            getPLMN() == DeviceValuesConstants.PlmnAllowedValueZero
                            || (getPLMN() >= DeviceValuesConstants.PlmnAllowedMinimumRangeValue && getPLMN() <= DeviceValuesConstants.PlmnAllowedMaximumRangeValue)
                           ),
                    string.Format
                    (
                        "PlmnNotInRangeMask".GetClientResource(),
                        DeviceValuesConstants.PlmnAllowedValueZero,
                        DeviceValuesConstants.PlmnAllowedMinimumRangeValue,
                        DeviceValuesConstants.PlmnAllowedMaximumRangeValue
                    ),
                    isExceptFromValidation);
            }
            else
            {
                notInRangeFatalRule = CreateFatalValidationRule(viewModelPropertyName,
                                        () => !(getPLMN() >= 0 && getPLMN() <= uint.MaxValue),
                                        string.Format(NotInRangeMaskFormat, 0, uint.MaxValue),
                                        isExceptFromValidation);
            }

            rules.Add(notInRangeFatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().PLMN.IsValid ? getPLMN() != fDevice().PLMN.Value : false, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForImageFileName(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getImageFileName)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getImageFileName().IsNullOrWhiteSpace());
            rules.Add(fatalRule);
        }

        public static void AddValidationRulesForFirmwareVersion(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<string> getFirmwareVersion,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsFWUpdateVersionSupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getFirmwareVersion().IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(fatalRule);
        }

        public static void AddValidationRulesForKDL(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getKDL,
            Func<bool> fIsManagementSelectedModality,
            int kdlMaxLength)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getKDL().IsNullOrWhiteSpace(), () => !fIsManagementSelectedModality());
            rules.Add(fatalRule);

            var lengthConstraint = CreateLengthConstraintValidationRule(viewModelPropertyName, () => getKDL(), kdlMaxLength,
                () => !fIsManagementSelectedModality() || getKDL().IsNullOrWhiteSpace());
            rules.Add(lengthConstraint);
        }

        public static void AddValidationRulesForHashTag(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getHashTag,
            Func<bool> fIsManagementSelectedModality,
            int hashTagMaxLength)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getHashTag().IsNullOrWhiteSpace(), () => !fIsManagementSelectedModality());
            rules.Add(fatalRule);

            var lengthConstraint = CreateLengthConstraintValidationRule(viewModelPropertyName, () => getHashTag(), hashTagMaxLength,
                () => !fIsManagementSelectedModality() || getHashTag().IsNullOrWhiteSpace());
            rules.Add(lengthConstraint);
        }

        public static void AddValidationRulesForKeyC(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getKeyC,
            Func<bool> fIsManagementSelectedModality,
            Func<ITMDevice> fDevice,
            int keyCMaxLength)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getKeyC().IsNullOrWhiteSpace(), () => !fIsManagementSelectedModality());
            rules.Add(fatalRule);

            var lengthConstraint = CreateLengthConstraintValidationRule(viewModelPropertyName, () => getKeyC(), keyCMaxLength,
                () => !fIsManagementSelectedModality() || getKeyC().IsNullOrWhiteSpace());
            rules.Add(lengthConstraint);
        }

        public static void AddValidationRulesForKeyT(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<string> getKeyT,
            Func<bool> fIsInstallerMaintainerSelectedModalityForSsmIcon250Lte,
            int keyTMaxLength)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getKeyT().IsNullOrWhiteSpace(), () => !fIsInstallerMaintainerSelectedModalityForSsmIcon250Lte());
            rules.Add(fatalRule);

            var lengthConstraint = CreateLengthConstraintValidationRule(viewModelPropertyName, () => getKeyT(), keyTMaxLength,
                () => !fIsInstallerMaintainerSelectedModalityForSsmIcon250Lte() || getKeyT().IsNullOrWhiteSpace());
            rules.Add(lengthConstraint);
        }

        public static void AddValidationRulesForPreProtectedStatus(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<DeviceAssociationKind?>> fSelectedModality,
            Func<bool> fIsCorrectSelectedModality,
            Func<List<PreProtectedInfo>> preProtectedMessages)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName,
                () => preProtectedMessages()?.Count == 0,
                () => fSelectedModality()?.Value is null || fIsCorrectSelectedModality());

            rules.Add(fatalRule);
        }

        public static void AddValidationRulesForSelectedDeviceStatus(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<DeviceStatus>> getStatus,
            IDeviceValue<DeviceStatus> deviceStatus)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getStatus()?.Value is null);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => deviceStatus.IsValid ? getStatus()?.Value != deviceStatus.Value : false);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForSelectedOrphanNetworkStatusMode(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<DLMSPM1OrphanNetworkStatusMode>> getOrphanNetworkStatusMode,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsPM1OrfanoSupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getOrphanNetworkStatusMode() is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().PM1NetworkStatus.IsValid)
                {
                    var selectedValue = getOrphanNetworkStatusMode()?.Value;
                    isMismatch = selectedValue != (fDevice().PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano)
                    ? DLMSPM1OrphanNetworkStatusMode.Active : DLMSPM1OrphanNetworkStatusMode.Inactive);
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForSelectedBattery(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<DeviceBattery?>> getSelectedBattery)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getSelectedBattery()?.Value is null);
            rules.Add(fatalRule);
        }

        public static void AddValidationRulesForSelectedBatteryType(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TrnUIValue<BatteryType?>> getSelectedBatteryType)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getSelectedBatteryType()?.Value is null);
            rules.Add(fatalRule);
        }

        //TMBL [CR-67686]
        public static void AddValidationRulesForBatteryCapacity(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<int?> getBatteryCapacity,
            Func<DeviceBattery?> getSelectedDeviceBattery,
            Func<ITMDevice> fDevice,
            int minValue,
            int maxValue)
        {
            Func<bool> isExceptFromValidation = () =>
            {
                switch (getSelectedDeviceBattery())
                {
                    case DeviceBattery.Battery0:
                        return !UIDeviceRules.IsBattery0ChangeCapacitySupported(fDevice().Model);

                    case DeviceBattery.Battery1:
                        return !UIDeviceRules.IsBattery1ChangeCapacitySupported(fDevice().Model);

                    default:
                        return true;
                }
            };

            var notEmptyFatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getBatteryCapacity().IsNullOrWhiteSpace(), isExceptFromValidation);
            rules.Add(notEmptyFatalRule);

            var notInRangeFatalRule = CreateFatalValidationRule(viewModelPropertyName,
             () =>
             {
                 var capacity = getBatteryCapacity() ?? 0;
                 bool isInRange = capacity >= minValue && capacity <= maxValue;
                 return !isInRange;
             },
             string.Format(NotInRangeMaskFormat, minValue, maxValue),
             isExceptFromValidation);
            rules.Add(notInRangeFatalRule);

            var batteryCapacityMismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
            () =>
            {
                bool isMismatch;
                var selectedBattery = getSelectedDeviceBattery();

                if (selectedBattery == DeviceBattery.Battery0)
                {
                    isMismatch = fDevice().Battery0.IsValid && fDevice().Battery0?.Value.InitialCapacity != getBatteryCapacity();
                }
                else if (selectedBattery == DeviceBattery.Battery1)
                {
                    isMismatch = fDevice().Battery1.IsValid && fDevice().Battery1?.Value.InitialCapacity != getBatteryCapacity();
                }
                else
                    isMismatch = false;

                return isMismatch;
            });
            rules.Add(batteryCapacityMismatchRule);
        }

        public static void AddValidationRulesForBatteryChangeDurationMinutes(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<int?> getTotOperationDurationMinutes,
            int minValue,
            int maxValue,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsBatteryChangeDurationMinutesSupported(fDevice().Model)
                                                       && !UIDeviceRules.IsBatteryChangeItronGallusSupported(fDevice().Model)
                                                       && !UIDeviceRules.IsBatteryChangeAemEus169Supported(fDevice().Model)
                                                       && !UIDeviceRules.IsBatteryChangeAemEus2169Supported(fDevice().Model)
                                                       && !UIDeviceRules.IsBatteryChangeAemEusGSMSupported(fDevice().Model)
                                                       && !UIDeviceRules.IsBatteryChangeSiconiaNBIoTSupported(fDevice().Model);

            var totOperationDurationMinutesFatalRule = CreateFatalValidationRule
            (
                viewModelPropertyName,
                () => !(getTotOperationDurationMinutes() >= minValue && getTotOperationDurationMinutes() <= maxValue),
                string.Format(NotInRangeMaskFormat,
                minValue,
                maxValue),
                isExceptFromValidation
            );

            rules.Add(totOperationDurationMinutesFatalRule);
        }

        public static void AddValidationRulesForLeakageTestDuration(this TrnValidationRuleCollection rules, string viewModelPropertyName,
            Func<TimeSpan?> getLeakageTestDuration,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLeakageTestDurationSupported(fDevice().Model);

            if (UIDeviceRules.IsLeakageTestDurationSupported(fDevice().Model))
            {
                var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getLeakageTestDuration() is null, isExceptFromValidation);
                rules.Add(fatalRule);

                TimeSpan minValue;
                TimeSpan maxValue;

                if (fDevice().Model.LeakageTestMinDurationSec.HasValue && fDevice().Model.LeakageTestMaxDurationSec.HasValue)
                {
                    minValue = new TimeSpan(0, 0, fDevice().Model.LeakageTestMinDurationSec.Value);
                    maxValue = new TimeSpan(0, 0, fDevice().Model.LeakageTestMaxDurationSec.Value);
                }
                else
                {
                    minValue = new TimeSpan(0, 0, 1);
                    maxValue = new TimeSpan(0, 30, 0);
                }

                Func<string> getNotInRangeMessage = () =>
                $"{string.Format(NotInRangeMaskFormat, minValue.TotalSeconds, maxValue.TotalSeconds)} {"TotalSecondsSuffix".GetClientResource()}";

                var notInRangeFatalRule = CreateFatalValidationRule(viewModelPropertyName,
                    () =>
                    {
                        bool isleakageTestDurationInRange = false;
                        isleakageTestDurationInRange = (getLeakageTestDuration() ?? TimeSpan.Zero) >= minValue && getLeakageTestDuration() <= maxValue;

                        return !isleakageTestDurationInRange;
                    },
                    getNotInRangeMessage(),
                    isExceptFromValidation);

                rules.Add(notInRangeFatalRule);

                var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
                {
                    bool isMismatch = getLeakageTestDuration() is not null && fDevice().LeakageTestDuration.IsValid
                    && getLeakageTestDuration().Value.TotalSeconds != fDevice().LeakageTestDuration.Value;

                    return isMismatch;

                });
                rules.Add(mismatchRule);
            }
        }

        public static void AddValidationRulesForLeakageGasFlow(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<int?> getLeakageGasFlow,
            Func<ITMDevice> fDevice)
        {
            var device = fDevice();
            if (UIDeviceRules.IsLeakageTestFlowSupported(device.Model))
            {
                var fatalRule = CreateFatalValidationRule(viewModelPropertyName,
                    () => getLeakageGasFlow() is null);
                rules.Add(fatalRule);

                int minFlow = 1;
                int maxFlow = 30;

                if (device.Model.LeakageTestMinFlowLh.HasValue && device.Model.LeakageTestMaxFlowLh.HasValue)
                {
                    minFlow = device.Model.LeakageTestMinFlowLh.Value;
                    maxFlow = device.Model.LeakageTestMaxFlowLh.Value;
                }

                var leakageGasFlowFatalRule = CreateFatalValidationRule(viewModelPropertyName,
                    () => !((getLeakageGasFlow() ?? 0) >= minFlow && getLeakageGasFlow() <= maxFlow),
                    string.Format(NotInRangeMaskFormat, minFlow, maxFlow),
                    () => false);
                rules.Add(leakageGasFlowFatalRule);

                var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => device.LeakageGasFlow.IsValid ? getLeakageGasFlow() != device.LeakageGasFlow.Value : false);
                rules.Add(mismatchRule);
            }
        }

        public static void AddValidationRulesForValveMustBeClosedWhenTamperingAttemptsAboveThreshold(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenTamperingAttemptsAboveThreshold,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.IsValid && getMustBeClosedWhenTamperingAttemptsAboveThreshold() != fDevice().ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenCriticalBatteryLevel(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenCriticalBatteryLevel,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenCriticalBatteryLevel.IsValid && getMustBeClosedWhenCriticalBatteryLevel() != fDevice().ValveMustBeClosedWhenCriticalBatteryLevel.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenTooLongBatteryChange(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenTooLongBatteryChange,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenTooLongBatteryChange.IsValid && getMustBeClosedWhenTooLongBatteryChange() != fDevice().ValveMustBeClosedWhenTooLongBatteryChange.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenUnauthorizedBatteryChange(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenUnauthorizedBatteryChange,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenUnauthorizedBatteryChange.IsValid && getMustBeClosedWhenUnauthorizedBatteryChange() != fDevice().ValveMustBeClosedWhenUnauthorizedBatteryChange.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenMeasuringSystemFault(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenMeasuringSystemFault,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenMeasuringSystemFault.IsValid && getMustBeClosedWhenMeasuringSystemFault() != fDevice().ValveMustBeClosedWhenMeasuringSystemFault.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveCannotBeClosedOnSpecialDays(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getCannotBeClosedOnSpecialDays,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveCannotBeClosedOnSpecialDays.IsValid && getCannotBeClosedOnSpecialDays() != fDevice().ValveCannotBeClosedOnSpecialDays.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMandatoryTestOnLossInOpening(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMandatoryTestOnLossInOpening,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMandatoryTestOnLossInOpening.IsValid && getMandatoryTestOnLossInOpening() != fDevice().ValveMandatoryTestOnLossInOpening.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForForMustBeClosedWhenEnabledLeakageTestFailed(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenEnabledLeakageTestFailed,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                                                            () => fDevice().ValveMustBeClosedWhenEnableLeakageTestAndFail.IsValid && getMustBeClosedWhenEnabledLeakageTestFailed() != fDevice().ValveMustBeClosedWhenEnableLeakageTestAndFail.Value,
                                                            isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForMustBeClosedWhenTamperingEvent(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenTamperingEvent,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenTamperingEvent.IsValid && getMustBeClosedWhenTamperingEvent() != fDevice().ValveMustBeClosedWhenTamperingEvent.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForMustBeClosedWhenOverflowEvent(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenOverflowEvent,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenOverflowEvent.IsValid && getMustBeClosedWhenOverflowEvent() != fDevice().ValveMustBeClosedWhenOverflowEvent.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForMustBeClosedWhenBackflowEvent(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenBackflowEvent,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenBackflowEvent.IsValid && getMustBeClosedWhenBackflowEvent() != fDevice().ValveMustBeClosedWhenBackflowEvent.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForMustBeClosedWhenBatteryLowEvent(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenBatteryLowEvent,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsItronValveConfigurationAdditionalSettingsSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenBatteryLowEvent.IsValid && getMustBeClosedWhenBatteryLowEvent() != fDevice().ValveMustBeClosedWhenBatteryLowEvent.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValvePINNeededForOpening(
            this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<string> getValveEnablePin,
            Func<bool> getPINNeededForOpening,
            Func<ITMDevice> fDevice)
        {
            rules.AddValidationRulesForPin(
                viewModelPropertyName,
                getValveEnablePin,
                () => fDevice().ValveEnablePin.Value,
                fDevice().ValveEnablePin,
                () => true,
                () => fDevice().Model,
                () => !getPINNeededForOpening());

            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model);
            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValvePINNeededForOpening.IsValid && getPINNeededForOpening() != fDevice().ValvePINNeededForOpening.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveNumberOfDaysWithoutCommsThreshold(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhenCommAbsenceForAConfigurableTime,
            Func<int?> getNumberOfDaysWithoutCommsThreshold,
            int minNumberOfDaysWithoutCommsThreshold,
            int maxNumberOfDaysWithoutCommsThreshold,
            Func<ITMDevice> fDevice)
        {
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName,
               () =>
               {
                   int numberOfDaysWithoutCommsThreshold = getNumberOfDaysWithoutCommsThreshold() ?? 0;
                   bool inRange = numberOfDaysWithoutCommsThreshold >= minNumberOfDaysWithoutCommsThreshold && numberOfDaysWithoutCommsThreshold <= maxNumberOfDaysWithoutCommsThreshold;
                   return !inRange;
               },
               () => !getMustBeClosedWhenCommAbsenceForAConfigurableTime()
                     || !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model)
                     || !UIDeviceRules.IsValveNumberOfDaysWithoutCommsThresholdSupported(fDevice().Model));
            rules.Add(fatalRule);

            Func<bool> isExceptFromValidation = () => !getMustBeClosedWhenCommAbsenceForAConfigurableTime()
                                                      || !UIDeviceRules.IsValveConfigurationPGVSupported(fDevice().Model) && !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule1 = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.IsValid && getMustBeClosedWhenCommAbsenceForAConfigurableTime() != fDevice().ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value,
                isExceptFromValidation);
            rules.Add(mismatchRule1);

            var mismatchRule2 = CreateMismatchValidationRule(viewModelPropertyName,
               () => fDevice().ValveNumberOfDaysWithoutCommsThreshold.IsValid && getNumberOfDaysWithoutCommsThreshold() != fDevice().ValveNumberOfDaysWithoutCommsThreshold.Value,
               isExceptFromValidation);
            rules.Add(mismatchRule2);
        }

        public static void AddValidationRulesForValveTamperingAttemptsThreshold(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getValveMustBeClosedWhenTamperingAttemptsAboveThreshold,
            Func<uint?> getValveTamperingAttemptsThreshold,
            int minValveTamperingAttemptsThreshold,
            uint maxValveTamperingAttemptsThreshold,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !getValveMustBeClosedWhenTamperingAttemptsAboveThreshold()
                                                  || !UIDeviceRules.IsValveTamperingAttemptsThresholdSupported(fDevice().Model);
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName,
               () =>
               {
                   uint? numberOfDaysWithoutCommsThreshold = getValveTamperingAttemptsThreshold();
                   bool inRange = numberOfDaysWithoutCommsThreshold >= minValveTamperingAttemptsThreshold && numberOfDaysWithoutCommsThreshold <= maxValveTamperingAttemptsThreshold;
                   return !inRange;
               }, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule1 = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.IsValid
                && getValveMustBeClosedWhenTamperingAttemptsAboveThreshold() != fDevice().ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value,
                isExceptFromValidation);
            rules.Add(mismatchRule1);

            var mismatchRule2 = CreateMismatchValidationRule(viewModelPropertyName,
               () => fDevice().ValveTamperingAttemptsThreshold.IsValid
               && getValveTamperingAttemptsThreshold() != fDevice().ValveTamperingAttemptsThreshold.Value,
               isExceptFromValidation);
            rules.Add(mismatchRule2);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> getMustBeClosedWhentheFlowRemainsAboveTheThresholdForAtLeastOneMinute,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.IsValid && getMustBeClosedWhentheFlowRemainsAboveTheThresholdForAtLeastOneMinute() != fDevice().ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenPressureIsOutOfRange(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> MustBeClosedWhenPressureIsOutOfRange,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenPressureIsOutOfRange.IsValid && MustBeClosedWhenPressureIsOutOfRange() != fDevice().ValveMustBeClosedWhenPressureIsOutOfRange.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenGasTemperatureIsOutOfRange(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> MustBeClosedWhenGasTemperatureIsOutOfRange,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenGasTemperatureIsOutOfRange.IsValid && MustBeClosedWhenGasTemperatureIsOutOfRange() != fDevice().ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenAmbientTemperatureIsOutOfRange(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> MustBeClosedWhenAmbientTemperatureIsOutOfRange,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.IsValid && MustBeClosedWhenAmbientTemperatureIsOutOfRange() != fDevice().ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenAirDetectedIntoGasPipe(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> MustBeClosedWhenAirDetectedIntoGasPipe,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenAirDetectedIntoGasPipe.IsValid && MustBeClosedWhenAirDetectedIntoGasPipe() != fDevice().ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenEarthquakeIsDetected(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> MustBeClosedWhenEarthquakeIsDetected,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeClosedWhenEarthquakeIsDetected.IsValid && MustBeClosedWhenEarthquakeIsDetected() != fDevice().ValveMustBeClosedWhenEarthquakeIsDetected.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveMustBeClosedWhenPowerRestoredAfterInterruption(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> MustBeClosedWhenPowerRestoredAfterInterruption,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsValveConfigurationPGVSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().ValveMustBeCloseWhenPowerRestoredAfterInterruption.IsValid && MustBeClosedWhenPowerRestoredAfterInterruption() != fDevice().ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartSensorErrorNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartSensorErrorNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartSensorErrorNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartSensorErrorNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopSensorErrorNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopSensorErrorNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopSensorErrorNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopSensorErrorNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartInverseFlowDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartInverseFlowDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartInverseFlowDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartInverseFlowDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopInverseFlowDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopInverseFlowDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopInverseFlowDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopInverseFlowDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartFlowrateOverflowDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartFlowrateOverflowDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartFlowrateOverflowDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartFlowrateOverflowDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopFlowrateOverflowDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopFlowrateOverflowDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopFlowrateOverflowDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopFlowrateOverflowDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartFlowrateOverloadDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartFlowrateOverloadDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartFlowrateOverloadDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartFlowrateOverloadDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopFlowrateOverloadDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopFlowrateOverloadDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopFlowrateOverloadDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopFlowrateOverloadDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartTamperingEventDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartTamperingEventDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartTamperingEventDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartTamperingEventDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopTamperingEventDetectedAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopTamperingEventDetectedAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopTamperingEventDetectedAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopTamperingEventDetected), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartLowBatteryNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartLowBatteryNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartLowBatteryNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartLowBatteryNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopLowBatteryNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopLowBatteryNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopLowBatteryNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopLowBatteryNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartCriticalBatteryLevelNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartCriticalBatteryLevelNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartCriticalBatteryLevelNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartCriticalBatteryLevelNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopCriticalBatteryLevelNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopCriticalBatteryLevelNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopCriticalBatteryLevelNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopCriticalBatteryLevelNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartOutOfRangeTemperatureNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartOutOfRangeTemperatureNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartOutOfRangeTemperatureNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartOutOfRangeTemperatureNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopOutOfRangeTemperatureNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopOutOfRangeTemperatureNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopOutOfRangeTemperatureNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopOutOfRangeTemperatureNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartTemperatureReadNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartTemperatureReadNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartTemperatureReadNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartTemperatureReadNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopTemperatureReadNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopTemperatureReadNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopTemperatureReadNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopTemperatureReadNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartAirDetectionNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartAirDetectionNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartAirDetectionNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartAirDetectionNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopAirDetectionNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopAirDetectionNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopAirDetectionNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopAirDetectionNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForFirmwareIntegrityErrorNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> FirmwareIntegrityErrorNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && FirmwareIntegrityErrorNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.FirmwareIntegrityErrorNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartOutOfRangePressureNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartOutOfRangePressureNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartOutOfRangePressureNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartOutOfRangePressureNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopOutOfRangePressureNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopOutOfRangePressureNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopOutOfRangePressureNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopOutOfRangePressureNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForEarthquakeNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> EarthquakeNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && EarthquakeNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.EarthquakeNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForValveClosedAlarmNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> ValveClosedAlarmNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && ValveClosedAlarmNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.ValveClosedAlarmNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStartOutOfRangeIntermediatePressureNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StartOutOfRangeIntermediatePressureNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StartOutOfRangeIntermediatePressureNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StartOutOfRangeIntermediatePressureNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForStopOutOfRangeIntermediatePressureNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> StopOutOfRangeIntermediatePressureNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && StopOutOfRangeIntermediatePressureNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.StopOutOfRangeIntermediatePressureNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForFirmwareResetNotificationAlarm(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<bool> FirmwareResetNotificationAlarm,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsAlarmMaskConfigurationFiorentiniSsmIcon250LteGen3Supported(fDevice().Model);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () => fDevice().AlarmMask.IsValid && FirmwareResetNotificationAlarm() != fDevice().AlarmMask.Value.GetFlag(AlarmMaskKind.FirmwareResetNotification), isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForTimeSpan
        (this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<TimeSpan?> viewModelValue,
            IValueInfo<TimeSpan?> deviceValue,
            IValueInfo<bool> isSupported
        )
        {
            Func<bool> isExceptFromValidation = () => !isSupported.Value;

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => viewModelValue() is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => deviceValue.IsValid ? viewModelValue() != deviceValue.Value : false, isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForSchedulePushSettings(this TrnValidationRuleCollection rules,
            PushSchedulerExecutionTimeViewModel vmSchedulePushSettings,
            string viewModelPropertyName,
            IDeviceValue<PushSchedulerExecutionTime> deviceValue,
            Func<bool> isSupported)
        {
            Func<bool> isExceptFromValidation = () => !isSupported();

            if (viewModelPropertyName == nameof(vmSchedulePushSettings.SelectedDayOfMonth))
            {
                var selectedDayOfMonthMandatoryRule = CreateFatalValidationRule(viewModelPropertyName, () =>
                {
                    if (vmSchedulePushSettings.IsScheduleEnabled)
                    {
                        bool isInValid = vmSchedulePushSettings.SelectedDayOfMonth is null;
                        return isInValid;
                    }
                    else
                        return false;
                }, isExceptFromValidation);
                rules.Add(selectedDayOfMonthMandatoryRule);
                var selectedDayOfMonthMismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
                {
                    bool atLeastOneDifferent = false;
                    if (vmSchedulePushSettings.IsScheduleEnabled)
                    {
                        if (isSupported()
                                    && deviceValue.IsValid
                                    && vmSchedulePushSettings.SelectedDayOfMonth?.Value != deviceValue.Value?.DayOfMonth)
                        {
                            atLeastOneDifferent = true;
                        }
                    }
                    return atLeastOneDifferent;
                }, isExceptFromValidation);
                rules.Add(selectedDayOfMonthMismatchRule);
            }
            else if (viewModelPropertyName == nameof(vmSchedulePushSettings.SelectedDayOfWeek))
            {
                var selectedDayOfWeekMandatoryRule = CreateFatalValidationRule(viewModelPropertyName, () =>
                {
                    if (vmSchedulePushSettings.IsScheduleEnabled)
                    {
                        bool isInValid = vmSchedulePushSettings.SelectedDayOfWeek is null;
                        return isInValid;
                    }
                    else
                        return false;
                }, isExceptFromValidation);
                rules.Add(selectedDayOfWeekMandatoryRule);
                var selectedDayOfWeekMismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
                {
                    bool atLeastOneDifferent = false;
                    if (vmSchedulePushSettings.IsScheduleEnabled)
                    {
                        if (isSupported()
                            && deviceValue.IsValid
                            && vmSchedulePushSettings.SelectedDayOfWeek?.Value != deviceValue.Value?.DayOfWeek)
                        {
                            atLeastOneDifferent = true;
                        }
                    }
                    return atLeastOneDifferent;
                }, isExceptFromValidation);
                rules.Add(selectedDayOfWeekMismatchRule);
            }
            else if (viewModelPropertyName == nameof(vmSchedulePushSettings.AwakeningTime1))
            {
                var awakeningTime1MandatoryRule = CreateFatalValidationRule(viewModelPropertyName, () =>
                {
                    if (vmSchedulePushSettings.IsScheduleEnabled)
                    {
                        bool isInValid = vmSchedulePushSettings.AwakeningTime1 is null;
                        return isInValid;
                    }
                    else
                        return false;
                }, isExceptFromValidation);

                rules.Add(awakeningTime1MandatoryRule);

                var awakeningTime1MismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
                {
                    bool atLeastOneDifferent = false;
                    if (vmSchedulePushSettings.IsScheduleEnabled)
                    {
                        if (isSupported()
                            && deviceValue.IsValid
                            && vmSchedulePushSettings.AwakeningTime1 != deviceValue.Value?.AwakeningTime)
                        {
                            atLeastOneDifferent = true;
                        }
                    }
                    return atLeastOneDifferent;
                }, isExceptFromValidation);

                rules.Add(awakeningTime1MismatchRule);
            }
        }

        public static void SacCommunicationTestWithCommunicationParameters(this TrnValidationRuleCollection rules,
            GasSacCommunicationTestWithCommunicationParametersDialogViewModel vm)
        {
            var selectedManualCommunicationDelayfatalRule =
                CreateFatalValidationRule(nameof(vm.SelectedManualCommunicationDelay),
                isFatal: () =>
                {
                    var selectedCommunicationDelay = vm.SelectedManualCommunicationDelay ?? 0;
                    return selectedCommunicationDelay <= 0 || selectedCommunicationDelay > ushort.MaxValue;
                },
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, ushort.MaxValue),
                isExceptFromValidation: () => false);
            rules.Add(selectedManualCommunicationDelayfatalRule);

            var selectedManualCommunicationPushIndexfatalRule =
                CreateFatalValidationRule(nameof(vm.SelectedManualCommunicationPushIndex), () => vm.SelectedManualCommunicationPushIndex?.Value is null);
            rules.Add(selectedManualCommunicationPushIndexfatalRule);
        }

        public static void AddValidationRulesForSelectedLoggerPeriod(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<TrnUIValue<uint?>> getSelectedLoggerPeriod,
            IDeviceValue<uint?> deviceSelectedLoggerPeriod,
             Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLoadProfileSettingsISKRAMT880Supported(fDevice().Model);
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getSelectedLoggerPeriod()?.Value is null,
                isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => deviceSelectedLoggerPeriod.IsValid ? getSelectedLoggerPeriod()?.Value != deviceSelectedLoggerPeriod.Value : false,
                isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForSelectedLoadProfileObjectCount(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<TrnUIValue<uint?>> getSelectedLoadProfileObjectCount,
            IDeviceValue<uint?> deviceSelectedLoadProfileObjectCount,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsLoadProfileSettingsISKRAMT880Supported(fDevice().Model);
            var fatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getSelectedLoadProfileObjectCount()?.Value is null,
                isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => deviceSelectedLoadProfileObjectCount.IsValid ? getSelectedLoadProfileObjectCount()?.Value != deviceSelectedLoadProfileObjectCount.Value : false,
                isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationForSwitchDateTimeRange(this TrnValidationRuleCollection rules,
            GMESwitchDateTimeRangeViewModel vm)
        {
            var missingStartDateTimeRule = CreateFatalValidationRule(nameof(vm.StartDateTime), () => vm.IsToggled && vm.StartDateTime is null);
            rules.Add(missingStartDateTimeRule);

            var missingEndDateTimeRule = CreateFatalValidationRule(nameof(vm.EndDateTime), () => vm.IsToggled && vm.EndDateTime is null);
            rules.Add(missingEndDateTimeRule);

            var endDateTimeMustBeGreaterThanStartDateTimeRule = CreateFatalValidationRule(nameof(vm.EndDateTime), () =>
            {
                var startDateTime = vm.StartDateTime;
                var endDatetime = vm.EndDateTime;

                return vm.IsToggled && startDateTime > endDatetime;
            }, "MessageEndDateTimeMustBeGreaterOrEqualToBeginDateTime".GetClientResource(), () => false);
            rules.Add(endDateTimeMustBeGreaterThanStartDateTimeRule);
        }

        public static void AddValidationRulesForSingleSelectedLoadProfileSettingsObjects(this SelectedLoadProfileSettingsObjectsViewModel vm,
            TrnValidationRuleCollection rules)
        {
            var fatalRule = CreateFatalValidationRule(nameof(vm.SelectedLoadProfileSettingsObjects),
                () => vm.SelectedLoadProfileSettingsObjects?.Value?.IsNullOrWhiteSpace() ?? true,
                () => !vm.IsVisible);
            rules.Add(fatalRule);
        }

        public static void AddValidationForRemoteReadingId(this TrnValidationRuleCollection rules,
            GMEMDMCommunicationTestDialogViewModel vm)
        {
            var fatalRule = CreateFatalValidationRule(nameof(vm.RemoteReadingId),
                () => vm.RemoteReadingId?.IsNullOrWhiteSpace() ?? true);
            rules.Add(fatalRule);
        }

        public static void AddValidationForSelectedHesPlugin(this TrnValidationRuleCollection rules,
            GMEMDMCommunicationTestDialogViewModel vm)
        {
            var selectedHesPluginFatalRule = CreateFatalValidationRule(nameof(vm.SelectedHesPlugin),
                () => vm.SelectedHesPlugin?.Value is null);
            rules.Add(selectedHesPluginFatalRule);
        }

        public static void AddValidationForCommunicationTypes(this TrnValidationRuleCollection rules,
            GMEMDMCommunicationTestDialogViewModel vm)
        {
            var selectedCommunicationTypeFatalRule = CreateFatalValidationRule(nameof(vm.SelectedCommunicationType),
                () => vm.SelectedCommunicationType?.Value is null);
            rules.Add(selectedCommunicationTypeFatalRule);
        }

        public static void AddValidationForMDMCommunicationTestGPRS(this TrnValidationRuleCollection rules,
            GMEMDMCommunicationTestDialogViewModel vm)
        {
            var ipAddressFatalRule = CreateFatalValidationRule(nameof(vm.IpAddress),
                () => vm.IpAddress?.IsNullOrWhiteSpace() ?? true,
                () => !vm.ShowGprsView);
            rules.Add(ipAddressFatalRule);

            var portAddressFatalRule = CreateFatalValidationRule(nameof(vm.Port),
                () => vm.Port?.IsNullOrWhiteSpace() ?? true,
                () => !vm.ShowGprsView);
            rules.Add(portAddressFatalRule);
        }

        public static void AddValidationForMDMCommunicationTestGSMOrAccessServer(this TrnValidationRuleCollection rules,
            GMEMDMCommunicationTestDialogViewModel vm)
        {
            var phoneNumberFatalRule = CreateFatalValidationRule(nameof(vm.PhoneNumber),
                () => vm.PhoneNumber?.IsNullOrWhiteSpace() ?? true,
                () => !vm.ShowGsmOrAccessServerView);
            rules.Add(phoneNumberFatalRule);
        }

        public static void AddValidationForCommunicationPriorities(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<TrnUIValue<CommunicationPriority?>> selectedCommunicationPriority,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(fDevice().Model);

            var fatalRule = CreateFatalValidationRule(viewModelPropertyName,
                () => selectedCommunicationPriority()?.Value is null, isExceptFromValidation);
            rules.Add(fatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName,
                () => fDevice().CommunicationPrioritySsmIcon250Lte.IsValid
                ? selectedCommunicationPriority()?.Value != fDevice().CommunicationPrioritySsmIcon250Lte.Value : false,
                isExceptFromValidation);
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForPressureThresholdsSettings(this GasPressureThresholdsSettingsViewModel vm,
            TrnValidationRuleCollection rules,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsGasPressureThresholdsFiorentiniSsmIcon250LteSupported(fDevice().Model);

            var minimumPressureThresholdFatalRule = CreateFatalValidationRule(nameof(vm.MinimumPressureThreshold),
               () => vm.MinimumPressureThreshold is null,
               isExceptFromValidation);
            var minimumPressureThresholdRangeFatalRule = CreateFatalValidationRule(nameof(vm.MinimumPressureThreshold),
             () => vm.MinimumPressureThreshold is not null && !(vm.MinimumPressureThreshold >= 0 && vm.MinimumPressureThreshold <= int.MaxValue),
             fatalMessage: string.Format(NotInRangeMaskFormat, 0, int.MaxValue),
             isExceptFromValidation);
            rules.Add(minimumPressureThresholdFatalRule);
            rules.Add(minimumPressureThresholdRangeFatalRule);

            var minimumPressureThresholdMismatchRule = CreateMismatchValidationRule(nameof(vm.MinimumPressureThreshold),
               () => fDevice().MinimumPressureThreshold.IsValid
               ? vm.MinimumPressureThreshold != fDevice().MinimumPressureThreshold.Value : false,
               isExceptFromValidation);
            rules.Add(minimumPressureThresholdMismatchRule);

            var lowPressureThresholdFatalRule = CreateFatalValidationRule(nameof(vm.LowPressureThreshold),
               () => vm.LowPressureThreshold is null,
               isExceptFromValidation);
            var lowPressureThresholdRangeFatalRule = CreateFatalValidationRule(nameof(vm.LowPressureThreshold),
               () => vm.LowPressureThreshold is not null && !(vm.LowPressureThreshold >= 0 && vm.LowPressureThreshold <= int.MaxValue),
               fatalMessage: string.Format(NotInRangeMaskFormat, 0, int.MaxValue),
               isExceptFromValidation);
            rules.Add(lowPressureThresholdFatalRule);
            rules.Add(lowPressureThresholdRangeFatalRule);

            var lowPressureThresholdMismatchRule = CreateMismatchValidationRule(nameof(vm.LowPressureThreshold),
             () => fDevice().LowPressureThreshold.IsValid
             ? vm.LowPressureThreshold != fDevice().LowPressureThreshold.Value : false,
             isExceptFromValidation);
            rules.Add(lowPressureThresholdMismatchRule);

            var highPressureThresholdFatalRule = CreateFatalValidationRule(nameof(vm.HighPressureThreshold),
               () => vm.HighPressureThreshold is null,
               isExceptFromValidation);
            var highPressureThresholdRangeFatalRule = CreateFatalValidationRule(nameof(vm.HighPressureThreshold),
               () => vm.HighPressureThreshold is not null && !(vm.HighPressureThreshold >= 0 && vm.HighPressureThreshold <= int.MaxValue),
               fatalMessage: string.Format(NotInRangeMaskFormat, 0, int.MaxValue),
               isExceptFromValidation);
            rules.Add(highPressureThresholdFatalRule);
            rules.Add(highPressureThresholdRangeFatalRule);

            var highPressureThresholdMismatchRule = CreateMismatchValidationRule(nameof(vm.HighPressureThreshold),
                () => fDevice().HighPressureThreshold.IsValid
                ? vm.HighPressureThreshold != fDevice().HighPressureThreshold.Value : false,
                isExceptFromValidation);
            rules.Add(highPressureThresholdMismatchRule);

            var maximumPressureThresholdFatalRule = CreateFatalValidationRule(nameof(vm.MaximumPressureThreshold),
               () => vm.MaximumPressureThreshold is null,
               isExceptFromValidation);
            var maximumPressureThresholdRangeFatalRule = CreateFatalValidationRule(nameof(vm.MaximumPressureThreshold),
             () => vm.MaximumPressureThreshold is not null && !(vm.MaximumPressureThreshold >= 0 && vm.MaximumPressureThreshold <= int.MaxValue),
             fatalMessage: string.Format(NotInRangeMaskFormat, 0, int.MaxValue),
             isExceptFromValidation);
            rules.Add(maximumPressureThresholdFatalRule);
            rules.Add(maximumPressureThresholdRangeFatalRule);

            var maximumPressureThresholdMismatchRule = CreateMismatchValidationRule(nameof(vm.MaximumPressureThreshold),
               () => fDevice().MaximumPressureThreshold.IsValid
               ? vm.MaximumPressureThreshold != fDevice().MaximumPressureThreshold.Value : false,
               isExceptFromValidation);
            rules.Add(maximumPressureThresholdMismatchRule);
        }

        public static void AddValidationForProverPulsesNumber(this TrnValidationRuleCollection rules,
            string viewModelPropertyName,
            Func<ushort?> getProverPulsesNumber,
            Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsProverPulsesNumberSupported(fDevice().Model);

            var missingValueFatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getProverPulsesNumber() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = CreateFatalValidationRule(viewModelPropertyName,
                () => getProverPulsesNumber() is not null && !(getProverPulsesNumber() >= 1 && getProverPulsesNumber() <= 50),
                fatalMessage: string.Format(NotInRangeMaskFormat, 1, 50),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().ProverPulsesNumber.IsValid)
                {
                    var selectedValue = getProverPulsesNumber();
                    isMismatch = selectedValue != fDevice().ProverPulsesNumber.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationForProverPulseDuration(this TrnValidationRuleCollection rules,
           string viewModelPropertyName,
           Func<ushort?> getProverPulseDuration,
           Func<ITMDevice> fDevice)
        {
            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsProverPulseDurationSupported(fDevice().Model);

            var missingValueFatalRule = CreateFatalValidationRule(viewModelPropertyName, () => getProverPulseDuration() is null, isExceptFromValidation);
            rules.Add(missingValueFatalRule);

            var outOfRangeFatalRule = CreateFatalValidationRule(viewModelPropertyName,
                () => getProverPulseDuration() is not null && !(getProverPulseDuration() >= 60 && getProverPulseDuration() <= 19800),
                fatalMessage: string.Format(NotInRangeMaskFormat, 60, 19800),
                isExceptFromValidation);
            rules.Add(outOfRangeFatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelPropertyName, () =>
            {
                bool isMismatch = false;
                if (fDevice().ProverPulseDuration.IsValid)
                {
                    var selectedValue = getProverPulseDuration();
                    isMismatch = selectedValue != fDevice().ProverPulseDuration.Value;
                }
                return isMismatch;

            }, () => isExceptFromValidation());
            rules.Add(mismatchRule);
        }

        public static void AddValidationRulesForVolumeAlignmentVM(this TrnValidationRuleCollection rules, string viewModelVMPropertyName,
            Func<uint?> getVM,
            Func<ITMDevice> fDevice)
        {

            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsVMSupported(fDevice().Model);
            var device = fDevice();
            var missingVMValueFatalRule = CreateFatalValidationRule(viewModelVMPropertyName,
                () => getVM().IsNullOrWhiteSpace() || getVM().Value < 0, isExceptFromValidation);
            rules.Add(missingVMValueFatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelVMPropertyName, () =>
            {
                bool isMismatch = false;
                System.Diagnostics.Debug.WriteLine($"viewModelVMPropertyName: {viewModelVMPropertyName}");
                if (device.VM.IsValid)
                {
                    var selectedValue = getVM();
                    isMismatch = selectedValue != device.VM.Value;
                }
                return isMismatch;

            }, isExceptFromValidation);
            rules.Add(mismatchRule);

        }

        public static void AddValidationRulesForVolumeAlignmentVME(this TrnValidationRuleCollection rules,
            string viewModelVMEPropertyName,
            Func<uint?> getVME,
            Func<ITMDevice> fDevice)
        {

            Func<bool> isExceptFromValidation = () => !UIDeviceRules.IsVMESupported(fDevice().Model);
            var device = fDevice();
            var missingVMEValueFatalRule = CreateFatalValidationRule(viewModelVMEPropertyName,
                () => getVME().IsNullOrWhiteSpace() || getVME().Value < 0, isExceptFromValidation);
            rules.Add(missingVMEValueFatalRule);

            var mismatchRule = CreateMismatchValidationRule(viewModelVMEPropertyName, () =>
            {
                bool isMismatch = false;
                System.Diagnostics.Debug.WriteLine($"viewModelVMPropertyName: {viewModelVMEPropertyName}");
                if (device.VME.IsValid)
                {
                    var selectedValue = getVME();
                    isMismatch = selectedValue != device.VME.Value;
                }
                return isMismatch;

            }, isExceptFromValidation);
            rules.Add(mismatchRule);
        }
    }
}