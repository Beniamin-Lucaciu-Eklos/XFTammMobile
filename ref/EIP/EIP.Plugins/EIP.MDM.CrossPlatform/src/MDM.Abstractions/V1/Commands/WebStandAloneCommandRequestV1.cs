using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    /// <summary>
    /// Web request of stand-alone command
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class WebStandAloneCommandRequestV1 : StandAloneCommandRequestV1
    {
        /// <summary>
        /// Company Id
        /// </summary>
        public string CompanyId { get; set; }
    }
}
