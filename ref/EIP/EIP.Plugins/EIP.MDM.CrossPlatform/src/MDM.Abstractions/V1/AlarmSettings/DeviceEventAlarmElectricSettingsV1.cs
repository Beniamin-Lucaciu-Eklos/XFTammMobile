using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    /// <summary>
    /// Device Event Alarm Electric Settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceEventAlarmElectricSettingsV1 :  DeviceEventAlarmSettingsBaseInfoV1, ITrnDto
    {
    }
  
}