using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSItronGallusNet.General
{
    public class StartOfConventionalGasDayForItronGallusNetKAttribute : StartOfConventionalGasDayBaseAttribute
    {
        protected new static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected new static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GAS_HOD_ITRON_GALLUS_NET_K };

        public StartOfConventionalGasDayForItronGallusNetKAttribute(ITMDevice device)
             : base(DLMSDateTimeProtocolMode.AsHourTimeFormat, new byte[] { 7, 0, 0, 9, 3, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForItronGallusNetKAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}