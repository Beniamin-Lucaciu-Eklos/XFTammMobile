using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    public interface IInternalCommunicationsTraceBufferedAdditionalContentV1
    {
        string Outcome { get; set; }
        string ErrorMessage { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceBufferedAdditionalContentForQueueTechnologyV1 : IInternalCommunicationsTraceBufferedAdditionalContentV1
    {
        public string Outcome { get; set; }
        public string ErrorMessage { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Outcome), Outcome)
                .Add(nameof(ErrorMessage), ErrorMessage);
        }
    }

    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceBufferedAdditionalContentForWebServiceTechnologyV1 : IInternalCommunicationsTraceBufferedAdditionalContentV1
    {
        public string Outcome { get; set; }
        public string ErrorMessage { get; set; }
        public string RawResponse { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Outcome), Outcome)
                .Add(nameof(RawResponse), RawResponse)
                .Add(nameof(ErrorMessage), ErrorMessage);
        }
    }
}
