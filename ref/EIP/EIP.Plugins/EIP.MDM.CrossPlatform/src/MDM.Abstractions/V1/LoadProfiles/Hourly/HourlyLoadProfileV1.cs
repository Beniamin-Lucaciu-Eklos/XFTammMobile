using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class HourlyLoadProfileAggregatedV1 : ITrnDto
    {
        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Service (Gas, Water, etc.)
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Version
        /// </summary>       
        [TrnMap(MdmProperty.Version)]
        public uint Version { get; set; }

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
        /// Granularity(Q = QuarterHourly, H = Hourly)
        /// </summary>
        [TrnMap(MdmProperty.Granularity)]
        public TrnEnum<MdmLoadProfileGranularity> Granularity { get; set; }

        /// <summary>
        /// Load profile, <see cref="MdmQuarterHourLoadProfileMeasureType"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantityCode)]
        public string PhysicalQuantityCode { get; set; }

        /// <summary>
        /// Load profile, localized description
        /// </summary>
        [TrnMap(MdmProperty.PhysicalQuantityDescription)]
        public string PhysicalQuantityDescription { get; set; }

        /// <summary>
        /// Unit Of Measurement
        /// </summary>
        [TrnMap(MdmProperty.UnitOfMeasurement)]
        public TrnEnum<MdmUnitOfMeasurement> UnitOfMeasurement { get; set; }

        /// <summary>
        /// Date
        /// </summary>
        [TrnMap(MdmProperty.Date)]
        public DateTime? Date { get; set; }

        /// <summary>
        /// DaylightSaving 
        /// </summary>       
        [TrnMap(MdmProperty.DaylightSaving)]
        public TrnEnum<MdmDaylightSaving> DaylightSaving { get; set; }

        /// <summary>
        /// LatestTimestamp
        /// </summary>       
        [TrnMap(MdmProperty.LatestTimestamp)]
        public DateTime? LatestTimestamp { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Hourly Value 1
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue1)]
        public HourlyLoadProfileValueV1 HourlyValue1 { get; set; }

        /// <summary>
        /// Hourly Value 2
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue2)]
        public HourlyLoadProfileValueV1 HourlyValue2 { get; set; }

        /// <summary>
        /// Hourly Value 3
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue3)]
        public HourlyLoadProfileValueV1 HourlyValue3 { get; set; }

        /// <summary>
        /// Hourly Value 4
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue4)]
        public HourlyLoadProfileValueV1 HourlyValue4 { get; set; }

        /// <summary>
        /// Hourly Value 5
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue5)]
        public HourlyLoadProfileValueV1 HourlyValue5 { get; set; }

        /// <summary>
        /// Hourly Value 6
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue6)]
        public HourlyLoadProfileValueV1 HourlyValue6 { get; set; }

        /// <summary>
        /// Hourly Value 7
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue7)]
        public HourlyLoadProfileValueV1 HourlyValue7 { get; set; }

        /// <summary>
        /// Hourly Value 8
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue8)]
        public HourlyLoadProfileValueV1 HourlyValue8 { get; set; }

        /// <summary>
        /// Hourly Value 9
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue9)]
        public HourlyLoadProfileValueV1 HourlyValue9 { get; set; }

        /// <summary>
        /// Hourly Value 10
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue10)]
        public HourlyLoadProfileValueV1 HourlyValue10 { get; set; }

        /// <summary>
        /// Hourly Value 11
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue11)]
        public HourlyLoadProfileValueV1 HourlyValue11 { get; set; }

        /// <summary>
        /// Hourly Value 12
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue12)]
        public HourlyLoadProfileValueV1 HourlyValue12 { get; set; }

        /// <summary>
        /// Hourly Value 13
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue13)]
        public HourlyLoadProfileValueV1 HourlyValue13 { get; set; }

        /// <summary>
        /// Hourly Value 14
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue14)]
        public HourlyLoadProfileValueV1 HourlyValue14 { get; set; }

        /// <summary>
        /// Hourly Value 15
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue15)]
        public HourlyLoadProfileValueV1 HourlyValue15 { get; set; }

        /// <summary>
        /// Hourly Value 16
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue16)]
        public HourlyLoadProfileValueV1 HourlyValue16 { get; set; }

        /// <summary>
        /// Hourly Value 17
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue17)]
        public HourlyLoadProfileValueV1 HourlyValue17 { get; set; }

        /// <summary>
        /// Hourly Value 18
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue18)]
        public HourlyLoadProfileValueV1 HourlyValue18 { get; set; }

        /// <summary>
        /// Hourly Value 19
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue19)]
        public HourlyLoadProfileValueV1 HourlyValue19 { get; set; }

        /// <summary>
        /// Hourly Value 20
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue20)]
        public HourlyLoadProfileValueV1 HourlyValue20 { get; set; }

        /// <summary>
        /// Hourly Value 21
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue21)]
        public HourlyLoadProfileValueV1 HourlyValue21 { get; set; }

        /// <summary>
        /// Hourly Value 22
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue22)]
        public HourlyLoadProfileValueV1 HourlyValue22 { get; set; }

        /// <summary>
        /// Hourly Value 23
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue23)]
        public HourlyLoadProfileValueV1 HourlyValue23 { get; set; }

        /// <summary>
        /// Hourly Value 24
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue24)]
        public HourlyLoadProfileValueV1 HourlyValue24 { get; set; }

        /// <summary>
        /// Hourly Value 25
        /// </summary>
        [TrnMap(MdmProperty.HourlyValue25)]
        public HourlyLoadProfileValueV1 HourlyValue25 { get; set; }
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class HourlyLoadProfileValueV1 : ITrnDto
    {
        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public double? Value { get; set; }

        /// <summary>
        /// Validity
        /// </summary>
        [TrnMap(MdmProperty.Validity)]
        public TrnEnum<MdmLoadProfileValidityGrouped> Validity { get; set; }
    }
}
