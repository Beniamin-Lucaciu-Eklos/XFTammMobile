using TammMobile.Comm.Dlms.Types.Historical.Events;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class MetrologicalLogbookCaptureObjectsForUniTSAttribute : DLMSAttribute<DLMSMetrologicalEventLogbookCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        public MetrologicalLogbookCaptureObjectsForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 1, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSMetrologicalEventLogbookCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogbookCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSMetrologicalEventLogbookCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData metrologicalEventCounterDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(1),
                                                                 new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)15, (byte)1, (byte)255 }),
                                                                 new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{metrologicalEventCounterDef,
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(this.Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(this.Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSMetrologicalEventLogbookCaptureObjectSearch Value { get; protected set; }
    }
}
