using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;
using static System.FormattableString;

namespace Terranova.CrossPlatform.Core.Diagnostics.Test
{
    public class TrnTestTraceListener : TrnTraceListener
    {
        private readonly bool _threadSafe;
        private readonly Action<TrnTraceParameters> _hook;

        public TrnTestTraceListener(string name)
            : this(name, false, null, null, null)
        {
        }

        public TrnTestTraceListener(string name, Action<TrnTraceParameters> hook)
            : this(name, false, hook, null, null)
        {
        }

        public TrnTestTraceListener
        (
            string name, bool threadSafe, Action<TrnTraceParameters> hook,
            ManualResetEvent isBreakOnError, ManualResetEvent isBreakOnTag
        )
            : base(name)
        {
            _threadSafe = threadSafe;
            _hook = hook;

            IsBreakOnError = isBreakOnError ?? new ManualResetEvent(false);
            IsBreakOnTag = isBreakOnTag ?? new ManualResetEvent(false);

            AllowedActivityTags = new ConcurrentDictionary<string, string>();
        }

        public ConcurrentDictionary<string, string> AllowedActivityTags { get; private set; }

        public override bool IsThreadSafe => _threadSafe;

        protected virtual void Hook(TrnTraceParameters parameters)
        {
            _hook?.Invoke(parameters);

            if (IsBreakOnError.WaitOne(0))
            {
                if (parameters.EventType == TraceEventType.Error)
                {
                    Debug.WriteLine($"{parameters.FormatOrMessage}, {parameters.Args.ValueToString()}");
                    Debugger.Break();
                }
            }
            else if (IsBreakOnTag.WaitOne(0))
            {
                if (!parameters.FormatOrMessage.IsNullOrWhiteSpace())
                {
                    if (AllowedActivityTags.Count > 0 && AllowedActivityTags.Any(x => parameters.FormatOrMessage.Contains(x.Value)))
                    {
                        Debug.WriteLine($"{parameters.FormatOrMessage}, {parameters.Args.ValueToString()}");
                        Debugger.Break();
                    }
                }
            }
            else
                Debug.WriteLine($"{parameters.FormatOrMessage}, {parameters.Args.ValueToString()}");
        }

        protected override void TraceCore(TrnTraceParameters parameters)
        {
            Hook(parameters);
        }

        protected override void FailCore(string message, string detailMessage)
        {
            Hook(new TrnTraceParameters { EventType = TraceEventType.Critical, FormatOrMessage = $"{message} {detailMessage}" });
        }

        protected override void FlushCore()
        {
            Hook(new TrnTraceParameters { EventType = TraceEventType.Verbose, FormatOrMessage = nameof(FlushCore) });
        }

        protected override void CloseCore()
        {
            Hook(new TrnTraceParameters { EventType = TraceEventType.Verbose, FormatOrMessage = nameof(CloseCore) });
        }

        protected virtual string WriteToConsole(string message)
        {
            string logMessage;
            try
            {
                StringBuilder sbLogMessage = new StringBuilder();

                sbLogMessage.Append(Invariant($"{_createLogMessageBuilder().NormalizeDateTime(DateTime.Now)}"));

                sbLogMessage.Append(Invariant($" Thread:{Thread.CurrentThread.ManagedThreadId}"));

                Activity activity = Activity.Current;
                if (activity is not null)
                {
                    sbLogMessage.Append(Invariant($" Activity:{activity.Id}, {activity.OperationName}"));

                    if (activity.Tags.Count() > 0)
                    {
                        sbLogMessage.Append($"Baggage: {activity.Baggage.ValueToString()}");
                    }

                    if (activity.Tags.Count() > 0)
                    {
                        sbLogMessage.Append($"Baggage: {activity.Baggage.ValueToString()}");
                    }
                }

                sbLogMessage.AppendLine(Invariant($" {message}"));

                logMessage = _createLogMessageBuilder().NormalizeNewLineCharacters(sbLogMessage.ToString());
            }
            catch (Exception ex)
            {
                logMessage = $"Even logging fails with {ex.Message}{Environment.NewLine}{message}";
            }

            return logMessage;
        }

        public ManualResetEvent IsBreakOnError { get; }

        public ManualResetEvent IsBreakOnTag { get; }

        protected override void Dispose(bool disposing)
        {
            Hook(new TrnTraceParameters { EventType = TraceEventType.Verbose, FormatOrMessage = $"{nameof(Dispose)} {disposing}" });
        }
    }
}
