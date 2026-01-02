using TammMobile.Comm.Dlms.Types.Historical.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Events
{
    public class MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE };

        public MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 2 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData metrologicalEventCounterDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(1),
                                                                 new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 7, 0, 99, 98, 128, 2 }),
                                                                 new Tsm.Dlms.Type.DlmsInteger(2),
                                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{metrologicalEventCounterDef,
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSMetrologicalEventLogbookFiorentiniSSMCaptureObjectSearch Value { get; protected set; }
    }
}