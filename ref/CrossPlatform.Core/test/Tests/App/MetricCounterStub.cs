using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Terranova.CrossPlatform.Core.Diagnostics;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.CrossPlatform.Core.Tests;

public interface IMetricCounterStub<T> : ITrnMetricCounter<T>
        where T : struct
{
}

public interface IMetricQueueCounterStub<T> : ITrnMetric
        where T : struct
{
    internal void Add(string queueName, T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags);
}

public class MetricCounterStub<T> : TrnMetricCounter<T>, IMetricCounterStub<T>, IMetricQueueCounterStub<T>
        where T : struct
{
    public MetricCounterStub(TrnMetricKey key, Counter<T> underlyingInstrument)
        : base(key, underlyingInstrument)
    {
    }

    public new TrnMetricKey Key => (TrnMetricKey)base.Key;

    public void SetEnabled(bool value)
    {
        Enabled = value;
    }

    void IMetricQueueCounterStub<T>.Add(string queueName, T delta, DateTime timestamp, string hostId, string companyInternalId, params TrnTelemData[] tags)
    {
        List<TrnTelemData> allTags = new List<TrnTelemData>(tags ?? new TrnTelemData[] { });

        allTags.Insert(0, queueName.GetQueueTelemData());

        base.Add(delta, timestamp, hostId, companyInternalId, allTags.ToArray());
    }
}
