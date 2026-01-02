#if NET472
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using TUFramework.Logging;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF
{
    [ExcludeFromCodeCoverage]
    public class TrnTUFLogListener : TrnLogListener
    {
        public TrnTUFLogListener()
            : base(nameof(LoggerManager))
        {
        }

        protected override void OnTraceCore(TrnTraceParameters parameters)
        {
            switch (parameters.EventType)
            {
                case TraceEventType.Error:
                    LoggerManager.Error(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Warning:
                    LoggerManager.Warn(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Information:
                    LoggerManager.Info(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Verbose:
                    LoggerManager.Trace(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Start:
                case TraceEventType.Stop:
                case TraceEventType.Suspend:
                case TraceEventType.Resume:
                case TraceEventType.Transfer:
                    LoggerManager.Trace(parameters.FormatOrMessage, parameters.Args);
                    break;

                default:
                    LoggerManager.Trace(parameters.FormatOrMessage, parameters.Args);
                    break;
            }
        }

        protected override void FailCore(string message, string detailMessage)
        {
            LoggerManager.Trace($"{message}, {detailMessage}");
        }
    }
}
#endif