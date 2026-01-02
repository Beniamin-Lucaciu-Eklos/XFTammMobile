using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Work Orders log
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderLogV1 : ITrnDto
    {
        /// <summary>
        /// Id of associated Work Order
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Id of associated Work Order
        /// </summary>
        [TrnMap(MdmProperty.WorkOrderId)]
        public string WorkOrderId { get; set; }

        /// <summary>
        /// Macro-phase
        /// </summary>
        [TrnMap(MdmProperty.MacroPhase)]
        public TrnEnum<MdmWorkOrderMacroPhaseKind> MacroPhase { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Activity start
        /// </summary>
        [TrnMap(MdmProperty.StartDate)]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Activity end
        /// </summary>
        [TrnMap(MdmProperty.EndDate)]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Source software code (see <see cref="MdmWorkOrderSoftwareCode"/>)
        /// </summary>
        [TrnMap(MdmProperty.SourceCode)]
        public string SourceCode { get; set; }

        /// <summary>
        /// Source software code (see <see cref="MdmWorkOrderSoftwareCode"/>)
        /// </summary>
        [TrnMap(MdmProperty.TargetCode)]
        public string TargetCode { get; set; }

        /// <summary>
        /// Source software code description
        /// </summary>
        [TrnMap(MdmProperty.SourceDescription)]
        public string SourceDescription { get; set; }

        /// <summary>
        /// Target software code description
        /// </summary>
        [TrnMap(MdmProperty.TargetDescription)]
        public string TargetDescription { get; set; }

        /// <summary>
        /// Outcome of activity
        /// </summary>
        [TrnMap(MdmProperty.Outcome)]
        public bool Outcome { get; set; }

        /// <summary>
        /// Failure outcome details
        /// </summary>
        [TrnMap(MdmProperty.FailureInfo)]
        public FailureInfoV1 FailureInfo { get; set; }
    }
}
