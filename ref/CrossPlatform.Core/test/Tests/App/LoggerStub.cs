using System;
using System.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public sealed class LoggerStub : TrnLogger
{
    public LoggerStub(ITrnTraceSource traceSource, Func<ITrnLogMessageBuilder> createMessageBuilder)
        : base(traceSource, createMessageBuilder)
    {
    }

    protected override string WriteCore(SourceLevels sourceLevels, Action<ITrnLogMessageBuilder> build)
    {
        return LastMessage = base.WriteCore(sourceLevels, build);
    }

    public string LastMessage { get; private set; }
}
