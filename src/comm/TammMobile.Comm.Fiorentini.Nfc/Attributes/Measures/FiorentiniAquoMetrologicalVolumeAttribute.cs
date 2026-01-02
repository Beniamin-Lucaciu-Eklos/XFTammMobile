using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures
{
    public class FiorentiniAquoMetrologicalVolumeAttribute : FiorentiniAquoAttribute<uint>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VM_TOTALIZER };

        public FiorentiniAquoMetrologicalVolumeAttribute(ITMDevice device)
            : base(0x0C, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoMetrologicalVolumeAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;
            SetValue(BitConverter.ToUInt32(bytes, 0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.IstantaneousTotalizer.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.IstantaneousTotalizer.Invalidate(exInvalidate);
        }
    }
}
