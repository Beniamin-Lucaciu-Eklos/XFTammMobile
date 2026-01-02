using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Alarms
{
    public class AlarmLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ALARM_EVENT_STORAGE_MAX_DEPTH_FIORENTINI_SSM_ICON250_LTE };

        public AlarmLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 6 }, 7, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AlarmLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(Convert.ToUInt32(value));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AlarmLogbookEntriesCount.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AlarmLogbookEntriesCount.Invalidate(exInvalidate);
        }
    }
}
