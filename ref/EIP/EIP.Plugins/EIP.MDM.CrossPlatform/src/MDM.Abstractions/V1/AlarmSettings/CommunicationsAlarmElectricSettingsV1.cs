using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    [ExcludeFromCodeCoverage]
    public class CommunicationsAlarmElectricSettingsV1
    {
        ///// <summary>
        ///// DaysOfToleranceAfterInstallation
        ///// </summary>
        [TrnMap(MdmProperty.DaysOfToleranceAfterInstallation)]
        public uint? DaysOfToleranceAfterInstallation { get; set; }

        ///// <summary>
        ///// DeviceNeverCommunicating
        ///// </summary>
        [TrnMap(MdmProperty.DeviceNeverCommunicating)]
        public DeviceNeverCommunicatingAlarmSettingsV1 DeviceNeverCommunicating { get; set; }

        ///// <summary>
        ///// DeviceCommunicationsStability
        ///// </summary>
        [TrnMap(MdmProperty.DeviceCommunicationsStability)]
        public DeviceCommunicationsStabilityAlarmSettingsV1 DeviceCommunicationsStability { get; set; }

        ///// <summary>
        ///// FailedDeviceCommunications
        ///// </summary>
        [TrnMap(MdmProperty.FailedDeviceCommunications)]
        public FailedDeviceCommunicationsAlarmSettingsV1 FailedDeviceCommunications { get; set; }

        ///// <summary>
        ///// MissingDeviceCommunications
        ///// </summary>
        [TrnMap(MdmProperty.MissingDeviceCommunications)]
        public MissingDeviceCommunicationsAlarmSettingsV1 MissingDeviceCommunications { get; set; }

    }
}

	
	
	
	
