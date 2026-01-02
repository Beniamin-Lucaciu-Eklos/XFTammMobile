using System;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.Core.Devices
{
    public class DataArchiveGroupedByModelAndSerialNumberItem
    {
        public TrnUIEnumValue<DeviceModelKind> ModelKind { get; set; }

        public string SerialNumber { get; set; }

        public long Count { get; set; }

        public long SentItemsCount { get; set; }

        public long AmountUnSentLeft { get { return Count - SentItemsCount; } }
    }

    public class DataArchiveGroupedByModelAndSerialNumberAndKindItem : DataArchiveGroupedByModelAndSerialNumberItem
    {
        public DeviceMeasureKind? MeasureKind { get; set; }

        public DeviceMeasureRepresentation? MeasureRepresentation { get; set; }

        public MdmDeviceEventQueue? EventQueue { get; set; }

        public string GroupTitle { get; set; }

        public DateTime LastSearchTimestamp { get; set; }

        public string LastSearchTimestampAsString
        {
            get
            {
                string timestamp = LastSearchTimestamp.AsFormattedDateTimeString();
                return timestamp;
            }
        }

        public bool IsDeviceEventsRawData { get; set; }

        public bool IsDeviceReadingsRawData { get; set; }

        public bool IsDeviceTracesRawData { get; set; }
    }
}