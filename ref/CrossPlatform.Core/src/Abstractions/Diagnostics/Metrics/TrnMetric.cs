using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnMetric
    {
        TrnMetricKey Key { get; }

        string Description { get; }

        string Unit { get; }

        bool Enabled { get; }
    }

    [ExcludeFromCodeCoverage]
    public abstract class TrnMetric<TInstrument, T> : ITrnMetric
        where TInstrument : Instrument<T>
        where T : struct
    {
        public TrnMetric(TrnMetricKey key, TInstrument underlyingInstrument)
        {
            Key = TrnGuard.ThrowIfNull(key, nameof(key));
            Instrument = TrnGuard.ThrowIfNull(underlyingInstrument, nameof(underlyingInstrument));
        }

        public TInstrument Instrument { get; }

        public TrnMetricKey Key { get; }

        public string Description => Instrument.Description;

        public string Unit => Instrument.Unit;

        public abstract bool Enabled { get; protected set; }

        public abstract TrnMetricsType Type { get; }
    }
}
