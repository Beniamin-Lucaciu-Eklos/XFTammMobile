using System;
using System.Text;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoRemoteIpAddressAttribute : FiorentiniAquoAttribute<string>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_1 };

        public FiorentiniAquoRemoteIpAddressAttribute(ITMDevice device)
            : base(0x69, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoRemoteIpAddressAttribute), SupportedModelParams);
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
                byte[] value = new byte[15];

                byte[] content = ASCIIEncoding.ASCII.GetBytes(Value);

                Array.Reverse(content);

                var offset = 15 - content.Length;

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
            SetValue(valuesForWriting.IPAddress.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.Invalidate(exInvalidate);
        }
    }
}