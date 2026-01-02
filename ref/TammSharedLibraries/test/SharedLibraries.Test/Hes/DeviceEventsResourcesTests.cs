using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Resources;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents.Resources;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Hes;

public class DeviceEventsResourcesTests
{
    private static readonly List<string> ResourcePathfileNames = new List<string>
    {
        @"..\..\..\..\..\src\Mappers.Hes\V1\Terranova\DeviceEvents\Resources\EventsResource.resx",
        @"..\..\..\..\..\src\Mappers.Hes\V1\Terranova\DeviceEvents\Resources\EventsResource-it.resx",
        @"..\..\..\..\..\src\Mappers.Hes\V1\Terranova\DeviceEvents\Resources\EventsResource-es.resx",
    };

    [Fact]
    public void ReorderResx()
    {
        Action<string, string> reorder = (resxPathFileName, orderedResxPathFileName) =>
        {
            TrnResxHelper.SortResxFile(resxPathFileName, orderedResxPathFileName, false);
            File.Copy(orderedResxPathFileName, resxPathFileName, overwrite: true);
            File.Delete(orderedResxPathFileName);
        };

        for (int i = 0; i < ResourcePathfileNames.Count; i++)
        {
            reorder(ResourcePathfileNames[i], $"{ResourcePathfileNames[i]}.sorted");
        }
    }

    [Fact]
    public void ResxMismatch()
    {
        for (int i = 1; i < ResourcePathfileNames.Count; i++)
        {
            var results = TrnResxHelper.CompareResxData(ResourcePathfileNames[0], ResourcePathfileNames[i]);

            Assert.True(results.MissingDataNamesInFirstResx.Count == 0,
                        results.MissingDataNamesInFirstResx.SafeJoin(" - "));
            Assert.True(results.MissingDataNamesInSecondResx.Count == 0,
                        results.MissingDataNamesInSecondResx.SafeJoin(" - "));
        }
    }

    [Fact]
    public void ResxDuplicates()
    {
        void checkForDuplicates(string resxPathFileName)
        {
            List<string> duplicates = TrnResxHelper.FindDuplicates(resxPathFileName);
            Assert.True(duplicates.Count == 0, duplicates.ValueToString());
        }

        for (int i = 0; i < ResourcePathfileNames.Count; i++)
        {
            checkForDuplicates(ResourcePathfileNames[i]);
        }
    }

    [Fact]
    public void ExistingLocalizedResource()
    {
        var mappers = DeviceEventsMapper.GetAllMappers();

        CultureInfo[] cultures = new CultureInfo[]
        {
            new CultureInfo("it"),
            new CultureInfo("en"),
            new CultureInfo("es"),
        };

        foreach (var mapper in mappers)
        {
            MdmDeviceEventQueue[] queues = mapper.Value().UseOneQueueOnly
                                            ? new MdmDeviceEventQueue[] { MdmDeviceEventQueue.Metrological }
                                            : (MdmDeviceEventQueue[])Enum.GetValues(typeof(MdmDeviceEventQueue));
            foreach (var queue in queues)
            {
                var firmwareVersions = GetFirmwareVersionByHesProtocolCode(mapper.Key);

                firmwareVersions.Each(firmwareVersion =>
                {
                    var events = mapper.Value(firmwareVersion).GetAllEvents(queue);

                    foreach (var eventKey in events.Keys)
                    {
                        foreach (var culture in cultures)
                        {
                            var localizedResource = DeviceEventsMapper.GetLocalizedResource(mapper.Key, eventKey, queue, firmwareVersion, culture);

                            Assert.True(localizedResource is not null, $"No localization for event {mapper.Key} 0x{eventKey.ToHexString()}), culture {culture}");
                        }
                    }
                });
            }
        }
    }

    private static IEnumerable<DeviceFirmwareVersion> GetFirmwareVersionByHesProtocolCode(string hesProtocolCode)
    {
        List<DeviceFirmwareVersion> firmwareVersions = new List<DeviceFirmwareVersion>
        {
            { null }
        };

        if (hesProtocolCode == $"{Costruttore.METERSIT_GSM_LLS}"
            || hesProtocolCode == $"{Costruttore.METERSIT_GSM_HLS}")
        {
            firmwareVersions.Add(new DeviceFirmwareVersion(0, "4.0.1"));
        }

        if (hesProtocolCode == $"{Costruttore.ITRON_GALLUS}")
        {
            firmwareVersions.Add(new DeviceFirmwareVersion(0, "2.15"));
            firmwareVersions.Add(new DeviceFirmwareVersion(0, "2.16"));
        }

        return firmwareVersions;
    }

    [Fact]
    public void GetLocalizedResourceOrDefault()
    {
        var mappers = DeviceEventsMapper.GetAllMappers();

        foreach (KeyValuePair<string, DeviceEventsMapper.MapperFactory> mapper in mappers)
        {
            MdmDeviceEventQueue[] queues = mapper.Value().UseOneQueueOnly
                                            ? new MdmDeviceEventQueue[] { MdmDeviceEventQueue.Metrological }
                                            : (MdmDeviceEventQueue[])Enum.GetValues(typeof(MdmDeviceEventQueue));
            foreach (MdmDeviceEventQueue queue in queues)
            {
                var events = mapper.Value().GetAllEvents(queue);

                foreach (var eventCode in events.Keys)
                {
                    var eventInfo = mapper.Value().FindInfo(eventCode, queue);

                    var localizedResource = DeviceEventsMapper.GetLocalizedResourceOrDefault(mapper.Key, eventCode, eventInfo.Queue.Value);

                    var expectedLocalizedResource = BuildExpectedlocalizedResource(mapper.Value(), eventCode, eventInfo.Queue.Value);

                    Assert.True(expectedLocalizedResource == localizedResource, $"Expected was:{expectedLocalizedResource}; actually found:{localizedResource}. Using {mapper.Key}, {queue} queue");
                }
            }
        }
    }

    private static string BuildExpectedlocalizedResource(DeviceEventsInfoMapper mapper, int eventCode, MdmDeviceEventQueue queue)
    {
        string localizedResource = null;

        DeviceEventInfoV1 eventInfo = mapper.FindInfo(eventCode, queue);

        if (eventInfo is not null)
        {
            string resourceKey;

            string hexEventCode = eventCode.ToHexString();

            if (mapper.UseOneQueueOnly)
                resourceKey = $"{eventInfo.ResourceKeyPrefix}_AllEventsQueue_Code{hexEventCode}";
            else
                resourceKey = $"{eventInfo.ResourceKeyPrefix}_{queue}Queue_Code{hexEventCode}";

            localizedResource = EventsResource.ResourceManager.GetString(resourceKey, CultureInfo.CurrentCulture);

            if (localizedResource.IsNullOrWhiteSpace())
            {
                localizedResource = eventInfo.RawDescription;
            }
        }

        if (localizedResource.IsNullOrWhiteSpace())
        {
            eventInfo = DeviceEventsMapper.CreateUnknownEventInfo(eventCode.ToString("X"), queue);
            localizedResource = eventInfo.RawDescription;
        }

        return localizedResource;
    }
}
