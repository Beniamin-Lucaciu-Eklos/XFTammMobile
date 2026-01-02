using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

[ExcludeFromCodeCoverage]
public class LoggerFactoryStub : TrnLoggerFactory<ITrnLogger, TrnLoggerOptions, LoggerBuilderStub>
{
    public LoggerFactoryStub(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    protected override ITrnLogger OnCreate()
    {
        ITrnResourcesService resources = ServiceProvider.GetRequiredService<ITrnResourcesService>();

        ITrnLogMessageBuilder logBuilder = ServiceProvider.GetRequiredService<ITrnLogMessageBuilder>();
        logBuilder.Use(resources);

        var traceSource = new TrnTraceSource(nameof(LogListenerStub));

        var listeners = ServiceProvider.GetServices<TrnLogListener>();
        listeners.Each(x => traceSource.Listeners.Add(x));

        traceSource.Switch.Level = SourceLevels.All;

        var logger = new LoggerStub(traceSource, () =>
        {
            var messageBuilder = new TrnLogMessageBuilder();
            messageBuilder.Use(resources);
            return messageBuilder;
        });

        return logger;
    }

    protected override ITrnLogger OnCreate(Action<LoggerBuilderStub> build)
    {
        return OnCreate();
    }
}