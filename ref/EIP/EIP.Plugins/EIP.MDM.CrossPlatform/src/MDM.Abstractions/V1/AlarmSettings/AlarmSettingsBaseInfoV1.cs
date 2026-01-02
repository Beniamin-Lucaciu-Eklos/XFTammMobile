using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class AlarmSettingsBaseInfoV1
    {
        ///// <summary>
        ///// Misalignment
        ///// </summary>
        [TrnMap(MdmProperty.Severity)]
        public MdmAlarmSeverity? Severity { get; set; }

        ///// <summary>
        ///// Misalignment
        ///// </summary>
        [TrnMap(MdmProperty.IsEnabled)]
        public bool IsEnabled { get; set; }
    }
}

	
	
	
	
