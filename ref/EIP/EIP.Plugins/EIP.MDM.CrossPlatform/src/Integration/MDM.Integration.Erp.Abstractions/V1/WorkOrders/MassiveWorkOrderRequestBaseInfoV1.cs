using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    [ExcludeFromCodeCoverage]
    public class MassiveWorkOrderRequestBaseInfoV1 : IMassiveWorkOrderRequestBaseInfoV1
    {
        /// <summary>
        /// Reference to external Work order (e.g. RETI Work Order Id)
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Execution mode, <see cref="MdmWorkOrderExecutionMode"/> for managed values 
        /// </summary>
        public MdmWorkOrderExecutionMode? ExecutionMode { get; set; }

        /// <summary>
        /// Work order kind, <see cref="MdmWorkOrderCode"/> for managed values 
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Requested Work order Start date
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Work order deadline
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Description of operator asking for Work order
        /// </summary>
        public string OperatorDescription { get; set; }

        /// <summary>
        /// Code of Software making the request, <see cref="MdmErpCode"/> for managed values
        /// </summary>
        public string ErpCode { get; set; }

        /// <summary>
        /// Specific content of request
        /// </summary>
        public WorkOrderContentV1 Content { get; set; }
    }
}
