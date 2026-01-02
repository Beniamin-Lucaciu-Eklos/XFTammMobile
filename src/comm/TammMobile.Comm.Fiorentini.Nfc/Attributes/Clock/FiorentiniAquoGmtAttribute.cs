using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Clock
{
    public class FiorentiniAquoGmtAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GMT_OFFSET };

        public FiorentiniAquoGmtAttribute(ITMDevice device)
            : base(0x73, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoGmtAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var values = (byte[])value;

            SetValue(values);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                return new SsmAquoTypedValue()
                {
                    { Command, Value }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            byte[] newValue = BitConverter.GetBytes(valuesForWriting.Water.GmtOffset.Value);
            byte[] arrayValue = valuesForReading.Water.NbiotClock.Value;

            newValue.CopyTo(arrayValue, 4);

            valuesForWriting.Water.NbiotClock.Value = arrayValue;

            SetValue(arrayValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            short gmtOffset = BitConverter.ToInt16(Value, 4);

            valuesForReading.Water.GmtOffset.SetValue(gmtOffset, ValueException);
            valuesForReading.Water.NbiotClock.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.GmtOffset.SetValue(valuesForWriting.Water.GmtOffset.Value, valuesForWriting.Water.GmtOffset.ValueException);
            valuesForReading.Water.NbiotClock.SetValue(valuesForWriting.Water.NbiotClock.Value, valuesForWriting.Water.NbiotClock.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.GmtOffset.Invalidate(exInvalidate);
            valuesForReading.Water.NbiotClock.Invalidate(exInvalidate);
        }
    }
}