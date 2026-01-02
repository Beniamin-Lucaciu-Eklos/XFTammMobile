using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class ManualCommunicationParametersForUniTSAttribute : DLMSAttribute<DLMSManualCommunicationParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MANUAL_COMMUNICATION_PARAMETERS };

        private ushort? _sacManualCommunicationDefaultDelay;
        private byte? _sacManualCommunicationDefaultPushIndex;

        public ManualCommunicationParametersForUniTSAttribute(ITMDevice device)
        : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ManualCommunicationParametersForUniTSAttribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 94, 39, 53, 255 }, 1, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
            _sacManualCommunicationDefaultDelay = device.Model.SacManualCommunicationDefaultDelay;
            _sacManualCommunicationDefaultPushIndex = device.Model.SacManualCommunicationDefaultPushIndex;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ManualCommunicationParametersForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                return new Tsm.Dlms.Type.DlmsStruct
                (
                    new Tsm.Dlms.Type.DlmsLongUnsigned(Value.delay.Value),
                    new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)Value.pushSetupIndex.Value, (byte)25, (byte)9, (byte)0, (byte)255 })
                );
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var value = new DLMSManualCommunicationParameters();

            value.delay = valuesForWriting.SacCommunicationTestWithCommunicationParameterManualDelay.Value is not null ?
                          valuesForWriting.SacCommunicationTestWithCommunicationParameterManualDelay.Value : _sacManualCommunicationDefaultDelay;

            value.pushSetupIndex = valuesForWriting.SacCommunicationTestWithCommunicationParameterManualPushIndex.Value is not null ?
                                   valuesForWriting.SacCommunicationTestWithCommunicationParameterManualPushIndex.Value : _sacManualCommunicationDefaultPushIndex;

            SetValue(value);
        }

        public override DLMSManualCommunicationParameters Value { get; protected set; }
    }
}
