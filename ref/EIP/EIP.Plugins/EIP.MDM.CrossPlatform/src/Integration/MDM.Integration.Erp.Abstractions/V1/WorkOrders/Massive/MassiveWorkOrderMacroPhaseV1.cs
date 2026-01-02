using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    /// <summary>
    /// A massive work order macro-phase
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveWorkOrderMacroPhaseV1 : ITrnDto
    {
        /// <summary>
        /// Kind of macro-phase , <see cref="MdmWorkOrderMacroPhaseKind"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<MdmWorkOrderMacroPhaseKind> Kind { get; set; }

        /// <summary>
        /// Status List 
        /// </summary>
        [TrnMap(MdmProperty.StatusList)]
        public List<MassiveDetailWorkOrderMacroPhaseV1> StatusList { get; set; }
    }

    /// <summary>
    /// A massive work order macro-phase detail
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class MassiveDetailWorkOrderMacroPhaseV1 : ITrnDto
    {
        /// <summary>
        /// Status of macro-phase, <see cref="MdmWorkOrderMacroPhaseStatus"/> for managed values 
        /// </summary>
        [TrnMap(MdmProperty.Status)]
        public TrnEnum<MdmWorkOrderMacroPhaseStatus> Status { get; set; }

        /// <summary>
        /// Number of involved supply points 
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointsInvolvedCounter)]
        public int? SupplyPointsInvolvedCounter { get; set; }

        /// <summary>
        /// Percentage of involved supply points
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointsInvolvedPercentage)]
        public double? SupplyPointsInvolvedPercentage { get; set; }
    }
}
