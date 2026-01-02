using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class InternalDataForAlarmBaseInfoV1
    {
        public MdmAlarmCategory Category { get; set; }
        public MdmAlarmSeverity Severity { get; set; }
        public MdmAlarmSource AlarmSource { get; set; }
        public MdmAlarmType AlarmType { get; set; }
        public string CurrentConfig { get; set; }
    }
}
