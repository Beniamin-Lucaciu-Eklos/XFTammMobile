using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [ExcludeFromCodeCoverage]
    public class InternalDeviceEventForAlarmProcessingV1 : InternalDataForAlarmProcessingV1
    {
        /// <summary>
        /// Id from the M_IEVEA
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Manufacturer event code
        /// </summary>
        public string ManufacturerEventCode { get; set; }

        /// <summary>
        /// Event Queue: see <see cref="MdmDeviceEventQueue"/>
        /// </summary>
        public MdmDeviceEventQueue EventQueue { get; set; }

        /// <summary>
        ///  Manufacturer event description
        /// </summary>
        public string ManufacturerEventDescription { get; set; }

        /// <summary>
        ///  Timing: see <see cref="MdmDeviceEventTiming"/>
        /// </summary>
        public MdmDeviceEventTiming EventTiming { get; set; }

        /// <summary>
        /// Event progressive value
        /// </summary>
        public long? EventProgressiveValue { get; set; }

        /// <summary>
        /// Receiving date(yyyyMMddHHmmss)
        /// </summary>
        public DateTime ReceivingDate { get; set; }

        /// <summary>
        ///  Source: see <see cref="MdmExternalDataSource"/>
        /// </summary>      
        public MdmExternalDataSource ExternalDataSource { get; set; }

        /// <summary>
        /// Hes-Device Communication Date(Key M_ICOMD)
        /// </summary>
        public DateTime? CommunicationDate { get; set; }
    }
}
