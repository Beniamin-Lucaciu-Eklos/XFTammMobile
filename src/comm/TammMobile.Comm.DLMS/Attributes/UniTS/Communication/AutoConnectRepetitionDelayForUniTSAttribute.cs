using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectRepetitionDelayForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP_REPETITION_DELAY };

        public const ushort DefaultRepetitionDelay = 10;

        public AutoConnectRepetitionDelayForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectRepetitionDelayForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(DefaultRepetitionDelay);
        }
    }
}
