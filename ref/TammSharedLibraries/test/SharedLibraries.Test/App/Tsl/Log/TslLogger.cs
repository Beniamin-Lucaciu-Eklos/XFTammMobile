using System;
using System.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public sealed class TslLogger : TrnLogger
{
    public TslLogger(ITrnTraceSource traceSource, Func<ITrnLogMessageBuilder> createMessageBuilder)
        : base(traceSource, createMessageBuilder)
    {
    }

    protected override string WriteCore(SourceLevels sourceLevels, Action<ITrnLogMessageBuilder> build)
    {
        return LastMessage = base.WriteCore(sourceLevels, build);
    }

    public string LastMessage { get; private set; }
}
