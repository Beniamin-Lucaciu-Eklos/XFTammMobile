using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PP3StatusForUniTSAttribute : DLMSAttribute<DLMSPP3Status>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_STATUS };

        public PP3StatusForUniTSAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3StatusForUniTSAttribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = (DLMSPP3Status)(byte)value;
        }

        private DLMSPP3Status _value;
        public override DLMSPP3Status Value
        {
            get => _value;
            protected set
            {
                _value = value;
            }
        }

        public PPCommunicationStatus CustomValue
        {
            get
            {
                byte customValue = (byte)(((byte)this.Value) >> 4);
                return (PPCommunicationStatus)customValue;
            }
        }
    }
}
