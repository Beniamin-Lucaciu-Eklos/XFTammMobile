using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Diagnostics;

public interface ITMMetricsFactory : ITrnMetricsFactory
{
    new ITMMetrics Build();
}

public class TMMetricsFactory : ITMMetricsFactory
{
    private static readonly Lazy<ITMMetricsFactory> _instance = new Lazy<ITMMetricsFactory>(() => new TMMetricsFactory());
    public static ITMMetricsFactory Instance => _instance.Value;

    public const string ServiceName = "TammMobile_Metrics";
    public const string ServiceVersion = "1.0";

    protected readonly object _lock = new object();

    protected ITMMetrics _metrics;

    public virtual ITMMetrics Build()
    {
        if (_metrics is null)
        {
            lock (_lock)
            {
                if (_metrics is null)
                {
                    try
                    {
                        var settings = new TrnMetricsSettings
                        {
                            HostId = "ALL",
                            ServiceName = ServiceName,
                            ServiceVersion = ServiceVersion,
                        };

                        _metrics = new TMMetrics(settings, new TrnMetricsProvider(), new Dictionary<string, Meter>(), new Dictionary<string, ITrnMetric>());
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                        _metrics = null;
                    }
                }
            }
        }

        return _metrics;
    }

    ITrnMetrics ITrnMetricsFactory.Build()
    {
        return Build();
    }

    public virtual void ForceReload()
    {
        lock (_lock)
        {
            _metrics?.Dispose();
            _metrics = null;
        }
    }
}