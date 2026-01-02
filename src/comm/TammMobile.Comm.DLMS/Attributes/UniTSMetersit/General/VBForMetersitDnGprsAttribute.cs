using System.Globalization;
using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.General
{
    public class VBForMetersitDnGprsAttribute : VBForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VB_TOTALIZER_METERSIT };

        public VBForMetersitDnGprsAttribute(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(VBForMetersitDnGprsAttribute), SupportedMicroOpeParam, SupportedModelParams);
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