using TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries;
using TammMobile.Comm.Dlms.Types.General;
using System;
using TammMobile.Core.Devices;
using System.Globalization;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Batteries
{
    public class BatteryChangeAuthorizationForUniTSAttribute : BatteryChangeAuthorizationBaseAttribute
    {
        public BatteryChangeAuthorizationForUniTSAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeAuthorizationForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Tsm.Dlms.Type.DlmsData authorization = new Tsm.Dlms.Type.DlmsUnsigned(Value.AuthorizationFlags);

                byte durationForUNITS = Convert.ToByte(Value.Duration, CultureInfo.InvariantCulture);
                Tsm.Dlms.Type.DlmsData presetDuration = new Tsm.Dlms.Type.DlmsUnsigned(durationForUNITS);

                Tsm.Dlms.Type.DlmsData batteryChangeStructure = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] { authorization, presetDuration });
                return batteryChangeStructure;
            }
        }

        public override DLMSBatteryChangeAuthorization Value { get; protected set; }
    }
}