using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebAlarmFurtherInfoV1 : ITrnDto
    {
        /// <summary>
        /// Details
        /// </summary>
        [TrnMap(MdmProperty.Details)]
        public string Details { get; set; }
    }
}