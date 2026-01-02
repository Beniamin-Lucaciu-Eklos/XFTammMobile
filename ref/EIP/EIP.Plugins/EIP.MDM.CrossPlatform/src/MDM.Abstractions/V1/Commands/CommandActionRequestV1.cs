using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class CommandActionRequestV1 : CommandActionRequestBaseV1
    {
        /// <summary>
        /// Command identifier
        /// </summary>
        public string Id { get; set; }
    }
}
