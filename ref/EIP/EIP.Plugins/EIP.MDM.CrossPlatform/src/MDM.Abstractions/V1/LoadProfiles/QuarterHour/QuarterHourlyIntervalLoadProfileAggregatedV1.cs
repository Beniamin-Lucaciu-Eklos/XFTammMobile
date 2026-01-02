using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour
{
    /// <summary>
    /// Note (!!!): at the moment use this class only for report of IEnumerable QuarterHourlyIntervalLoadProfileAggregatedV1
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class QuarterHourlyIntervalLoadProfileAggregatedV1 : ITrnDto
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
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public MdmExternalDataSource? Source { get; set; }

        /// <summary>
        /// Interval
        /// </summary>       
        [TrnMap(MdmProperty.Interval)]
        public string Interval { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public QuarterHourlyLoadProfileValueV1 Value { get; set; }

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }
    }
}
