using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class ClockMisalignmentAlarmSettingsV1 : AlarmSettingsBaseInfoV1
    {
        ///// <summary>
        ///// SecThreshold
        ///// </summary>
        [TrnMap(MdmProperty.SecThreshold)]
        public uint? SecThreshold { get; set; }
    }
}

	
	
	
	
