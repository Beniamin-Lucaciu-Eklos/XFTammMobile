using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnTraceListener : TraceListener, ITrnDIDependent<Func<ITrnLogMessageBuilder>>
    {
        protected Func<ITrnLogMessageBuilder> _createLogMessageBuilder;

        protected TrnTraceListener()
        {
        }

        protected TrnTraceListener(string name)
            : base(name)
        {
        }

        public void Use(Lazy<Func<ITrnLogMessageBuilder>> dependency)
        {
            Use(dependency.Value);
        }

        public void Use(Func<ITrnLogMessageBuilder> dependency)
        {
            _createLogMessageBuilder = dependency;
        }

        public sealed override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
        {
            if (Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, null, null, data, null))
                return;

            base.TraceData(eventCache, source, eventType, id, data);

            TraceCore(new TrnTraceParameters(eventCache, source, eventType, id, null, null, data, null, null));
        }

        public sealed override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
        {
            if (Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, data))
                return;

            base.TraceData(eventCache, source, eventType, id, data);

            TraceCore(new TrnTraceParameters(eventCache, source, eventType, id, null, null, null, data, null));
        }

        public sealed override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id)
        {
            if (Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, null))
                return;

            base.TraceEvent(eventCache, source, eventType, id);

            TraceCore(new TrnTraceParameters(eventCache, source, eventType, id, null, null, null, null, null));
        }

        public sealed override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
        {
            if (Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, message, null, null, null))
                return;

            base.TraceEvent(eventCache, source, eventType, id, message);

            TraceCore(new TrnTraceParameters(eventCache, source, eventType, id, message, null, null, null, null));
        }

        public sealed override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
        {
            if (Filter is not null && !Filter.ShouldTrace(eventCache, source, eventType, id, format, args, null, null))
                return;

            base.TraceEvent(eventCache, source, eventType, id, format, args);

            TraceCore(new TrnTraceParameters(eventCache, source, eventType, id, format, args, null, null, null));
        }

        public sealed override void TraceTransfer(TraceEventCache eventCache, string source, int id, string message, Guid relatedActivityId)
        {
            if (Filter is not null && !Filter.ShouldTrace(eventCache, source, TraceEventType.Transfer, id, message, null, null, null))
                return;

            base.TraceTransfer(eventCache, source, id, message, relatedActivityId);

            TraceCore(new TrnTraceParameters(eventCache, source, TraceEventType.Transfer, id, message, null, null, null, relatedActivityId.ToString("N")));
        }

        protected abstract void TraceCore(TrnTraceParameters parameters);

        public override void Write(string message)
        {
        }

        public override void WriteLine(string message)
        {
        }

        public sealed override void Fail(string message)
        {
            base.Fail(message);

            FailCore(message, null);
        }

        public override void Fail(string message, string detailMessage)
        {
            base.Fail(message, detailMessage);

            FailCore(null, detailMessage);
        }

        protected virtual void FailCore(string message, string detailMessage)
        {
        }

        public sealed override void Flush()
        {
            base.Flush();

            FlushCore();
        }

        protected virtual void FlushCore()
        {
        }

        public sealed override void Close()
        {
            base.Close();

            CloseCore();
        }

        protected virtual void CloseCore()
        {
        }
    }
}