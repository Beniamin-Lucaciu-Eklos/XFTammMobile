using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    [ExcludeFromCodeCoverage]
    public class DeviceRawDataV1 : ITrnDto
    {
        /// <summary>
        /// External Id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Device Serial Number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Remote Reading Id
        /// </summary>
        [TrnMap(MdmProperty.RemoteReadingId)]
        public string RemoteReadingId { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Kind of data
        /// </summary>       
        [TrnMap(MdmProperty.Kind)]
        public MdmDeviceRawDataKind? Kind { get; set; }

        /// <summary>
        /// Extra info for custom data
        /// </summary>       
        [TrnMap(MdmProperty.CustomInfo)]
        public CustomDeviceRawDataInfoV1 CustomInfo { get; set; }

        /// <summary>
        /// Raw Value
        /// </summary>
        [TrnMap(MdmProperty.RawValue)]
        public string RawValue { get; set; }

        /// <summary>
        /// (Source) Acquisition date
        /// </summary>       
        [TrnMap(MdmProperty.AcquisitionDate)]
        public DateTime? AcquisitionDate { get; set; }


        /// <summary>
        /// Date of Source - Device communication with which the data was read
        /// </summary>       
        [TrnMap(MdmProperty.DeviceCommunicationDate)]
        public DateTime? DeviceCommunicationDate { get; set; }
    }
}
