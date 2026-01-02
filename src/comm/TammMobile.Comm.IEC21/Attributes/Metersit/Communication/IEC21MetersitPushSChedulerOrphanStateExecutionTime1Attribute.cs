using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSchedulerOrphanStateExecutionTime1Attribute : IEC21MetersitPushSchedulerBaseExecutionTimeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE};

        public IEC21MetersitPushSchedulerOrphanStateExecutionTime1Attribute(ITMDevice device) 
            : base("7902", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSchedulerOrphanStateExecutionTime1Attribute), SupportedModelParams);
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSchedulerSettings1OnOrphanState;
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSchedulerSettings1OnOrphanState;
        }
    }
}
