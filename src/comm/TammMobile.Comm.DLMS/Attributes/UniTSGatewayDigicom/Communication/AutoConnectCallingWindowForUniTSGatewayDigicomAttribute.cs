using TammMobile.Comm.Dlms.Attributes.DlmsBase.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSGatewayDigicom.Communication
{
    public class AutoConnectCallingWindowForUniTSGatewayDigicomAttribute : AutoConnectCallingWindowBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1_GATEWAY_DIGICOM };

        public AutoConnectCallingWindowForUniTSGatewayDigicomAttribute(ITMDevice device)
        : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public AutoConnectCallingWindowForUniTSGatewayDigicomAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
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
