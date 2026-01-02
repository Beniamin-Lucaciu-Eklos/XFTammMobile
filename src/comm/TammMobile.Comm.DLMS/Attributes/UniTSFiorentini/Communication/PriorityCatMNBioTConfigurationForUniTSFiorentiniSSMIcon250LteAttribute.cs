using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class PriorityCatMNBioTConfigurationForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<CommunicationPriority>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.COMMUNICATION_PRIORITY_FIORENTINI_SSM_ICON250_LTE };

        private const string NBIOT = "0302";
        private const string CATM = "0203";

        public PriorityCatMNBioTConfigurationForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 0, 128, 93, 39, 255, 17 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PriorityCatMNBioTConfigurationForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Tsm.Dlms.Type.DlmsVisibleString content;

                switch (Value)
                {
                    case CommunicationPriority.NBIoT:
                        content = new Tsm.Dlms.Type.DlmsVisibleString(NBIOT);
                        break;
                    case CommunicationPriority.CatM:
                        content = new Tsm.Dlms.Type.DlmsVisibleString(CATM);
                        break;
                    default:
                        content = new Tsm.Dlms.Type.DlmsVisibleString(NBIOT);
                        break;
                }

                return content;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.CommunicationPrioritySsmIcon250Lte.Value);
        }

        protected override void OnAcquireValue(object value)
        {
            string commPriority = value as string;

            switch (commPriority)
            {
                case NBIOT:
                    SetValue(CommunicationPriority.NBIoT);
                    break;
                case CATM:
                    SetValue(CommunicationPriority.CatM);
                    break;
                default:
                    SetValue(CommunicationPriority.NBIoT);
                    break;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CommunicationPrioritySsmIcon250Lte.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CommunicationPrioritySsmIcon250Lte.SetValue(valuesForWriting.CommunicationPrioritySsmIcon250Lte.Value, valuesForWriting.CommunicationPrioritySsmIcon250Lte.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CommunicationPrioritySsmIcon250Lte.Invalidate(exInvalidate);
        }

        public override CommunicationPriority Value { get; protected set; }
    }
}
