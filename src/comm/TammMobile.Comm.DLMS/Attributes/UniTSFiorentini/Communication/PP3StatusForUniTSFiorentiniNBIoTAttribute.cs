using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class PP3StatusForUniTSFiorentiniNBIoTAttribute : DLMSAttribute<DLMSPP3FiorentiniNBioTStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NBIOT_STATUS_FIORENTINI };

        public PP3StatusForUniTSFiorentiniNBIoTAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3StatusForUniTSFiorentiniNBIoTAttribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSFiorentiniNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((DLMSPP3FiorentiniNBioTStatus)(byte)value);
        }

        public PPCommunicationStatus CustomValue
        {
            get
            {
                switch (Value)
                {
                    case DLMSPP3FiorentiniNBioTStatus.TransmissionSessionCompletedAndPSMActive:
                        return PPCommunicationStatus.TransmissionSessionCompletedAndPSMActive;

                    case DLMSPP3FiorentiniNBioTStatus.ErrorOfAccessCommunicationModule:
                        return PPCommunicationStatus.ErrorOfAccessCommunicationModule;

                    case DLMSPP3FiorentiniNBioTStatus.NoNetworkConnection:
                        return PPCommunicationStatus.NoNetworkConnection;

                    case DLMSPP3FiorentiniNBioTStatus.WrongSIMPIN:
                        return PPCommunicationStatus.WrongSIMPIN;

                    case DLMSPP3FiorentiniNBioTStatus.ModemStartUp:
                        return PPCommunicationStatus.ModemStartUp;

                    case DLMSPP3FiorentiniNBioTStatus.Nd1:
                        return PPCommunicationStatus.Nd1;

                    case DLMSPP3FiorentiniNBioTStatus.Nd2:
                        return PPCommunicationStatus.Nd2;

                    case DLMSPP3FiorentiniNBioTStatus.Nd3:
                        return PPCommunicationStatus.Nd3;

                    case DLMSPP3FiorentiniNBioTStatus.Nd4:
                        return PPCommunicationStatus.Nd4;

                    case DLMSPP3FiorentiniNBioTStatus.Nd5:
                        return PPCommunicationStatus.Nd5;

                    case DLMSPP3FiorentiniNBioTStatus.Nd6:
                        return PPCommunicationStatus.Nd6;

                    case DLMSPP3FiorentiniNBioTStatus.FramePushTransmission:
                        return PPCommunicationStatus.FramePushTransmission;

                    case DLMSPP3FiorentiniNBioTStatus.NBIoTNetworkAttached:
                        return PPCommunicationStatus.NBIoTNetworkAttached;

                    case DLMSPP3FiorentiniNBioTStatus.TransmissionSessionCompletedAndPSMInactive:
                        return PPCommunicationStatus.TransmissionSessionCompletedAndPSMInactive;

                    case DLMSPP3FiorentiniNBioTStatus.CommunicationAttemptDenied:
                        return PPCommunicationStatus.CommunicationAttemptDenied;

                    case DLMSPP3FiorentiniNBioTStatus.TransmissionSessionCompletedAndPDPContextLoss:
                        return PPCommunicationStatus.TransmissionSessionCompletedAndPDPContextLoss;

                    default:
                        return PPCommunicationStatus.CallUnsuccessful;
                }
            }
        }

        public override DLMSPP3FiorentiniNBioTStatus Value { get; protected set; }
    }
}
