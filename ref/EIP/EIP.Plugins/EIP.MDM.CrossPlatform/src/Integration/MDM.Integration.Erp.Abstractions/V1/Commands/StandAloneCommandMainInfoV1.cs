using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Main info of stand-alone command
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class StandAloneCommandMainInfoV1 : ITrnDto
    {
        /// <summary>
        /// Command identifier
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Request Id, chosen by caller
        /// </summary>
        [TrnMap(MdmProperty.RequestId)]
        public string RequestId { get; set; }
    }
}
