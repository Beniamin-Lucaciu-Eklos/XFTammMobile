using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public class InternalCommunicationStabilityAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {        
        // Last days when no actual successful communication was found
        public int DaysWithoutSuccessCommunications { get; set; }
    }
}
