using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Diagnostics;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Metrics
{
    public class OpenTelemetryTester
    {
        private const string SampleHostId = "CP_Host";
        private const string SampleServiceName = "CP_Service";
        private const string SampleServiceVersion = "1.0";
        private const string SampleCompanyInternalId = "CP_Company";
        private const string SampleScopeName = "CP_Scope";
        private const string SampleScopeVersion = "1.0";
        private const string SampleMetricName = "CP_Counter";
        private const string SampleMetricVersion = "1.0";

        private SampleMetricsSettingsBuilder GetSampleMetricsSettingsBuilder()
        {
            return new SampleMetricsSettingsBuilder()
                .HostId(SampleHostId)
                .ServiceName(SampleServiceName)
                .ServiceVersion(SampleServiceVersion);
        }

        [Fact(Skip = "Manual only")]
        public void BasicExportMetrics()
        {
            const int MiminumPauseBetweenMetricsMilliseconds = 1;

            var exportedMetrics = new List<Metric>();

            var settingsBuilder = GetSampleMetricsSettingsBuilder();

            var settings = settingsBuilder.Build();

            settings.ExportSettings.Endpoint = new Uri("http://192.168.68.82:4317");
            settings.ExportSettings.Protocol = TrnMetricsProtocol.Grpc;

            SampleMetricsOpenTelemetryBuilder metricsBuilder = new SampleMetricsOpenTelemetryBuilder(settings)
                                                                    .AddInMemoryExporter(exportedMetrics);

            TrnMetricScopeKey scopeKey = new TrnMetricScopeKey(SampleScopeName, SampleScopeVersion);
            TrnMetricKey metricKey = new TrnMetricKey(scopeKey, SampleMetricName, SampleMetricVersion);

            TrnMetricCounter<int> counter = null;

            metricsBuilder.CreateCounter<int>(metricKey, c => counter = c);

            SampleMetrics metrics = metricsBuilder.Build();

            Assert.Equal(counter, metrics.TryGetMetric<TrnMetricCounter<int>>(metricKey.Id));

            int itemsToExportCount = 10000;
            int counterDelta = 100;

            for (int i = 1; i <= itemsToExportCount; i++)
            {
                counter.Add(counterDelta, DateTime.Now, SampleHostId, SampleCompanyInternalId);
                Debug.WriteLine($"Add {i}");
                Thread.Sleep(MiminumPauseBetweenMetricsMilliseconds);
            }

            metrics.ForceFlush();

            long totalExported = 0;

            foreach (var metric in exportedMetrics)
            {
                foreach (var metricPoint in metric.GetMetricPoints())
                {
                    long value = metricPoint.GetSumLong();

                    Assert.Equal(counterDelta, value);
                    Assert.Equal(3, metricPoint.Tags.Count);

                    totalExported += value;
                }
            }

            Thread.Sleep(200);

            Assert.Equal(itemsToExportCount * counterDelta, totalExported);
        }

        [Fact(Skip = "Manual only")]
        public async Task RawMetricsAsync()
        {
            using var meter = new Meter(SampleScopeName, SampleScopeVersion);

            var providerBuilder = Sdk.CreateMeterProviderBuilder()
                                        .ConfigureResource(r => r.AddService(SampleServiceName, null, SampleServiceVersion))
                                        .AddMeter(meter.Name);

            providerBuilder.
                AddConsoleExporter((exporterOptions, metricReaderOptions) =>
                {
                    exporterOptions.Targets = ConsoleExporterOutputTargets.Console;
                })
                .AddOtlpExporter(opt =>
                {
                    opt.Endpoint = new Uri("http://lab-web:4320");
                    opt.Protocol = OtlpExportProtocol.Grpc;
                });

            providerBuilder.AddReader(new PeriodicExportingMetricReader(new SampleExporter(), 1000));

            using var provider = providerBuilder.Build();

            Counter<int> counter = meter.CreateCounter<int>("MdmCounter", "SampleUnit", "A count of Samples");

            Histogram<int> histogram = meter.CreateHistogram<int>("MdmHistogram");

            var observableCounter = meter.CreateObservableGauge("MdmGauge", () =>
            {
                return new List<Measurement<int>>()
            {
                    new Measurement<int>(
                        (int)Process.GetCurrentProcess().PrivateMemorySize64,
                        new KeyValuePair<string, object>("tag1", "value1")),
            };
            });

            System.Console.WriteLine("Press any key to exit.");
            while (!System.Console.KeyAvailable)
            {
                histogram?.Record(10);

                histogram?.Record(
                    100,
                    new KeyValuePair<string, object>("tag1", "value1"));

                histogram?.Record(
                    200,
                    new KeyValuePair<string, object>("tag1", "value2"),
                    new KeyValuePair<string, object>("tag2", "value2"));

                histogram?.Record(
                    100,
                    new KeyValuePair<string, object>("tag1", "value1"));

                histogram?.Record(
                    200,
                    new KeyValuePair<string, object>("tag2", "value2"),
                    new KeyValuePair<string, object>("tag1", "value2"));

                counter?.Add(10);

                counter?.Add(
                    100,
                    new KeyValuePair<string, object>("tag1", "value1"));

                counter?.Add(
                    200,
                    new KeyValuePair<string, object>("tag1", "value2"),
                    new KeyValuePair<string, object>("tag2", "value2"));

                counter?.Add(
                    100,
                    new KeyValuePair<string, object>("tag1", "value1"));

                counter?.Add(
                    200,
                    new KeyValuePair<string, object>("tag2", "value2"),
                    new KeyValuePair<string, object>("tag1", "value2"));

                await Task.Delay(500);
            }
        }

        [Fact(Skip = "Manual only")]
        public async Task RawAggregatedMetricsAsync()
        {
            using var meter = new Meter(SampleScopeName, SampleScopeVersion);

            var providerBuilder = Sdk.CreateMeterProviderBuilder()
                                        .ConfigureResource(r => r.AddService(SampleServiceName, null, SampleServiceVersion))
                                        .AddMeter(meter.Name);

            providerBuilder.
                AddConsoleExporter((exporterOptions, metricReaderOptions) =>
                {
                    exporterOptions.Targets = ConsoleExporterOutputTargets.Console;
                })
                .AddOtlpExporter((exporterOptions, metricReaderOptions) =>
                {
                    exporterOptions.Endpoint = new Uri("http://lab-web:4320"); // "http://192.168.68.87:4317");
                    exporterOptions.Protocol = OtlpExportProtocol.Grpc;

                    exporterOptions.TimeoutMilliseconds = 10000;

                    metricReaderOptions.PeriodicExportingMetricReaderOptions.ExportIntervalMilliseconds = 60000;
                    metricReaderOptions.TemporalityPreference = MetricReaderTemporalityPreference.Cumulative;

                });

            //providerBuilder.AddReader(new PeriodicExportingMetricReader(new SampleExporter(), 1000));

            using var provider = providerBuilder.Build();

            Counter<int> counter = meter.CreateCounter<int>("MdmAggrCounter", "SampleUnit", "An aggregated count of Samples");

            System.Console.WriteLine("Press any key to exit.");
            while (!System.Console.KeyAvailable)
            {
                counter?.Add(1, new KeyValuePair<string, object>("tag1", DateTime.Now.ToString("yyyyMMddHHmm")));

                await Task.Delay(1000);
            }

            Console.WriteLine($"Shutdown: {provider.Shutdown()}");
        }
    }
}
