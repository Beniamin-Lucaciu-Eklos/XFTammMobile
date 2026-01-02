#if NET472
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.CrossPlatform.Core.Diagnostics.TUF
{
    [ExcludeFromCodeCoverage]
    public class TrnTUFLoggerFactory : TrnLoggerFactory<ITrnLogger, TrnTUFLogSettings, TrnTUFLoggerBuilder>
    {
        public TrnTUFLoggerFactory(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }

        protected override ITrnLogger OnCreate()
        {
            return CreateCore();
        }

        protected override ITrnLogger OnCreate(Action<TrnTUFLoggerBuilder> build)
        {
            //var builder = new TrnTUFLoggerBuilder();
            //build(builder);

            return CreateCore();
        }

        private ITrnLogger CreateCore()
        {
            ITrnResourcesService resources = ServiceProvider.GetRequiredService<ITrnResourcesService>();

            var traceSource = new TrnTraceSource(nameof(TrnTUFLogListener));
            traceSource.Listeners.Add(new TrnTUFLogListener());
            traceSource.Switch.Level = SourceLevels.All;

            var logger = new TrnLogger(traceSource, () => new TrnTUFLogMessageBuilder(resources));
            return logger;
        }
    }
}
#endif