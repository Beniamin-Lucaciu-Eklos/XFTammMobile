using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public class InternalClockMisalignmentAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        public int LastClockMisalignmentSec {get; set; }
    }
}
