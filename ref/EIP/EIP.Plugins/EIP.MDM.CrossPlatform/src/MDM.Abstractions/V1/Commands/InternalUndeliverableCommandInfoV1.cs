using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalUndeliverableCommandInfoV1
    {
        public string Id { get; set; }
        public CommandFailureInfoV1 FailureInfo { get; set; }
        public DateTime RequestDate { get; set; }
        public CommandRequestContentV1 RequestContent { get; set; }
    }
}
