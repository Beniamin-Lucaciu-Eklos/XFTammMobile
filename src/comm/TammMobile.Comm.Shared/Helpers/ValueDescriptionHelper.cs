using System;
using System.Text;
using TammMobile.Comm.Shared.Types.Valve;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Shared
{
    public static class ValueDescriptionHelper
    {
        public const string ValuesSeparator = ", ";

        public static string GetValueAsString(object value, bool bytesAsAscii)
        {
            string stringValue = value.ValueToString(bytesAsAscii);
            return stringValue;
        }

        public static string GetValueAsString(DeviceStatus value)
        {
            return ClientResources.GetLocalizedDBDescription(value);
        }

        public static string GetValueAsString(ValveConfigurationPGV value)
        {
            StringBuilder sbValue = new StringBuilder();

            if (value is not null)
            {
                if (value.MustBeClosedWhenCommAbsenceForAConfigurableTime)
                    sbValue.AppendWithSeparator("MustBeClosedWhenCommAbsenceForAConfigurableTime", ValuesSeparator);

                if (value.MustBeClosedWhenTamperingAttemptsAboveThreshold)
                    sbValue.AppendWithSeparator("MustBeClosedWhenTamperingAttemptsAboveThreshold", ValuesSeparator);

                if (value.MustBeClosedWhenCriticalBatteryLevel)
                    sbValue.AppendWithSeparator("MustBeClosedWhenCriticalBatteryLevel", ValuesSeparator);

                if (value.MustBeClosedWhenUnauthorizedBatteryChange)
                    sbValue.AppendWithSeparator("MustBeClosedWhenUnauthorizedBatteryChange", ValuesSeparator);

                if (value.MustBeClosedWhenTooLongBatteryChange)
                    sbValue.AppendWithSeparator("MustBeClosedWhenTooLongBatteryChange", ValuesSeparator);

                if (value.MustBeClosedWhenMeasuringSystemFault)
                    sbValue.AppendWithSeparator("MustBeClosedWhenMeasuringSystemFault", ValuesSeparator);

                if (value.CannotBeClosedOnSpecialDays)
                    sbValue.AppendWithSeparator("CannotBeClosedOnSpecialDays", ValuesSeparator);

                if (value.PINNeededForOpening)
                    sbValue.AppendWithSeparator("PINNeededForOpening", ValuesSeparator);

                if (value.MandatoryTestOnLossInOpening)
                    sbValue.AppendWithSeparator("MandatoryTestOnLossInOpening", ValuesSeparator);
            }

            return sbValue.ToString();
        }

        public static string GetDetailedOutcomeDescriptionForGet(ValveConfigurationPGV value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(ValveConfigurationPGV value, ValveConfigurationPGV previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(DeviceStatus value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetValueAsString(DateTime? value)
        {
            return value.FormatAsUIDateTime();
        }

        public static string GetDetailedOutcomeDescriptionForGet(DateTime? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(DateTime? value, DateTime? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetValueAsString(TimeSpan? value)
        {
            return value.FormatAsUITime();
        }

        public static string GetDetailedOutcomeDescriptionForGet(TimeSpan? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(TimeSpan? value, TimeSpan? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(uint value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value.ToString(), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(uint value, uint previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.ToString(), previousValue.ToString(), errorMessage);
        }
        public static string GetDetailedOutcomeDescriptionForSet(ushort value, ushort previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.ToString(), previousValue.ToString(), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(ushort value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value.ToString(), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(ushort? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value.IfNotNull(x => x.ToString()), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(ushort? value, ushort? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.IfNotNull(x => x.ToString()), previousValue.IfNotNull(x => x.ToString()), errorMessage);
        }

        public static string GetValueAsString(bool value)
        {
            return ClientResources.GetResourceString(value ? "Enabled" : "Disabled");
        }

        public static string GetDetailedOutcomeDescriptionForGet(bool value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(bool value, bool previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGet(string value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(value, errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(string value, string previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value, previousValue, errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForGetCore(object value, string errorMessage)
        {
            if (errorMessage.IsNullOrWhiteSpace())
            {
                string valueText = value.IfNotNull(x => x.ToString());
                valueText = !valueText.IsNullOrWhiteSpace() ? valueText : ClientResources.GetResourceString("NoValueAcquired");
                return string.Format(ClientResources.GetResourceString("OperationGetSuccessfulDetailInfoMask"), valueText);
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationGetFailedDetailInfoMask"), errorMessage);
            }
        }

        public static string GetDetailedOutcomeDescriptionForSetCore(object value, object previousValue, string errorMessage)
        {
            if (errorMessage.IsNullOrWhiteSpace())
            {
                return string.Format(ClientResources.GetResourceString("OperationSetSuccessfulDetailInfoMask"), value, previousValue);
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationSetFailedDetailInfoMask"), value, previousValue, errorMessage);
            }
        }

        public static string GetDetailedOutcomeDescriptionForAction(string errorMessage)
        {
            if (errorMessage.IsNullOrWhiteSpace())
            {
                return ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo");
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationActionFailedDetailInfoMask"), errorMessage);
            }
        }

        public static string FormatAsUIDateTime(this Tsm.Dlms.Type.DlmsDateTime value)
        {
            return value?.FormatAsUIDateTime();
        }
    }
}
