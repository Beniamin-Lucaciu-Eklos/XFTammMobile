using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// Filters for Work order logs
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderLogV1Filters : ITrnFilters
    {
        public TrnEnumFilter<MdmWorkOrderMacroPhaseKind> MacroPhase { get; set; }

        public TrnStringFilter SourceCode { get; set; }

        public TrnStringFilter TargetCode { get; set; }
    }
}
