using TammMobile.Comm.Dlms.Types.Historical.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Events
{
    public class NonMetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSEventLogbookFiorentiniSSMCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE };

        public NonMetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 1 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSEventLogbookFiorentiniSSMCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSEventLogbookFiorentiniSSMCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);
            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData eventLogbookCounterDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                            new Tsm.Dlms.Type.DlmsLongUnsigned(1),
                                                            new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 7, 0, 99, 98, 128, 1 }),
                                                            new Tsm.Dlms.Type.DlmsInteger(2),
                                                            new Tsm.Dlms.Type.DlmsLongUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {eventLogbookCounterDef,
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSEventLogbookFiorentiniSSMCaptureObjectSearch Value { get; protected set; }
    }
}
