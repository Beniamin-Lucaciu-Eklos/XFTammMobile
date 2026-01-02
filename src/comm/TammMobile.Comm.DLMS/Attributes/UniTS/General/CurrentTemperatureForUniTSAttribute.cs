using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentTemperatureForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.TEMPERATURE_INSTANTANEOUS };

        public CurrentTemperatureForUniTSAttribute(ITMDevice device)
            : this(new byte[] { 7, 0, 41, 0, 0, 255 }, 3, 2, device)
        {
        }

        public CurrentTemperatureForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentTemperatureForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentTemperature.SetValue(Value * 0.01d - 273.15, ValueException);
            valuesForReading.CurrentTemperature.UnitMeasure = UnitMeasure.TemperatureC;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentTemperature.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CurrentTemperature.ValueToString(false);
            return descriptiveValue;
        }
    }
}