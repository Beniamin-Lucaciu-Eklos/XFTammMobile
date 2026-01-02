using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Methods.UniTS.General
{
    public class ManualCommunicationForUniTSMethod : GlobalScriptMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MANUAL_COMMUNICATION };

        public ManualCommunicationForUniTSMethod(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ManualCommunicationForUniTSMethod(ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ManualCommunicationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override ushort ScriptID { get { return 21; } } //protected override ushort ScriptID => 21;
    }
}
