using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication
{
    public class SacIPForItronLLSCPAttribute : DLMSStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP };

        public SacIPForItronLLSCPAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 25, 7, 128, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SacIPForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return Value is not null
                    ? (Tsm.Dlms.Type.DlmsData)new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(Value.ToUintIPAddress())
                    : (Tsm.Dlms.Type.DlmsData)new Tsm.Dlms.Type.DlmsNull();
            }
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(((uint)value).ToIPAddress());
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value is not null ? Value : null;
        }
    }
}
