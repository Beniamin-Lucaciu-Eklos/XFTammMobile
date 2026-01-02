using System;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class VeAsVmeForUniTSAttribute : VEForUniTSAttribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VE_TOTALIZER_AS_VME_TOTALIZER };

        public VeAsVmeForUniTSAttribute(ITMDevice device) : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VeAsVmeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VME.SetValue(Value * Device.Model.DefaultScaler, ValueException);
            valuesForReading.VME.Timestamp = DateTime.Now;
            valuesForReading.VME.UnitMeasure = Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.Mc : UnitMeasure.cf;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VME.Invalidate(exInvalidate);
        }
    }
}
