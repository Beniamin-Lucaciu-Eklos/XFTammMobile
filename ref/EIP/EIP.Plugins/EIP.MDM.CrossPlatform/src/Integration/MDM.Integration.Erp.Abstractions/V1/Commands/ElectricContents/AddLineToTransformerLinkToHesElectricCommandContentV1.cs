using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Add Line To Transformer Link to hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AddLineToTransformerLinkToHesElectricCommandContentV1 : IAddLineToTransformerLinkToHesElectricCommandContentV1
    {
        /// <summary>
        /// Line Code
        /// </summary>
        public string LineCode { get; set; }

        /// <summary>
        /// Transformer External Id
        /// </summary>
        public string TransformerExternalId { get; set; }

        /// <summary>
        /// Transformer Code
        /// </summary>
        public string TransformerCode { get; set; }
    }
}
