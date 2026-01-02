using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class ClockAlarmElectricSettingsV1
    {
        ///// <summary>
        ///// Misalignment
        ///// </summary>
        [TrnMap(MdmProperty.Misalignment)]
        public ClockMisalignmentAlarmSettingsV1 Misalignment { get; set; }
    }
}

	
	
	
	
