using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

[ExcludeFromCodeCoverage]
public class TslLoggerFactory : TrnLoggerFactory<ITrnLogger, TrnLoggerOptions, TslLoggerBuilder>
{
    public TslLoggerFactory(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override ITrnLogger OnCreate()
    {
        ITrnResourcesService resources = ServiceProvider.GetRequiredService<ITrnResourcesService>();

        ITrnLogMessageBuilder logBuilder = ServiceProvider.GetRequiredService<ITrnLogMessageBuilder>();
        logBuilder.Use(resources);

        var traceSource = new TrnTraceSource(nameof(TslLogListener));

        var listeners = ServiceProvider.GetServices<TrnLogListener>();
        listeners.Each(x => traceSource.Listeners.Add(x));

        traceSource.Switch.Level = SourceLevels.All;

        var logger = new TslLogger(traceSource, () =>
        {
            var messageBuilder = new TrnLogMessageBuilder();
            messageBuilder.Use(resources);
            return messageBuilder;
        });

        return logger;
    }

    protected override ITrnLogger OnCreate(Action<TslLoggerBuilder> build)
    {
        return OnCreate();
    }
}