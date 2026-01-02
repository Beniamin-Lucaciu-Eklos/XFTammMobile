using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public class InternalDaysWithoutConsumptionAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        public int ZeroConsumptionReadingsDaysCount { get; set; }
    }
}
