using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public interface ITrnMetricCounter<T> : ITrnMetric
        where T : struct
    {
        internal void Add(T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags);
    }

    [ExcludeFromCodeCoverage]
    public class TrnMetricCounter<T> : TrnMetric<Counter<T>, T>, ITrnMetricCounter<T>
        where T : struct
    {
        public override TrnMetricsType Type => TrnMetricsType.Counter;

        private delegate void delegateAdd(T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags);

        private delegateAdd _add;

        public TrnMetricCounter(TrnMetricKey key, Counter<T> underlyingInstrument)
            : base(key, underlyingInstrument)
        {
            _add = OnAdd;
        }

        protected virtual void Add(T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags)
        {
            try
            {
                _add(delta, timestamp, hostId, companyInternalId, tags);
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        protected virtual void OnAdd(T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags)
        {
            List<TrnTelemData> allTags = new List<TrnTelemData>(tags ?? new TrnTelemData[] { });

            allTags.Insert(0, hostId.GetHostIdTelemData());
            allTags.Insert(0, companyInternalId.GetCompanyIdTelemData());
            allTags.Insert(0, timestamp.GetTimestampTelemData());
            allTags.Insert(0, Type.GetTypeTelemData());

            Instrument.Add(delta, allTags.ToArray());
        }

        void ITrnMetricCounter<T>.Add(T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags)
        {
            Add(delta, timestamp, hostId, companyInternalId, tags);
        }

        internal virtual void SetEnabled(bool value)
        {
            Enabled = value;
        }

        private bool _enabled;
        public override bool Enabled
        {
            get => _enabled;
            protected set
            {
                _add = value ? OnAdd : delegate { };
                _enabled = value;
            }
        }
    }
}
