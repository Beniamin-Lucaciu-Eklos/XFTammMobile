using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class TammHesCommandActionRequestV1 : CommandActionRequestBaseV1
    {
        /// <summary>
        /// Tamm Amr command identifier
        /// </summary>
        public string ExternalId { get; set; }
    }
}
