using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web.Http.Filters;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public static class AlarmExtensions
    {
        public const string ResourcePrefix = nameof(MdmAlarmValue);
        public const string DetailSuffix= "Detail";

        private static readonly Dictionary<MdmDeviceEvent, DeviceEventSettingsV1> DeviceEventSettings = new()
        {
            { MdmDeviceEvent.Generic, new DeviceEventSettingsV1(MdmAlarmCategory.Others, new List<MdmServiceKind> { MdmServiceKind.Electric })},
            { MdmDeviceEvent.DeviceReset, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.ClockSynchroOK, new DeviceEventSettingsV1(MdmAlarmCategory.Clock, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.FailedClockSynchro, new DeviceEventSettingsV1(MdmAlarmCategory.Clock, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.TariffPlanActivation, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.TariffPlanProgramming, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.GenericError, new DeviceEventSettingsV1(MdmAlarmCategory.ErrorsAndFailures, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.DownloadedFirmware, new DeviceEventSettingsV1(MdmAlarmCategory.Firmware, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.FirmwaresUpdatingStart, new DeviceEventSettingsV1(MdmAlarmCategory.Firmware, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.FirmwaresCheckFailed, new DeviceEventSettingsV1(MdmAlarmCategory.Firmware, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.FirmwareActivationOK, new DeviceEventSettingsV1(MdmAlarmCategory.Firmware, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.LocalConnection, new DeviceEventSettingsV1(MdmAlarmCategory.Connection, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.ExternalPowerSupplyMissing, new DeviceEventSettingsV1(MdmAlarmCategory.Power, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.InternalFailure, new DeviceEventSettingsV1(MdmAlarmCategory.ErrorsAndFailures, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.BatteryToBeChanged, new DeviceEventSettingsV1(MdmAlarmCategory.Power, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.RemoteConnection, new DeviceEventSettingsV1(MdmAlarmCategory.Connection, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.RemoteConnectionTimeout, new DeviceEventSettingsV1(MdmAlarmCategory.Connection, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.UpdatedBillingPeriod, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.MasterKeyChanged, new DeviceEventSettingsV1(MdmAlarmCategory.SecurityKeys, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.BillingPeriodClosure, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.BatteryBelowCriticalLevel, new DeviceEventSettingsV1(MdmAlarmCategory.Power, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.BatteryLevelBelow10, new DeviceEventSettingsV1(MdmAlarmCategory.Power, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.TamperingDetected, new DeviceEventSettingsV1(MdmAlarmCategory.Tampering, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.RemoteCommunicationModuleError, new DeviceEventSettingsV1(MdmAlarmCategory.Modem, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.DSTSummerTime, new DeviceEventSettingsV1(MdmAlarmCategory.Clock, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.MemoryError, new DeviceEventSettingsV1(MdmAlarmCategory.ErrorsAndFailures, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.PasswordChanged, new DeviceEventSettingsV1(MdmAlarmCategory.SecurityKeys, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.DefaultPasswordRestored, new DeviceEventSettingsV1(MdmAlarmCategory.SecurityKeys, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.ConfigurationChange, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.EventsRegisterReset, new DeviceEventSettingsV1(MdmAlarmCategory.Logbook, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.ResetHistoricalData, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.ConfigurationFailed, new DeviceEventSettingsV1(MdmAlarmCategory.Configurations, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.DiagnosticRegisterReset, new DeviceEventSettingsV1(MdmAlarmCategory.Logbook, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.MissingVoltage, new DeviceEventSettingsV1(MdmAlarmCategory.Voltage, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.VoltageRecovery, new DeviceEventSettingsV1(MdmAlarmCategory.Voltage, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.StuckMeter, new DeviceEventSettingsV1(MdmAlarmCategory.ErrorsAndFailures, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.WrongPhaseSequence, new DeviceEventSettingsV1(MdmAlarmCategory.Voltage, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.BreakerFailure, new DeviceEventSettingsV1(MdmAlarmCategory.ErrorsAndFailures, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.InvalidPassword, new DeviceEventSettingsV1(MdmAlarmCategory.SecurityKeys, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.NetworkError, new DeviceEventSettingsV1(MdmAlarmCategory.ErrorsAndFailures, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.VoltageVariation, new DeviceEventSettingsV1(MdmAlarmCategory.Voltage, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.ReversePowerFlow, new DeviceEventSettingsV1(MdmAlarmCategory.Voltage, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
            { MdmDeviceEvent.DBReset, new DeviceEventSettingsV1(MdmAlarmCategory.Logbook, new List<MdmServiceKind> { MdmServiceKind.Electric }) },
        };

        private static readonly Dictionary<MdmAlarmCategory, AlarmCategorySettingsV1> AlarmCategorySettings = new()
        {
            {
                MdmAlarmCategory.Communications,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Device })
            },
            {
                MdmAlarmCategory.Clock,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Device, MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Power,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Device, MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.SecurityKeys,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Configurations,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Connection,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.ErrorsAndFailures,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Firmware,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Tampering,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Modem,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Logbook,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Voltage,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Others,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Event })
            },
            {
                MdmAlarmCategory.Consumption,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Measurement })
            },
            {
                MdmAlarmCategory.Flow,
                new AlarmCategorySettingsV1(
                new List<MdmAlarmSource>() { MdmAlarmSource.Measurement })
            },
        };

        private static readonly Dictionary<int, AlarmValueSettingsV1> AlarmValueSettings = new()
        {
            {
                MdmAlarmValue.BatteryRemainingTime,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Power },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },
            {
                MdmAlarmValue.Signal,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Communications },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },
            {
                MdmAlarmValue.DeviceNeverCommunicating,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Communications },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.DeviceCommunicationStability,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Communications },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.FailedDeviceCommunications,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Communications },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.MissingDeviceCommunications,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Communications },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.OverflowFromTrace,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Flow },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },
            {
                MdmAlarmValue.MetersitDeviceReverseFlow,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Flow },
                new List<MdmServiceKind>() { MdmServiceKind.Gas })
            },
            {
                MdmAlarmValue.AnomalousSamples,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water})
            },
            {
                MdmAlarmValue.InvalidSamples,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.AnomalousTotalizers,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },
            {
                MdmAlarmValue.InvalidTotalizers,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.HoursWithoutConsumption,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.DaysWithoutConsumption,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
            },
            {
                MdmAlarmValue.LowHourlyConsumption,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },

            {
                MdmAlarmValue.NightTimeHourlyConsumption,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },
            {
                MdmAlarmValue.NegativeConsumption,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Consumption },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water })
            },
            {
                MdmAlarmValue.ClockMisalignment,
                new AlarmValueSettingsV1(
                new List<MdmAlarmCategory>() { MdmAlarmCategory.Clock },
                new List<MdmServiceKind>() { MdmServiceKind.Gas, MdmServiceKind.Water, MdmServiceKind.Electric })
},
};

        public static Dictionary<MdmDeviceEvent, DeviceEventSettingsV1> GetDeviceEventsSettings(TrnEnumArrayFilter<MdmServiceKind> services, TrnStringArrayFilter categories)
        {
            IEnumerable<KeyValuePair<MdmDeviceEvent, DeviceEventSettingsV1>> search = DeviceEventSettings.Select(t => t);
            if (services.IsApplicable()) {
                search = search.Where(tt => tt.Value.Service.Any(s => services.Value.Contains(s)));
            }
            if (categories.IsApplicable())
            {
                search = search.Where(tt => categories.Value.Any(gg => gg == tt.Value.Category.ToString()));
            }
            return search.ToDictionary(t => t.Key, t => t.Value);
        }
        public static DeviceEventSettingsV1 GetDeviceEventSettings(this MdmDeviceEvent deviceEvent)
        {
            var internalCode = DeviceEventSettings.ContainsKey(deviceEvent) ? DeviceEventSettings[deviceEvent] : null;
            return internalCode;
        }

        public static List<MdmAlarmSource> GetAlarmSource(this MdmAlarmCategory alarmCategory)
        {
            var result = new List<MdmAlarmSource>();

            if (AlarmCategorySettings.ContainsKey(alarmCategory))
            {
                var item = AlarmCategorySettings[alarmCategory];
                result.AddRange(item.Sources);
            }

            return result;
        }

        public static List<MdmAlarmCategory> GetAlarmCategory(this int alarmValue)
        {
            var result = new List<MdmAlarmCategory>();

            if (AlarmValueSettings.ContainsKey(alarmValue))
            {
                var item = AlarmValueSettings[alarmValue];
                result.AddRange(item.Categories);
            }

            return result;
        }

        public static Dictionary<int, AlarmValueSettingsV1> GetAlarmValueSettings()
        {
            return AlarmValueSettings;
        }

        public static string GetAlarmDescription(this int value, ITrnContext context)
        {
            string description = null;

            if (Enumerable.Range(0, 10000).Contains((int)value))
            {
                if (((MdmDeviceEvent)value).HasDefinedValue())
                    description = ((MdmDeviceEvent)value).Wrap(context).Description;
            }
            else if (Enumerable.Range(10001, 10015).Contains((int)value))
            {
                description = GetAlarmValueResource(value, context.Resources, context.User.GetCultureInfo());
            }

            return description.IfNullOrEmpty(() => value.ToString());
        }

        public static string GetAlarmValueResource(this int value, ITrnResourcesService manager, CultureInfo culture)
        {
            string commandCodeResource = manager.GetConstantResource(ResourcePrefix, value.ToString(), culture);
            return commandCodeResource;
        }

        public static string GetAlarmDetail(this int value, ITrnResourcesService manager, CultureInfo culture)
        {
            var constantValue = $"{value}{TrnSeparators.ClassPropertyPathSeparator}{DetailSuffix}";
            var detail = manager.GetConstantResource(ResourcePrefix, constantValue, culture);
            return detail;
        }
    }
}