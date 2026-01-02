namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    public interface IUpdateWorkForceOperatorToHesCommandContentExtendedV1 : IWorkForceOperatorInfoCommandContentV1
    {
        string CompanyCode { get; set; }
    }
}
