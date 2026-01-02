using TammMobile.Comm.Dlms.Attributes.DlmsBase.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectCallingWindowForUniTSDigicomFWAttribute : AutoConnectCallingWindowBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1_DIGICOM_FW };

        public AutoConnectCallingWindowForUniTSDigicomFWAttribute(ITMDevice device)
        : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public AutoConnectCallingWindowForUniTSDigicomFWAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindowForUniTSDigicomFWAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMSWindowElement CreateDisabledWindowElement()
        {
            return DLMSWindowElement.CreateDisabledForSamgasWithDigicomFw();
        }
    }
}