using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Diagnostics reset", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class DiagnosticsResetElectricCommandContentV1 : IDiagnosticsResetElectricCommandContentV1
    {
        /// <summary>
        /// (Ampere transformer) Primary element ratio transformer (KAPI)
        /// </summary>
        public uint? PrimaryElementRatioTransformer { get; set; }

        /// <summary>
        /// (Ampere transformer) Secondary element ratio transformer (KASI)
        /// </summary>
        public uint? SecondaryElementRatioTransformer { get; set; }
    }
}
