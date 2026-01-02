using Microsoft.Extensions.DependencyInjection;
using NLog;
using NLog.Config;
using NLog.Targets;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics.NLog
{
    [ExcludeFromCodeCoverage]
    public class TrnNLogFactory : TrnLoggerFactory<ITrnLogger, TrnNLogOptions, TrnNLogBuilder>
    {
        public TrnNLogFactory(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }

        protected override ITrnLogger OnCreate()
        {
            var settings = new TrnNLogOptions();

            return CreateCore(settings);
        }

        protected override ITrnLogger OnCreate(Action<TrnNLogBuilder> build)
        {
            var builder = new TrnNLogBuilder();
            build(builder);

            TrnNLogOptions settings = builder.Build();

            return CreateCore(settings);
        }

        protected virtual ITrnLogger CreateCore(TrnNLogOptions settings)
        {
            var configuration = new LoggingConfiguration();
            //var consoleTarget = new ConsoleTarget("logconsole");
            var fileTarget = new FileTarget("logfile")
            {
                FileName = settings.PathFileName,
                LineEnding = LineEndingMode.CRLF,
                Layout = "${longdate}|${level:uppercase=true}|${message:withexception=true}"
            };

            if (settings.IsDailyArchive)
                fileTarget.ArchiveEvery = FileArchivePeriod.Day;

            var minLevel = settings.IsTraceEnabled ? LogLevel.Trace : LogLevel.Debug;

            //configuration.AddRule(LogLevel.Trace, LogLevel.Fatal, consoleTarget);
            configuration.AddRule(minLevel, LogLevel.Fatal, fileTarget);

            LogManager.Configuration = configuration;

            ITrnResourcesService resources = ServiceProvider.GetRequiredService<ITrnResourcesService>();

            var traceSource = new TrnTraceSource(nameof(TrnNLogListener));
            traceSource.Listeners.Add(new TrnNLogListener(LogManager.GetCurrentClassLogger()));
            traceSource.Switch.Level = SourceLevels.All;

            var logger = new TrnLogger(traceSource, () => new TrnNLogMessageBuilder(resources));
            return logger;
        }
    }
}