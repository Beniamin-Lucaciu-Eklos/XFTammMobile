using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class DeviceAlarmBaseInfoV1
    {
        public string DeviceId { get; set; }

        public MdmAlarmSeverity AlarmSeverity { get; set; }

        public MdmAlarmType AlarmType { get; set; }

        public MdmAlarmSource AlarmSource { get; set; }

        public MdmAlarmCategory AlarmCategory { get; set; }

        public int AlarmValue { get; set; }

        public string CurrentConfig { get; set; }

        public DateTime? StartDate { get; set; }

        public int AlarmCounter { get; set; }

        public DateTime? CounterDate { get; set; }
    }
}
