using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PP3StatusForUniTSSamgasRseNBIoTGen2Attribute : DLMSAttribute<DLMSPP3SamgasNBIoTCustomStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN2 };

        public PP3StatusForUniTSSamgasRseNBIoTGen2Attribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3StatusForUniTSSamgasRseNBIoTGen2Attribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3StatusForUniTSSamgasRseNBIoTGen2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((DLMSPP3SamgasNBIoTCustomStatus)(byte)value);
        }

        public PPCommunicationStatus CustomValue
        {
            get
            {
                switch (Value)
                {
                    case DLMSPP3SamgasNBIoTCustomStatus.TransmissionSessionCompletedAndPSMActive:
                        return PPCommunicationStatus.CallSuccessful;

                    case DLMSPP3SamgasNBIoTCustomStatus.TransmissionSessionCompletedAndPSMInactive:
                        return PPCommunicationStatus.NoNetworkConnection;

                    default:
                        return PPCommunicationStatus.CallInProgress;
                }
            }
        }

        public override DLMSPP3SamgasNBIoTCustomStatus Value { get; protected set; }
    }
}
