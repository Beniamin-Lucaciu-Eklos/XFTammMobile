using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileWorkOrderV1 : TammMobileWorkOrderReducedV1
    {
        public List<string> ActivityCodes { get; set; }

        public TammMobileWorkOrderDeviceV1 Device { get; set; }

        public TammMobileWorkOrderExecutionDataV1 ExecutionData { get; set; }

        public TammMobileWorkOrderDeviceV1 AdditionalDevice { get; set; }

        public TammMobileWorkOrderExecutionDataV1 AdditionalExecutionData { get; set; }
    }
}