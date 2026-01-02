using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class UpdateOperationalUnitToHesCommandContentExtendedV1 : UpdateOperationalUnitToHesCommandContentV1, IUpdateOperationalUnitToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
