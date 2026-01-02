using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.General
{
    public class LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute : LeakageTestParametersForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_SAMGAS_WITH_FIORENTINI_FW };

        public LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Value.TestDuration = 360;
                return base.TypedValue;
            }
        }
    }
}
