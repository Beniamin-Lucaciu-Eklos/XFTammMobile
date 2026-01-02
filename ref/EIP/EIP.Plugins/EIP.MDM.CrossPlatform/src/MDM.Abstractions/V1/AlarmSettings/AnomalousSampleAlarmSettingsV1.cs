using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public class AnomalousSampleAlarmSettingsV1 : AlarmSettingsBaseInfoV1
    {
        [TrnMap(MdmProperty.CounterThreshold)]
        public uint? CounterThreshold { get; set; }

        [TrnMap(MdmProperty.ValidSamplesCounterThresholdForAutoResolution)]
        public uint? ValidSamplesCounterThresholdForAutoResolution { get; set; }
    }
}