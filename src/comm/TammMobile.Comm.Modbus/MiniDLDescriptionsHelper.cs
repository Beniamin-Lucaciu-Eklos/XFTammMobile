using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = TammMobile.Resources.Comm.ResourcesHelper;
using ContractsResources = TammMobile.Resources.Contracts.ResourcesHelper;
using ClientResources = TammMobile.Resources.ResourcesHelper;
using TammMobile.Core.Devices;
using TammMobile.Core;
using Terranova.CrossPlatform.Core.Abstractions;
using TammMobile.Core.Extensions;

namespace TammMobile.Comm.Modbus
{
    internal static class MiniDLDescriptionsHelper
    {
        private const string ValuesSeparator = ", ";

        private static string GetValueAsString(CurrentDiagnosticsFlags diag)
        {
            StringBuilder sbValue = new StringBuilder();

            if (diag != null)
            {
                if (diag.GetFlag(CurrentDiagnosticsValue.DigitalInput1Status))
                    sbValue.AppendWithSeparator("DigitalInput1Status", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.DigitalInput2Status))
                    sbValue.AppendWithSeparator("DigitalInput2Status", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical))
                    sbValue.AppendWithSeparator("BatteryLevelCritical", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.GeneralAlarm))
                    sbValue.AppendWithSeparator("GeneralAlarm", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.AlarmSensor1))
                    sbValue.AppendWithSeparator("AlarmSensor1", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.AlarmSensor2))
                    sbValue.AppendWithSeparator("AlarmSensor2", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.RTCError))
                    sbValue.AppendWithSeparator("RTCError", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.AlarmLogged))
                    sbValue.AppendWithSeparator("AlarmLogged", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.CommunicationError))
                    sbValue.AppendWithSeparator("CommunicationError", ValuesSeparator);

                if (diag.GetFlag(CurrentDiagnosticsValue.ConversionError))
                    sbValue.AppendWithSeparator("ConversionError", ValuesSeparator);
            }

            return sbValue.ToString();
        }

        public static string GetDetailedOutcomeDescriptionForGet(CurrentDiagnosticsFlags value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        private static string GetValueAsString(KnownTimeZoneValue? value)
        {
            return value != null ? DBEnum<KnownTimeZoneValue>.GetDBValue(value.Value) : string.Empty;
        }

        public static string GetDetailedOutcomeDescriptionForGet(KnownTimeZoneValue? value, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForGetCore(GetValueAsString(value), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(KnownTimeZoneValue? value, KnownTimeZoneValue? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(GetValueAsString(value), GetValueAsString(previousValue), errorMessage);
        }

        private static string GetValueAsString(DateTime? value)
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

        private static string GetValueAsString(TimeSpan? value)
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
            return GetDetailedOutcomeDescriptionForGetCore(value.With(x => x.ToString()), errorMessage);
        }

        public static string GetDetailedOutcomeDescriptionForSet(ushort? value, ushort? previousValue, string errorMessage)
        {
            return GetDetailedOutcomeDescriptionForSetCore(value.With(x => x.ToString()), previousValue.With(x => x.ToString()), errorMessage);
        }

        private static string GetValueAsString(bool value)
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
            if (errorMessage.IsNullOrEmpty())
            {
                string valueText = value.With(x => x.ToString());
                valueText = !valueText.IsNullOrEmpty() ? valueText : ClientResources.GetResourceString("NoValueAcquired");
                return string.Format(ClientResources.GetResourceString("OperationGetSuccessfulDetailInfoMask"), valueText);
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationGetFailedDetailInfoMask"), errorMessage);
            }
        }

        public static string GetDetailedOutcomeDescriptionForSetCore(object value, object previousValue, string errorMessage)
        {
            if (errorMessage.IsNullOrEmpty())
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
            if (errorMessage.IsNullOrEmpty())
            {
                return ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo");
            }
            else
            {
                return string.Format(ClientResources.GetResourceString("OperationActionFailedDetailInfoMask"), errorMessage);
            }
        }
    }
}
