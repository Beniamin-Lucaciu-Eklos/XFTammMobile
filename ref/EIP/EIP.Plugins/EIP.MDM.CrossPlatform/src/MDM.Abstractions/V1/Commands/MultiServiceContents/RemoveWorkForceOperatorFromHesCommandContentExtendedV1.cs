using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class RemoveWorkForceOperatorFromHesCommandContentExtendedV1 : RemoveWorkForceOperatorFromHesCommandContentV1, IRemoveWorkForceOperatorFromHesCommandContentExtendedV1
    {
        public string CompanyCode { get; set; }
    }
}
