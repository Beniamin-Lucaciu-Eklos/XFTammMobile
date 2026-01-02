using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A Work order (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkOrderV1 : IWebWorkOrderInfoV1
    {
        /// <summary>
        /// Work order identifier
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Request Id, chosen by caller, should be unique
        /// </summary>
        [TrnMap(MdmProperty.RequestId)]
        public string RequestId { get; set; }

        /// <summary>
        /// Reference to external Work order
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Requested start date
        /// </summary>
        [TrnMap(MdmProperty.RequestedStartDate)]
        public DateTime? RequestedStartDate { get; set; }

        /// <summary>
        /// End date
        /// </summary>
        [TrnMap(MdmProperty.EndDate)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmWorkOrderStatus> Status { get; set; }

        /// <summary>
        /// Failure infos..
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public WorkOrderFailureInfoV1 FailureInfo { get; set; }

        /// <summary>
        /// Campaign identifier
        /// </summary>
        [TrnMap(MdmProperty.MassiveWorkOrderId)]
        public string MassiveWorkOrderId { get; set; }

        /// <summary>
        /// Linked work order Id: to be used when a work force work order is requested following a failed remote work order
        /// </summary>
        [TrnMap(MdmProperty.LinkedId)]
        public string LinkedId { get; set; }

        /// <summary>
        /// Reference to external Work Order Type (e.g. Erp Work order type)
        /// </summary>
        [TrnMap(MdmProperty.ExternalActivityCode)]
        public string ExternalActivityCode { get; set; }

        /// <summary>
        /// Execution mode, <see cref="MdmWorkOrderExecutionMode"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.ExecutionMode)]
        public TrnEnum<MdmWorkOrderExecutionMode> ExecutionMode { get; set; }

        /// <summary>
        /// Work order kind, <see cref="MdmWorkOrderCode"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// Work order kind, localized description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Supply point id
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointId)]
        public string SupplyPointId { get; set; }

        /// <summary>
        /// Supply point code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Device serial id
        /// </summary>
        [TrnMap(MdmProperty.DeviceId)]
        public string DeviceId { get; set; }

        /// <summary>
        /// Device serial number
        /// </summary>
        [TrnMap(MdmProperty.DeviceSerialNumber)]
        public string DeviceSerialNumber { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Requested Work order Start date
        /// </summary>
        [TrnMap(MdmProperty.StartDate)]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Work order deadline
        /// </summary>
        [TrnMap(MdmProperty.DueDate)]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Description of operator asking for Work order
        /// </summary>
        [TrnMap(MdmProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

        /// <summary>
        /// External company code (e.g. IDN for RETI)
        /// </summary>
        [TrnMap(MdmProperty.ExternalCompanyCode)]
        public string ExternalCompanyCode { get; set; }

        /// <summary>
        /// Code of Software making the request, <see cref="MdmErpCode"/> for managed values
        /// </summary>
        [TrnMap(MdmProperty.ErpCode)]
        public string ErpCode { get; set; }

        /// <summary>
        /// Code of Software making the request, localized resource
        /// </summary>
        [TrnMap(MdmProperty.ErpDescription)]
        public string ErpDescription { get; set; }

        /// <summary>
        /// Company 
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Main info of work order macro-phases 
        /// </summary>
        [TrnMap(MdmProperty.MacroPhases)]
        public List<WorkOrderMacroPhaseV1> MacroPhases { get; set; }

        /// <summary>
        /// Last work order log
        /// </summary>
        [TrnMap(MdmProperty.LastWorkOrderLog)]
        public WorkOrderLogV1 LastWorkOrderLog { get; set; }

        /// <summary>
        /// Work order duration
        /// </summary>
        [TrnMap(MdmProperty.Duration)]
        public TimeSpan? Duration { get; set; }

        //TODO [CR] utilizzare OVHelper per eseguire toString nel formato Nome:Valore,....Essenziale che il Nome sia l'MdmProperty
        public override string ToString()
        {
            return $"Id: {Id}, RequestId: {RequestId}, ExternalId: {ExternalId}, Code: {Code}, ExternalActivityCode: {ExternalActivityCode}, StartDate: {StartDate}, DueDate: {DueDate}, SupplyPointCode: {SupplyPointCode}, DeviceSerialNumber: {DeviceSerialNumber}, ErpCode: {ErpCode}, OperatorDescription: {OperatorDescription}";
        }
    }
}