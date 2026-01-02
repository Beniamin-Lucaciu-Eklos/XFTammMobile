using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.Tamm.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ReadingRawDataV1 : ITrnDto, IDeviceRawInfo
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
        /// Status(0 = Ok, 1 = Error, 2 = Null, etc.)
        /// </summary>
        [TrnMap(MdmProperty.ValidationStatus)]
        public MdmReadingValidity? ValidationStatus { get; set; }

        /// <summary>
        /// Prevalidation details
        /// </summary>
        [TrnMap(MdmProperty.ValidationDetail)]
        public string ValidationDetail { get; set; }

        /// <summary>
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Physical Quantity
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantity)]
        public MdmReadingMeasureType? PhysicalQuantity { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        [TrnMap(MdmProperty.ReadingType)]
        public MdmReadingType? ReadingType { get; set; }

        /// <summary>
        /// Reading Origin, see <see cref="MdmReadingOrigin"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Origin)]
        public MdmReadingOrigin? Origin { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public double Value { get; set; }

        /// <summary>
        /// Value Data Rate 1
        /// </summary>
        [TrnMap(MdmProperty.ValueRate1)]
        public double? ValueRate1 { get; set; }

        /// <summary>
        /// Value Data Rate 2
        /// </summary>
        [TrnMap(MdmProperty.ValueRate2)]
        public double? ValueRate2 { get; set; }

        /// <summary>
        /// Value Data Rate 3
        /// </summary>
        [TrnMap(MdmProperty.ValueRate3)]
        public double? ValueRate3 { get; set; }

        /// <summary>
        /// Value Data Rate 4
        /// </summary>
        [TrnMap(MdmProperty.ValueRate4)]
        public double? ValueRate4 { get; set; }

        /// <summary>
        /// Value Data Rate 5
        /// </summary>
        [TrnMap(MdmProperty.ValueRate5)]
        public double? ValueRate5 { get; set; }

        /// <summary>
        /// Value Data Rate 6
        /// </summary>
        [TrnMap(MdmProperty.ValueRate6)]
        public double? ValueRate6 { get; set; }
    }
}
