using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures
{
    public class FiorentiniAquoBackwardVolumeAttribute : FiorentiniAquoAttribute<uint>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.INVERSE_FLOW_TOTALIZER };

        public FiorentiniAquoBackwardVolumeAttribute(ITMDevice device)
            : base(0x0D, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoBackwardVolumeAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;
            SetValue(BitConverter.ToUInt32(bytes, 0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.InverseFlowTotalizer.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.InverseFlowTotalizer.Invalidate(exInvalidate);
        }
    }
}
