using System;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IMassiveWorkOrderRequestBaseInfoV1
    {
        /// <summary>
        /// Reference to external Work order (e.g. RETI Work Order Id)
        /// </summary>
        string ExternalId { get; set; }

        /// <summary>
        /// Execution mode, <see cref="MdmWorkOrderExecutionMode"/> for managed values 
        /// </summary>
        MdmWorkOrderExecutionMode? ExecutionMode { get; set; }

        /// <summary>
        /// Work order kind, <see cref="MdmWorkOrderCode"/> for managed values 
        /// </summary>
        string Code { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Requested Work order Start date
        /// </summary>
        DateTime? StartDate { get; set; }

        /// <summary>
        /// Work order deadline
        /// </summary>
        DateTime? DueDate { get; set; }

        /// <summary>
        /// Description of operator asking for Work order
        /// </summary>
        string OperatorDescription { get; set; }

        /// <summary>
        /// Code of Software making the request, <see cref="MdmErpCode"/> for managed values
        /// </summary>
        string ErpCode { get; set; }

        /// <summary>
        /// Specific content of request
        /// </summary>
        WorkOrderContentV1 Content { get; set; }
    }
}
