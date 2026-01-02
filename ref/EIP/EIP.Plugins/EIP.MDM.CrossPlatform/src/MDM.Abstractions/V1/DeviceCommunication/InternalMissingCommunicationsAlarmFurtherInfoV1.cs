using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public class InternalMissingCommunicationsAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        public int DaysWithoutCommunications { get; set; }
    }
}
