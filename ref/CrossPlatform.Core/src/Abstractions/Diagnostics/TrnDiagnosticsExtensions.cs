using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public static class TrnDiagnosticsExtensions
    {
        public static TrnTelemData ToTelemData(this string tag)
        {
            return new TrnTelemData(tag, tag);
        }

        public static IEnumerable<TrnTelemData> ToTelemData(this IEnumerable<string> tags)
        {
            return tags.SelectNotNull(tag => new TrnTelemData(tag, tag));
        }

        private static readonly Dictionary<TraceEventType, SourceLevels> _eventTypeSourceLevelsMap = new Dictionary<TraceEventType, SourceLevels>
        {
            {TraceEventType.Critical, SourceLevels.Critical},
            {TraceEventType.Error, SourceLevels.Error},
            {TraceEventType.Warning, SourceLevels.Warning},
            {TraceEventType.Information, SourceLevels.Information},
            {TraceEventType.Verbose, SourceLevels.Verbose},
            {TraceEventType.Start , SourceLevels.ActivityTracing},
            {TraceEventType.Stop , SourceLevels.ActivityTracing},
            {TraceEventType.Suspend , SourceLevels.ActivityTracing},
            {TraceEventType.Resume , SourceLevels.ActivityTracing},
            {TraceEventType.Transfer , SourceLevels.ActivityTracing}
        };

        public static SourceLevels ToSourceLevels(this TraceEventType eventType)
        {
            return _eventTypeSourceLevelsMap.ContainsKey(eventType)
                ? _eventTypeSourceLevelsMap[eventType]
                : SourceLevels.Off;
        }

        public static TraceEventType ToTraceEventType(this SourceLevels sourceLevels)
        {
            TraceEventType eventType = _eventTypeSourceLevelsMap.FirstOrDefault(x => x.Value.HasFlag(sourceLevels)).Key;
            return eventType.HasDefinedValue() ? eventType : TraceEventType.Error;
        }
    }
}