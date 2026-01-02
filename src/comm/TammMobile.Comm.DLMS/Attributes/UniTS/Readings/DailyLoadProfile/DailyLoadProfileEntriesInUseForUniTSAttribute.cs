using System;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile
{
    public class DailyLoadProfileEntriesInUseForUniTSAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOADABLE_RECORDS };

        public DailyLoadProfileEntriesInUseForUniTSAttribute(ITMDevice device)
        : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileEntriesInUseForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.DailyLoadProfileCount.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.DailyLoadProfileCount.Invalidate(exInvalidate);
        }
    }
}
