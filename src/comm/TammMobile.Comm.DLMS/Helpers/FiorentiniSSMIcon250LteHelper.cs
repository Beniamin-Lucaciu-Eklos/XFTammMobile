using System;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Helpers
{
    public static class FiorentiniSSMIcon250LteHelper
    {
        public static CurrentDiagnosticsFlags ConvertToCurrentDiagnosticsFlags(ushort content)
        {
            var currentDiagnosticsFlags = new CurrentDiagnosticsFlags();

            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, (content & (1 << 0)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, (content & (1 << 1)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, (content & (1 << 2)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError, (content & (1 << 3)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, (content & (1 << 4)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.OverOrReverseFlow, (content & (1 << 5)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.MemoryError, (content & (1 << 6)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.UNITSDeviceStatusModified, (content & (1 << 7)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, (content & (1 << 8)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, (content & (1 << 9)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.TamperingDetected, (content & (1 << 10)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AirInGasPipe, (content & (1 << 11)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ValveErrorClosing, (content & (1 << 12)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationOngoing, (content & (1 << 13)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.PressureOutOfRange, (content & (1 << 14)) != 0);
            currentDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.EarthquakeEvent, (content & (1 << 15)) != 0);

            return currentDiagnosticsFlags;
        }

        public static LoadProfileStatistics GetDailyStatisticsForSSMIcon250Lte(this DlmsStruct dailyStatistics)
        {
            LoadProfileStatistics statistics = new LoadProfileStatistics();

            statistics.Pressure_avg = Convert.ToInt32(dailyStatistics.Value[0].Value);
            statistics.Pressure_std = Convert.ToInt32(dailyStatistics.Value[1].Value);
            statistics.Pressure_max = Convert.ToInt32(dailyStatistics.Value[2].Value);
            statistics.Pressure_min = Convert.ToInt32(dailyStatistics.Value[3].Value);
            statistics.Temperature_avg = Convert.ToUInt16(dailyStatistics.Value[4].Value);
            statistics.Temperature_std = Convert.ToUInt16(dailyStatistics.Value[5].Value);
            statistics.Temperature_max = Convert.ToUInt16(dailyStatistics.Value[6].Value);
            statistics.Temperature_min = Convert.ToUInt16(dailyStatistics.Value[7].Value);
            statistics.Flowrate_avg = Convert.ToUInt32(dailyStatistics.Value[8].Value);
            statistics.Flowrate_std = Convert.ToUInt32(dailyStatistics.Value[9].Value);
            statistics.Flowrate_max = Convert.ToUInt32(dailyStatistics.Value[10].Value);
            statistics.Flowrate_min = Convert.ToUInt32(dailyStatistics.Value[11].Value);
            statistics.Gain_up_avg = Convert.ToByte(dailyStatistics.Value[12].Value);
            statistics.Gain_up_std = Convert.ToByte(dailyStatistics.Value[13].Value);
            statistics.Gain_up_max = Convert.ToByte(dailyStatistics.Value[14].Value);
            statistics.Gain_up_min = Convert.ToByte(dailyStatistics.Value[15].Value);
            statistics.Gain_down_avg = Convert.ToByte(dailyStatistics.Value[16].Value);
            statistics.Gain_down_std = Convert.ToByte(dailyStatistics.Value[17].Value);
            statistics.Gain_down_max = Convert.ToByte(dailyStatistics.Value[18].Value);
            statistics.Gain_down_min = Convert.ToByte(dailyStatistics.Value[19].Value);
            statistics.Speed_of_sound_avg = Convert.ToUInt16(dailyStatistics.Value[20].Value);
            statistics.Speed_of_sound_std = Convert.ToUInt16(dailyStatistics.Value[21].Value);
            statistics.Speed_of_sound_max = Convert.ToUInt16(dailyStatistics.Value[22].Value);
            statistics.Speed_of_sound_min = Convert.ToUInt16(dailyStatistics.Value[23].Value);
            statistics.Umu_error = Convert.ToUInt16(dailyStatistics.Value[24].Value);

            byte[] octString = (byte[])dailyStatistics.Value[25].Value;
            statistics.Flowrate_max_timestamp = new DlmsDateTime((ushort)((octString[0] << 8) | octString[1]),
                                                                (DlmsDateTimeConstants.Month)octString[2],
                                                                octString[3],
                                                                (DlmsDateTimeConstants.DayOfWeek)octString[4],
                                                                octString[5],
                                                                octString[6],
                                                                octString[7],
                                                                0,
                                                                0,
                                                                0).Value.ToDateTime();

            return statistics;
        }
    }
}
