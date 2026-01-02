using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Clock
{
    public class UnixTimeForUniTSAttribute : DLMSAttribute<DateTime>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public const int MaxAllowedDeviationMinutes = 15;

        public UnixTimeForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 1, 1, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(UnixTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                DateTime dtUtc;

                if (Value.Kind != DateTimeKind.Utc)
                    dtUtc = Value.ToUniversalTime();
                else
                    dtUtc = Value;

                return new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(dtUtc.ToUnixSeconds());
            }
        }

        protected override void OnAcquireValue(object value)
        {
            uint seconds = (uint)value;
            Value = seconds.UnixSecondsToUtcTime();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.LocalDateTime.Value);
        }

        public override DateTime Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value != DateTime.MinValue; } }
    }
}
