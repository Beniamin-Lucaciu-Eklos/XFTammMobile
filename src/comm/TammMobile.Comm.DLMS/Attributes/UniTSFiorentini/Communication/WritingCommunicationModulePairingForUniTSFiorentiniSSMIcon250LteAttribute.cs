using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class WritingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<PairingCommunicationModuleWriting>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.COMMUNICATION_MODULE_PAIRING_FIORENTINI_SSM_ICON250_LTE };

        public WritingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 128, 93, 39, 255, 41 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WritingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                if (Value == PairingCommunicationModuleWriting.Enable)
                {
                    return new Tsm.Dlms.Type.DlmsLongUnsigned(1);
                }
                else
                {
                    return new Tsm.Dlms.Type.DlmsLongUnsigned(0);
                }
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PairingCommunicationModule.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PairingCommunicationModule.SetValue(valuesForWriting.PairingCommunicationModule.Value, valuesForWriting.PairingCommunicationModule.ValueException);
        }

        protected override void OnAcquireValue(object value)
        {
            //Nothing to do
        }

        public override PairingCommunicationModuleWriting Value { get; protected set; }
    }
}
