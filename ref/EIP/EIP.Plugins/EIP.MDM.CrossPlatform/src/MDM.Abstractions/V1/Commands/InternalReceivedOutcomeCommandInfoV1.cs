using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalReceivedOutcomeCommandInfoV1
    {
        public string Id { get; set; }
        public CommandOutcomeContentV1 Content { get; set; }
        public DateTime Date { get; set; }
    }
}
