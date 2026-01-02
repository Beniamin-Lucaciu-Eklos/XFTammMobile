using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A specific Work order request for Wfm to be performed in local
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class WfmWorkOrderRequestV1 : ITrnDto
    {
        /// <summary>
        /// Request Id, chosen by caller, should be unique
        /// </summary>
        public string RequestId { get; set; }

        /// <summary>
        ///  Reference to external Work order (e.g. RETI Work Order code)
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Reference to external Work Order Type (e.g. RETI Work order type)
        /// </summary>
        public string ExternalActivityCode { get; set; }

        /// <summary>
        /// Work order kind, <see cref="MdmWorkOrderCode"/> for managed codes 
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Description of operator asking for Work order
        /// </summary>
        public string OperatorDescription { get; set; }

        /// <summary>
        /// External company code (e.g. IDN for RETI)
        /// </summary>
        public string ExternalCompanyCode { get; set; }

        /// <summary>
        /// Work order specific content
        /// </summary>
        public WorkOrderContentV1 Content { get; set; }

        public static implicit operator WorkOrderRequestV1(WfmWorkOrderRequestV1 wfRequest)
        {
            return new WorkOrderRequestV1()
            {
                Code = wfRequest.Code,
                RequestId = wfRequest.RequestId,
                ExternalId = wfRequest.ExternalId,
                ExternalActivityCode = wfRequest.ExternalActivityCode,
                DeviceSerialNumber = wfRequest.DeviceSerialNumber,
                SupplyPointCode = wfRequest.SupplyPointCode,
                Service = wfRequest.Service,
                OperatorDescription = wfRequest.OperatorDescription,
                ExternalCompanyCode = wfRequest.ExternalCompanyCode,
                ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                Content = wfRequest.Content
            };
        }
    }
}
