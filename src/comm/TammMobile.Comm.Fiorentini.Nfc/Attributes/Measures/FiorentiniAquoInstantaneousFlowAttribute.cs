using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures
{
    public class FiorentiniAquoInstantaneousFlowAttribute : FiorentiniAquoAttribute<ushort>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QM_INSTANTANEOUS };

        public FiorentiniAquoInstantaneousFlowAttribute(ITMDevice device)
            : base(0x0F, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoInstantaneousFlowAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;
            SetValue(BitConverter.ToUInt16(bytes, 0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.InstantaneousFlow.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.InstantaneousFlow.Invalidate(exInvalidate);
        }
    }
}
