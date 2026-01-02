using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class CommandRequestContentV1
    {
        public MdmCommandRequestTarget Target { get; set; }

        public string Raw { get; set; }

        public string Address { get; set; }
    }
}
