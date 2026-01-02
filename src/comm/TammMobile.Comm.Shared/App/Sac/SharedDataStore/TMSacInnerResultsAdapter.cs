using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;

namespace TammMobile.Comm.Shared.Sac;

public class TMSacInnerResultsAdapter : IInnerResultsAdapter
{
    private readonly TMSacStrategyResult _parent;

    public TMSacInnerResultsAdapter(TMSacStrategyResult parent)
    {
        _parent = parent;
    }

    public void AddInnerResulCommandResult(string IDTLT, DateTime Timestamp, MeterCommandResult mcr)
    {
        _parent.AddInnerResulCommandResult(IDTLT, Timestamp, mcr);
    }

    public void AddInnerResult(string IDTLT, DateTime Timestamp, IStrategyResultLite srl)
    {
        _parent.AddInnerResult(IDTLT, Timestamp, (TMSacStrategyResultLite)srl);
    }

    public void AddInnerResultMeterConfiguration(string id, DateTime Timestamp, DeviceConfiguration mc)
    {
        _parent.AddInnerResultMeterConfiguration(id, Timestamp, mc);
    }

    public void AddInnerResultMeterDiag(string IDTLT, DateTime Timestamp, MeterDiag md)
    {
        _parent.AddInnerResultMeterDiag(IDTLT, Timestamp, md);
    }

    public void AddInnerResultMeterInfo(string IDTLT, DateTime Timestamp, MeterInfo mi)
    {
        _parent.AddInnerResultMeterInfo(IDTLT, Timestamp, mi);
    }

    public void AddInnerResultMeterReading(string id, DateTime Timestamp, MeterReading mr)
    {
        _parent.AddInnerResultMeterReading(id, Timestamp, mr);
    }

    public void AddRangeInnerResultMeterTrace(string idtlt, DateTime timestamp, List<MeterTrace> mtList)
    {
        _parent.AddRangeInnerResultMeterTrace(idtlt, timestamp, mtList);
    }

    public void SetValue(string IDTLT, Dictionary<DateTime, IStrategyResultLite> value)
    {
        _parent.InnerResults[IDTLT] = ToContravariant(value);
    }

    public bool TryGetValue(string key, out IReadOnlyDictionary<DateTime, IStrategyResultLite> value)
    {
        if (_parent.InnerResults.TryGetValue(key, out Dictionary<DateTime, TMSacStrategyResultLite> result))
        {
            value = ToCovariant(result);
            return true;
        }

        value = default;
        return false;
    }

    public bool Remove(string key)
    {
        return _parent.InnerResults.Remove(key);
    }

    public void Clear()
    {
        _parent.InnerResults.Clear();
    }

    public ICollection<string> Keys => _parent.InnerResults.Keys;

    public int Count => _parent.InnerResults.Count;

    public IEnumerator<KeyValuePair<string, Dictionary<DateTime, IStrategyResultLite>>> GetEnumerator()
    {
        var outcome = new Dictionary<string, Dictionary<DateTime, IStrategyResultLite>>();

        var innerResults = _parent.InnerResults;

        foreach (var innerResult in innerResults)
        {
            outcome.Add(innerResult.Key, ToCovariant(innerResult.Value));
        }

        return outcome.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return _parent.InnerResults.GetEnumerator();
    }

    private static Dictionary<DateTime, IStrategyResultLite> ToCovariant(Dictionary<DateTime, TMSacStrategyResultLite> dictionary)
    {
        var outcome = new Dictionary<DateTime, IStrategyResultLite>();

        foreach (var item in dictionary)
        {
            outcome.Add(item.Key, item.Value);
        }

        return outcome;
    }

    private static Dictionary<DateTime, TMSacStrategyResultLite> ToContravariant(Dictionary<DateTime, IStrategyResultLite> dictionary)
    {
        var outcome = new Dictionary<DateTime, TMSacStrategyResultLite>();

        foreach (var item in dictionary)
        {
            outcome.Add(item.Key, (TMSacStrategyResultLite)item.Value);
        }

        return outcome;
    }
}