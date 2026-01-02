using TammMobile.Comm.Dlms.Attributes.DlmsBase.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectCallingWindowForUniTSAttribute : AutoConnectCallingWindowBaseAttribute
    {
        protected static readonly MicroOperationParam _SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] _SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1 };

        public AutoConnectCallingWindowForUniTSAttribute(ITMDevice device)
            : this(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public AutoConnectCallingWindowForUniTSAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
        : base(device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindowForUniTSAttribute), _SupportedMicroOpeParam, _SupportedModelParams);
        }

        protected override DLMSWindowElement CreateDisabledWindowElement()
        {
            return DLMSWindowElement.CreateDisabledForUniTS();
        }
    }
}