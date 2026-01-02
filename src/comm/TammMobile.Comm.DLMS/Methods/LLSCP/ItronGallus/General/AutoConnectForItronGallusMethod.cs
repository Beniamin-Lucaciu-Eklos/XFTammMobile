using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.LLSCP.ItronGallus.General
{
    public class AutoConnectForItronGallusMethod : DLMSMethod<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_COMMUNICATION_TEST };

        private const ushort ScritpID = 275;

        public AutoConnectForItronGallusMethod(ITMDevice device)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {

        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectForItronGallusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            //nothing to do here
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsLongUnsigned(Value);
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ScritpID);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //nothing to do here
        }
    }
}
