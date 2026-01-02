using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSchedulerOrphanStateExecutionTime3Attribute : IEC21MetersitPushSchedulerBaseExecutionTimeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE};

        public IEC21MetersitPushSchedulerOrphanStateExecutionTime3Attribute(ITMDevice device) 
            : base("7904", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSchedulerOrphanStateExecutionTime3Attribute), SupportedModelParams);
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSchedulerSettings3OnOrphanState;
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSchedulerSettings3OnOrphanState;
        }
    }
}
