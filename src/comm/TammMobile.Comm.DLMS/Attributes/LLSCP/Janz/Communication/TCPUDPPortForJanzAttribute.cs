using System;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public class TcpUdpPortForJanzAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.INTERNAL_PORT };

        public TcpUdpPortForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 0, 0, 255 }, 41, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TcpUdpPortForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InternalPort.SetValue(Value.ToString(CultureInfo.InvariantCulture), ValueException);
        }

        protected override void InvalidateReading(TammValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InternalPort.Invalidate(exInvalidate);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort newValue = Convert.ToUInt16(valuesForWriting.InternalPort.Value, CultureInfo.InvariantCulture);
            SetValue(newValue);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.InternalPort.SetValue(valuesForWriting.InternalPort.Value, valuesForWriting.InternalPort.ValueException);
        }
    }
}