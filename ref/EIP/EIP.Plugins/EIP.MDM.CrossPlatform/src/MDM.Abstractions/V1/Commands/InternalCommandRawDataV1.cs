using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalCommandRawDataV1 : ITrnDto
    {
        public Guid HesTicket { get; set; }

        public Guid? HesTicketForGroup { get; set; }

        public DateTime? OutcomeDate { get; set; }

        public CommandOutcomeContentV1 OutcomeContent { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(HesTicket), HesTicket);
        }
    }
}
