using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Operators;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// A workforce order (web interface)
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebWorkForceOrderV1 : WorkForceOrderReducedV1
    {
        /// <summary>
        /// Request operator
        /// </summary>
        [TrnMap(MdmProperty.RequestOperator)]
        public OperatorMainInfoV1 RequestOperator { get; set; }

        /// <summary>
        /// Failure infos..
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public WorkOrderFailureInfoV1 FailureInfo { get; set; }

        /// <summary>
        /// work force result..
        /// </summary>
        [TrnMap(MdmProperty.WorkForceResult)]
        public TrnEnum<MdmWorkForceOrderPhaseResult> WorkForceResult { get; set; }

        /// <summary>
        /// Hes communication result..
        /// </summary>
        [TrnMap(MdmProperty.HesCommunicationResult)]
        public TrnEnum<MdmWorkForceOrderPhaseResult> HesCommunicationResult { get; set; }

        /// <summary>
        /// Operator assignment date
        /// </summary>
        [TrnMap(MdmProperty.OperatorAssignmentDate)]
        public DateTime? OperatorAssignmentDate { get; set; }

        /// <summary>
        /// Handheld download date
        /// </summary>
        [TrnMap(MdmProperty.HandheldDownloadDate)]
        public DateTime? HandheldDownloadDate { get; set; }

        /// <summary>
        /// WorkForce execution date
        /// </summary>
        [TrnMap(MdmProperty.WorkForceExecutionDate)]
        public DateTime? WorkForceExecutionDate { get; set; }

        /// <summary>
        /// Hes communication request date
        /// </summary>
        [TrnMap(MdmProperty.HesCommunicationRequestDate)]
        public DateTime? HesCommunicationRequestDate { get; set; }

        /// <summary>
        /// End date
        /// </summary>
        [TrnMap(MdmProperty.EndDate)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Work force order deadline
        /// </summary>
        [TrnMap(MdmProperty.DueDate)]
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Work force creation flag 
        /// </summary>
        public bool IsWorkForceRequest { get; set; }

        /// <summary>
        /// Request operator note
        /// </summary>
        [TrnMap(MdmProperty.RequestOperatorNote)]
        public string RequestOperatorNote { get; set; }

        /// <summary>
        /// Work force operator note
        /// </summary>
        [TrnMap(MdmProperty.WorkForceOperatorNote)]
        public string WorkForceOperatorNote { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(LinkedExternalId), LinkedExternalId)
                .Add(nameof(RequestOperator), RequestOperator)
                .AddIf(() => nameof(FailureInfo), FailureInfo?.Code)
                .AddIf(() => nameof(WorkForceResult), WorkForceResult?.Value)
                .AddIf(() => nameof(HesCommunicationResult), HesCommunicationResult?.Value)
                .Add(nameof(OperatorAssignmentDate), OperatorAssignmentDate)
                .Add(nameof(HandheldDownloadDate), HandheldDownloadDate)
                .Add(nameof(WorkForceExecutionDate), WorkForceExecutionDate)
                .Add(nameof(HesCommunicationRequestDate), HesCommunicationRequestDate)
                .Add(nameof(EndDate), EndDate);
        }
    }
}