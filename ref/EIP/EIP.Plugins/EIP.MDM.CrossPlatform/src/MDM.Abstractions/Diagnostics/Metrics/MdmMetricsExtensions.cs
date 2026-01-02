using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public static class MdmMetricsExtensions
    {
        public static void Add<T>(this IMdmMetricCounter<T> counter, T delta, DateTimeOffset timestamp, string hostId, string companyInternalId, string companyMode, params TrnTelemData[] tags)
            where T : struct
        {
            (counter as ITrnMetricCounter<T>)?.Add(delta, timestamp, hostId, companyInternalId, companyMode, tags);
        }

        public static void Add<T>(this IMdmMetricQueueCounter<T> counter, string queueName, T delta, DateTimeOffset timestamp, string hostId, string companyInternalId, string companyMode, params TrnTelemData[] tags)
            where T : struct, IConvertible
        {
            counter?.Add(queueName, delta, timestamp, hostId, companyInternalId, companyMode, tags);
        }
    }
}
