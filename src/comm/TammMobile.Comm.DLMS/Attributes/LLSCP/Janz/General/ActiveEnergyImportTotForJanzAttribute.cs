using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class ActiveEnergyImportTotForJanzAttribute : ActiveEnergyImportBaseUIntAttribute
    {
        public ActiveEnergyImportTotForJanzAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveEnergyImportTotForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            //deviceValue.ApplyDeviceValueConversionIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.Wh;
        }
    }
}
