using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSTexnopark.Readings.HourlyLoadProfile
{
    public class HourlyLoadProfileEntriesInUseForRseGsmAttribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_DOWNLOADABLE_RECORDS_FIORENTINI_RSE };

        public HourlyLoadProfileEntriesInUseForRseGsmAttribute(ITMDevice device)
            : base(new byte[] { 7, 1, 99, 99, 2, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileEntriesInUseForRseGsmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var counter = Convert.ToUInt32(value);

            Value = counter;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.HourlyLoadProfileInUse.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.HourlyLoadProfileInUse.Invalidate(exInvalidate);
        }
    }
}
