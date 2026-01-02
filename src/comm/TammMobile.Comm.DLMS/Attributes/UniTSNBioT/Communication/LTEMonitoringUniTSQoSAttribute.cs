using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBioT.Communication
{
    public class LTEMonitoringUniTSQoSAttribute : DLMSAttribute<LTEQualityOfService>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LTE_QOS_MONITORING };

        public LTEMonitoringUniTSQoSAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public LTEMonitoringUniTSQoSAttribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 11, 0, 255 }, 151, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LTEMonitoringUniTSQoSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new LTEQualityOfService((object[])value, LTEQualityOfService.Format.BlueBook12);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LteQualityOfService.SetValue(Value, ValueException);
        }

        public override LTEQualityOfService Value { get; protected set; }
    }
}
