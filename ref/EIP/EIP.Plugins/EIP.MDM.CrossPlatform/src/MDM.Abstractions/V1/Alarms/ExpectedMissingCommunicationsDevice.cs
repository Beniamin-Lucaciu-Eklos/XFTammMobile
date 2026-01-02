namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class ExpectedMissingCommunicationsDevice : MissingCommunicationsDevice
    {
        public int ExpectedMissingCommunications { get; set; }
        public int CurrentAlarmCounter { get; set; }
        public int CommunicationsAfterCurrentAlarm { get; set; }
        public uint AlarmThresholdDays { get; set; }
    }
}
