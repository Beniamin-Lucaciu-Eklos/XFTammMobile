using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    public class InternalInvalidTraceAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        public int InvalidTraceCount { get; set; }
    }
}
