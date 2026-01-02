using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSetupOnOrphanStateRandomisationStartIntervalAttribute : IEC21MetersitBasePushSetupRandomisationStartInterval
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_ORPHAN_STATE };

        public IEC21MetersitPushSetupOnOrphanStateRandomisationStartIntervalAttribute(ITMDevice device)
            : base("7913", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSetupOnOrphanStateRandomisationStartIntervalAttribute), SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSetupRandomisationStartIntervalOnOrphanState;
        }

        protected override IDeviceValue<TimeSpan?> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSetupRandomisationStartIntervalOnOrphanState;
        }
    }
}
