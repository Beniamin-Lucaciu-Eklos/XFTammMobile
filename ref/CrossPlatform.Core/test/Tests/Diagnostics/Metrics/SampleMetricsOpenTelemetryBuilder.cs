using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Diagnostics.OpenTelemetry.Metrics;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Metrics
{
    public class SampleMetricsOpenTelemetryBuilder : TrnMetricsOpenTelemetryBuilder<SampleMetrics, SampleMetricsSettings, SampleMetricsOpenTelemetryBuilder>
    {
        public SampleMetricsOpenTelemetryBuilder(SampleMetricsSettings settings)
            : base(settings)
        {
        }

        public override SampleMetrics Build()
        {
            //MeterProviderBuilder.AddMeter($"{Options.ServiceId}*");
            Meters.Each(x => MeterProviderBuilder.AddMeter(x.Key));

            Exporters.Each(x => x.Export());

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

            var meterProvider = MeterProviderBuilder.Build();

            TrnMetricsOpenTelemetryProvider metricsProvider = new TrnMetricsOpenTelemetryProvider(Settings, meterProvider);

            Dictionary<string, ITrnMetric> metrics = new Dictionary<string, ITrnMetric>();
            Metrics.Each(x => metrics.Add(x.Key, x.Value.Metric()));

            var sampleMetrics = new SampleMetrics(Settings, metricsProvider, Meters, metrics);

            return sampleMetrics;
        }
    }
}
