using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class ReadingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<PairingCommunicationModuleReading>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.COMMUNICATION_MODULE_PAIRING_FIORENTINI_SSM_ICON250_LTE };

        public ReadingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 128, 93, 39, 255, 41 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReadingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((PairingCommunicationModuleReading)(ushort)value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentPairingCommunicationModule.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentPairingCommunicationModule.Invalidate(exInvalidate);
        }

        public override PairingCommunicationModuleReading Value { get; protected set; }
    }
}