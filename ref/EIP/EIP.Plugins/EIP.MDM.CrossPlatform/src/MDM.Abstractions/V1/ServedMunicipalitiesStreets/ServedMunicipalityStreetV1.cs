using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ServedMunicipalityStreetV1 : ServedMunicipalityStreetMainInfoV1
    {
        /// <summary>
        /// Street
        /// </summary>
        [TrnMap(MdmProperty.Street)]
        public string Street { get; set; }

        /// <summary>
        /// Block
        /// </summary>
        [TrnMap(MdmProperty.Block)]
        public string Block { get; set; }

        /// <summary>
        /// Served municipality the street is associated
        /// </summary>
        [TrnMap(MdmProperty.ServedMunicipality)]
        public ServedMunicipalityMainInfoV1 ServedMunicipality { get; set; }

        /// <summary>
        /// Company to which the served municipality is associated
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(Street), Street)
                .Add(nameof(Block), Block);
        }
    }
}