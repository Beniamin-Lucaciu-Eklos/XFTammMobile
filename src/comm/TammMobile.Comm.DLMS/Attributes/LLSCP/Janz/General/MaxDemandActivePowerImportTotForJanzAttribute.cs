using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class MaxDemandActivePowerImportTotForJanzAttribute : MaxDemandActivePowerImportBaseUIntAttribute
    {
        public MaxDemandActivePowerImportTotForJanzAttribute(ITMDevice device)
            : base(new byte[] { 1, 0, 1, 6, 0, 255 }, 4, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxDemandActivePowerImportTotForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            //deviceValue.ApplyDeviceValueConversionIfNeeded();
        }
        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.W;
        }
    }
}
