using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmMetricCounter<T> : ITrnMetricCounter<T>
            where T : struct
    {
    }

    public interface IMdmMetricQueueCounter<T> : ITrnMetric
            where T : struct
    {
        internal void Add(string queueName, T delta, DateTimeOffset timestamp, string hostId, string companyInternalId, string companyMode, params TrnTelemData[] tags);
    }

    [ExcludeFromCodeCoverage]
    public class MdmMetricCounter<T> : TrnMetricCounter<T>, IMdmMetricCounter<T>, IMdmMetricQueueCounter<T>
            where T : struct
    {
        public override TrnMetricsType Type => TrnMetricsType.Histogram;

        public MdmMetricCounter(MdmMetricKey key, Counter<T> underlyingInstrument)
            : base(key, underlyingInstrument)
        {
        }

        public new MdmMetricKey Key => (MdmMetricKey)base.Key;

        internal void SetEnabled(bool value)
        {
            Enabled = value;
        }

        void IMdmMetricQueueCounter<T>.Add(string queueName, T delta, DateTimeOffset timestamp, string hostId, string companyInternalId, string companyMode, params TrnTelemData[] tags)
        {
            List<TrnTelemData> allTags = new List<TrnTelemData>(tags ?? new TrnTelemData[] { });

            allTags.Insert(0, queueName.GetQueueTelemData());

            base.Add(delta, timestamp, hostId, companyInternalId, companyMode, allTags.ToArray());
        }
    }
}
