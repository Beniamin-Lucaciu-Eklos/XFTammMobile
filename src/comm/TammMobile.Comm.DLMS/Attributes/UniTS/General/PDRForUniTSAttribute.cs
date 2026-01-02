using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PdrForUniTSAttribute : PdrBaseAttribute
    {
        public PdrForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 96, 1, 10, 255 }, 1, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PdrForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return Value.ToVisibleString();
            }
        }
    }
}