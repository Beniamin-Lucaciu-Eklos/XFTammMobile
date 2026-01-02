using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A Work order macro-phase
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderMacroPhaseV1 : ITrnDto
    {
        /// <summary>
        /// Kind of macro-phase , <see cref="MdmWorkOrderMacroPhaseKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmWorkOrderMacroPhaseKind> Kind { get; set; }

        /// <summary>
        /// Status of macro-phase, <see cref="MdmWorkOrderMacroPhaseStatus"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmWorkOrderMacroPhaseStatus> Status { get; set; }
    }
}
