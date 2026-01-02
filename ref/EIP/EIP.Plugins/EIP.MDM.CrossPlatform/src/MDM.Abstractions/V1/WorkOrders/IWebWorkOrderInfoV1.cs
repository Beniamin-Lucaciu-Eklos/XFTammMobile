using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public interface IWebWorkOrderInfoV1 : IWorkOrderMainInfoV1
    {
        DateTime? CreationDate { get; set; }
        DateTime? RequestedStartDate { get; set; }
        DateTime? EndDate { get; set; }
        TrnEnum<MdmWorkOrderStatus> Status { get; set; }
        WorkOrderFailureInfoV1 FailureInfo { get; set; }
        string MassiveWorkOrderId { get; set; }
        string LinkedId { get; set; }
        string ExternalActivityCode { get; set; }
        TrnEnum<MdmWorkOrderExecutionMode> ExecutionMode { get; set; }
        string Code { get; set; }
        string Description { get; set; }
        string SupplyPointId { get; set; }
        string SupplyPointCode { get; set; }
        string DeviceId { get; set; }
        string DeviceSerialNumber { get; set; }
        TrnEnum<MdmServiceKind> Service { get; set; }
        DateTime? StartDate { get; set; }
        DateTime? DueDate { get; set; }
        string OperatorDescription { get; set; }
        string ExternalCompanyCode { get; set; }
        string ErpCode { get; set; }
        string ErpDescription { get; set; }
        CompanyMainInfoV1 Company { get; set; }
        WorkOrderLogV1 LastWorkOrderLog { get; set; }
        TimeSpan? Duration { get; set; }
    }
}