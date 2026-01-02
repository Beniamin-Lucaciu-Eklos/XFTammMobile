using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Valve
{
    public class ValveOutputStateForMetersitDnGprsAttribute : ValveOutputStateForUniTSAttribute
    {
        protected static new readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VALVE_STATE_METERSIT };

        public ValveOutputStateForMetersitDnGprsAttribute(ITMDevice device) 
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveOutputStateForMetersitDnGprsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(!(bool)value);
        }
    }
}
