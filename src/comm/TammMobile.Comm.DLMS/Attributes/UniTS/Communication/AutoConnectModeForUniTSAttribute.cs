using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectModeForUniTSAttribute : DLMSAttribute<DLMSAutoConnectMode>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION };

        public AutoConnectModeForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsEnum((byte)Value); } }

        protected override void OnAcquireValue(object value)
        {
            byte mode = (byte)value;
            Value = (DLMSAutoConnectMode)mode;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IsSacCommunicationEnabled.Value ? DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod : DLMSAutoConnectMode.NoAutoDialling);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(Value == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(valuesForWriting.IsSacCommunicationEnabled.Value, valuesForWriting.IsSacCommunicationEnabled.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IsSacCommunicationEnabled.Invalidate(exInvalidate);
        }

        public override DLMSAutoConnectMode Value { get; protected set; }
    }
}
