using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_STATUS_FIORENTINI_SSM_ICON250_LTE };

        public PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte commStatusValue = (PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte)(byte)value;

            if (commStatusValue is PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.ModemStartup
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.ModemNotResponding
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.ModemErrorResponse
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.SocketOperationalError
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushFailed
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.SimNotPresent
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.IccdError
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmKO
                or PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmOK)
            {
                SetValue(commStatusValue);
            }
            else
            {
                SetValue(PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.Undefined);
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte.SetValue(Value, ValueException);
        }

        public override PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte Value { get; protected set; }
    }
}
