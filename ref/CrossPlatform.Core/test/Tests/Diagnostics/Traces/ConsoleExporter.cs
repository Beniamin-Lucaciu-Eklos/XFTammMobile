using OpenTelemetry;
using OpenTelemetry.Metrics;
using System;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.OpenTelemetry
{
    public class ConsoleExporter : BaseExporter<Metric>
    {
        public override ExportResult Export(in Batch<Metric> batch)
        {
            using var scope = SuppressInstrumentationScope.Begin();

            foreach (var metric in batch)
            {
                Console.WriteLine($"Export: {metric.MetricType}");

                foreach (ref readonly var metricPoint in metric.GetMetricPoints())
                {
                    Console.WriteLine($"Export: {metricPoint.StartTime}");
                }
            }

            return ExportResult.Success;
        }
    }
}
