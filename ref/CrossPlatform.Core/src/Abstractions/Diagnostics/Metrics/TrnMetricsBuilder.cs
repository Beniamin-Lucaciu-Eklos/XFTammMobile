using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public abstract class TrnMetricsBuilder<TMetrics, TSettings, TBuilder>
        where TMetrics : ITrnMetrics
        where TSettings : TrnMetricsSettings, new()
        where TBuilder : TrnMetricsBuilder<TMetrics, TSettings, TBuilder>
    {
        protected class MetricFactory
        {
            public MetricFactory(TrnMetricKey key, Meter meter, Func<TrnMetricKey, Meter, ITrnMetric> metric)
            {
                Key = key;
                Meter = meter;
                Metric = () => metric(Key, Meter);
            }

            public Meter Meter { get; }

            public TrnMetricKey Key { get; }

            public Func<ITrnMetric> Metric { get; }
        }

        protected class ExporterFactory
        {
            public ExporterFactory(Action export)
            {
                Export = export;
            }

            public Action Export { get; }
        }

        public TrnMetricsBuilder(TSettings settings)
        {
            Settings = TrnMetricsGuard.ThrowIfInvalid(settings, nameof(settings));

            Metrics = new Dictionary<string, MetricFactory>();
            Meters = new Dictionary<string, Meter>();
            Exporters = new List<ExporterFactory>();
        }

        /// <summary>
        /// Scope must be max 29 chars length
        /// </summary>
        /// <param name="scope"></param>
        /// <returns></returns>
        public TBuilder CreateCounter<T>(TrnMetricKey metricKey, Action<TrnMetricCounter<T>> acquireCounter, string unit = null, string description = null)
            where T : struct, IConvertible
        {
            TrnGuard.ThrowIfNull(metricKey, nameof(metricKey));

            ValidateMetricsStreamsAvalability();

            ValidateUniqueMetricKey(metricKey);

            Meter meter = GetOrAddScope(metricKey.Scope);

            var metric = new MetricFactory(metricKey, meter, (mk, m) =>
            {
                var underlyingCounter = m.CreateCounter<T>(mk, unit, description);
                var counter = new TrnMetricCounter<T>(mk, underlyingCounter);
                acquireCounter(counter);
                return counter;
            });

            Metrics.Add(metric.Key, metric);

            return (TBuilder)this;
        }

        public abstract TBuilder AddExporter(ITrnMetricsExporter exporter, int exportIntervalMilliSeconds = Timeout.Infinite);

        protected Meter GetOrAddScope(TrnMetricScopeKey scope)
        {
            Meter meter = Meters.FirstOrDefault(x => x.Key == scope).Value;

            if (meter is null)
            {
                meter = new Meter(scope, scope.Version);
                Meters.Add(scope, meter);
            }

            return meter;
        }

        protected void ValidateMetricsStreamsAvalability()
        {
            if (Metrics.Count >= TrnMetricsExtensions.MaxMetricStreamsCount)
            {
                throw new InvalidOperationException($"Max Metric Streams Count {TrnMetricsExtensions.MaxMetricStreamsCount} reached");
            }
        }

        protected void ValidateUniqueMetricKey(TrnMetricKey key)
        {
            if (Metrics.Any(x => x.Value.Key == key))
            {
                throw new InvalidOperationException($"Counter {key.Name} already exists");
            }
        }

        protected abstract ITrnMetricsProvider MetricsProvider { get; }

        protected Dictionary<string, MetricFactory> Metrics { get; }

        protected Dictionary<string, Meter> Meters { get; }

        protected List<ExporterFactory> Exporters { get; }

        public TSettings Settings { get; }

        public abstract TMetrics Build();
    }
}