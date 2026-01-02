using TammMobile.Comm.Dlms.Methods;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.DLMS.Methods.UniTSFiorentini.Readings
{
    public class ResetMetrologicalLogbookForUniTSFiorentiniSSMIcon250LteMethod : DLMSMethod<sbyte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_RESET_FIORENTINI_SSM_ICON250_LTE };

        public ResetMetrologicalLogbookForUniTSFiorentiniSSMIcon250LteMethod(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 2 }, 7, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ResetMetrologicalLogbookForUniTSFiorentiniSSMIcon250LteMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return new Tsm.Dlms.Type.DlmsInteger(Value); } }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(0);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MetrologicalEventDownloadableRecords.SetValue(0, ValueException);
        }
    }
}
