using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Clock
{
    public class FiorentiniAquoDstAttribute : FiorentiniAquoAttribute<byte>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DST_OFFSET };

        // TMBL [REMIRA] check static _storedValues, InvalidateReading touches _storedValues
        private static byte[] _storedValues = Array.Empty<byte>();

        public FiorentiniAquoDstAttribute(ITMDevice device)
            : base(0x56, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoDstAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            _storedValues = (byte[])value;

            SetValue(_storedValues[0]);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                return new SsmAquoTypedValue() { { Command, _storedValues } };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            _storedValues[0] = valuesForWriting.Water.DstOffset.Value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.DstOffset.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.DstOffset.SetValue(valuesForWriting.Water.DstOffset.Value, valuesForWriting.Water.DstOffset.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            _storedValues = Array.Empty<byte>();

            valuesForReading.Water.DstOffset.Invalidate(exInvalidate);
        }
    }
}
