using System.Collections.Generic;
using TammMobile.Core.Devices;

namespace TammMobile.Core.Data
{
    public static class DeviceReadingsRawDataRepositoryMappingHelper
    {
        public static IEnumerable<DbDeviceReadingRawData> FillMeasureSamples(IEnumerable<DbDeviceReadingRawData> items)
        {
            foreach (var item in items)
            {
                item.MeasureSamples = DbMappingHelper.TryGetDeviceMeasureSamples(item.Content);
            }

            return items;
        }

        public static List<DbDeviceReadingRawData> Map(List<DeviceTotalizersSearchResultDescriptor> items)
        {
            var dbItems = new List<DbDeviceReadingRawData>();

            items.ForEach(item => dbItems.Add(Map(item)));

            return dbItems;
        }

        public static DbDeviceReadingRawData Map(DeviceTotalizersSearchResultDescriptor item)
        {
            return new DbDeviceReadingRawData
            {
                Content = DbMappingHelper.TryGetDeviceMeasureSamplesAsJson(item.Totalizers),
                MeasureKind = item.MeasureKind,
                MeasureSamples = item.Totalizers,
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
