using TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Clock
{
    public class ClockDaylightSavingsEnabledForUniTSGMEAttribute : ClockDaylightSavingsEnabledAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.AUTO_DLS };

        public ClockDaylightSavingsEnabledForUniTSGMEAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 8, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsEnabledForUniTSGMEAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //TMBL [CR] this override skips the timezone check (supports dls)
            SetValue(valuesForWriting.DaylightSavingsEnabled.Value);
        }
    }
}
