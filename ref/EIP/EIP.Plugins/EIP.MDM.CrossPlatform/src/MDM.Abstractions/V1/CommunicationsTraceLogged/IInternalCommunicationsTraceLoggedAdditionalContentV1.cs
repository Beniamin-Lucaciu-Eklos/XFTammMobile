using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    public interface IInternalCommunicationsTraceLoggedAdditionalContentV1
    {
        string Outcome { get; set; }
        string ErrorMessage { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceLoggedAdditionalContentForQueueTechnologyV1 : IInternalCommunicationsTraceLoggedAdditionalContentV1
    {
        public string Outcome { get; set; }
        public string ErrorMessage { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceLoggedAdditionalContentForWebServiceTechnologyV1 : IInternalCommunicationsTraceLoggedAdditionalContentV1
    {
        public string Outcome { get; set; }
        public string ErrorMessage { get; set; }
        public string RawResponse { get; set; }
    }
}
