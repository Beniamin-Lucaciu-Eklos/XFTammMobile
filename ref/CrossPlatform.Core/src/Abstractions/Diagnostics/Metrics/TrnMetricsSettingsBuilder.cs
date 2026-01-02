using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnMetricsSettingsBuilder<TSettings, TBuilder> : TrnDIOptionsBuilder<TSettings, TBuilder>,
                                                                            ITrnAcquireService<TSettings, TBuilder>
        where TSettings : TrnMetricsSettings, new()
        where TBuilder : TrnMetricsSettingsBuilder<TSettings, TBuilder>
    {
        public TrnMetricsSettingsBuilder(TSettings settings = null)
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
                Value.ExportSettings = new TrnMetricsExportSettings();
                Value.ExportSettings.Endpoint = entity.ExportSettings.Endpoint;
                Value.ExportSettings.Headers = entity.ExportSettings.Headers;
                Value.ExportSettings.Protocol = entity.ExportSettings.Protocol;
                Value.ExportSettings.TimeoutMilliseconds = entity.ExportSettings.TimeoutMilliseconds;
                Value.ExportSettings.PeriodMilliseconds = entity.ExportSettings.PeriodMilliseconds;
            }

            return (TBuilder)this;
        }

        public override TBuilder ResetToDefaults()
        {
            Value.HostId = null;
            Value.ServiceName = null;
            Value.ServiceVersion = null;
            Value.ServiceNamespace = null;
            Value.ExportSettings = new TrnMetricsExportSettings();
            Value.ExportSettings.Endpoint = null;
            Value.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;
            Value.ExportSettings.PeriodMilliseconds = TrnMetricsExtensions.DefaultExportIntervalMilliseconds;
            Value.ExportSettings.TimeoutMilliseconds = TrnMetricsExtensions.DefaultExportTimeoutMilliseconds;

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
