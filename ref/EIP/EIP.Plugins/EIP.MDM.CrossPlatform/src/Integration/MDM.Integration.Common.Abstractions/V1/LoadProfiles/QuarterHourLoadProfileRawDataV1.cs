using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [ExcludeFromCodeCoverage]
    public class QuarterHourLoadProfileRawDataV1 : IDeviceRawInfo
    {
        /// <summary>
        /// External Id
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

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
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Physical Quantity
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantity)]
        public MdmQuarterHourLoadProfileMeasureType? PhysicalQuantity { get; set; }

        /// <summary>
        /// Values
        /// </summary>
        [TrnMap(MdmProperty.Values)]
        public double?[] Values { get; set; }

        /// <summary>
        /// Checks
        /// </summary>
        [TrnMap(MdmProperty.Checks)]
        public MdmLoadProfileValidityRawData?[] Checks { get; set; }

        public QuarterHourLoadProfileRawDataV1(QuarterHourLoadProfileRawDataV1 item)
        {
            ExternalId = item.ExternalId;
            DeviceSerialNumber = item.DeviceSerialNumber;
            RemoteReadingId = item.RemoteReadingId;
            Timestamp = item.Timestamp;
            PhysicalQuantity = item.PhysicalQuantity;
            Values = item.Values;
            Checks = item.Checks;
        }

        public QuarterHourLoadProfileRawDataV1() { }
    }
}
