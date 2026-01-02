//[CR] TODO: il namespace è del SICONIA ma è usato anche dagli RSE di PF...
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSSiconia.Communication
{
    public class MonitoringCommunicationDataForUniTS12Attribute : DLMSAttribute<DLMSMonitoringCommDataParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.MONITORING_COMMUNICATION_DATA };

        public MonitoringCommunicationDataForUniTS12Attribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public MonitoringCommunicationDataForUniTS12Attribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 94, 39, 56, 255 }, 1, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MonitoringCommunicationDataForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSMonitoringCommDataParameters monitoingCommData = new DLMSMonitoringCommDataParameters();

            monitoingCommData.SetMonitoringCommDataParameters(value);

            this.Value = monitoingCommData;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NumberOfActivations.SetValue(Value.NumberOfActivations);
            valuesForReading.TotalTimeOfActivity.SetValue(Value.TotalTimeOfActivity);
            valuesForReading.NumberOfNetworkRegistrations.SetValue(Value.NumberOfNetworkRegistrations);
            valuesForReading.TotalTimeSpentInNetworkRegistration.SetValue(Value.TotalTimeSpentInNetworkRegistration);
            valuesForReading.NumberOfSentBytes.SetValue(Value.NumberOfSentByte);
            valuesForReading.NumberOfReceivedBytes.SetValue(Value.NumberOfReceivedByte);
            valuesForReading.NumberOfReceivedFirmwarePacket.SetValue(Value.NumberOfReceivedFirmwarePacket);
            valuesForReading.TotalTimeSpentInPaging.SetValue(Value.TotalTimeSpentInPaging);
            valuesForReading.TotalTimeSpentInDeepSleep.SetValue(Value.TotalTimeSpentInDeepSleep);
        }

        public override DLMSMonitoringCommDataParameters Value { get; protected set; }
    }
}
