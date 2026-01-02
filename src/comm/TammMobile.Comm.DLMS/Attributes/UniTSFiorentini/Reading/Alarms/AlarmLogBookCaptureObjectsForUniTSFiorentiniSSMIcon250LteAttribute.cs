using TammMobile.Comm.Dlms.Types.Historical.Alarms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Alarms
{
    public class AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSAlarmLogbookCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ALARM_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE };

        public AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 6 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSAlarmLogbookCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSAlarmLogbookCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsData eventLogbookCounterDef = new DlmsStruct(new DlmsData[] {
                                                            new DlmsLongUnsigned(1),
                                                            new DlmsOctetString(new byte[] { 7, 0, 99, 98, 128, 6 }),
                                                            new DlmsInteger(2),
                                                            new DlmsLongUnsigned(0) });

            DlmsData parameter = new DlmsStruct(new DlmsData[] {eventLogbookCounterDef,
                                               new DlmsLongUnsigned(Value.FromIndex),
                                               new DlmsLongUnsigned(Value.ToIndex),
                                               new DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSAlarmLogbookCaptureObjectSearch Value { get; protected set; }
    }

}
