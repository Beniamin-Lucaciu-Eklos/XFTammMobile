using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TUFramework.TerranovaORM;

namespace TammMobile.Core.Data.Model
{
    public class DbDataArchiveGroupedByModelAndSerialNumberAndKindItem
    {
        public DeviceModelKind ModelKind { get; set; }

        public string SerialNumber { get; set; }

        public DeviceMeasureKind? MeasureKind { get; set; }

        public DeviceMeasureRepresentation? MeasureRepresentation { get; set; }

        public MdmDeviceEventQueue? EventQueue { get; set; }

        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime LastSearchTimestamp { get; set; }

        public long Count { get; set; }

        public long SentItemsCount { get; set; }
    }
}
