using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MonthlyLoadProfileAggregatedV1 : ITrnDto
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
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmDeviceStatusKind> Status { get; set; }

        /// <summary>
        /// Granularity(Q = QuarterHourly, H = Hourly)
        /// </summary>
        [TrnMap(MdmProperty.Granularity)]
        public TrnEnum<MdmLoadProfileGranularity> Granularity { get; set; }

        /// <summary>
        /// Date from of the monthly load profile
        /// </summary>
        [TrnMap(MdmProperty.DateFrom)]
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// Date to of the monthly load profile
        /// </summary>
        [TrnMap(MdmProperty.DateTo)]
        public DateTime? DateTo { get; set; }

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
        /// LatestTimestamp
        /// </summary>       
        [TrnMap(MdmProperty.LatestTimestamp)]
        public DateTime? LatestTimestamp { get; set; }

        /// <summary>
        /// Size class
        /// </summary>
        [TrnMap(MdmProperty.SizeClass)]
        public TrnEnum<MdmExternalSizeClassKind> SizeClass { get; set; }

        /// <summary>
        /// Monthly Value 1
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue1)]
        public MonthlyLoadProfileValueV1 MonthlyValue1 { get; set; }

        /// <summary>
        /// Monthly Value 2
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue2)]
        public MonthlyLoadProfileValueV1 MonthlyValue2 { get; set; }

        /// <summary>
        /// Monthly Value 3
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue3)]
        public MonthlyLoadProfileValueV1 MonthlyValue3 { get; set; }

        /// <summary>
        /// Monthly Value 4
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue4)]
        public MonthlyLoadProfileValueV1 MonthlyValue4 { get; set; }

        /// <summary>
        /// Monthly Value 5
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue5)]
        public MonthlyLoadProfileValueV1 MonthlyValue5 { get; set; }

        /// <summary>
        /// Monthly Value 6
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue6)]
        public MonthlyLoadProfileValueV1 MonthlyValue6 { get; set; }

        /// <summary>
        /// Monthly Value 7
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue7)]
        public MonthlyLoadProfileValueV1 MonthlyValue7 { get; set; }

        /// <summary>
        /// Monthly Value 8
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue8)]
        public MonthlyLoadProfileValueV1 MonthlyValue8 { get; set; }

        /// <summary>
        /// Monthly Value 9
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue9)]
        public MonthlyLoadProfileValueV1 MonthlyValue9 { get; set; }

        /// <summary>
        /// Monthly Value 10
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue10)]
        public MonthlyLoadProfileValueV1 MonthlyValue10 { get; set; }

        /// <summary>
        /// Monthly Value 11
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue11)]
        public MonthlyLoadProfileValueV1 MonthlyValue11 { get; set; }

        /// <summary>
        /// Monthly Value 12
        /// </summary>
        [TrnMap(MdmProperty.MonthlyValue12)]
        public MonthlyLoadProfileValueV1 MonthlyValue12 { get; set; }
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MonthlyLoadProfileValueV1 : ITrnDto
    {
        /// <summary>
        /// Year
        /// </summary>
        [TrnMap(MdmProperty.Year)]
        public int Year { get; set; }

        /// <summary>
        /// Month
        /// </summary>
        [TrnMap(MdmProperty.Month)]
        public int Month { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public double? Value { get; set; }

        /// <summary>
        /// is Completed
        /// </summary>
        [TrnMap(MdmProperty.Validity)]
        public TrnEnum<MdmLoadProfileValidityGrouped> Validity { get; set; }
    }
}
