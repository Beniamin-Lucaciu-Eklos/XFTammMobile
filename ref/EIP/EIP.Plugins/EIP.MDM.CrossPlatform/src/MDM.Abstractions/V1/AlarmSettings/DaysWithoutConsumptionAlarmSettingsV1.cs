using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public class DaysWithoutConsumptionAlarmSettingsV1 : AlarmSettingsBaseInfoV1
    {
        [TrnMap(MdmProperty.DaysThreshold)]
        public uint? DaysThreshold { get; set; }
    }
}