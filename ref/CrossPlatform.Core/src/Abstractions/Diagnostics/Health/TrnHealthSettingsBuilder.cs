using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnHealthSettingsBuilder<TOptions, TBuilder> : TrnDIOptionsBuilder<TOptions, TBuilder>,
                                                                            ITrnAcquireService<TOptions, TBuilder>
        where TOptions : TrnHealthSettings, new()
        where TBuilder : TrnHealthSettingsBuilder<TOptions, TBuilder>
    {
        public TrnHealthSettingsBuilder(TOptions options = null)
            : base(options)
        {
        }

        public virtual TBuilder Acquire(TOptions entity)
        {
            if (entity is not null && entity != Value)
            {
                Value.HostId = entity.HostId;
                Value.ServiceName = entity.ServiceName;
                Value.ServiceVersion = entity.ServiceVersion;
                Value.ServiceNamespace = entity.ServiceNamespace;
            }

            return (TBuilder)this;
        }

        public override TBuilder ResetToDefaults()
        {
            Value.HostId = null;
            Value.ServiceName = null;
            Value.ServiceVersion = null;
            Value.ServiceNamespace = null;

            return (TBuilder)this;
        }

        public override TOptions Build()
        {
            return Value;
        }

        public virtual TBuilder HostId(string value)
        {
            Value.HostId = value;
            return (TBuilder)this;
        }

        public virtual TBuilder ServiceName(string value)
        {
            Value.ServiceName = value;
            return (TBuilder)this;
        }

        public virtual TBuilder ServiceVersion(string value)
        {
            Value.ServiceVersion = value;
            return (TBuilder)this;
        }

        public virtual TBuilder ServiceNamespace(string value)
        {
            Value.ServiceNamespace = value;
            return (TBuilder)this;
        }
    }
}
