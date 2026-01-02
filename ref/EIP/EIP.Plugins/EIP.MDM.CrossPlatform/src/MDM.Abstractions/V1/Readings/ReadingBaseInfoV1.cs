using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ReadingBaseInfoV1 : ITrnDto
    {
        /// <summary>
        /// Supply Point Code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device Serial Number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Source (‘H’ = HES, ‘M’ = Mobile, ‘I’ = Imported)
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Physical Quantity
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantity)]
        public TrnEnum<MdmReadingMeasureType> PhysicalQuantity { get; set; }

        /// <summary>
        /// Unit Of Measurement
        /// </summary>
        [TrnMap(MdmProperty.UnitOfMeasurement)]
        public TrnEnum<MdmUnitOfMeasurement> UnitOfMeasurement { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        [TrnMap(MdmProperty.ReadingType)]
        public TrnEnum<MdmReadingType> ReadingType { get; set; }

        /// <summary>
        /// Origin
        /// </summary>
        [TrnMap(MdmProperty.Origin)]
        public TrnEnum<MdmReadingOrigin> Origin { get; set; }

        /// <summary>
        /// Total Value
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
