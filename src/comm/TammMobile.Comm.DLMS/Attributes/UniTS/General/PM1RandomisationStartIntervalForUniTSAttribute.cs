using System;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PM1RandomisationStartIntervalForUniTSAttribute : DLMSTimeAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP_RANDOMISATION_START_INTERVAL };

        public PM1RandomisationStartIntervalForUniTSAttribute(ITMDevice device)
            : base(DLMSDateTimeProtocolMode.AsSecondsInUShort, new byte[] { 0, 1, 25, 9, 0, 255 }, 40, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1RandomisationStartIntervalForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeSpan tsRandomStart = valuesForWriting.PM1RandomAwakeningTime.Value is not null ? valuesForWriting.PM1RandomAwakeningTime.Value.Value : TimeSpan.Zero;
            SetValue(tsRandomStart);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1RandomAwakeningTime.SetValue(this.IsValid ? this.Value : (TimeSpan?)null, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PM1RandomAwakeningTime.SetValue(valuesForWriting.PM1RandomAwakeningTime.Value, valuesForWriting.PM1RandomAwakeningTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PM1RandomAwakeningTime.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.PM1RandomAwakeningTime.Value);
        }
    }
}