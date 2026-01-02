using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Communication
{
    public class PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForMetersitDnNBIoTAttribute : PushSchedulerBaseExecutionTimeForMetersitDnNBioTAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS };

        public PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForMetersitDnNBIoTAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForMetersitDnNBIoTAttribute(ITMDevice device, MicroOperationParam microOpeParam, TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 0, 3, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForMetersitDnNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        private static IDeviceValue<PushSchedulerExecutionTime> ComputeFromOpenedAndClosedValveSettings(IDeviceValue<PushSchedulerExecutionTime> openedValveSettings)
        {
            var executionTime = new TMDeviceValue<PushSchedulerExecutionTime>(openedValveSettings?.PropertyName);

            PushSchedulerExecutionTime scheduler = new PushSchedulerExecutionTime();

            if (openedValveSettings?.Value is not null)
            {
                scheduler.Year = 0;
                scheduler.Month = 0;
                scheduler.DayOfMonth = 3;
                scheduler.DayOfWeek = 11;

                scheduler.AwakeningTime = openedValveSettings.Value.AwakeningTime;
            }
            else
            {
                scheduler.Year = 0;
                scheduler.Month = 0;
                scheduler.DayOfMonth = 0;
                scheduler.DayOfWeek = 0;
                scheduler.AwakeningTime = new TimeSpan(0, 0, 0);
            }

            executionTime.SetValue(scheduler);

            return executionTime;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedAndClosedValveSettings(values.PushSchedulerSettings1OnOpenedAndClosedValve) : values.PushSchedulerSettings1OnBillingState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedAndClosedValveSettings(values.PushSchedulerSettings2OnOpenedAndClosedValve) : values.PushSchedulerSettings2OnBillingState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedAndClosedValveSettings(values.PushSchedulerSettings3OnOpenedAndClosedValve) : values.PushSchedulerSettings3OnBillingState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedAndClosedValveSettings(values.PushSchedulerSettings4OnOpenedAndClosedValve) : values.PushSchedulerSettings4OnBillingState;
        }
    }
}