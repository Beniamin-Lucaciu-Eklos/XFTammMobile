using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTS.Clock
{
    public class ClockDaylightSavingsDeviationForUniTSAttribute : ClockDaylightSavingsDeviationAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.AUTO_DLS_DEVIATION };

        public ClockDaylightSavingsDeviationForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockDaylightSavingsDeviationForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
