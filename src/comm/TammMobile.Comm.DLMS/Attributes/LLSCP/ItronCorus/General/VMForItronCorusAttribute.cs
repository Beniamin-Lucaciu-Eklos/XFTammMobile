using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.General
{
    public class VMForItronCorusAttribute : VMForUniTSAttribute
    {
        protected new static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected new static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VM_TOTALIZER };

        public VMForItronCorusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 11, 0, 0, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VMForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VM.SetValue(Value, ValueException);
            valuesForReading.VM.Timestamp = DateTime.Now;
            valuesForReading.VM.UnitMeasure = Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.Mc : UnitMeasure.cf;
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VM.Invalidate(exInvalidate);
        }


        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            uint? vm = (uint)valuesForWriting.VM.Value;
            SetValue(vm is not null && vm.Value > 0 ? vm.Value : (uint)0);
        }


        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.VM.SetValue(valuesForWriting.VM.Value, valuesForWriting.VM.ValueException);
        }
    }
}