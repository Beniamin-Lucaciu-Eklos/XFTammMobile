using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute : AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute
    {
        protected new static readonly MicroOperationParam _SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected new static readonly TammDeviceFieldModelParam[] _SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_DIGICOM_FW };

        public AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute(ITMDevice device)
            : base(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeCallingWindowDependentForUniTSSamgasWithDigicomFwAttribute), _SupportedMicroOpeParam, _SupportedModelParams);
        }

        protected override DLMSWindowElement CreateDisabledWindowElement()
        {
            return DLMSWindowElement.CreateDisabledForSamgasWithDigicomFw();
        }
    }
}