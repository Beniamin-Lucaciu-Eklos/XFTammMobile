namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IRemoveOperationalUnitFromHesCommandContentExtendedV1 : IRemoveOperationalUnitFromHesCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
