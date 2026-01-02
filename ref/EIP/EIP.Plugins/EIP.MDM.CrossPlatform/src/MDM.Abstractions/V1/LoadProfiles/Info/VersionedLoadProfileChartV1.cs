using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class VersionedLoadProfileChartV1 : ITrnDto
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
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// Series #1
        /// </summary>       
        [TrnMap(MdmProperty.Series1)]
        public int Series1 { get; set; }

        /// <summary>
        /// Series #2
        /// </summary>       
        [TrnMap(MdmProperty.Series2)]
        public int Series2 { get; set; }

        /// <summary>
        /// Series #3
        /// </summary>       
        [TrnMap(MdmProperty.Series3)]
        public int Series3 { get; set; }

        /// <summary>
        /// Series #4
        /// </summary>       
        [TrnMap(MdmProperty.Series4)]
        public int Series4 { get; set; }

        /// <summary>
        /// Series #5
        /// </summary>       
        [TrnMap(MdmProperty.Series5)]
        public int Series5 { get; set; }

        /// <summary>
        /// Series #6
        /// </summary>       
        [TrnMap(MdmProperty.Series6)]
        public int Series6 { get; set; }
    }
}
