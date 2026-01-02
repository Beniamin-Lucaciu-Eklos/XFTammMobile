using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    /// <summary>
    /// Device Event Alarm Settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceEventAlarmSettingsBaseInfoV1 : ITrnDto
    {
        [TrnMap(MdmProperty.DaysOfToleranceAfterInstallation)]
        public uint? DaysOfToleranceAfterInstallation { get; set; }

        [TrnMap(MdmProperty.Settings)]
        public List<DeviceEventAlarmSettingsV1> Settings { get; set; }

        [TrnMap(MdmProperty.AutoResolutionInCaseOfDeviceRemoval)]
        public bool AutoResolutionInCaseOfDeviceRemoval { get; set; }
    }    
}
