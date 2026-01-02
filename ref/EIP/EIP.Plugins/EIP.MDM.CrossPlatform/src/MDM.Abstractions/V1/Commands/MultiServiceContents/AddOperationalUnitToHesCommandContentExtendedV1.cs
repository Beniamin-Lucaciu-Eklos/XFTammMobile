using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class AddOperationalUnitToHesCommandContentExtendedV1 : AddOperationalUnitToHesCommandContentV1, IAddOperationalUnitToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
