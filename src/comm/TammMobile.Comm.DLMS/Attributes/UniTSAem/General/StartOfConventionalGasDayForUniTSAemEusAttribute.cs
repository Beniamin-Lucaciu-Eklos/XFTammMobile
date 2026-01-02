using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Attributes.UniTSAem.General
{
    public class StartOfConventionalGasDayForUniTSAemEusAttribute : StartOfConventionalGasDayForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GAS_HOD_AEM_EUS };

        public StartOfConventionalGasDayForUniTSAemEusAttribute(ITMDevice device) : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayForUniTSAemEusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] Value = (byte[])value;
            TimeSpan gashod = new(Value[0], Value[1], Value[2]);
            SetValue(gashod);
        }
    }
}
