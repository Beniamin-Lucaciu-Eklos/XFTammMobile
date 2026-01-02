using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [ExcludeFromCodeCoverage]
    public class MassiveWorkForceDataReadingOrderRequestV1 : MassiveWorkForceDataReadingOrderRequestBaseInfoV1
    {
        public string ExternalCompanyCode { get; set; }

        public string WorkForceOperatorEmail { get; set; }

        public string RequestOperatorEmail { get; set; }

        public List<WorkForceDataReadingOrderRequestV1> WorkForceOrderRequests { get; set; }
    }
}