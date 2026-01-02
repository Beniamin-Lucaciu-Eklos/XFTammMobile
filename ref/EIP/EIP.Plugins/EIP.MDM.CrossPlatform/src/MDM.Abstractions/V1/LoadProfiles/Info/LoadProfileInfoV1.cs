using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class LoadProfileInfoV1 : ITrnDto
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
        /// Timestamp
        /// </summary>       
        [TrnMap(MdmProperty.Timestamp)]
        public DateTime? Timestamp { get; set; }

        /// <summary>
        /// DaylightSaving 
        /// </summary>       
        [TrnMap(MdmProperty.DaylightSaving)]
        public TrnEnum<MdmDaylightSaving> DaylightSaving { get; set; }

        /// <summary>
        /// List Version
        /// </summary>
        [TrnMap(MdmProperty.AvailableVersions)]
        public List<uint> AvailableVersions { get; set; }
    }
}
