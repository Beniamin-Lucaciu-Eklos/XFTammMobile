using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Position;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointV1 : SupplyPointReducedV1
    {
        /// <summary>
        /// Calculated field
        /// </summary>
        [TrnMap(MdmProperty.IsMaster)]
        public bool IsMaster { get; set; }

        /// <summary>
        /// Position of PdM
        /// </summary>
        [TrnMap(MdmProperty.Position)]
        public PositionV1 Position { get; set; }

        /// <summary>
        /// Connected plant
        /// </summary>
        [TrnMap(MdmProperty.Plant)]
        public PlantV1 Plant { get; set; }
    }
}