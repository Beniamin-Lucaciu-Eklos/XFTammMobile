using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class QuarterHourlyLoadProfileAggregatedV1 : ITrnDto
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
        /// Granularity(Q = QuarterHourly)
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
        /// LatestTimestamp
        /// </summary>       
        [TrnMap(MdmProperty.LatestTimestamp)]
        public DateTime? LatestTimestamp { get; set; }

        /// <summary>
        /// DaylightSaving 
        /// </summary>       
        [TrnMap(MdmProperty.DaylightSaving)]
        public TrnEnum<MdmDaylightSaving> DaylightSaving { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<MdmExternalDataSource> Source { get; set; }

        /// <summary>
        /// QuarterHourly Value 00 - 15
        /// </summary>
        [TrnMap(MdmProperty.QuarterHourlyValue0015)]
        public QuarterHourlyLoadProfileValueV1 QuarterHourlyValue0015 { get; set; }

        /// <summary>
        /// QuarterHourly Value 15 - 30
        /// </summary>
        [TrnMap(MdmProperty.QuarterHourlyValue1530)]
        public QuarterHourlyLoadProfileValueV1 QuarterHourlyValue1530 { get; set; }

        /// <summary>
        /// QuarterHourly Value 30 - 45
        /// </summary>
        [TrnMap(MdmProperty.QuarterHourlyValue3045)]
        public QuarterHourlyLoadProfileValueV1 QuarterHourlyValue3045 { get; set; }

        /// <summary>
        /// QuarterHourly Value 45 - 00
        /// </summary>
        [TrnMap(MdmProperty.QuarterHourlyValue4500)]
        public QuarterHourlyLoadProfileValueV1 QuarterHourlyValue4500 { get; set; }

        public static implicit operator List<QuarterHourlyIntervalLoadProfileAggregatedV1>(QuarterHourlyLoadProfileAggregatedV1 x)
        {
            var items = new List<QuarterHourlyIntervalLoadProfileAggregatedV1>();

            items.Add(new QuarterHourlyIntervalLoadProfileAggregatedV1()
            {
                Id = x.Id,
                SupplyPointCode = x.SupplyPointCode,
                SupplyPointCustomer = x.SupplyPointCustomer,
                DeviceSerialNumber = x.DeviceSerialNumber,
                Granularity = x.Granularity,
                PhysicalQuantityCode = x.PhysicalQuantityCode,
                PhysicalQuantityDescription = x.PhysicalQuantityDescription,
                UnitOfMeasurement = x.UnitOfMeasurement,
                Date = x.Date,
                LatestTimestamp = x.LatestTimestamp,
                Source = x.Source,
                Interval = "1-15",
                Value = x.QuarterHourlyValue0015,
                Company = x.Company,
            });
            items.Add(new QuarterHourlyIntervalLoadProfileAggregatedV1()
            {
                Id = x.Id,
                SupplyPointCode = x.SupplyPointCode,
                SupplyPointCustomer = x.SupplyPointCustomer,
                DeviceSerialNumber = x.DeviceSerialNumber,
                Granularity = x.Granularity,
                PhysicalQuantityCode = x.PhysicalQuantityCode,
                PhysicalQuantityDescription = x.PhysicalQuantityDescription,
                UnitOfMeasurement = x.UnitOfMeasurement,
                Date = x.Date,
                LatestTimestamp = x.LatestTimestamp,
                Source = x.Source,
                Interval = "16-30",
                Value = x.QuarterHourlyValue1530,
                Company = x.Company,
            });
            items.Add(new QuarterHourlyIntervalLoadProfileAggregatedV1()
            {
                Id = x.Id,
                SupplyPointCode = x.SupplyPointCode,
                SupplyPointCustomer = x.SupplyPointCustomer,
                DeviceSerialNumber = x.DeviceSerialNumber,
                Granularity = x.Granularity,
                PhysicalQuantityCode = x.PhysicalQuantityCode,
                PhysicalQuantityDescription = x.PhysicalQuantityDescription,
                UnitOfMeasurement = x.UnitOfMeasurement,
                Date = x.Date,
                LatestTimestamp = x.LatestTimestamp,
                Source = x.Source,
                Interval = "31-45",
                Value = x.QuarterHourlyValue3045,
                Company = x.Company,
            });
            items.Add(new QuarterHourlyIntervalLoadProfileAggregatedV1()
            {
                Id = x.Id,
                SupplyPointCode = x.SupplyPointCode,
                SupplyPointCustomer = x.SupplyPointCustomer,
                DeviceSerialNumber = x.DeviceSerialNumber,
                Granularity = x.Granularity,
                PhysicalQuantityCode = x.PhysicalQuantityCode,
                PhysicalQuantityDescription = x.PhysicalQuantityDescription,
                UnitOfMeasurement = x.UnitOfMeasurement,
                Date = x.Date,
                LatestTimestamp = x.LatestTimestamp,
                Source = x.Source,
                Interval = "46-60",
                Value = x.QuarterHourlyValue4500,
                Company = x.Company,
            });

            return items;
        }
    }
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RateStatistics : ITrnDto
    {
        /// <summary>
        /// Day 
        /// </summary>
        [TrnMap(MdmProperty.Day)]
        public int Day { get; set; }
        /// <summary>
        /// Tariff Code
        /// </summary>
        [TrnMap(MdmProperty.Rate)]
        public string Rate { get; set; }
        /// <summary>
        /// Total Load Profile by day and rate 
        /// </summary>
        [TrnMap(MdmProperty.Total)]
        public double Total { get; set; }
    }
}