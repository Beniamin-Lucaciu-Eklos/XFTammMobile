using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class CancellationCommandContentExtendedV1 : CancellationCommandContentV1
    {
        public string CompanyCode { get; set; }
        public string WorkOrderCodeToCancel { get; set; }
    }
}
