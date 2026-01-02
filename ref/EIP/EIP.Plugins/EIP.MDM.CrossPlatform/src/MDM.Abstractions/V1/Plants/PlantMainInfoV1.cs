using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PlantMainInfoV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Description (name) plant.
        /// Mandatory in POST and PUT.
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).Add(nameof(Description), Description);
        }
    }
}