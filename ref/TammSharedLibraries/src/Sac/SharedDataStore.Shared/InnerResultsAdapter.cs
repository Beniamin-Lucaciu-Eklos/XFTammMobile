using System;
using System.Collections.Generic;

namespace SharedDataStore
{
    public interface IInnerResultsAdapter : IEnumerable<KeyValuePair<string, Dictionary<DateTime, IStrategyResultLite>>>
    {
        bool TryGetValue(string key, out IReadOnlyDictionary<DateTime, IStrategyResultLite> value);

        void SetValue(string IDTLT, Dictionary<DateTime, IStrategyResultLite> value);

        void AddInnerResult(string IDTLT, DateTime Timestamp, IStrategyResultLite srl);

        void AddInnerResulCommandResult(string IDTLT, DateTime Timestamp, MeterCommandResult mcr);

        void AddInnerResultMeterConfiguration(string id, DateTime Timestamp, DeviceConfiguration mc);

        void AddInnerResultMeterDiag(string IDTLT, DateTime Timestamp, MeterDiag md);

        void AddInnerResultMeterInfo(string IDTLT, DateTime Timestamp, MeterInfo mi);

        void AddInnerResultMeterReading(string id, DateTime Timestamp, MeterReading mr);

        void AddRangeInnerResultMeterTrace(string idtlt, DateTime timestamp, List<MeterTrace> mtList);

        bool Remove(string key);

        void Clear();

        ICollection<string> Keys { get; }

        int Count { get; }
    }
}
