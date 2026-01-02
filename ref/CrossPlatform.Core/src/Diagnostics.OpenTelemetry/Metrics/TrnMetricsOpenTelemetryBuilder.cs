using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace Terranova.CrossPlatform.Core.Diagnostics.OpenTelemetry.Metrics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnMetricsOpenTelemetryBuilder<TMetrics, TSettings, TBuilder> : TrnMetricsBuilder<TMetrics, TSettings, TBuilder>
        where TMetrics : ITrnMetrics
        where TSettings : TrnMetricsSettings, new()
        where TBuilder : TrnMetricsOpenTelemetryBuilder<TMetrics, TSettings, TBuilder>
    {
        public TrnMetricsOpenTelemetryBuilder(TSettings settings)
            : base(settings)
        {
            _meterProviderBuilder = new Lazy<MeterProviderBuilder>(() => CreateMeterProviderBuilder());
        }

        public override TBuilder AddExporter(ITrnMetricsExporter exporter, int exportIntervalMilliSeconds = Timeout.Infinite)
        {
            Exporters.Add(new ExporterFactory(() =>
            {
                if (exportIntervalMilliSeconds == Timeout.Infinite)
                {
                    // Export triggered manually only.
                    MeterProviderBuilder.AddReader(new BaseExportingMetricReader((BaseExporter<Metric>)exporter));
                }
                else
                {
                    // Export is triggered periodically.
                    MeterProviderBuilder.AddReader(new PeriodicExportingMetricReader((BaseExporter<Metric>)exporter, exportIntervalMilliSeconds));
                }
            }));

            return (TBuilder)this;
        }

        public virtual TBuilder AddInMemoryExporter(ICollection<Metric> exportedItems)
        {
            Exporters.Add(new ExporterFactory(() =>
            {
                MeterProviderBuilder.AddInMemoryExporter(exportedItems, metricReaderOptions =>
                {
                    metricReaderOptions.TemporalityPreference = MetricReaderTemporalityPreference.Cumulative;
                });
            }));

            return (TBuilder)this;
        }

        private MeterProviderBuilder CreateMeterProviderBuilder()
        {
            var providerBuilder = Sdk.CreateMeterProviderBuilder()
                                    .ConfigureResource(x =>
                                    x.AddService(Settings.ServiceName, Settings.ServiceNamespace, Settings.ServiceVersion));

            return providerBuilder;
        }

        private readonly Lazy<MeterProviderBuilder> _meterProviderBuilder;
        protected MeterProviderBuilder MeterProviderBuilder => _meterProviderBuilder.Value;

        protected override ITrnMetricsProvider MetricsProvider { get; }
    }
}