using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics.NLog
{
    [ExcludeFromCodeCoverage]
    public class TrnNLogListener : TrnLogListener
    {
        private readonly Logger _logger;

        public TrnNLogListener(Logger logger)
            : base(nameof(TrnNLogListener))
        {
            _logger = logger;
        }

        protected override void OnTraceCore(TrnTraceParameters parameters)
        {
            switch (parameters.EventType)
            {
                case TraceEventType.Error:
                    _logger.Error(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Warning:
                    _logger.Warn(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Information:
                    _logger.Info(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Verbose:
                    _logger.Trace(parameters.FormatOrMessage, parameters.Args);
                    break;

                case TraceEventType.Start:
                case TraceEventType.Stop:
                case TraceEventType.Suspend:
                case TraceEventType.Resume:
                case TraceEventType.Transfer:
                    _logger.Info(parameters.FormatOrMessage, parameters.Args);
                    break;

                default:
                    _logger.Trace(parameters.FormatOrMessage, parameters.Args);
                    break;
            }
        }

        protected override void FlushCore()
        {
            _logger.Factory.Flush();
        }

        protected override void CloseCore()
        {
            //Intentionally empty.
        }

        protected override void FailCore(string message, string detailMessage)
        {
            _logger.Trace($"message, {detailMessage}");
        }
    }
}
