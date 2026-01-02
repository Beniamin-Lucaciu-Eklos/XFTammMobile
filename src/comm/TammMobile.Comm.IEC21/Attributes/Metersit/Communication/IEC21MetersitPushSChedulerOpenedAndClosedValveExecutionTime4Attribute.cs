using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime4Attribute : IEC21MetersitPushSchedulerBaseExecutionTimeAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SCHEDULER_FOR_OPENED_AND_CLOSE_VALVE };
        
        public IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime4Attribute(ITMDevice device) 
            : base("7705", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSchedulerOpenedAndClosedValveExecutionTime4Attribute), SupportedModelParams);
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSchedulerSettings4OnOpenedAndClosedValve;
        }

        protected override IDeviceValue<PushSchedulerExecutionTime> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSchedulerSettings4OnOpenedAndClosedValve;
        }
    }
}
