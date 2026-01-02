using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Plants;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SupplyPointPlantV1 : PlantV1
    {
        public SupplyPointPlantV1() { }

        /// <summary>
        /// Supply Point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPoint)]
        public SupplyPointMainInfoV1 SupplyPoint { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString()).AddIf(() => nameof(SupplyPoint), SupplyPoint?.Id);
        }
    }
}