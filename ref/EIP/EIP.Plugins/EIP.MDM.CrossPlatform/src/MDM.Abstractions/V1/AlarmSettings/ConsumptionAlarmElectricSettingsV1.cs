using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public class ConsumptionAlarmElectricSettingsV1
    {
        [TrnMap(MdmProperty.InvalidTrace)]
        public InvalidConsumptionAlarmElectricSettingsV1 InvalidTrace { get; set; }

        [TrnMap(MdmProperty.InvalidTotalizer)]
        public InvalidConsumptionAlarmElectricSettingsV1 InvalidTotalizer { get; set; }

        [TrnMap(MdmProperty.DaysWithoutConsumption)]
        public DaysWithoutConsumptionAlarmElectricSettingsV1 DaysWithoutConsumption { get; set; }

        [TrnMap(MdmProperty.AnomalousTrace)]
        public AnomalousConsumptionAlarmElectricSettingsV1 AnomalousTrace { get; set; }
    }
}

