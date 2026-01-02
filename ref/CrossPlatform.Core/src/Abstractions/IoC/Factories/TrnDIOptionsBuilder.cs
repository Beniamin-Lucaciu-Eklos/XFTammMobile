using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    /// <summary>
    /// Inheritable Options Builder
    /// </summary>
    /// <typeparam name="TOptions"></typeparam>
    /// <typeparam name="TBuilder"></typeparam>
    [ExcludeFromCodeCoverage]
    public abstract class TrnDIOptionsBuilder<TOptions, TBuilder> : ITrnDefaultService<TBuilder>,
                                                                       ITrnDIDependent<TOptions>
        where TOptions : class, new()
        where TBuilder : TrnDIOptionsBuilder<TOptions, TBuilder>
    {
        public TrnDIOptionsBuilder(TOptions value = null)
        {
            Value = value ?? new TOptions();
        }

        public virtual void Use(Lazy<TOptions> dependency)
        {
            Use(dependency.Value);
        }

        public virtual void Use(TOptions dependency)
        {
            Value = dependency;
        }

        public virtual TOptions Build()
        {
            return Value;
        }

        public abstract TBuilder ResetToDefaults();

        protected TOptions Value { get; set; }
    }
}
