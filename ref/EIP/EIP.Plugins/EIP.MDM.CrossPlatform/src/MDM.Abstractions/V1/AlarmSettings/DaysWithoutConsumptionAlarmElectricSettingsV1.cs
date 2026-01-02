using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public class DaysWithoutConsumptionAlarmElectricSettingsV1
    {
        [TrnMap(MdmProperty.MonoPhaseDevice)]
        public DaysWithoutConsumptionAlarmSettingsV1 MonoPhaseDevice { get; set; }

        [TrnMap(MdmProperty.ThreePhaseDevice)]
        public DaysWithoutConsumptionAlarmSettingsV1 ThreePhaseDevice { get; set; }

        [TrnMap(MdmProperty.SemiDirectDevice)]
        public DaysWithoutConsumptionAlarmSettingsV1 SemiDirectDevice { get; set; }

        [TrnMap(MdmProperty.GmeDevice)]
        public DaysWithoutConsumptionAlarmSettingsV1 GmeDevice { get; set; }
    }
}
