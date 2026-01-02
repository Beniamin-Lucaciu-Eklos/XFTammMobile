namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IRemoveWorkForceOperatorFromHesCommandContentExtendedV1 : IRemoveWorkForceOperatorFromHesCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
