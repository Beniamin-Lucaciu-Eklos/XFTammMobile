using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.Tamm.Abstractions.V1.DeviceEvents
{
    /// <summary>
    /// Content about Device event received from Hes (raw data)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DeviceEventRawDataV1 : ITrnDto, IDeviceRawInfo
    {
        /// <summary>
        /// External Id
        /// </summary>
        [TrnMap(TammSharedProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Device Serial Number
        /// </summary>
        [TrnMap(TammSharedProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Remote Reading Id
        /// </summary>
        [TrnMap(TammSharedProperty.RemoteReadingId)]
        public string RemoteReadingId { get; set; }

        /// <summary>
        /// (Event) Info
        /// </summary>
        [TrnMap(TammSharedProperty.Info)]
        public DeviceEventInfoV1 Info { get; set; }

        /// <summary>
        /// (Event) Further info
        /// </summary>
        [TrnMap(TammSharedProperty.FurtherInfo)]
        public string FurtherInfo { get; set; }

        /// <summary>
        /// (Event) Timestamp
        /// </summary>
        [TrnMap(TammSharedProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Date of Source - Device communication with which the data was read
        /// </summary>       
        [TrnMap(TammSharedProperty.DeviceCommunicationDate)]
        public DateTime? DeviceCommunicationDate { get; set; }
    }
}
