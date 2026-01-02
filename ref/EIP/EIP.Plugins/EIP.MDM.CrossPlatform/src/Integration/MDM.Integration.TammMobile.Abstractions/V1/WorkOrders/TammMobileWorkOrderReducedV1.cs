using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class TammMobileWorkOrderReducedV1 : ITrnDto
    {
        public string Id { get; set; }

        public string CompanyId { get; set; }

        public string ExternalCompanyCode { get; set; }

        public string ExternalId { get; set; }

        public string ExternalActivityCode { get; set; }

        public string Code { get; set; }

        public string SupplyPointCode { get; set; }

        public MdmServiceKind? Service { get; set; }
    }
}
