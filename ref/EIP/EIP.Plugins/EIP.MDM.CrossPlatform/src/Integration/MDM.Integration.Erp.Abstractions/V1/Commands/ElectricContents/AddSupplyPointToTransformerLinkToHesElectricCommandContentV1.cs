using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Add supply point to transformer link to Hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AddSupplyPointToTransformerLinkToHesElectricCommandContentV1 : IAddSupplyPointToTransformerLinkToHesElectricCommandContentV1
    {
        /// <summary>
        /// Feeder of the Supply Point
        /// </summary>
        public string Feeder { get; set; }

        /// <summary>
        /// Network point of the Supply Point
        /// </summary>
        public string NetworkConnectionPoint { get; set; }

        /// <summary>
        /// X coordinate where the supply point is located
        /// </summary>
        public string XCoordinate { get; set; }

        /// <summary>
        /// Y coordinate where the supply point is located
        /// </summary>
        public string YCoordinate { get; set; }
    }
}
