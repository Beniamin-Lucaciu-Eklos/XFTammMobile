using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.Tamm.SharedLibraries.Test;

public interface IMetricsStub : ITrnMetrics
{
    new TslMetricsOptions Settings { get; }
}

public class TslMetrics : TrnMetrics, IMetricsStub
{
    public TslMetrics(TslMetricsOptions settings,
                            ITrnMetricsProvider metricsProvider,
                            Dictionary<string, Meter> meters,
                            Dictionary<string, ITrnMetric> metrics)
        : base(settings, metricsProvider, meters, metrics)
    {
    }

    public new TslMetricsOptions Settings => (TslMetricsOptions)base.Settings;
}
