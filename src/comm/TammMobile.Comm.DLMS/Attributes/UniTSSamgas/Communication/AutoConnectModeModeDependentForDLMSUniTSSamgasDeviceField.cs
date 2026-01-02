using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField : AutoConnectModeForUniTSAttribute
    {
        protected new static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENABLE_SAC_COMMUNICATION_MODE_DEPENDENT_SAMGAS };

        public AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField(ITMDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectModeModeDependentForDLMSUniTSSamgasDeviceField), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IsSacCommunicationEnabled.Value ? DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod : DLMSAutoConnectMode.NoAutoDialling);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(Value == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod
                                                                || Value == DLMSAutoConnectMode.ConnectMethod, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IsSacCommunicationEnabled.SetValue(valuesForWriting.IsSacCommunicationEnabled.Value, valuesForWriting.IsSacCommunicationEnabled.ValueException);
        }
    }
}