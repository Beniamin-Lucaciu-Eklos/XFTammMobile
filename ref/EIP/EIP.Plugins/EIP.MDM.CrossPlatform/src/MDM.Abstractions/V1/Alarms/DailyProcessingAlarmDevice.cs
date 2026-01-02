using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    public class DailyProcessingAlarmDevice
    {
        public DateTime ProcessingDay { get; set; }

        public string DeviceId { get; set; }

        public int AlarmValue { get; set; }

        public MdmServiceKind ServiceKind { get; set; }
    }
}
