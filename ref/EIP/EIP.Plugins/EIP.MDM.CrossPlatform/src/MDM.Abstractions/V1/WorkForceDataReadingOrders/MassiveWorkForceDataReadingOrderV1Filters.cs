using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkForceDataReadingOrderV1Filters : ITrnFilters
    {
        public TrnStringFilter Id { get; set; }

        public TrnStringFilter ExternalId { get; set; }

        public TrnStringFilter ExternalCode { get; set; }

        public TrnEnumFilter<MdmServiceKind> Service { get; set; }

        public TrnDateTimeFilter CreationDate { get; set; }

        public TrnEnumArrayFilter<MdmMassiveWorkForceDataReadingOrderStatus> Status { get; set; }

        public TrnStringFilter WorkForceOperatorId { get; set; }

        public TrnDateTimeFilter DueDate { get; set; }

        public TrnStringArrayFilter CompanyId { get; set; }

        public TrnDateTimeFilter WorkForceExecutionDate { get; set; }

        public TrnStringFilter WorkForceOperatorNote { get; set; }

        public TrnStringFilter RequestOperatorNote { get; set; }
    }
}
