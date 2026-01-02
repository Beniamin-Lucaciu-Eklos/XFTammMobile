using System;
using System.Text;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoPlmnAttribute : FiorentiniAquoAttribute<uint?>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PLMN };

        public FiorentiniAquoPlmnAttribute(ITMDevice device)
            : base(0x68, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoPlmnAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            Array.Reverse(bytes);

            Value = bytes.ToASCIIDecodedStringEmptyIfNull().TryParseAsUInt();

            SetValue(Value);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                byte[] value = new byte[5];

                byte[] content = ASCIIEncoding.ASCII.GetBytes(Value.ToString());

                Array.Reverse(content);

                var offset = 5 - content.Length;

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
            SetValue(valuesForWriting.PLMN.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PLMN.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PLMN.SetValue(valuesForWriting.PLMN.Value, valuesForWriting.PLMN.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PLMN.Invalidate(exInvalidate);
        }
    }
}