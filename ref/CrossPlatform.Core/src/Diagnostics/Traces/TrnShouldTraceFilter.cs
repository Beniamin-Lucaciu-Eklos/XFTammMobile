using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public delegate bool TrnShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data);

    [ExcludeFromCodeCoverage]
    public class TrnShouldTraceFilter : TrnTraceFilter
    {
        private readonly TrnShouldTrace _shouldTrace;

        public TrnShouldTraceFilter(TrnShouldTrace shouldTrace)
        {
            _shouldTrace = shouldTrace;
        }

        public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
        {
            return _shouldTrace(cache, source, eventType, id, formatOrMessage, args, data1, data);
        }
    }
}
