using System;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PushSetup1RandomisationStartIntervalForUniTS12Attribute : PushSetupBaseRandomisationStartIntervalForUniTS12Attribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PUSH_SETTINGS_1_RANDOMISATION_START_INTERVAL };

        public PushSetup1RandomisationStartIntervalForUniTS12Attribute(ITMDevice device)
            : base(new byte[] { 0, 1, 25, 9, 0, 255 }, 40, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSetup1RandomisationStartIntervalForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<TimeSpan?> GetRandomAwakeningTime(IDeviceValues values, bool forWriting)
        {
            return values.PushSetupRandomisationStartIntervalOnScheduler1;
        }
    }
}