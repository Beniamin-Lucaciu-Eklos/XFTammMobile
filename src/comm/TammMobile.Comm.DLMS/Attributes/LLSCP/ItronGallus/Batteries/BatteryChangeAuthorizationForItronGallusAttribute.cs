using TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.Batteries
{
    public class BatteryChangeAuthorizationForItronGallusAttribute : BatteryChangeAuthorizationBaseAttribute
    {
        public BatteryChangeAuthorizationForItronGallusAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeAuthorizationForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Tsm.Dlms.Type.DlmsData authorization = new Tsm.Dlms.Type.DlmsUnsigned(Value.AuthorizationFlags);
                Tsm.Dlms.Type.DlmsData presetDuration = new Tsm.Dlms.Type.DlmsLongUnsigned(Value.Duration);
                Tsm.Dlms.Type.DlmsData batteryChangeStructure = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] { authorization, presetDuration });
                return batteryChangeStructure;
            }
        }
    }
}