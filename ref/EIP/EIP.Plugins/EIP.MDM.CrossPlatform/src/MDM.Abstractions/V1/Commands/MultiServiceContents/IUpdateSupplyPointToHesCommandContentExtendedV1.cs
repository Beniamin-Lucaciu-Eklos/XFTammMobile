namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IUpdateSupplyPointToHesCommandContentExtendedV1 : ISupplyPointInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
