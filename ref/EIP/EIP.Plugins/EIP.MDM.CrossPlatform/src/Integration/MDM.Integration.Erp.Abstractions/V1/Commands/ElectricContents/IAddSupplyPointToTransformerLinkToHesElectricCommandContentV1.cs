namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents
{
    public interface IAddSupplyPointToTransformerLinkToHesElectricCommandContentV1 : ICommandContent
    {
        /// <summary>
        /// Feeder of the Supply Point
        /// </summary>
        string Feeder { get; set; }

        /// <summary>
        /// Network point of the Supply Point
        /// </summary>
        string NetworkConnectionPoint { get; set; }

        /// <summary>
        /// X coordinate where the supply point is located
        /// </summary>
        string XCoordinate { get; set; }

        /// <summary>
        /// Y coordinate where the supply point is located
        /// </summary>
        string YCoordinate { get; set; }
    }
}
