using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DailyLoadProfileAggregatedV1 : ITrnDto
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
        /// Size class
        /// </summary>
        [TrnMap(MdmProperty.SizeClass)]
        public TrnEnum<MdmExternalSizeClassKind> SizeClass { get; set; }

        /// <summary>
        /// Granularity(Q = QuarterHourly, H = Hourly)
        /// </summary>
        [TrnMap(MdmProperty.Granularity)]
        public TrnEnum<MdmLoadProfileGranularity> Granularity { get; set; }

        /// <summary>
        /// Date from of the daily load profile
        /// </summary>
        [TrnMap(MdmProperty.DateFrom)]
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// Date to of the daily load profile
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
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmDeviceStatusKind> Status { get; set; }

        /// <summary>
        /// Daily Value 1
        /// </summary>
        [TrnMap(MdmProperty.DailyValue1)]
        public DailyLoadProfileValueV1 DailyValue1 { get; set; }

        /// <summary>
        /// Daily Value 2
        /// </summary>
        [TrnMap(MdmProperty.DailyValue2)]
        public DailyLoadProfileValueV1 DailyValue2 { get; set; }

        /// <summary>
        /// Daily Value 3
        /// </summary>
        [TrnMap(MdmProperty.DailyValue3)]
        public DailyLoadProfileValueV1 DailyValue3 { get; set; }

        /// <summary>
        /// Daily Value 4
        /// </summary>
        [TrnMap(MdmProperty.DailyValue4)]
        public DailyLoadProfileValueV1 DailyValue4 { get; set; }

        /// <summary>
        /// Daily Value 5
        /// </summary>
        [TrnMap(MdmProperty.DailyValue5)]
        public DailyLoadProfileValueV1 DailyValue5 { get; set; }

        /// <summary>
        /// Daily Value 6
        /// </summary>
        [TrnMap(MdmProperty.DailyValue6)]
        public DailyLoadProfileValueV1 DailyValue6 { get; set; }

        /// <summary>
        /// Daily Value 7
        /// </summary>
        [TrnMap(MdmProperty.DailyValue7)]
        public DailyLoadProfileValueV1 DailyValue7 { get; set; }

        /// <summary>
        /// Daily Value 8
        /// </summary>
        [TrnMap(MdmProperty.DailyValue8)]
        public DailyLoadProfileValueV1 DailyValue8 { get; set; }

        /// <summary>
        /// Daily Value 9
        /// </summary>
        [TrnMap(MdmProperty.DailyValue9)]
        public DailyLoadProfileValueV1 DailyValue9 { get; set; }

        /// <summary>
        /// Daily Value 10
        /// </summary>
        [TrnMap(MdmProperty.DailyValue10)]
        public DailyLoadProfileValueV1 DailyValue10 { get; set; }

        /// <summary>
        /// Daily Value 11
        /// </summary>
        [TrnMap(MdmProperty.DailyValue11)]
        public DailyLoadProfileValueV1 DailyValue11 { get; set; }

        /// <summary>
        /// Daily Value 12
        /// </summary>
        [TrnMap(MdmProperty.DailyValue12)]
        public DailyLoadProfileValueV1 DailyValue12 { get; set; }

        /// <summary>
        /// Daily Value 13
        /// </summary>
        [TrnMap(MdmProperty.DailyValue13)]
        public DailyLoadProfileValueV1 DailyValue13 { get; set; }

        /// <summary>
        /// Daily Value 14
        /// </summary>
        [TrnMap(MdmProperty.DailyValue14)]
        public DailyLoadProfileValueV1 DailyValue14 { get; set; }

        /// <summary>
        /// Daily Value 15
        /// </summary>
        [TrnMap(MdmProperty.DailyValue15)]
        public DailyLoadProfileValueV1 DailyValue15 { get; set; }

        /// <summary>
        /// Daily Value 16
        /// </summary>
        [TrnMap(MdmProperty.DailyValue16)]
        public DailyLoadProfileValueV1 DailyValue16 { get; set; }

        /// <summary>
        /// Daily Value 17
        /// </summary>
        [TrnMap(MdmProperty.DailyValue17)]
        public DailyLoadProfileValueV1 DailyValue17 { get; set; }

        /// <summary>
        /// Daily Value 18
        /// </summary>
        [TrnMap(MdmProperty.DailyValue18)]
        public DailyLoadProfileValueV1 DailyValue18 { get; set; }

        /// <summary>
        /// Daily Value 19
        /// </summary>
        [TrnMap(MdmProperty.DailyValue19)]
        public DailyLoadProfileValueV1 DailyValue19 { get; set; }

        /// <summary>
        /// Daily Value 20
        /// </summary>
        [TrnMap(MdmProperty.DailyValue20)]
        public DailyLoadProfileValueV1 DailyValue20 { get; set; }

        /// <summary>
        /// Daily Value 21
        /// </summary>
        [TrnMap(MdmProperty.DailyValue21)]
        public DailyLoadProfileValueV1 DailyValue21 { get; set; }

        /// <summary>
        /// Daily Value 22
        /// </summary>
        [TrnMap(MdmProperty.DailyValue22)]
        public DailyLoadProfileValueV1 DailyValue22 { get; set; }

        /// <summary>
        /// Daily Value 23
        /// </summary>
        [TrnMap(MdmProperty.DailyValue23)]
        public DailyLoadProfileValueV1 DailyValue23 { get; set; }

        /// <summary>
        /// Daily Value 24
        /// </summary>
        [TrnMap(MdmProperty.DailyValue24)]
        public DailyLoadProfileValueV1 DailyValue24 { get; set; }

        /// <summary>
        /// Daily Value 25
        /// </summary>
        [TrnMap(MdmProperty.DailyValue25)]
        public DailyLoadProfileValueV1 DailyValue25 { get; set; }

        /// <summary>
        /// Daily Value 26
        /// </summary>
        [TrnMap(MdmProperty.DailyValue26)]
        public DailyLoadProfileValueV1 DailyValue26 { get; set; }

        /// <summary>
        /// Daily Value 27
        /// </summary>
        [TrnMap(MdmProperty.DailyValue27)]
        public DailyLoadProfileValueV1 DailyValue27 { get; set; }

        /// <summary>
        /// Daily Value 28
        /// </summary>
        [TrnMap(MdmProperty.DailyValue28)]
        public DailyLoadProfileValueV1 DailyValue28 { get; set; }

        /// <summary>
        /// Daily Value 29
        /// </summary>
        [TrnMap(MdmProperty.DailyValue29)]
        public DailyLoadProfileValueV1 DailyValue29 { get; set; }

        /// <summary>
        /// Daily Value 30
        /// </summary>
        [TrnMap(MdmProperty.DailyValue30)]
        public DailyLoadProfileValueV1 DailyValue30 { get; set; }


        /// <summary>
        /// Daily Value 31
        /// </summary>
        [TrnMap(MdmProperty.DailyValue31)]
        public DailyLoadProfileValueV1 DailyValue31 { get; set; }
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DailyLoadProfileValueV1 : ITrnDto
    {
        /// <summary>
        /// Date
        /// </summary>
        [TrnMap(MdmProperty.Date)]
        public DateTime Date { get; set; }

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
