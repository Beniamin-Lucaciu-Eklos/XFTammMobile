using OpenTelemetry;
using OpenTelemetry.Metrics;
using System;

namespace Terranova.CrossPlatform.Core.Tests.Diagnostics.Metrics
{
    public class SampleExportEventArgs : EventArgs
    {
        public SampleExportEventArgs(Batch<Metric> batch)
        {
            Batch = batch;
        }

        public Batch<Metric> Batch { get; }
    }
}