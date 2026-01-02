using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Remove Line To Transformer Link from hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class RemoveLineToTransformerLinkFromHesElectricCommandContentV1 : IRemoveLineToTransformerLinkFromHesElectricCommandContentV1
    {
        /// <summary>
        /// Line Code
        /// </summary>
        public string LineCode { get; set; }
    }
}
