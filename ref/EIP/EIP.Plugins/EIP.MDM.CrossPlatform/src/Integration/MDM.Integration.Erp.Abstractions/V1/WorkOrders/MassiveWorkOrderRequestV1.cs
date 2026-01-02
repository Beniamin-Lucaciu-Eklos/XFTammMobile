using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Request of massive local or remote work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkOrderRequestV1 : IMassiveWorkOrderRequestBaseInfoV1
    {

        /// <summary>
        /// Reference to external Massive Work order (e.g. RETI Massive Work Order Id)
        /// </summary>
        public string ExternalId { get; set; }

        /// <summary>
        /// Linked massive work order Id: to be used to link multiple massive work orders
        /// </summary>
        public string LinkedId { get; set; }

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

        /// <summary>
        /// List of (main info) Work order
        /// </summary>
        public List<WorkOrderRequestMainInfoV1> WorkOrderRequests { get; set; }

        /// <summary>
        /// External company code (e.g. IDN for RETI)
        /// </summary>
        public string ExternalCompanyCode { get; set; }

    public static implicit operator List<WorkOrderRequestV1>(MassiveWorkOrderRequestV1 massiveRequest)
        {
            List<WorkOrderRequestV1> items = new List<WorkOrderRequestV1>();

            foreach (var requestMainInfo in massiveRequest.WorkOrderRequests)
            {
                items.Add(new WorkOrderRequestV1()
                {
                    RequestId = requestMainInfo.RequestId,
                    SupplyPointCode = requestMainInfo.SupplyPointCode,
                    DeviceSerialNumber = requestMainInfo.DeviceSerialNumber,
                    SupplyPointGroup = requestMainInfo.SupplyPointGroup,
                    WorkForceInfo = requestMainInfo.WorkForceInfo,
                });
            }

            items.ForEach(r =>
            {
                r.Code = massiveRequest.Code;
                r.Content = massiveRequest.Content;
                r.DueDate = massiveRequest.DueDate;
                r.ErpCode = massiveRequest.ErpCode;
                r.ExecutionMode = massiveRequest.ExecutionMode;
                r.ExternalCompanyCode = massiveRequest.ExternalCompanyCode;
                r.ExternalId = massiveRequest.ExternalId;
                r.OperatorDescription = massiveRequest.OperatorDescription;
                r.Service = massiveRequest.Service;
                r.StartDate = massiveRequest.StartDate;
            });

            return items;
        }

        public static implicit operator MassiveWorkOrderRequestBaseInfoV1(MassiveWorkOrderRequestV1 massiveRequest)
        {
            if (massiveRequest is null)
                return null;

            return new MassiveWorkOrderRequestBaseInfoV1
            {
                Code = massiveRequest.Code,
                Content = massiveRequest.Content,
                DueDate = massiveRequest.DueDate,
                ErpCode = massiveRequest.ErpCode,
                ExecutionMode = massiveRequest.ExecutionMode,
                ExternalId = massiveRequest.ExternalId,
                OperatorDescription = massiveRequest.OperatorDescription,
                Service = massiveRequest.Service,
                StartDate = massiveRequest.StartDate,
            };
        }
    }
}
