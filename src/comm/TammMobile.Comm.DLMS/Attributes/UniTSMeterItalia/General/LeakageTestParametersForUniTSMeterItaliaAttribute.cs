using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMeterItalia.General
{
    public class LeakageTestParametersForUniTSMeterItaliaAttribute : LeakageTestParametersForUniTSAttribute
    {
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_METERITALIA };

        private const ushort DefaultTestDuration = 48;

        public LeakageTestParametersForUniTSMeterItaliaAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSMeterItaliaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort testDuration = valuesForWriting.LeakageTestDuration.Value is not null && valuesForWriting.LeakageTestDuration.Value.HasValue ?
                (ushort)valuesForWriting.LeakageTestDuration.Value.Value :
                DefaultTestDuration;

            valuesForWriting.LeakageTestDuration.SetValue(testDuration);

            base.SetValue(valuesForReading, valuesForWriting);
        }
    }
}
