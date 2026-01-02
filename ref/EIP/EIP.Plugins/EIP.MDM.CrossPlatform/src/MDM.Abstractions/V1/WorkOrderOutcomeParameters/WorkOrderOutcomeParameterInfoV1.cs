using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderOutcomeParameters
{
    /// <summary>
    /// Parameter informations of work order outcome
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WorkOrderOutcomeParameterInfoV1 : ITrnDto
    {
        /// <summary>
        /// Outcome parameter description
        /// </summary>
        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        /// <summary>
        /// Outcome parameter value (Erp value)
        /// </summary>
        [TrnMap(MdmProperty.Value)]
        public string Value { get; set; }

        /// <summary>
        /// Outcome parameter value (Work force value)
        /// </summary>
        [TrnMap(MdmProperty.WorkForceValue)]
        public string WorkForceValue { get; set; }
    }
}
