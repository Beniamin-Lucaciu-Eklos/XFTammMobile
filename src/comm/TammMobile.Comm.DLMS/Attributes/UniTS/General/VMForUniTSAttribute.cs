using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class VMForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VM_TOTALIZER };

        public VMForUniTSAttribute(ITMDevice device)
            : this(new byte[] { 7, 0, 3, 1, 0, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }
        public VMForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VMForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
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