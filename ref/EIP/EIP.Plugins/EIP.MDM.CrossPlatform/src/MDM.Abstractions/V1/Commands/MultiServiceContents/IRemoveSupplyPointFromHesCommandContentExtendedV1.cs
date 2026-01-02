namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IRemoveSupplyPointFromHesCommandContentExtendedV1 : IRemoveSupplyPointFromHesCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
