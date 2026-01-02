using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy
{
    public class MaxDemandActivePowerExportWithTimestampForActarisSL7000Attribute : MaxDemandActivePowerExportWithTimestampAttribute
    {
        public MaxDemandActivePowerExportWithTimestampForActarisSL7000Attribute(ITMDevice device)
            : base(new byte[] { 0, 0, 98, 133, 62, 255 }, 7, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MaxDemandActivePowerExportWithTimestampForActarisSL7000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyGmeRawValueConversionByTargetUnitMeasureIfNeeded();
        }

        protected override UnitMeasure GetDeviceUnitMeasure()
        {
            return UnitMeasure.W;
        }
    }
}
