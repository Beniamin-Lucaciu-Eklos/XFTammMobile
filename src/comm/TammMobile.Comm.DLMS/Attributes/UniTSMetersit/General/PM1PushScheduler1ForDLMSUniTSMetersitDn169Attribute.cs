using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.General
{
    public class PM1PushScheduler1ForDLMSUniTSMetersitDn169Attribute : AwakeningTimeForUnitsAttribute
    {
        protected static new readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP1 };

        public PM1PushScheduler1ForDLMSUniTSMetersitDn169Attribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler1ForDLMSUniTSMetersitDn169Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
