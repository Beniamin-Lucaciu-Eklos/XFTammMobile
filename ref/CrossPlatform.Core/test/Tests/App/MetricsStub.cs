using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Tests;

public interface IMetricsStub : ITrnMetrics
{
    new MetricsOptionsStub Settings { get; }
}

public class MetricsStub : TrnMetrics, IMetricsStub
{
    public MetricsStub(MetricsOptionsStub settings,
                            ITrnMetricsProvider metricsProvider,
                            Dictionary<string, Meter> meters,
                            Dictionary<string, ITrnMetric> metrics)
        : base(settings, metricsProvider, meters, metrics)
    {
    }

    public new MetricsOptionsStub Settings => (MetricsOptionsStub)base.Settings;
}
