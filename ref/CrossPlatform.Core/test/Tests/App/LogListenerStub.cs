using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

[ExcludeFromCodeCoverage]
public class LogListenerStub : TrnLogListener
{
    public LogListenerStub()
        : base(nameof(LogListenerStub))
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