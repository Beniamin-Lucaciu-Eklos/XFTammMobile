using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Class), ExcludeFromCodeCoverage]
    public class DeviceEventV1: ITrnDto
    {
        /// <summary>
        /// Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Device
        /// </summary>
        [TrnMap(MdmProperty.Device)]
        public DeviceMainInfoV1 Device { get; set; }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        /// <summary>
        /// Company to which the device event is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// TAMM event code, see <see cref="MdmDeviceEvent"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public uint Value { get; set; }

        /// <summary>
        /// TAMM event description, see <see cref="MdmDeviceEvent"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Raw event code (received from device manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.RawCode)]
        public string RawCode { get; set; }

        /// <summary>
        /// Raw event description (received from device manufacturer)
        /// </summary>
        [TrnMap(MdmProperty.RawDescription)]
        public string RawDescription { get; set; }

        /// <summary>
        /// (Event) timing, see <see cref="MdmDeviceEventTiming"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Timing)]
        public TrnEnum<MdmDeviceEventTiming> Timing { get; set; }

        /// <summary>
        /// (Event) queue, see <see cref="MdmDeviceEventQueue"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Queue)]
        public TrnEnum<MdmDeviceEventQueue> Queue { get; set; }

        /// <summary>
        /// (Event) progressive value
        /// </summary>
        [TrnMap(MdmProperty.ProgressiveValue)]
        public long? ProgressiveValue { get; set; }

        /// <summary>
        /// (Event) Further info
        /// </summary>
        [TrnMap(MdmProperty.FurtherInfo)]
        public string FurtherInfo { get; set; }

        /// <summary>
        /// (Event) Timestamp
        /// </summary>
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Device communication date
        /// </summary>
        [TrnMap(MdmProperty.DeviceCommunicationDate)]
        public DateTime? DeviceCommunicationDate { get; set; }

        /// <summary>
        /// Receiving date
        /// </summary>
        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime ReceivingDate { get; set; }

        /// <summary>
        /// Source, see <see cref="MdmExternalDataSource"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }
    }
}
