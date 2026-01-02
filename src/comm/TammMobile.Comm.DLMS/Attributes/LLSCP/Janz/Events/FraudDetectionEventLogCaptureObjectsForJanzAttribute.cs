using TammMobile.Comm.Dlms.Types.Readings.Events;
using TammMobile.Comm.Dlms.Types.Readings.Janz;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.Tamm.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public class FraudDetectionEventLogCaptureObjectsForJanzAttribute : EventLogCaptureObjectsBaseForJanzAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FRAUD_EVENT };

        public FraudDetectionEventLogCaptureObjectsForJanzAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 99, 98, 1, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FraudDetectionEventLogCaptureObjectsForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMSEventLogCaptureObjectsBase ParseCaptureObject(object[] rawValue)
        {
            return new DLMSFraudDetectionEventLogCaptureObjectsForJanz(rawValue);
        }

        public override DeviceSearchCriteria Value { get; protected set; }
    }
}
