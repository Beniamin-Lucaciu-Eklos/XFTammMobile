using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class NBIoTModeEnabledForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<NBIoTMode>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NBIOT_MODE_FIORENTINI_SSM_ICON250_LTE };

        public NBIoTModeEnabledForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 0, 128, 0, 1, 255, 5 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NBIoTModeEnabledForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                switch (Value)
                {
                    case NBIoTMode.RegistrationAtEachCommunication:
                        return new Tsm.Dlms.Type.DlmsUnsigned(0);
                    case NBIoTMode.EnabledCommunication:
                        return new Tsm.Dlms.Type.DlmsUnsigned(1);
                    case NBIoTMode.DisableCommunication:
                        return new Tsm.Dlms.Type.DlmsUnsigned(2);
                    default:
                        return new Tsm.Dlms.Type.DlmsUnsigned(1);
                }
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.NBIoTMode.Value);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((NBIoTMode)(byte)value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NBIoTMode.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.NBIoTMode.SetValue(valuesForWriting.NBIoTMode.Value, valuesForWriting.NBIoTMode.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NBIoTMode.Invalidate(exInvalidate);
        }

        public override NBIoTMode Value { get; protected set; }
    }
}