using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveOperationalUnitFromHesCommandContentExtendedV1 : RemoveOperationalUnitFromHesCommandContentV1, IRemoveOperationalUnitFromHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
