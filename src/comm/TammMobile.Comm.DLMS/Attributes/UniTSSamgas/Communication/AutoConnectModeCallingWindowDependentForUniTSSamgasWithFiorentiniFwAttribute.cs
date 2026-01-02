using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute : AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute
    {
        protected new static readonly MicroOperationParam _SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected new static readonly TammDeviceFieldModelParam[] _SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_WINDOW_DEPENDENT_SAMGAS_WITH_FIORENTINI_FW };

        public AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeCallingWindowDependentForUniTSSamgasWithFiorentiniFwAttribute), _SupportedMicroOpeParam, _SupportedModelParams);
        }
    }
}