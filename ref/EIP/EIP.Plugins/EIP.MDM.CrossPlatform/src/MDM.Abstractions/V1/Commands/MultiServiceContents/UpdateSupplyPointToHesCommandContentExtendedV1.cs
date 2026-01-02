using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class UpdateSupplyPointToHesCommandContentExtendedV1 : UpdateSupplyPointToHesCommandContentV1, IUpdateSupplyPointToHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
