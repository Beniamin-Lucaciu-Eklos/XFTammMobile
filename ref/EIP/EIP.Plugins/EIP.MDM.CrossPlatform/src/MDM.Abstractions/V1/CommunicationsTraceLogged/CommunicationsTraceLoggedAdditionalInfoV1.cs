using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    /// <summary>
    /// Specialized info of a communications trace logged base class
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommunicationsTraceLoggedAdditionalInfoV1
    {
        public string Outcome { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Specialized info of a communications trace logged base class for queue technology
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommunicationsTraceLoggedAdditionalInfoForQueueTechnologyV1 : CommunicationsTraceLoggedAdditionalInfoV1
    {
    }

    /// <summary>
    /// Specialized info of a communications trace logged base class for web service technology
    /// </summary>
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class CommunicationsTraceLoggedAdditionalInfoForWebServiceTechnologyV1 : CommunicationsTraceLoggedAdditionalInfoV1
    {
        public string RawResponse { get; set; }
    }
}
