using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public enum AlarmMaskKind
    {
        StartSensorErrorNotification,
        StartOutOfRangeIntermediatePressureNotification,
        StartInverseFlowDetected,
        StartFlowrateOverflowDetected,
        StartFlowrateOverloadDetected,
        StartTamperingEventDetected,
        StartLowBatteryNotification,
        StartCriticalBatteryLevelNotification,
        StartOutOfRangeTemperatureNotification,
        StartTemperatureReadNotification,
        FirmwareIntegrityErrorNotification,
        StartOutOfRangePressureNotification,
        EarthquakeNotification,
        ValveClosedAlarmNotification,
        StartAirDetectionNotification,
        StopSensorErrorNotification,
        StopInverseFlowDetected,
        StopFlowrateOverflowDetected,
        StopFlowrateOverloadDetected,
        StopTamperingEventDetected,
        StopLowBatteryNotification,
        StopCriticalBatteryLevelNotification,
        StopOutOfRangeTemperatureNotification,
        StopTemperatureReadNotification,
        StopOutOfRangePressureNotification,
        StopAirDetectionNotification,
        StopOutOfRangeIntermediatePressureNotification,
        FirmwareResetNotification
    }

    public class AlarmMaskFlags : TrnEnumFlagsDictionary<AlarmMaskKind>
    {
        public uint ToUint()
        {
            uint content = 0;

            bool[] values = Values.ToArray();

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i])
                    content |= (uint)(1 << i);
            }

            return content;
        }
    }
}
