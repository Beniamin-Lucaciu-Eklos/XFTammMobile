using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Valve
{
    public class FiorentiniSsmAquoValveCommandMethod : FiorentiniAquoAttribute<byte>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE };

        public FiorentiniSsmAquoValveCommandMethod(ITMDevice device)
            : base(0x6D, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniSsmAquoValveCommandMethod), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            throw new System.NotImplementedException();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            throw new NotImplementedException();
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.ValveCurrentStatus.SetValue(valuesForWriting.Water.ValveCurrentStatus.Value, ValueException);
        }
    }
}
