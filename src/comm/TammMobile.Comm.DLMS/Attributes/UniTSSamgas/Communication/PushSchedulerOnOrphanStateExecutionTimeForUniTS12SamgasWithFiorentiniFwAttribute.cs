using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute : PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams =
            new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SAMGAS_WITH_FIORENTINI_FW };

        public PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute),
                SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
