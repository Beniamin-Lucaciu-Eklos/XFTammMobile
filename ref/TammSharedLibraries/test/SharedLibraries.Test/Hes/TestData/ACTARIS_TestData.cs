using System.Collections.Generic;
using Terranova.Tamm.Abstractions;

namespace Terranova.Tamm.SharedLibraries.Test.Hes.TestData;

public static class ACTARIS_TestData
{
    public static IEnumerable<object[]> BuildEventInfoTestData()
    {
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x0, RawCode = "0", RawDescription = "PERIODICAL_EOI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1, RawCode = "1", RawDescription = "ASYNCHRONOUS_EOI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2, RawCode = "2", RawDescription = "PERIODICAL_EOB", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3, RawCode = "3", RawDescription = "PROGRAMMED_EOB", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x4, RawCode = "4", RawDescription = "ASYNCHRONOUS_EOB", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x5, RawCode = "5", RawDescription = "INDEX_DPM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x6, RawCode = "6", RawDescription = "RESTORE_INTERNAL_INDEX", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x7, RawCode = "7", RawDescription = "INDEX_CI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x8, RawCode = "8", RawDescription = "DAY_PROFILE_CL", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x9, RawCode = "9", RawDescription = "RESTORE_INTERNAL_DAY_PROFILE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xA, RawCode = "A", RawDescription = "DAY_PROFILE_CI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xB, RawCode = "B", RawDescription = "SEASON_SM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xC, RawCode = "C", RawDescription = "RESTORE_INTERNAL_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xD, RawCode = "D", RawDescription = "SEASON_CI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xE, RawCode = "E", RawDescription = "DST_WITH_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0xF, RawCode = "F", RawDescription = "EXTERNAL_SYNCHRO_AND_DST_WITH_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DSTSummerTime } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x10, RawCode = "10", RawDescription = "ENTER_DOWNLOAD_MODE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x11, RawCode = "11", RawDescription = "NOT_USED", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x12, RawCode = "12", RawDescription = "ASSOCIATION_LN_PROGRAMMING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x13, RawCode = "13", RawDescription = "DATA_PUSH_ACTIVATION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x14, RawCode = "14", RawDescription = "SAVE_MANUFACTURER_PARAMETERS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x15, RawCode = "15", RawDescription = "RESET_TER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x16, RawCode = "16", RawDescription = "CLEAR_ONE_NON_FATAL_ALARM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x17, RawCode = "17", RawDescription = "NON_FATAL_ALARM_APPEARANCE", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x18, RawCode = "18", RawDescription = "NON_FATAL_ALARM_DISAPPEARANCE", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x19, RawCode = "19", RawDescription = "FATAL_ALARM_APPEARANCE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1A, RawCode = "1A", RawDescription = "PARAMETERS_SAVING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1B, RawCode = "1B", RawDescription = "CLEAR_NON_FATAL_ALARMS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1C, RawCode = "1C", RawDescription = "CLEAR_FATAL_ALARMS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1D, RawCode = "1D", RawDescription = "INTERNAL_CLOCK_SYNCHRO", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1E, RawCode = "1E", RawDescription = "EXTERNAL_CLOCK_SYNCHRO", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x1F, RawCode = "1F", RawDescription = "EV_EVENT_CLOCK_SETTING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x20, RawCode = "20", RawDescription = "EXTERNAL_SYNCHRO_AND_DST_WITHOUT_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x21, RawCode = "21", RawDescription = "DST_WITHOUT_SEASON", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.ClockSynchroOK } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x22, RawCode = "22", RawDescription = "AC_FAIL_APPEARANCE", Timing = MdmDeviceEventTiming.Start, Value = MdmDeviceEvent.ExternalPowerSupplyMissing } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x23, RawCode = "23", RawDescription = "AC_FAIL_DISAPPEARANCE", Timing = MdmDeviceEventTiming.End, Value = MdmDeviceEvent.ExternalPowerSupplyMissing } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x24, RawCode = "24", RawDescription = "PWR_FAIL_APPEARANCE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x25, RawCode = "25", RawDescription = "POWER_UP", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.MissingVoltage } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x26, RawCode = "26", RawDescription = "PROGRAMMING_CM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x27, RawCode = "27", RawDescription = "PROGRAMMING_DI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x28, RawCode = "28", RawDescription = "CANCEL_PROGRAMMING_DI", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x29, RawCode = "29", RawDescription = "RESET_MEASUREMENT_DATA", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2A, RawCode = "2A", RawDescription = "START_MEASUREMENT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2B, RawCode = "2B", RawDescription = "STOP_MEASUREMENT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2C, RawCode = "2C", RawDescription = "START_TRIGGERED_TESTS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2D, RawCode = "2D", RawDescription = "STOP_TRIGGERED_TESTS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2E, RawCode = "2E", RawDescription = "END_OF_CURRENT_DATA_SAVING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x2F, RawCode = "2F", RawDescription = "LOAD_PROFILE_RESET", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DBReset } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x30, RawCode = "30", RawDescription = "PASSWORD_RESTORATION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.DefaultPasswordRestored } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x31, RawCode = "31", RawDescription = "INDEX_CLOCK_LOSS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.FailedClockSynchro } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x32, RawCode = "32", RawDescription = "SUCCESSFUL_COMMUNICATION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x33, RawCode = "33", RawDescription = "COMMUNICATION_WITH_CONTRACT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x34, RawCode = "34", RawDescription = "PROGRAMMING_CM2", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x35, RawCode = "35", RawDescription = "THD_DEFECT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x36, RawCode = "36", RawDescription = "START_WAVE_FORM", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x37, RawCode = "37", RawDescription = "MANUFACTURER_ALARM_APPEARANCE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x38, RawCode = "38", RawDescription = "CLEAR_MANUFACTURER_ALARMS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.GenericError } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x39, RawCode = "39", RawDescription = "TRACE_UFER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3A, RawCode = "3A", RawDescription = "INDEX_PARAMETER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3B, RawCode = "3B", RawDescription = "TEST_WATCHDOG", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3C, RawCode = "3C", RawDescription = "HW_RESET_NOT_PERFORMED_CAUSE_INHIBITION", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3D, RawCode = "3D", RawDescription = "SERIAL_FLASH_ACTIONS", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3E, RawCode = "3E", RawDescription = "RESET_DIPS_NUMBER", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x3F, RawCode = "3F", RawDescription = "RTC_FREQUENCY_TEST_OUTPUT", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x40, RawCode = "40", RawDescription = "END_OF_CURRENT_DATA_RESTORING", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
        yield return new object[] { new DeviceEventInfoV1ForTest { Code = 0x41, RawCode = "41", RawDescription = "TEST_MODE", Timing = MdmDeviceEventTiming.SnapshotDate, Value = MdmDeviceEvent.Generic } };
    }
}