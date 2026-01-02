using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class RemovalContent
    {
        public MeterStatus? MeterStatusAfterRemoval { get; set; }

        public string RemovalCause { get; set; }

        public List<ExecutedReadingV1> Readings { get; set; }
    }
}
