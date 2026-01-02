using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    /// <summary>
    /// Measurement Alarm Electric Settings
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MeasurementAlarmElectricSettingsV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Consumption)]
        public ConsumptionAlarmElectricSettingsV1 Consumption { get; set; }

        [TrnMap(MdmProperty.DaysOfToleranceAfterInstallation)]
        public uint? DaysOfToleranceAfterInstallation { get; set; }

        [TrnMap(MdmProperty.AutoResolutionInCaseOfDeviceRemoval)]
        public bool AutoResolutionInCaseOfDeviceRemoval { get; set; }
    }
}