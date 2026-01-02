using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public class InternalInvalidTotalizerAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        public int InvalidReadingsCount { get; set; }
    }
}
