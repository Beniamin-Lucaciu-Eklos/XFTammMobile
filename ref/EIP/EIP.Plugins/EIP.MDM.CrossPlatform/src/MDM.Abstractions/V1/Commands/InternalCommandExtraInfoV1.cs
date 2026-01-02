using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalCommandExtraInfoV1
    {
        public DateTime? RequestDate { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public string RequestRawContent { get; set; }

        public string OutcomeRawContent { get; set; }
    }
}
