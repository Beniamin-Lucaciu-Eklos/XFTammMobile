using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ReadingV1 : ITrnDto
    {
        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Supply Point Code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Supply Point Customer
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCustomer)]
        public string SupplyPointCustomer { get; set; }

        /// <summary>
        /// Device Serial Number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Status(0 = Ok, 1 = Error, 2 = Null, etc.)
        /// </summary>
        [TrnMap(MdmProperty.ValidationStatus)]
        public TrnEnum<MdmReadingValidity> ValidationStatus { get; set; }

        /// <summary>
        /// Prevalidation details
        /// </summary>
        [TrnMap(MdmProperty.ValidationDetail)]
        public string ValidationDetail { get; set; }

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
        /// Receiving Date
        /// </summary>       
        [TrnMap(MdmProperty.ReceivingDate)]
        public DateTime ReceivingDate { get; set; }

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
        /// Size class
        /// </summary>
        [TrnMap(MdmProperty.SizeClass)]
        public TrnEnum<MdmExternalSizeClassKind> SizeClass { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmDeviceStatusKind> Status { get; set; }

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

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Prevalidation result
        /// </summary>       
        [TrnMap(MdmProperty.PrevalidationResult)]
        public TrnEnum<MdmReadingPrevalidationResult> PrevalidationResult { get; set; }
    }

    public static class ReadingV1Extensions
    {
        public static IEnumerable<ReadingBaseInfoV1> ToReadingBaseInfoV1(this IEnumerable<ReadingV1> items, ITrnContext context)
        {
            List<ReadingBaseInfoV1> baseItems = new List<ReadingBaseInfoV1>();

            if (items != null)
                items.Each(x =>
                {
                    baseItems.Add(x.ToReadingBaseInfoV1(context));
                });

            return baseItems;
        }

        public static ReadingBaseInfoV1 ToReadingBaseInfoV1(this ReadingV1 item, ITrnContext context)
        {
            return new ReadingBaseInfoV1
            {
                DeviceSerialNumber = item.DeviceSerialNumber,
                Origin = item.Origin,
                PhysicalQuantity = item.PhysicalQuantity,
                ReadingType = item.ReadingType,
                Source = item.Source,
                SupplyPointCode = item.SupplyPointCode,
                Timestamp = item.Timestamp,
                UnitOfMeasurement = item.UnitOfMeasurement,
                Value = item.Value,
                ValueRate1 = item.ValueRate1,
                ValueRate2 = item.ValueRate2,
                ValueRate3 = item.ValueRate3,
                ValueRate4 = item.ValueRate4,
                ValueRate5 = item.ValueRate5,
                ValueRate6 = item.ValueRate6,
            };
        }
    }
}
