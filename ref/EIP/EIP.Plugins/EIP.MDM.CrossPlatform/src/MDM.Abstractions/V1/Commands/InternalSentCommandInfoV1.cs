using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalSentCommandInfoV1 : ISentCommandInfoV1
    {
        public string Id { get; set; }
        public MdmCommandStatus Status { get; set; }
        public Guid? Ticket { get; set; }
        public Guid? TicketGroup { get; set; }
        public CommandFailureInfoV1 FailureInfo { get; set; }
        public DateTime? RequestDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public DateTime? OutcomeDate { get; set; }
        public CommandRequestContentV1 RequestContent { get; set; }
        public CommandAnswerContentV1 ResponseContent { get; set; }
        public CommandOutcomeContentV1 OutcomeContent { get; set; }
    }

    public interface ISentCommandMainInfoV1
    {
        string Id { get; set; }
        CommandFailureInfoV1 FailureInfo { get; set; }
        DateTime? RequestDate { get; set; }
        DateTime? ResponseDate { get; set; }
        CommandRequestContentV1 RequestContent { get; set; }
        CommandAnswerContentV1 ResponseContent { get; set; }
    }

    public interface ISentCommandInfoV1 : ISentCommandMainInfoV1
    {
        Guid? Ticket { get; set; }
        Guid? TicketGroup { get; set; }
        DateTime? OutcomeDate { get; set; }
        CommandOutcomeContentV1 OutcomeContent { get; set; }
    }
}
