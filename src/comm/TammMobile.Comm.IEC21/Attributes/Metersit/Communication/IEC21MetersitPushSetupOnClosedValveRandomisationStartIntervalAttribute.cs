using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSetupOnClosedValveRandomisationStartIntervalAttribute : IEC21MetersitBasePushSetupRandomisationStartInterval
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_CLOSED_VALVE };

        public IEC21MetersitPushSetupOnClosedValveRandomisationStartIntervalAttribute(ITMDevice device)
            : base("7613", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSetupOnClosedValveRandomisationStartIntervalAttribute), SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSetupRandomisationStartIntervalOnClosedValve;
        }

        protected override IDeviceValue<TimeSpan?> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSetupRandomisationStartIntervalOnClosedValve;
        }
    }
}
