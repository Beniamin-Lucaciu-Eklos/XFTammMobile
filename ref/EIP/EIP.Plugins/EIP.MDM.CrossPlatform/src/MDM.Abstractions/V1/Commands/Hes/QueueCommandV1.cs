using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes
{
    [ExcludeFromCodeCoverage]
    public class QueueCommandV1
    {
        public List<InternalCommandHesV1> LinkedCommands { get; set; }
        public InternalCommandHesV1 Command { get; set; }
        public CommandEnqueuingResponseV1 EnqueuingResponse { get; set; }
    }
}
