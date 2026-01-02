using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ServedMunicipalitiesStreets
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class ServedMunicipalityStreetMainInfoV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id);
        }
    }
}