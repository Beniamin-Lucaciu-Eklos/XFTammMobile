using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute : PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12Attribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams =
            new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSED_VALVE_SAMGAS_WITH_FIORENTINI_FW };

        public PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOpenedAndClosedValveExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}