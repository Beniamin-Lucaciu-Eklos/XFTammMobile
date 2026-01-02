using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

[ExcludeFromCodeCoverage]
public class TslLogListener : TrnLogListener
{
    public TslLogListener()
        : base(nameof(TslLogListener))
    {
    }

    protected override void OnTraceCore(TrnTraceParameters parameters)
    {
        switch (parameters.EventType)
        {
            case TraceEventType.Error:
                Console.WriteLine($"ERROR: {parameters.FormatOrMessage}", parameters.Args);
                break;

            case TraceEventType.Warning:
                Console.WriteLine($"WARNING: {parameters.FormatOrMessage}", parameters.Args);
                break;

            case TraceEventType.Information:
                Console.WriteLine($"INFO: {parameters.FormatOrMessage}", parameters.Args);
                break;

            case TraceEventType.Verbose:
                Console.WriteLine($"TRACE: {parameters.FormatOrMessage}", parameters.Args);
                break;

            case TraceEventType.Start:
            case TraceEventType.Stop:
            case TraceEventType.Suspend:
            case TraceEventType.Resume:
            case TraceEventType.Transfer:
                Console.WriteLine($"{parameters.EventType}: {parameters.FormatOrMessage}", parameters.Args);
                break;

            default:
                Console.WriteLine(parameters.FormatOrMessage, parameters.Args);
                break;
        }
    }

    protected override void FailCore(string message, string detailMessage)
    {
        Console.WriteLine($"{message}, {detailMessage}");
    }
}