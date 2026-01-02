using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSchedulerClosedValveExecutionTime4Attribute : IEC21MetersitPushSchedulerBaseExecutionTimeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE };

        public IEC21MetersitPushSchedulerClosedValveExecutionTime4Attribute(ITMDevice device) 
            : base("7604", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSchedulerClosedValveExecutionTime4Attribute), SupportedModelParams);
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSchedulerSettings4OnClosedValve;
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSchedulerSettings4OnClosedValve;
        }
    }
}
