using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnLoggerBuilder<TOptions, TBuilder> : TrnDIOptionsBuilder<TOptions, TBuilder>
        where TOptions : TrnLoggerOptions, new()
        where TBuilder : TrnLoggerBuilder<TOptions, TBuilder>
    {
        public TrnLoggerBuilder(TOptions options = null)
            : base(options)
        {
        }

        public override TBuilder ResetToDefaults()
        {
            Value = new TOptions();
            return (TBuilder)this;
        }
    }
}