using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class VBForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VB_TOTALIZER };

        public VBForUniTSAttribute(ITMDevice device)
            : this(new byte[] { 7, 0, 13, 2, 0, 255 }, 3, 2, device)
        {
        }

        public VBForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VBForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VB.SetValue(Value * Device.Model.DefaultScaler, ValueException);
            valuesForReading.VB.Timestamp = DateTime.Now;
            valuesForReading.VB.UnitMeasure = Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.SMc : UnitMeasure.ccf;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VB.Invalidate(exInvalidate);
        }
    }
}