namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddTransformerToHesElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// Code of the Transformer
        /// </summary>
        string TransformerCode { get; set; }

        /// <summary>
        /// External identification of the Substation
        /// </summary>
        string SubstationExternalId { get; set; }

        /// <summary>
        /// Technology of the transformer
        /// </summary>
        string TransformerTechnology { get; set; }
    }
}
