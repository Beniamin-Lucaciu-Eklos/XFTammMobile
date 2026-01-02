using System;
using System.Diagnostics;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnTraceSource
    {
        TraceListenerCollection Listeners { get; }
        string Name { get; }
        SourceSwitch Switch { get; }

        void Close();
        void Flush();
        string ToString();
        void TraceData(TraceEventType eventType, int id, object data);
        void TraceData(TraceEventType eventType, int id, params object[] data);
        void TraceEvent(TraceEventType eventType, int id);
        void TraceEvent(TraceEventType eventType, int id, string message);
        void TraceEvent(TraceEventType eventType, int id, string format, params object[] args);
        void TraceInformation(string message);
        void TraceInformation(string format, params object[] args);
        void TraceTransfer(int id, string message, Guid relatedActivityId);
    }
}