using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PM1PushScheduler1ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute : PushSchedulerBaseExecutionTimeForUniTS12Attribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_1_FIORENTINI_SSM_ICON250_LTE };

        public PM1PushScheduler1ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PM1PushScheduler1ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute(ITMDevice device, MicroOperationParam microOpeParam, TammDeviceFieldModelParam[] modelParams)
           : base(new byte[] { 0, 1, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler1ForDLMSUniTSFiorentiniSsmIcon250LteExecutionTimeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings1OnScheduler1;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings2OnScheduler1;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings3OnScheduler1;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings4OnScheduler1;
        }
    }
}
