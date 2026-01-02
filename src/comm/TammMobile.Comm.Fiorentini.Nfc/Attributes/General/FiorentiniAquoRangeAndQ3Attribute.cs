using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.General
{
    public class FiorentiniAquoRangeAndQ3Attribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RANGE_AND_Q3_FIORENTINI_SSM_AQUO };

        private short _range;
        private ushort _q3;

        public FiorentiniAquoRangeAndQ3Attribute(ITMDevice device)
            : base(0x33, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoRangeAndQ3Attribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((byte[])value);

            _range = BitConverter.ToInt16(Value, 0);

            _q3 = BitConverter.ToUInt16(Value, 2);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.Range.SetValue(_range, ValueException);
            valuesForReading.Water.Q3.SetValue(_q3, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.Range.Invalidate(exInvalidate);
            valuesForReading.Water.Q3.Invalidate(exInvalidate);
        }
    }
}
