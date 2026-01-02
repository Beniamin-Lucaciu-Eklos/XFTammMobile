using System;
using System.Text;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoApnAttribute : FiorentiniAquoAttribute<string>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_NBIOT };

        public FiorentiniAquoApnAttribute(ITMDevice device)
            : base(0x64, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoApnAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            Array.Reverse(bytes);

            Value = bytes.ToASCIIDecodedStringEmptyIfNull();

            SetValue(Value);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                byte[] value = new byte[16];

                byte[] content = ASCIIEncoding.ASCII.GetBytes(Value);

                Array.Reverse(content);

                var offset = 16 - content.Length;

                if (offset > 0)
                {
                    content.CopyTo(value, offset);
                }
                else
                {
                    content.CopyTo(value, 0);
                }

                return new SsmAquoTypedValue()
                {
                    { Command, value }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Apn.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Apn.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Apn.SetValue(valuesForWriting.Apn.Value, valuesForWriting.Apn.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Apn.Invalidate(exInvalidate);
        }
    }
}