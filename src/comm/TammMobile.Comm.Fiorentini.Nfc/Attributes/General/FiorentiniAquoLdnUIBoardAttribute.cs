using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.General
{
    public class FiorentiniAquoLdnUIBoardAttribute : FiorentiniAquoAttribute<string>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LDN_UI_BOARD };

        public FiorentiniAquoLdnUIBoardAttribute(ITMDevice device)
            : base(0x07, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoLdnUIBoardAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            Array.Reverse(bytes);

            var ldn = BitConverter.ToUInt32(bytes, 0);

            SetValue(ldn.ToString());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LdnUIBoard.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LdnUIBoard.Invalidate(exInvalidate);
        }
    }
}
