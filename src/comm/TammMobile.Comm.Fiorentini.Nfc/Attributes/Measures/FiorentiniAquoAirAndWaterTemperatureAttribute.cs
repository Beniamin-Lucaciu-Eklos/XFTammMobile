using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures
{
    public class FiorentiniAquoAirAndWaterTemperatureAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS };

        private int _airTemperature;
        private int _waterTemperature;

        public FiorentiniAquoAirAndWaterTemperatureAttribute(ITMDevice device)
            : base(0x10, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoAirAndWaterTemperatureAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((byte[])value);

            _airTemperature = BitConverter.ToInt16(Value, 0) / 100;
            _waterTemperature = BitConverter.ToInt16(Value, 2) / 100;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.AirTemperature.SetValue(_airTemperature, ValueException);
            valuesForReading.Water.WaterTemperature.SetValue(_waterTemperature, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.AirTemperature.Invalidate(exInvalidate);
            valuesForReading.Water.WaterTemperature.Invalidate(exInvalidate);
        }
    }
}
