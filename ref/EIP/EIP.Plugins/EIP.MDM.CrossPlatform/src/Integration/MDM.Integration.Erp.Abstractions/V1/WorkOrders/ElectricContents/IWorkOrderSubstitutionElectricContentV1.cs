using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWorkOrderSubstitutionElectricContentV1 : IRemovalElectricCommandContentV1, IInstallationElectricCommandContentV1
    {
        uint? NumberOfTokenValidityDays { get; set; }
    }
}
