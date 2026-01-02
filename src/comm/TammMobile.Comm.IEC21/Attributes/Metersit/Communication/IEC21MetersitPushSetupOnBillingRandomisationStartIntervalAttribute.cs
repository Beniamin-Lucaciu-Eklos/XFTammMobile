using System;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPushSetupOnBillingRandomisationStartIntervalAttribute : IEC21MetersitBasePushSetupRandomisationStartInterval
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_AND_CLOSED_VALVE_SETTINGS };

        public IEC21MetersitPushSetupOnBillingRandomisationStartIntervalAttribute(ITMDevice device)
            : base("7813", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPushSetupOnBillingRandomisationStartIntervalAttribute), SupportedModelParams);
        }

        protected override IDeviceValue<TimeSpan?> GetValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.PushSetupRandomisationStartIntervalOnBillingState;
        }

        protected override IDeviceValue<TimeSpan?> GetValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.PushSetupRandomisationStartIntervalOnBillingState;
        }
    }
}
