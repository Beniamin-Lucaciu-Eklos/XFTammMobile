using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class CommandOutcomeInfoV1
    {
        public MdmCommandOutcomeSource? Source { get; set; }
        public MdmCommandStatus Status { get; set; }
        public DateTime? ExecutionDate { get; set; }
        public CommandFailureInfoV1 FailureInfo { get; set; }
        public CommandOutcomeDataV1 Data { get; set; } = new CommandOutcomeDataV1();
    }
}
