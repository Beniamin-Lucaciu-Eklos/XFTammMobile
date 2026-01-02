using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public class InvalidConsumptionAlarmElectricSettingsV1
    {
        [TrnMap(MdmProperty.ActiveEnergyImport)]
        public InvalidSampleAlarmSettingsV1 ActiveEnergyImport { get; set; }

        [TrnMap(MdmProperty.ActiveEnergyExport)]
        public InvalidSampleAlarmSettingsV1 ActiveEnergyExport { get; set; }
    }
}