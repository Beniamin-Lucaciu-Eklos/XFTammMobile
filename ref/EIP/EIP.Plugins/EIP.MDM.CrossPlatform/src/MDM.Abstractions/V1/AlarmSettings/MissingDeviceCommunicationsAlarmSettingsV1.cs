using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class MissingDeviceCommunicationsAlarmSettingsV1 : AlarmSettingsBaseInfoV1
    {
        ///// <summary>
        ///// Counter Threshold
        ///// </summary>
        [TrnMap(MdmProperty.CounterThreshold)]
        public uint? CounterThreshold { get; set; }
    }
}

	
	
	
	
