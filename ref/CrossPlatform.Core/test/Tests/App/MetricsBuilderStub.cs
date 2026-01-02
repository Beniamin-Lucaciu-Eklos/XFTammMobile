using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.OpenTelemetry.Metrics;

namespace Terranova.CrossPlatform.Core.Tests;

public class MetricsBuilderStub : TrnMetricsOpenTelemetryBuilder<IMetricsStub, MetricsOptionsStub, MetricsBuilderStub>
{
    public MetricsBuilderStub(MetricsOptionsStub settings)
        : base(settings)
    {
    }

    protected class MdmMetricFactory : MetricFactory
    {
        public MdmMetricFactory(TrnMetricKey key, Meter meter, Func<TrnMetricKey, Meter, ITrnMetric> metric)
            : base(key, meter, (k, m) => metric((TrnMetricKey)k, m))
        {
        }
    }

    /// <summary>
    /// Scope must be max 29 chars length
    /// </summary>
    /// <param name="scope"></param>
    /// <returns></returns>
    public MetricsBuilderStub CreateCounter<T>(TrnMetricKey metricKey,
                                                bool enabled,
                                                Action<IMetricCounterStub<T>> acquireCounter,
                                                string unit = null,
                                                string description = null)
        where T : struct, IConvertible
    {
        TrnGuard.ThrowIfNull(metricKey, nameof(metricKey));

        ValidateMetricsStreamsAvalability();

        ValidateUniqueMetricKey(metricKey);

        Meter meter = GetOrAddScope(metricKey.Scope);

        var metric = new MdmMetricFactory(metricKey, meter, (mk, m) =>
        {
            var underlyingCounter = m.CreateCounter<T>(mk, unit, description);
            var counter = new MetricCounterStub<T>(mk, underlyingCounter);
            counter.SetEnabled(enabled);
            acquireCounter(counter);
            return counter;
        });

        Metrics.Add(metric.Key, metric);

        return this;
    }

    public override MetricsBuilderStub AddInMemoryExporter(ICollection<Metric> exportedItems)
    {
        Exporters.Add(new ExporterFactory(() =>
        {
            MeterProviderBuilder.AddInMemoryExporter(exportedItems);
        }));

        return this;
    }

    public override IMetricsStub Build()
    {
        //MeterProviderBuilder.AddMeter($"{Options.ServiceId}*");
        Meters.Each(x => MeterProviderBuilder.AddMeter(x.Key));

#if DEBUG
        MeterProviderBuilder.AddConsoleExporter((exporterOptions, metricReaderOptions) =>
        {
            exporterOptions.Targets = ConsoleExporterOutputTargets.Console;
        });
#endif
        if (!Settings.ExportSettings.Endpoint.IsNullOrWhiteSpace())
        {
            MeterProviderBuilder.AddOtlpExporter(opt =>
            {
                opt.Endpoint = Settings.ExportSettings.Endpoint;
                opt.Protocol = Settings.ExportSettings.Protocol switch
                {
                    TrnMetricsProtocol.Grpc => OtlpExportProtocol.Grpc,
                    TrnMetricsProtocol.ProtocolBuffer => OtlpExportProtocol.HttpProtobuf,
                    _ => OtlpExportProtocol.Grpc
                };

                opt.TimeoutMilliseconds = Settings.ExportSettings.TimeoutMilliseconds;
                opt.BatchExportProcessorOptions.ExporterTimeoutMilliseconds = Settings.ExportSettings.TimeoutMilliseconds;
                opt.BatchExportProcessorOptions.ScheduledDelayMilliseconds = Settings.ExportSettings.PeriodMilliseconds;
            });
        }

        Exporters.Each(x => x.Export());

        var meterProvider = MeterProviderBuilder.Build();

        var metricsProvider = new TrnMetricsOpenTelemetryProvider(Settings, meterProvider);

        Dictionary<string, ITrnMetric> metrics = new Dictionary<string, ITrnMetric>();
        Metrics.Each(x => metrics.Add(x.Key, x.Value.Metric()));

        var sampleMetrics = new MetricsStub(Settings, metricsProvider, Meters, metrics);

        return sampleMetrics;
    }
}
