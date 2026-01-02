using TammMobile.Comm.DLMS.Attributes.UniTS.Clock;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSAem.Clock
{
    public class ClockDaylightSavingsDeviationForUniTSAemEusAttribute : ClockDaylightSavingsDeviationForUniTSAttribute
    {
        public ClockDaylightSavingsDeviationForUniTSAemEusAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsDeviationForUniTSAemEusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            sbyte fixedAemDeviation = 60;

            SetValue(fixedAemDeviation);
        }
    }
}
