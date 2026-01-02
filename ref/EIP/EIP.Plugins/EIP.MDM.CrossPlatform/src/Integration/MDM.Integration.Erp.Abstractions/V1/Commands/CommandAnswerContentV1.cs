using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class CommandAnswerContentV1
    {
        public MdmCommandAnswerSource Source { get; set; }

        public string Raw { get; set; }

        public string Address { get; set; }
    }
}
