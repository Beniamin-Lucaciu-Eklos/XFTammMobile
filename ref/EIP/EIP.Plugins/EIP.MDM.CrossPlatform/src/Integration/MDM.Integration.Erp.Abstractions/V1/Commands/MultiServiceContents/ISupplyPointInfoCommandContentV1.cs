namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface ISupplyPointInfoCommandContentV1 : ICommandContent
    {
        MdmPhysicalDeliveryPointsCategory? PhysicalDeliveryPointsCategory { get; set; }

        string LineExternalId { get; set; }

        string SupplyPointGroup { get; set; }

        string PositionAddress { get; set; }

        string PositionMunicipality { get; set; }
    }
}
