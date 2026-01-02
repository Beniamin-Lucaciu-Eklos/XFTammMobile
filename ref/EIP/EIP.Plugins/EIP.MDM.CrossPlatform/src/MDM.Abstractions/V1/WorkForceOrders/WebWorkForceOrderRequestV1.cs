using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// Updating's request for Work force order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkForceOrderRequestV1 : ITrnDto
    {
        /// <summary>
        /// Work order Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// device serial number
        /// </summary>
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// work force operator id
        /// </summary>
        public string WorkForceOperatorId { get; set; }

        /// <summary>
        /// Company id
        /// </summary>
        public string CompanyId { get; set; }

        /// <summary>
        /// work order content
        /// </summary>
        public WorkOrderContentV1 Content { get; set; }

        /// <summary>
        /// Creation strategy, <see cref="MdmWorkForceOrderCreationStrategy"/> for managed values 
        /// </summary>
        public MdmWorkForceOrderCreationStrategy? CreationStrategy { get; set; }


        /// <summary>
        /// Work force order deadline
        /// </summary>
        public DateTime? DueDate { get; set; }


        /// <summary>
        /// Request operator note
        /// </summary>
        public string RequestOperatorNote { get; set; }

        public static implicit operator WorkOrderRequestBaseInfoV1(WebWorkForceOrderRequestV1 wfor)
        {
            if (wfor == null)
                return null;

            return new WorkOrderRequestBaseInfoV1
            {
                Code = wfor.Code,
                Content = wfor.Content,
                DeviceSerialNumber = wfor.DeviceSerialNumber,
                ExecutionMode = MdmWorkOrderExecutionMode.WorkForce,
                Service = wfor.Service,
                SupplyPointCode = wfor.SupplyPointCode,
            };
        }
    }
}
