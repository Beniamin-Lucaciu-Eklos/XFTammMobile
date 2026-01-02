using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoNBIoTConfigAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NBIOT_CONFIGURATION_FIORENTINI_AQUO };

        public FiorentiniAquoNBIoTConfigAttribute(ITMDevice device)
            : base(0x63, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoNBIoTConfigAttribute), SupportedModelParams);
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
            var value = valuesForReading.Water.NBIoTConfig.Value;

            value[0] = (byte)(value[0] ^ (1 << 0));

            SetValue(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ushort nbiotFlags = BitConverter.ToUInt16(Value, 0);

            var isEnabled = ((nbiotFlags >> 0) & 1) != 0;

            valuesForReading.Water.NBIoTCommunicationEnabled.SetValue(isEnabled, ValueException);
            valuesForReading.Water.NBIoTConfig.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.NBIoTCommunicationEnabled.SetValue(valuesForWriting.Water.NBIoTCommunicationEnabled.Value, valuesForWriting.Water.NBIoTCommunicationEnabled.ValueException);
            valuesForReading.Water.NBIoTConfig.SetValue(valuesForWriting.Water.NBIoTConfig.Value, valuesForWriting.Water.NBIoTConfig.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.NBIoTCommunicationEnabled.Invalidate(exInvalidate);
            valuesForReading.Water.NBIoTConfig.Invalidate(exInvalidate);
        }
    }
}
