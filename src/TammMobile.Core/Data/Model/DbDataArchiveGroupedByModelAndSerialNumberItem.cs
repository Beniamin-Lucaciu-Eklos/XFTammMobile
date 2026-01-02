using TammMobile.Core.Devices.Models;

namespace TammMobile.Core.Data.Model
{
    public class DbDataArchiveGroupedByModelAndSerialNumberItem
    {
        public DeviceModelKind ModelKind { get; set; }

        public string SerialNumber { get; set; }

        public long Count { get; set; }

        public long SentItemsCount { get; set; }
    }
}
