using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General
{
    public class VBForItronLLSCPAttribute : VBForUniTSAttribute
    {
        public VBForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 11, 83, 0, 255 }, 3, 2, device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VBForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VB.SetValue(Value, ValueException);
            valuesForReading.VB.Timestamp = DateTime.Now;
            valuesForReading.VB.UnitMeasure = Device.Model.MeasurementSystem == DeviceMeasurementSystem.International ? UnitMeasure.Mc : UnitMeasure.cf;
        }
    }
}