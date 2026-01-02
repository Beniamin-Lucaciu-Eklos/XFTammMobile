using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [ExcludeFromCodeCoverage]
    public class WfmMassiveWorkForceDataReadingOrderFinalizeActionContentV1
    {
        public List<WfmWorkForceDataReadingOrderOutcomeV1> Outcomes { get; set; }
        public bool IsLastDataBlock { get; set; }
    }
}
