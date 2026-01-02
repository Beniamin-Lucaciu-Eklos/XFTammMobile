using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public static class MdmAlarmValue
    {
        public const int BatteryRemainingTime = 10001;

        public const int Signal = 10002;

        public const int DeviceNeverCommunicating = 10003;

        public const int DeviceCommunicationStability = 10004;
         
        public const int FailedDeviceCommunications = 10005;

        public const int MissingDeviceCommunications = 10006;

        public const int OverflowFromTrace = 10007;

        public const int MetersitDeviceReverseFlow = 10008;

        public const int AnomalousSamples = 10009;

        public const int InvalidSamples = 10010;

        public const int AnomalousTotalizers = 10011;

        public const int InvalidTotalizers = 10012;

        public const int HoursWithoutConsumption = 10013;

        public const int DaysWithoutConsumption = 10014;

        public const int LowHourlyConsumption = 10015;

        public const int NightTimeHourlyConsumption = 10016;

        public const int NegativeConsumption = 10017;

        public const int ClockMisalignment = 10018;
    }
}