using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    /// <summary>
    /// Device Alarm Electric Settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DeviceAlarmElectricSettingsV1: ITrnDto
    {
        ///// <summary>
        ///// Clock
        ///// </summary>
        [TrnMap(MdmProperty.Clock)]
        public ClockAlarmElectricSettingsV1 Clock { get; set; }

        ///// <summary>
        ///// Communications
        ///// </summary>
        [TrnMap(MdmProperty.Communications)]
        public CommunicationsAlarmElectricSettingsV1 Communications { get; set; }

        /// <summary>
        /// Autoresolution of alarm in case of device removal
        /// </summary>
        [TrnMap(MdmProperty.AutoResolutionInCaseOfDeviceRemoval)]
        public bool AutoResolutionInCaseOfDeviceRemoval { get; set; }
    }
}
