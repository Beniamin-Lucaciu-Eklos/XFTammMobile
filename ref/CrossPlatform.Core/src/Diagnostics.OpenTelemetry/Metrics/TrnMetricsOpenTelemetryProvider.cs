using OpenTelemetry.Metrics;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics.OpenTelemetry.Metrics
{
    [ExcludeFromCodeCoverage]
    public class TrnMetricsOpenTelemetryProvider : ITrnMetricsProvider
    {
        public TrnMetricsOpenTelemetryProvider(TrnMetricsSettings settings, MeterProvider meterProvider)
        {
            Settings = TrnGuard.ThrowIfNull(settings, nameof(settings));
            MeterProvider = TrnGuard.ThrowIfNull(meterProvider, nameof(meterProvider));
        }

        public bool ForceFlush(int timeoutMilliseconds = Timeout.Infinite)
        {
            bool flushed = MeterProvider.ForceFlush(timeoutMilliseconds);
            return flushed;
        }

        public TrnMetricsSettings Settings { get; }

        public MeterProvider MeterProvider { get; }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    MeterProvider?.Dispose();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}