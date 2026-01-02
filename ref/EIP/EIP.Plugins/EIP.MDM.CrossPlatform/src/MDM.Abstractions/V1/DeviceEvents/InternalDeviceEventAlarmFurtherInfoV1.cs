using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public class InternalDeviceEventAlarmFurtherInfoV1 : InternalBaseAlarmFurtherInfoV1
    {
        /// <summary>
        /// Manufacturer event code
        /// </summary>
        public string ManufacturerEventCode { get; set; }

        /// <summary>
        ///  Manufacturer event description
        /// </summary>
        public string ManufacturerEventDescription { get; set; }
    }
}
