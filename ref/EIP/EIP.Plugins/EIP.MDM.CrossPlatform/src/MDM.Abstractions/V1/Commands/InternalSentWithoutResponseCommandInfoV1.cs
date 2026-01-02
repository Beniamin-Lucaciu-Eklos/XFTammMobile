using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalSentWithoutResponseCommandInfoV1
    {
        public string Id { get; set; }
        public Guid? Ticket { get; set; }
        public Guid? TicketGroup { get; set; }
        public DateTime? Date { get; set; }
        public string RawContent { get; set; }
    }
}
