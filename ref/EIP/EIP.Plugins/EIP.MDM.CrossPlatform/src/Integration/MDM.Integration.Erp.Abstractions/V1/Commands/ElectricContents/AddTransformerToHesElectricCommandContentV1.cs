using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    /// <summary>
    /// Content about command request of type "Add transformer to hes", with Electric service
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class AddTransformerToHesElectricCommandContentV1 : IAddTransformerToHesElectricCommandContentV1
    {
        /// <summary>
        /// Code of the Transformer
        /// </summary>
        public string TransformerCode { get; set; }

        /// <summary>
        /// External identification of the Substation
        /// </summary>
        public string SubstationExternalId { get; set; }

        /// <summary>
        /// Technology of the transformer
        /// </summary>
        public string TransformerTechnology { get; set; }
    }
}
