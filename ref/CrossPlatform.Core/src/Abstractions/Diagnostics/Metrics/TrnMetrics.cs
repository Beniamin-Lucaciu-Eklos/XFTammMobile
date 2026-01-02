using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnMetrics : IDisposable
    {
        T TryGetMetric<T>(string id)
            where T : ITrnMetric;

        Dictionary<string, ITrnMetric> Metrics { get; }

        TrnMetricsSettings Settings { get; }

        bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite);
    }

    [ExcludeFromCodeCoverage]
    public abstract class TrnMetrics : ITrnMetrics
    {
        private readonly object _lock = new object();

        public TrnMetrics(TrnMetricsSettings settings, ITrnMetricsProvider metricsProvider, Dictionary<string, Meter> meters, Dictionary<string, ITrnMetric> metrics)
        {
            Settings = TrnMetricsGuard.ThrowIfInvalid(settings, nameof(settings));

            MetricsProvider = metricsProvider;

            Meters = TrnGuard.ThrowIfNull(meters, nameof(meters));

            Metrics = TrnGuard.ThrowIfNull(metrics, nameof(metrics));
        }

        public T TryGetMetric<T>(TrnMetricKey key)
            where T : ITrnMetric
        {
            return TryGetMetric<T>(key.Id);
        }

        public T TryGetMetric<T>(string id)
            where T : ITrnMetric
        {
            return Metrics.TryGetValue(id, out ITrnMetric metric) ? (T)metric : default;
        }

        public virtual bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite)
        {
            return MetricsProvider.ForceFlush(timeoutMilliseconds);
        }

        internal ITrnMetricsProvider MetricsProvider { get; }

        public Dictionary<string, Meter> Meters { get; }

        public Dictionary<string, ITrnMetric> Metrics { get; }

        public TrnMetricsSettings Settings { get; }

        public override string ToString()
        {
            return Settings.GetId();
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                lock (_lock)
                {
                    Meters.Each(x =>
                    {
                        try
                        {
                            x.Value.Dispose();
                        }
                        catch
                        {
                            //nothing to do here
                        }
                    });

                    Meters.Clear();

                    Metrics.Clear();

                    try
                    {
                        MetricsProvider.Dispose();
                    }
                    catch
                    {
                        //nothing to do here
                    }
                }
            }
        }
    }
}
