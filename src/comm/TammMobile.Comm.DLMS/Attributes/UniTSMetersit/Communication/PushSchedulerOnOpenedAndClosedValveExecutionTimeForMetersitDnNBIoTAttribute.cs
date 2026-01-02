using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Communication
{
    public class PushSchedulerOnOpenedAndClosedValveExecutionTimeForMetersitDnNBIoTAttribute : PushSchedulerBaseExecutionTimeForMetersitDnNBioTAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE };

        public PushSchedulerOnOpenedAndClosedValveExecutionTimeForMetersitDnNBIoTAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushSchedulerOnOpenedAndClosedValveExecutionTimeForMetersitDnNBIoTAttribute(ITMDevice device, MicroOperationParam microOpeParam, TammDeviceFieldModelParam[] modelParams)
           : base(new byte[] { 0, 2, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOpenedAndClosedValveExecutionTimeForMetersitDnNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings1OnOpenedAndClosedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings2OnOpenedAndClosedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings3OnOpenedAndClosedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings4OnOpenedAndClosedValve;
        }
    }
}