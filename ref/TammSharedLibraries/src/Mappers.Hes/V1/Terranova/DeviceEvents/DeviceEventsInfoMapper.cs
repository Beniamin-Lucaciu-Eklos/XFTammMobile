using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

public abstract class DeviceEventsInfoMapper
{
    private Dictionary<MdmDeviceEventQueue, Dictionary<int, DeviceEventInfoV1>> Events { get; }

    protected DeviceEventsInfoMapper(bool useOneQueueOnly)
    {
        UseOneQueueOnly = useOneQueueOnly;

        if (UseOneQueueOnly)
        {
            var allEvents = new Dictionary<int, DeviceEventInfoV1>();
            Events = new Dictionary<MdmDeviceEventQueue, Dictionary<int, DeviceEventInfoV1>>
            {
                { MdmDeviceEventQueue.Metrological, allEvents },
                { MdmDeviceEventQueue.NonMetrological, allEvents },
                { MdmDeviceEventQueue.Alarm, allEvents },
                { MdmDeviceEventQueue.Earthquake, allEvents },
                { MdmDeviceEventQueue.Communication, allEvents }
            };
        }
        else
        {
            Events = new Dictionary<MdmDeviceEventQueue, Dictionary<int, DeviceEventInfoV1>>
            {
                { MdmDeviceEventQueue.Metrological, new Dictionary<int, DeviceEventInfoV1>() },
                { MdmDeviceEventQueue.NonMetrological, new Dictionary<int, DeviceEventInfoV1>() },
                { MdmDeviceEventQueue.Alarm, new Dictionary<int, DeviceEventInfoV1>() },
                { MdmDeviceEventQueue.Earthquake, new Dictionary<int, DeviceEventInfoV1>() },
                { MdmDeviceEventQueue.Communication, new Dictionary<int, DeviceEventInfoV1>() }
            };
        }
    }

    protected void Add(int rawCode, DeviceEventInfoV1 eventInfo, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        if (rawCode.IsNullOrWhiteSpace())
            throw new ArgumentNullException(nameof(rawCode), $"Invalid {nameof(rawCode)}");

        if (!Enum.IsDefined(typeof(MdmDeviceEventQueue), queue))
        {
            throw new ArgumentException($"Unknown Event Queue {queue}");
        }

        if (Events[queue].ContainsKey(rawCode))
        {
            throw new ArgumentException($"Event with code {rawCode} already exists in queue {queue}");
        }

        Events[queue].Add(rawCode, eventInfo);
    }

    protected void Remove(int rawCode, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        if (!Enum.IsDefined(typeof(MdmDeviceEventQueue), queue))
        {
            throw new ArgumentException($"Unknown Event Queue {queue}");
        }

        if (!Events[queue].ContainsKey(rawCode))
        {
            throw new ArgumentException($"Event with code {rawCode} doesn't exists in queue {queue}");
        }

        Events[queue].Remove(rawCode);
    }

    protected void AddOrOverwrite(int rawCode, DeviceEventInfoV1 eventInfo, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        if (!Enum.IsDefined(typeof(MdmDeviceEventQueue), queue))
        {
            throw new ArgumentException($"Unknown Event Queue {queue}");
        }

        Events[queue].Remove(rawCode);

        Events[queue].Add(rawCode, eventInfo);
    }

    public DeviceEventInfoV1 FindInfo(int rawCode, MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        if (!Enum.IsDefined(typeof(MdmDeviceEventQueue), queue))
        {
            throw new ArgumentException($"Unknown Event Queue {queue}");
        }

        DeviceEventInfoV1 eventInfo;
        try
        {
            eventInfo = Events[queue][rawCode]?.Clone();

            if (eventInfo is not null && eventInfo.Queue is null)
                eventInfo.Queue = queue;
        }
        catch (Exception ex)
        {
            _ = ex;
            eventInfo = null;
        }

        return eventInfo;
    }

    internal bool UseOneQueueOnly { get; }

    internal IReadOnlyDictionary<int, DeviceEventInfoV1> GetAllEvents(MdmDeviceEventQueue queue = MdmDeviceEventQueue.Metrological)
    {
        return Events[queue];
    }
}
