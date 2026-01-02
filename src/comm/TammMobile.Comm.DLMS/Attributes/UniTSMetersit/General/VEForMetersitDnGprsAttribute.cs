using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.General
{
    public class VEForMetersitDnGprsAttribute : VEForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VE_TOTALIZER_METERSIT };

        public VEForMetersitDnGprsAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VEForMetersitDnGprsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            if (value is int)
            {
                int i = (int)value;
                Value = (uint)i;
            }
            else
            {
                Value = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
            }
        }
    }
}