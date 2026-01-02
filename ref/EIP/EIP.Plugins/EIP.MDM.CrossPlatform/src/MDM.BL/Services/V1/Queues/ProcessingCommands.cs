using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Queues
{
    public class ProcessingCommands
    {
        public IEnumerable<QueueCommandV1> CommandsToSend { get; set; }
        public IEnumerable<QueueCommandV1> FailedCommands { get; set; }
    }
}
