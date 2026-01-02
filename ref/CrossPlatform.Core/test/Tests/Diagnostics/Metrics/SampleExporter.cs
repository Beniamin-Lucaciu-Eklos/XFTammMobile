using OpenTelemetry;
using OpenTelemetry.Metrics;
using System;
using System.Collections.Concurrent;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Metrics
{
    public class SampleExporter : BaseExporter<Metric>, ITrnMetricsExporter
    {
        public event EventHandler<SampleExportEventArgs> OnExport;

        private readonly string _name;

        public SampleExporter(string name = nameof(SampleExporter))
        {
            _name = name;
            Batches = new ConcurrentQueue<Batch<Metric>>();
        }

        public override ExportResult Export(in Batch<Metric> batch)
        {
            // SuppressInstrumentationScope should be used to prevent exporter
            // code from generating telemetry and causing live-loop.
            using var scope = SuppressInstrumentationScope.Begin();

            Batches.Enqueue(batch);

            var sb = new StringBuilder();
            foreach (var metric in batch)
            {
                if (sb.Length > 0)
                {
                    sb.Append(", ");
                }

                sb.Append($"{metric.Name}");

                foreach (ref readonly var metricPoint in metric.GetMetricPoints())
                {
                    sb.AppendLine($"StartTime: {metricPoint.StartTime}");
                    foreach (var metricPointTag in metricPoint.Tags)
                    {
                        sb.AppendLine($"Tag: {metricPointTag.Key}={metricPointTag.Value}");
                    }
                }
            }

            if (batch.Count > 0)
            {
                OnExport?.Invoke(this, new SampleExportEventArgs(batch));
            }

            Console.WriteLine($"{DateTime.Now:yyyyMMddhhmmss} {_name}.Export([{sb}])");
            return ExportResult.Success;
        }

        protected override bool OnShutdown(int timeoutMilliseconds)
        {
            Console.WriteLine($"{_name}.OnShutdown(timeoutMilliseconds={timeoutMilliseconds})");
            return true;
        }

        public ConcurrentQueue<Batch<Metric>> Batches { get; }

        protected override void Dispose(bool disposing)
        {
            Console.WriteLine($"{_name}.Dispose({disposing})");
        }
    }
}
