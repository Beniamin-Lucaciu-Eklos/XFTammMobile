using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class DeviceCommunicationsStabilityAlarmSettingsV1 : AlarmSettingsBaseInfoV1
    {
        ///// <summary>
        ///// Days Threshold
        ///// </summary>
        [TrnMap(MdmProperty.DaysThreshold)]
        public uint? DaysThreshold { get; set; }
    }
}


