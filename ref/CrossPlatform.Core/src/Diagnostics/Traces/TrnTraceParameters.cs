using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnTraceParameters
    {
        public TrnTraceParameters()
        {
        }

        public TrnTraceParameters(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
        {
            EventCache = eventCache;
            Source = source;
            EventType = eventType;
            Id = id;
            Data1 = data;
        }

        public TrnTraceParameters(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
        {
            EventCache = eventCache;
            Source = source;
            EventType = eventType;
            Id = id;
            Data = data;
        }

        public TrnTraceParameters(TraceEventCache eventCache, string source, TraceEventType eventType, int id)
        {
            EventCache = eventCache;
            Source = source;
            EventType = eventType;
            Id = id;
        }

        public TrnTraceParameters(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
        {
            EventCache = eventCache;
            Source = source;
            EventType = eventType;
            Id = id;
            FormatOrMessage = message;
        }

        public TrnTraceParameters(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
        {
            EventCache = eventCache;
            Source = source;
            EventType = eventType;
            Id = id;
            FormatOrMessage = format;
            Args = args;
        }

        public TrnTraceParameters(TraceEventCache eventCache, string source, int id, string message, string relatedActivityId)
        {
            EventCache = eventCache;
            Source = source;
            EventType = TraceEventType.Transfer;
            Id = id;
            FormatOrMessage = message;
            RelatedActivityId = relatedActivityId;
        }

        public TraceEventCache EventCache { get; set; }

        public string Source { get; set; }

        public TraceEventType EventType { get; set; }

        public int Id { get; set; }

        public string FormatOrMessage { get; set; }

        public object[] Args { get; set; }

        public object Data1 { get; set; }

        public object[] Data { get; set; }

        public string RelatedActivityId { get; set; }
    }
}
