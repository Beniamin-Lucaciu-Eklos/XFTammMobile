using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Queueing;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Response for Command
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class CommandEnqueuingResponseV1 : ITrnDto
    {
        public string Id { get; set; }

        public MdmCommandRequestedStatus? Status { get; set; }

        public CommandFailureInfoV1 FailureInfo { get; set; }

        public DateTime? RequestSentDate { get; set; }

        public CommandRequestContentV1 RequestContent { get; set; }

        public QueueTextMessageV1 HesQueueMessage { get; set; }

        public DateTime? RequestAnswerDate { get; set; }

        public CommandAnswerContentV1 RequestAnswerContent { get; set; }

        public Guid? HesTicket { get; set; }

        public Guid? HesTicketForGroup { get; set; }

        public CommandOutcomeContentV1 OutcomeContent { get; set; }

        public DateTime? OutcomeDate { get; set; }

        public DateTime? ExecutionDate { get; set; }
    }
}
