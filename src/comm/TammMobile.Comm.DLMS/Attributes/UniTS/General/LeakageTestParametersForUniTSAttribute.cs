using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class LeakageTestParametersForUniTSAttribute : DLMSAttribute<DLMSLeakageTestParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW };

        public LeakageTestParametersForUniTSAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public LeakageTestParametersForUniTSAttribute(ITMDevice device, MicroOperationParam SupportedMicroOpeParam, params TammDeviceFieldModelParam[] SupportedModelParams)
            : base(new byte[] { 0, 0, 94, 39, 26, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSLeakageTestParameters();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{ new Tsm.Dlms.Type.DlmsLongUnsigned(Value.TestDuration),
                                                    new Tsm.Dlms.Type.DlmsLongUnsigned(Value.GasFlow)
                });
            }
        }

        protected override void OnAcquireValue(object value)
        {
            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object[])value) as Tsm.Dlms.Type.DlmsData[];
            Value.TestDuration = (ushort)dlmsData[0].Value;
            Value.GasFlow = (ushort)dlmsData[1].Value;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSLeakageTestParameters leakageTestParameters = new DLMSLeakageTestParameters();
            leakageTestParameters.TestDuration = valuesForWriting.LeakageTestDuration.Value is not null && valuesForWriting.LeakageTestDuration.Value.HasValue ? (ushort)valuesForWriting.LeakageTestDuration.Value.Value : (ushort)0;
            leakageTestParameters.GasFlow = valuesForWriting.LeakageGasFlow.Value is not null && valuesForWriting.LeakageGasFlow.Value.HasValue ? (ushort)valuesForWriting.LeakageGasFlow.Value.Value : (ushort)0;

            SetValue(leakageTestParameters);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.SetValue(Value.TestDuration, ValueException);
            valuesForReading.LeakageGasFlow.SetValue(Value.GasFlow, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LeakageTestDuration.SetValue(valuesForWriting.LeakageTestDuration.Value, valuesForWriting.LeakageTestDuration.ValueException);
            valuesForReading.LeakageGasFlow.SetValue(valuesForWriting.LeakageGasFlow.Value, valuesForWriting.LeakageGasFlow.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.Invalidate(exInvalidate);
            valuesForReading.LeakageGasFlow.Invalidate(exInvalidate);
        }

        public override DLMSLeakageTestParameters Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }
    }
}
