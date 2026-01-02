using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Data
{
    public static class DeviceTracesRawDataRepositoryMappingHelper
    {
        public static IEnumerable<DbDeviceTraceRawData> FillMeasureSamples(IEnumerable<DbDeviceTraceRawData> items)
        {
            foreach (var item in items)
            {
                item.MeasureSamples = DbMappingHelper.TryGetDeviceMeasureSamples(item.Content);
            }

            return items;
        }

        public static List<DbDeviceTraceRawData> Map(List<DeviceTraceSearchResultDescriptor> items)
        {
            var dbItems = new List<DbDeviceTraceRawData>();

            items.ForEach(item => dbItems.Add(Map(item)));

            return dbItems;
        }

        public static DbDeviceTraceRawData Map(DeviceTraceSearchResultDescriptor item)
        {
            return new DbDeviceTraceRawData
            {
                Content = DbMappingHelper.TryGetDeviceMeasureSamplesAsJson(item.TraceSamples),
                MeasureKind = item.MeasureKind,
                MeasureSamples = item.TraceSamples,
                ModelKind = item.ModelKind,
                OperatorId = item.OperatorId,
                Representation = item.Representation,
                SamplingKind = item.SamplingKind,
                SearchTimestamp = item.SearchTimestamp,
                SerialNumber = item.SerialNumber,
                SupplyPointCode = item.SupplyPointCode,
                Timestamp = item.Timestamp,
                UnitOfMeasure = item.UnitOfMeasure,
            };
        }
    }
}
