using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public class AnomalousConsumptionAlarmElectricSettingsV1
    {
        [TrnMap(MdmProperty.ActiveEnergyImport)]
        public AnomalousSampleAlarmSettingsV1 ActiveEnergyImport { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyExport)]
        public AnomalousSampleAlarmSettingsV1 ActiveEnergyExport { get; set; }
    }
}