using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.General
{
    public class PP3StatusForUniTSMeterItaliaAttribute : DLMSAttribute<byte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_STATUS_METERITALIA };

        public PP3StatusForUniTSMeterItaliaAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 55, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSMeterItaliaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = (byte)value;
        }

        public override byte Value { get; protected set; }

        public PPCommunicationStatus CustomValue
        {
            get
            {
                return (Value & (byte)(1 << 7)) != 0 ? PPCommunicationStatus.CallSuccessful : PPCommunicationStatus.CallUnsuccessful;
            }
        }
    }
}
