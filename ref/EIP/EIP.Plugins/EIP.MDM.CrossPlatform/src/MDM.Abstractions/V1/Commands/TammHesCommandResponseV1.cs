using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class TammHesCommandResponseV1
    {
        public Guid Ticket { get; set; }

        public int ErrorCode { get; set; }

        public string ErrorDescription { get; set; }

        public DateTime? ExecutionDate { get; set; }

        public string Raw { get; set; }
    }
}
