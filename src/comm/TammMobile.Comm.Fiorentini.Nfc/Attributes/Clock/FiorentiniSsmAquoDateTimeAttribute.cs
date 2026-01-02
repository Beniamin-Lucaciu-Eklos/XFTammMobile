using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Clock
{
    public class FiorentiniSsmAquoDateTimeAttribute : FiorentiniAquoDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public FiorentiniSsmAquoDateTimeAttribute(ITMDevice device)
            : base(0x05, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniSsmAquoDateTimeAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] datetime = (byte[])value;

            SetValue(FiorentiniAquoHelper.ConvertByteArrayValueToDateTime(datetime));
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                byte[] dt = new byte[5];
                dt[0] = Convert.ToByte(Value.Year! - 2000);
                dt[1] = Convert.ToByte(Value.Month);
                dt[2] = Convert.ToByte(Value.Day);
                dt[3] = Convert.ToByte(Value.Hour);
                dt[4] = Convert.ToByte(Value.Minute);

                var tv = new SsmAquoTypedValue
                {
                    { Command, dt }
                };

                return tv;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        public override DateTime Value { get; protected set; }
    }
}