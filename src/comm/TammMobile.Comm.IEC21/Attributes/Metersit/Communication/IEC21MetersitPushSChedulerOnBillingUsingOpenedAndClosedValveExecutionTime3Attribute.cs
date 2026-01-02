using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime3Attribute : IEC21MetersitPushSchedulerBaseExecutionTimeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS };

        public IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime3Attribute(ITMDevice device) 
            : base("7804", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSChedulerOnBillingUsingOpenedAndClosedValveExecutionTime3Attribute), SupportedModelParams);
        }

        private IDeviceValue<PushSchedulerExecutionTime> ComputeFromOpenedValveSettings(IDeviceValue<PushSchedulerExecutionTime> openedValveSettings)
        {
            IDeviceValue<PushSchedulerExecutionTime> bExT = new TMDeviceValue<PushSchedulerExecutionTime>(openedValveSettings?.PropertyName);

            if (openedValveSettings?.Value is not null)
            {
                PushSchedulerExecutionTime scheduler = new PushSchedulerExecutionTime();
                scheduler.Year = 0;
                scheduler.Month = 0;
                scheduler.DayOfMonth = 3;
                scheduler.DayOfWeek = 11;

                scheduler.AwakeningTime = openedValveSettings.Value.AwakeningTime;
                bExT.SetValue(scheduler);
            }

            return bExT;
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForReading(IDeviceValues valuesForReading)
        {
            return ComputeFromOpenedValveSettings(valuesForReading.PushSchedulerSettings3OnBillingState);
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return ComputeFromOpenedValveSettings(valuesForWriting.PushSchedulerSettings3OnOpenedAndClosedValve);
        }
    }
}
