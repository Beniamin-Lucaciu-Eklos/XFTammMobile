using System;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents
{
    public class ACTARIS_DeviceEventsInfoMapper : DeviceEventsInfoMapper
    {
        private static readonly Lazy<ACTARIS_DeviceEventsInfoMapper> _instance = new Lazy<ACTARIS_DeviceEventsInfoMapper>(() => new ACTARIS_DeviceEventsInfoMapper());
        public static ACTARIS_DeviceEventsInfoMapper Instance => _instance.Value;

        public ACTARIS_DeviceEventsInfoMapper()
            : base(useOneQueueOnly: true)
        {
            //Key = Codice interno HEX
            //RawCode = Codice interno
            //RawDescription = Descrizione dell'evento fornita dal SAC
            //Timing = Inzio/Fine
            //Value = EGID (MdmDeviceEvent.Generic se vuoto)
            Add(0x0, new DeviceEventInfoV1 { RawCode = "0", RawDescription = "PERIODICAL_EOI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1, new DeviceEventInfoV1 { RawCode = "1", RawDescription = "ASYNCHRONOUS_EOI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2, new DeviceEventInfoV1 { RawCode = "2", RawDescription = "PERIODICAL_EOB", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3, new DeviceEventInfoV1 { RawCode = "3", RawDescription = "PROGRAMMED_EOB", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x4, new DeviceEventInfoV1 { RawCode = "4", RawDescription = "ASYNCHRONOUS_EOB", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x5, new DeviceEventInfoV1 { RawCode = "5", RawDescription = "INDEX_DPM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x6, new DeviceEventInfoV1 { RawCode = "6", RawDescription = "RESTORE_INTERNAL_INDEX", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x7, new DeviceEventInfoV1 { RawCode = "7", RawDescription = "INDEX_CI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x8, new DeviceEventInfoV1 { RawCode = "8", RawDescription = "DAY_PROFILE_CL", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x9, new DeviceEventInfoV1 { RawCode = "9", RawDescription = "RESTORE_INTERNAL_DAY_PROFILE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0xA, new DeviceEventInfoV1 { RawCode = "A", RawDescription = "DAY_PROFILE_CI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0xB, new DeviceEventInfoV1 { RawCode = "B", RawDescription = "SEASON_SM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0xC, new DeviceEventInfoV1 { RawCode = "C", RawDescription = "RESTORE_INTERNAL_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0xD, new DeviceEventInfoV1 { RawCode = "D", RawDescription = "SEASON_CI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0xE, new DeviceEventInfoV1 { RawCode = "E", RawDescription = "DST_WITH_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0xF, new DeviceEventInfoV1 { RawCode = "F", RawDescription = "EXTERNAL_SYNCHRO_AND_DST_WITH_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x10, new DeviceEventInfoV1 { RawCode = "10", RawDescription = "ENTER_DOWNLOAD_MODE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x11, new DeviceEventInfoV1 { RawCode = "11", RawDescription = "NOT_USED", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x12, new DeviceEventInfoV1 { RawCode = "12", RawDescription = "ASSOCIATION_LN_PROGRAMMING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x13, new DeviceEventInfoV1 { RawCode = "13", RawDescription = "DATA_PUSH_ACTIVATION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x14, new DeviceEventInfoV1 { RawCode = "14", RawDescription = "SAVE_MANUFACTURER_PARAMETERS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x15, new DeviceEventInfoV1 { RawCode = "15", RawDescription = "RESET_TER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x16, new DeviceEventInfoV1 { RawCode = "16", RawDescription = "CLEAR_ONE_NON_FATAL_ALARM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x17, new DeviceEventInfoV1 { RawCode = "17", RawDescription = "NON_FATAL_ALARM_APPEARANCE", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x18, new DeviceEventInfoV1 { RawCode = "18", RawDescription = "NON_FATAL_ALARM_DISAPPEARANCE", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x19, new DeviceEventInfoV1 { RawCode = "19", RawDescription = "FATAL_ALARM_APPEARANCE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1A, new DeviceEventInfoV1 { RawCode = "1A", RawDescription = "PARAMETERS_SAVING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1B, new DeviceEventInfoV1 { RawCode = "1B", RawDescription = "CLEAR_NON_FATAL_ALARMS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1C, new DeviceEventInfoV1 { RawCode = "1C", RawDescription = "CLEAR_FATAL_ALARMS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1D, new DeviceEventInfoV1 { RawCode = "1D", RawDescription = "INTERNAL_CLOCK_SYNCHRO", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1E, new DeviceEventInfoV1 { RawCode = "1E", RawDescription = "EXTERNAL_CLOCK_SYNCHRO", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x1F, new DeviceEventInfoV1 { RawCode = "1F", RawDescription = "EV_EVENT_CLOCK_SETTING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x20, new DeviceEventInfoV1 { RawCode = "20", RawDescription = "EXTERNAL_SYNCHRO_AND_DST_WITHOUT_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x21, new DeviceEventInfoV1 { RawCode = "21", RawDescription = "DST_WITHOUT_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x22, new DeviceEventInfoV1 { RawCode = "22", RawDescription = "AC_FAIL_APPEARANCE", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ExternalPowerSupplyMissing, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x23, new DeviceEventInfoV1 { RawCode = "23", RawDescription = "AC_FAIL_DISAPPEARANCE", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ExternalPowerSupplyMissing, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x24, new DeviceEventInfoV1 { RawCode = "24", RawDescription = "PWR_FAIL_APPEARANCE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x25, new DeviceEventInfoV1 { RawCode = "25", RawDescription = "POWER_UP", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x26, new DeviceEventInfoV1 { RawCode = "26", RawDescription = "PROGRAMMING_CM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x27, new DeviceEventInfoV1 { RawCode = "27", RawDescription = "PROGRAMMING_DI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x28, new DeviceEventInfoV1 { RawCode = "28", RawDescription = "CANCEL_PROGRAMMING_DI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x29, new DeviceEventInfoV1 { RawCode = "29", RawDescription = "RESET_MEASUREMENT_DATA", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2A, new DeviceEventInfoV1 { RawCode = "2A", RawDescription = "START_MEASUREMENT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2B, new DeviceEventInfoV1 { RawCode = "2B", RawDescription = "STOP_MEASUREMENT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2C, new DeviceEventInfoV1 { RawCode = "2C", RawDescription = "START_TRIGGERED_TESTS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2D, new DeviceEventInfoV1 { RawCode = "2D", RawDescription = "STOP_TRIGGERED_TESTS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2E, new DeviceEventInfoV1 { RawCode = "2E", RawDescription = "END_OF_CURRENT_DATA_SAVING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x2F, new DeviceEventInfoV1 { RawCode = "2F", RawDescription = "LOAD_PROFILE_RESET", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x30, new DeviceEventInfoV1 { RawCode = "30", RawDescription = "PASSWORD_RESTORATION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DefaultPasswordRestored, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x31, new DeviceEventInfoV1 { RawCode = "31", RawDescription = "INDEX_CLOCK_LOSS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedClockSynchro, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x32, new DeviceEventInfoV1 { RawCode = "32", RawDescription = "SUCCESSFUL_COMMUNICATION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x33, new DeviceEventInfoV1 { RawCode = "33", RawDescription = "COMMUNICATION_WITH_CONTRACT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x34, new DeviceEventInfoV1 { RawCode = "34", RawDescription = "PROGRAMMING_CM2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x35, new DeviceEventInfoV1 { RawCode = "35", RawDescription = "THD_DEFECT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x36, new DeviceEventInfoV1 { RawCode = "36", RawDescription = "START_WAVE_FORM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x37, new DeviceEventInfoV1 { RawCode = "37", RawDescription = "MANUFACTURER_ALARM_APPEARANCE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x38, new DeviceEventInfoV1 { RawCode = "38", RawDescription = "CLEAR_MANUFACTURER_ALARMS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x39, new DeviceEventInfoV1 { RawCode = "39", RawDescription = "TRACE_UFER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3A, new DeviceEventInfoV1 { RawCode = "3A", RawDescription = "INDEX_PARAMETER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3B, new DeviceEventInfoV1 { RawCode = "3B", RawDescription = "TEST_WATCHDOG", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3C, new DeviceEventInfoV1 { RawCode = "3C", RawDescription = "HW_RESET_NOT_PERFORMED_CAUSE_INHIBITION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3D, new DeviceEventInfoV1 { RawCode = "3D", RawDescription = "SERIAL_FLASH_ACTIONS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3E, new DeviceEventInfoV1 { RawCode = "3E", RawDescription = "RESET_DIPS_NUMBER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x3F, new DeviceEventInfoV1 { RawCode = "3F", RawDescription = "RTC_FREQUENCY_TEST_OUTPUT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x40, new DeviceEventInfoV1 { RawCode = "40", RawDescription = "END_OF_CURRENT_DATA_RESTORING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
            Add(0x41, new DeviceEventInfoV1 { RawCode = "41", RawDescription = "TEST_MODE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic, ResourceKeyPrefix = EventsResourcePrefixes.ACTARIS });
        }
    }
}
