using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute : PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams =
            new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_AND_CLOSED_VALVE_SETTINGS_SAMGAS_WITH_FIORENTINI_FW };

        public PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute),
                SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
