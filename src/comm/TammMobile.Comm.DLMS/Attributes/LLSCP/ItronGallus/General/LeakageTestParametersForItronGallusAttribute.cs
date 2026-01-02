using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class LeakageTestParametersForItronGallusAttribute : LeakageTestParametersForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW };

        public LeakageTestParametersForItronGallusAttribute(ITMDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSLeakageTestParameters leakageTestParameters = new DLMSLeakageTestParameters();
            ushort gasFlow = valuesForWriting.LeakageGasFlow.Value is not null && valuesForWriting.LeakageGasFlow.Value.HasValue ? (ushort)valuesForWriting.LeakageGasFlow.Value.Value : (ushort)0;

            if (gasFlow < 3)
                gasFlow = 3;
            else if (gasFlow > 30)
                gasFlow = 30;

            leakageTestParameters.GasFlow = gasFlow;
            leakageTestParameters.TestDuration = valuesForWriting.LeakageTestDuration.Value is not null && valuesForWriting.LeakageTestDuration.Value.HasValue ? (ushort)valuesForWriting.LeakageTestDuration.Value.Value : (ushort)60;


            SetValue(leakageTestParameters);
        }
    }
}
