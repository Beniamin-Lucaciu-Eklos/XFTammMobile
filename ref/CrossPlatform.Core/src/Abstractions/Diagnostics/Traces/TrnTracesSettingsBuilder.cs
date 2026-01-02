using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnTracesSettingsBuilder<TSettings, TBuilder> : TrnDIOptionsBuilder<TSettings, TBuilder>,
                                                                            ITrnAcquireService<TSettings, TBuilder>
        where TSettings : TrnTracesSettings, new()
        where TBuilder : TrnTracesSettingsBuilder<TSettings, TBuilder>
    {
        public TrnTracesSettingsBuilder(TSettings settings = null)
            : base(settings)
        {
        }

        public virtual TBuilder Acquire(TSettings entity)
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

        public override TSettings Build()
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
