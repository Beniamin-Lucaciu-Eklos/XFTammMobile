using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [ExcludeFromCodeCoverage]
    public class WfmWorkForceDataReadingOrderOutcomeV1
    {
        public string Id { get; set; }
        public ReadingRawDataV1 Reading { get; set; }
        public string OutcomeRawContent { get; set; }
    }
}
