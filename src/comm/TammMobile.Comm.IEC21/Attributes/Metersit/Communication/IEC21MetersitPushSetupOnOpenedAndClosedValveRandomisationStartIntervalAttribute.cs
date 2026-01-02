using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSetupOnOpenedAndClosedValveRandomisationStartIntervalAttribute : IEC21MetersitBasePushSetupRandomisationStartInterval
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_OPENED_AND_CLOSED_VALVE };

        public IEC21MetersitPushSetupOnOpenedAndClosedValveRandomisationStartIntervalAttribute(ITMDevice device)
            : base("7713", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSetupOnOpenedAndClosedValveRandomisationStartIntervalAttribute), SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve;
        }

        protected override IDeviceValue<TimeSpan?> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve;
        }
    }
}
