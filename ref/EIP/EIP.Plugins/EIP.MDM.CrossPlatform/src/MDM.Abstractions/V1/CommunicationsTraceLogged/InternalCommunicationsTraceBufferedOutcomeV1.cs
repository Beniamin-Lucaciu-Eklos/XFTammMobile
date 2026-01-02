using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    [ExcludeFromCodeCoverage]
    public class InternalCommunicationsTraceBufferedOutcomeV1
    {
        public bool Outcome { get; }

        public bool OutcomeFalseForNotEnabled { get; }

        public bool OutcomeFalseForException { get; }

        public InternalCommunicationsTraceBufferedV1 InternalCommunicationsTraceBuffered { get; }

        public InternalCommunicationsTraceBufferedOutcomeV1(InternalCommunicationsTraceBufferedV1 internalCommunicationsTraceBuffered, bool outcome, bool outcomeFalseForNotEnabled, bool outcomeFalseForException) 
        {
            Outcome = outcome;
            OutcomeFalseForNotEnabled = outcomeFalseForNotEnabled;
            OutcomeFalseForException = outcomeFalseForException;
            InternalCommunicationsTraceBuffered = internalCommunicationsTraceBuffered;
        }
    }
}
