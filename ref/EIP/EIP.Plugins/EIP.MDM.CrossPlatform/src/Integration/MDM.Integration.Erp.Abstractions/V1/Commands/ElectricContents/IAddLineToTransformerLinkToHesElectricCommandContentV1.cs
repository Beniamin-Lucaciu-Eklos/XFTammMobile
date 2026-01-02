namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddLineToTransformerLinkToHesElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// Line Code
        /// </summary>
        string LineCode { get; set; }

        /// <summary>
        /// Transformer External Id
        /// </summary>
        string TransformerExternalId { get; set; }

        /// <summary>
        /// Transformer Code
        /// </summary>
        string TransformerCode { get; set; }
    }
}
