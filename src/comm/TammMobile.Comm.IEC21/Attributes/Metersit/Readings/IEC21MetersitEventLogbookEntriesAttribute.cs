using System;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Readings
{
    public class IEC21MetersitEventLogbookEntriesAttribute : IEC21TMDeviceField<uint>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOADABLE_RECORDS };

        public IEC21MetersitEventLogbookEntriesAttribute(ITMDevice device)
            : base("9003", null, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitEventLogbookEntriesAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            var counter = value[0];
            string eventLogEntries = counter.Substring(4, 4);

            string invertedEventLogEntries = eventLogEntries.ToInvertedHexString();
            SetValue(Convert.ToUInt16(invertedEventLogEntries, 16));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogbookEntriesCount.SetValue(Value, ValueException);
            valuesForReading.MetrologicalEventDownloadableRecords.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MetrologicalEventLogbookEntriesCount.Invalidate(exInvalidate);
            valuesForReading.MetrologicalEventDownloadableRecords.Invalidate(exInvalidate);
        }

        public override uint Value { get; protected set; }
    }
}
