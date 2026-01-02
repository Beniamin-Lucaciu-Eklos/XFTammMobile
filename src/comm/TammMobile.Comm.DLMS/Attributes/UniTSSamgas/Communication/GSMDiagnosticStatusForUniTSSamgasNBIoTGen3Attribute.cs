using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute : DLMSAttribute<DLMSSamgasGSMDiagnosticCustomStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.GSM_STATUS_SAMGAS_NBIOT_GEN3 };

        public GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue((DLMSSamgasGSMDiagnosticCustomStatus)(byte)value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.GsmStatusComTestDetailResult.SetValue(Convert.ToUInt32(Value, CultureInfo.InvariantCulture));
        }

        public PPCommunicationStatus CustomValue
        {
            get
            {
                switch (Value)
                {
                    case DLMSSamgasGSMDiagnosticCustomStatus.TransmissionSessionCompletedAndPSMActive:
                        return PPCommunicationStatus.CallSuccessful;

                    case DLMSSamgasGSMDiagnosticCustomStatus.ErrorOfAccessCommunicationModule:
                        return PPCommunicationStatus.ErrorOfAccessCommunicationModule;

                    case DLMSSamgasGSMDiagnosticCustomStatus.ErrorCommunicationModuleConfiguration:
                        return PPCommunicationStatus.ErrorCommunicationModuleConfiguration;

                    case DLMSSamgasGSMDiagnosticCustomStatus.ModemStartUp:
                        return PPCommunicationStatus.ModemStartUp;

                    case DLMSSamgasGSMDiagnosticCustomStatus.WrongSIMPIN:
                        return PPCommunicationStatus.WrongSIMPIN;

                    case DLMSSamgasGSMDiagnosticCustomStatus.NBIoTNetworkAttached:
                    case DLMSSamgasGSMDiagnosticCustomStatus.CommunicationAttemptDenied:
                    case DLMSSamgasGSMDiagnosticCustomStatus.TransmissionSessionCompletedAndPSMInactive:
                    case DLMSSamgasGSMDiagnosticCustomStatus.TransmissionSessionCompletedAndPDPContextLoss:
                        return PPCommunicationStatus.CallUnsuccessful;

                    default:
                        return PPCommunicationStatus.CallInProgress;
                }
            }
        }

        public override DLMSSamgasGSMDiagnosticCustomStatus Value { get; protected set; }
    }
}
