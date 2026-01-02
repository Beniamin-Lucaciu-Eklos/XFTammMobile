using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.MultiServiceContents
{
    [ExcludeFromCodeCoverage]
    public class CancellationCommandContentV1 : ICommandContent
    {
        public string RequestIdToCancel { get; set; }
    }
}
