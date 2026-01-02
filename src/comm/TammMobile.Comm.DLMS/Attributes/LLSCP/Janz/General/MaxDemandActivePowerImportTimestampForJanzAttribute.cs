using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class MaxDemandActivePowerImportTimestampForJanzAttribute : MaxDemandActivePowerImportTimestampBaseAttribute
    {
        public MaxDemandActivePowerImportTimestampForJanzAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 6, 0, 255 }, 4, 5, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxDemandActivePowerImportTimestampForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
