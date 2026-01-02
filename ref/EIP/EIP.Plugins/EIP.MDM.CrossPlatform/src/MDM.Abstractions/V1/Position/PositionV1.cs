using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalities;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Position
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PositionV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Served Municipality
        /// </summary>
        [TrnMap(MdmProperty.ServedMunicipality)]
        public ServedMunicipalityV1 ServedMunicipality { get; set; }

        /// <summary>
        /// Served Municipality Street
        /// </summary>
        [TrnMap(MdmProperty.ServedMunicipalityStreet)]
        public ServedMunicipalityStreetV1 ServedMunicipalityStreet { get; set; }

        /// <summary>
        /// House number
        /// </summary>
        [TrnMap(MdmProperty.StreetNumber)]
        public string StreetNumber { get; set; }

        /// <summary>
        /// Suite
        /// </summary>
        [TrnMap(MdmProperty.Suite)]
        public string Suite { get; set; }

        /// <summary>
        /// Room
        /// </summary>
        [TrnMap(MdmProperty.Room)]
        public string Room { get; set; }

        /// <summary>
        /// Address reduced.
        /// </summary>
        [TrnMap(MdmProperty.Address)]
        public string Address { get; set; }

        /// <summary>
        /// Address extended
        /// </summary>
        [TrnMap(MdmProperty.FullAddress)]
        public string FullAddress { get; set; }

        /// <summary>
        /// GPS position
        /// </summary>
        [TrnMap(MdmProperty.GPSPoint)]
        public GPSPointV1 GPSPoint { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Address), Address);
        }
    }
}