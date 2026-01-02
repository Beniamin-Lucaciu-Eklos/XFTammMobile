using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class VbAsVmForUniTSAttribute : VBForUniTSAttribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VB_TOTALIZER_AS_VM_TOTALIZER };

        public VbAsVmForUniTSAttribute(ITMDevice device) : base(device)
        {

        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VbAsVmForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VM.SetValue(Value * Device.Model.DefaultScaler, ValueException);
            valuesForReading.VM.Timestamp = DateTime.Now;
            valuesForReading.VM.UnitMeasure = Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.Mc : UnitMeasure.cf;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VM.Invalidate(exInvalidate);
        }
    }
}
