using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnLoggerFactory<TLogger, TSettings, TBuilder> : TrnDIFactory<TLogger, TBuilder>
        where TLogger : ITrnLogger
        where TSettings : TrnLoggerOptions, new()
        where TBuilder : TrnLoggerBuilder<TSettings, TBuilder>
    {
        public TrnLoggerFactory(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }
    }
}