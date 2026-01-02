using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public class InternalConsecutiveKOAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        public uint ConsecutiveKOs { get; set; }
    }
}
