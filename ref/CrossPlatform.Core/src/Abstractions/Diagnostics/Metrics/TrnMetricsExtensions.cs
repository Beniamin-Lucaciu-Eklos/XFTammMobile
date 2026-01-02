using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using TrnTelemData = System.Collections.Generic.KeyValuePair<string, object>;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public static class TrnMetricsExtensions
    {
        public const int MaxMetricStreamsCount = 1000;

        public const TrnMetricsProtocol DefaultExportProtocol = TrnMetricsProtocol.Grpc;

        public const int DefaultExportTimeoutMilliseconds = 10000;

        public const int DefaultExportIntervalMilliseconds = 60000;

        public const string InstrumentTimestampTag = "timestamp";
        public const string InstrumentHostIdTag = "host_id";
        public const string InstrumentTypeTag = "type";
        public const string InstrumentCompanyIdTag = "company_id";
        public const string InstrumentQueueTag = "queue";

        public const string KeySeparator = ".";
        public const string KeySeparatorSubstitutor = "_";

        public static string SubstituteMetricKeySeparators(this string value)
        {
            string normalized = value.Replace(KeySeparator, KeySeparatorSubstitutor);
            return normalized;
        }

        public static void Add<T>(this ITrnMetricCounter<T> counter, T delta, DateTime timestamp, string hostId, string companyId, params TrnTelemData[] tags)
            where T : struct
        {
            counter.Add(delta, timestamp, hostId, companyId, tags);
        }

        public static TrnTelemData GetTimestampTelemData(this DateTime timestamp)
        {
            return new TrnTelemData(InstrumentTimestampTag, timestamp.PackDateTimeyyyyMMddHHmm());
        }

        public static TrnTelemData GetHostIdTelemData(this string hostId)
        {
            return new TrnTelemData(InstrumentHostIdTag, hostId);
        }

        public static TrnTelemData GetTypeTelemData(this TrnMetricsType metricType)
        {
            string type;
            switch (metricType)
            {
                case TrnMetricsType.Counter:
                    type = "counter";
                    break;
                case TrnMetricsType.Histogram:
                    type = "histogram";
                    break;
                default:
                    type = "unknown";
                    break;
            }

            return new TrnTelemData(InstrumentTypeTag, type);
        }

        public static TrnTelemData GetCompanyIdTelemData(this string companyId)
        {
            return new TrnTelemData(InstrumentCompanyIdTag, companyId);
        }

        public static TrnTelemData GetQueueTelemData(this string queueName)
        {
            return new TrnTelemData(InstrumentQueueTag, queueName);
        }
    }
}