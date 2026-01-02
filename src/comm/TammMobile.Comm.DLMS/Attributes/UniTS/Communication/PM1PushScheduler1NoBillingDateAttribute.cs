using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.Communication
{
    public class PM1PushScheduler1NoBillingDateAttribute : AwakeningTimeForUnitsAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP1_NO_BILLING_DATE };

        public PM1PushScheduler1NoBillingDateAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler1NoBillingDateAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
