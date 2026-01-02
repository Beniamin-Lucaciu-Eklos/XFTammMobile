using SACObjects.Abstractions.SharedHelpers;
using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication
{
    public class ReadingRemoteCommunicationActivationDateForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DateTime>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.READING_REMOTE_COMMUNICATION_ACTIVATION_DATE_FIORENTINI_SSM_ICON250_LTE };

        public ReadingRemoteCommunicationActivationDateForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 128, 93, 39, 255, 57 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReadingRemoteCommunicationActivationDateForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DateTime dtDateTime = EpochLibrary.Unix.ToDateTime((uint)value);
            SetValue(dtDateTime);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.RemoteCommunicationActivationDate.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.RemoteCommunicationActivationDate.Invalidate(exInvalidate);
        }

        public override DateTime Value { get; protected set; }
    }
}
