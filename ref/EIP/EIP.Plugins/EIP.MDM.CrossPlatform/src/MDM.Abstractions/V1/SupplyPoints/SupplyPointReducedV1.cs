using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointReducedV1 : SupplyPointMainInfoV1
    {
        /// <summary>
        /// Service (Gas, Water, etc.)
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Connection date
        /// </summary>
        [TrnMap(MdmProperty.ConnectionDate)]
        public DateTime? ConnectionDate { get; set; }

        /// <summary>
        /// Removal date
        /// </summary>
        [TrnMap(MdmProperty.RemovalDate)]
        public DateTime? RemovalDate { get; set; }

        /// <summary>
        /// Location of device
        /// </summary>
        [TrnMap(MdmProperty.Location)]
        public string Location { get; set; }

        /// <summary>
        /// Physical accessibility
        /// </summary>
        [TrnMap(MdmProperty.Accessibility)]
        public TrnEnum<MdmAccessibilityKind> Accessibility { get; set; }

        /// <summary>
        /// Notes related to PdM
        /// </summary>
        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        /// <summary>
        /// Company to which the PdM is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }
    }
}