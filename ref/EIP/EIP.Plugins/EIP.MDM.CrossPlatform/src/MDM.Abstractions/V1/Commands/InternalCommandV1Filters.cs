using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    [ExcludeFromCodeCoverage]
    public class InternalCommandV1Filters : ITrnFilters
    {
        public TrnStringFilter Id { get; set; }

        public TrnStringFilter WorkOrderId { get; set; }

        public TrnStringFilter WorkOrderRequestId { get; set; }

        public TrnStringFilter SupplyPointCode { get; set; }

        public TrnStringFilter DeviceSerialNumber { get; set; }

        public TrnEnumFilter<MdmServiceKind> Service { get; set; }

        public TrnStringArrayFilter Code { get; set; }

        public TrnStringArrayFilter HesTicket { get; set; }

        public TrnEnumArrayFilter<MdmCommandStatus> Status { get; set; }

        public TrnDateTimeFilter RequestDate { get; set; }

        public TrnDateTimeFilter AnswerDate { get; set; }

        public TrnDateTimeFilter ExecutionDate { get; set; }
    }
}
