using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    /// <summary>
    /// Massive local or remote work order
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkOrderV1 : ITrnDto
    {
        /// <summary>
        /// Resource Id.
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Reference to external massive work order
        /// </summary>
        [TrnMap(MdmProperty.ExternalId)]
        public string ExternalId { get; set; }

        /// <summary>
        /// Id of linked massive work order 
        /// </summary>
        [TrnMap(MdmProperty.LinkedId)]
        public string LinkedId { get; set; }

        /// <summary>
        /// Service, <see cref="MdmServiceKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public MdmServiceKind? Service { get; set; }

        /// <summary>
        /// Requested start date
        /// </summary>
        [TrnMap(MdmProperty.RequestedStartDate)]
        public DateTime? RequestedStartDate { get; set; }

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
        /// Description of operator asking for Work order
        /// </summary>
        [TrnMap(MdmProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [TrnMap(MdmProperty.CreationDate)]
        public DateTime? CreationDate { get; set; }

        /// <summary>
        /// Update Date
        /// </summary>       
        [TrnMap(MdmProperty.UpdateDate)]
        public DateTime? UpdateDate { get; set; }

        /// <summary>
        /// Number of involved supply points
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointsInvolvedCounter)]
        public int? SupplyPointsInvolvedCounter { get; set; }

        /// <summary>
        /// Number of ended work orders
        /// </summary>
        [TrnMap(MdmProperty.EndedWorkOrdersCounter)]
        public int? EndedWorkOrdersCounter { get; set; }

        /// <summary>
        /// Percentage of ended work orders
        /// </summary>>
        [TrnMap(MdmProperty.EndedWorkOrdersPercentage)]
        public double? EndedWorkOrdersPercentage { get; set; }

        /// <summary>
        /// Number of successfully completed work orders
        /// </summary>
        [TrnMap(MdmProperty.CompletedWorkOrdersCounter)]
        public int? CompletedWorkOrdersCounter { get; set; }

        /// <summary>
        /// Percentage of successfully completed work orders
        /// </summary>
        [TrnMap(MdmProperty.CompletedWorkOrdersPercentage)]
        public double? CompletedWorkOrdersPercentage { get; set; }

        /// <summary>
        /// Number of failed work orders
        /// </summary>
        [TrnMap(MdmProperty.FailedWorkOrdersCounter)]
        public int? FailedWorkOrdersCounter { get; set; }

        /// <summary>
        /// Percentage of failed work orders
        /// </summary>
        [TrnMap(MdmProperty.FailedWorkOrdersPercentage)]
        public double? FailedWorkOrdersPercentage { get; set; }

        /// <summary>
        /// Main info of work order macro-phases 
        /// </summary>
        [TrnMap(MdmProperty.MacroPhases)]
        public List<MassiveWorkOrderMacroPhaseV1> MacroPhases { get; set; }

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
        /// External company code (e.g. IDN for RETI)
        /// </summary>
        [TrnMap(MdmProperty.ExternalCompanyCode)]
        public string ExternalCompanyCode { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmMassiveWorkOrderStatus> Status { get; set; }
    }
}
