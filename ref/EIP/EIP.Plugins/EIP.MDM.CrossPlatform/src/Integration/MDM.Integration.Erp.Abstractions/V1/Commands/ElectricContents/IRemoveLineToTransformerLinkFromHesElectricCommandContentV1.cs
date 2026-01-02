namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IRemoveLineToTransformerLinkFromHesElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// Line Code
        /// </summary>
        string LineCode { get; set; }
    }
}
