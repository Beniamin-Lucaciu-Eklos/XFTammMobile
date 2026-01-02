using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileWorkOrderExecutionDataV1
    {
        public TammMobileWorkOrderProgrammingParametersV1 ProgrammingParameters { get; set; }

        public TammMobileWorkOrderReadingParametersV1 ReadingParameters { get; set; }

        public string ExecutionStrategyCode { get; set; }
    }
}
