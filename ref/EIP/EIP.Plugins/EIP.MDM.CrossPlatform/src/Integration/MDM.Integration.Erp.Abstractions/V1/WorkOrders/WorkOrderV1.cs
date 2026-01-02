using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A Work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderV1 : WorkOrderReducedV1
    {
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
        /// Specific content of request
        /// </summary>
        [TrnMap(MdmProperty.Content)]
        public WorkOrderContentV1 Content { get; set; }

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
        /// Differences on the main parameters, for example between mobile data outcome and erp data outcome 
        /// </summary>
        [TrnMap(MdmProperty.Difference)]
        public string Difference { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
               .Add(nameof(ExternalId), ExternalId)
               .Add(nameof(Code), Code)
               .Add(nameof(ExternalActivityCode), ExternalActivityCode)
               .AddIf(() => nameof(StartDate), StartDate)
               .AddIf(() => nameof(DueDate), DueDate)
               .Add(nameof(SupplyPointCode), SupplyPointCode)
               .Add(nameof(DeviceSerialNumber), DeviceSerialNumber)
               .Add(nameof(ErpCode), ErpCode)
               .Add(nameof(OperatorDescription), OperatorDescription);
        }
    }
}