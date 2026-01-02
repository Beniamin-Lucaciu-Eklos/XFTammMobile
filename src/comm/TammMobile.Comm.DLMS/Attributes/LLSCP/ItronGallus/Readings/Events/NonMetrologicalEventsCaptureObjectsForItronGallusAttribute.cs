using TammMobile.Comm.Dlms.Types.Historical.Events.ItronGallus;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Readings.Events
{
    public class NonMetrologicalEventsCaptureObjectsForItronGallusAttribute : DLMSAttribute<DLMSItronGallusEventLogbookCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NON_METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        public NonMetrologicalEventsCaptureObjectsForItronGallusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSItronGallusEventLogbookCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalEventsCaptureObjectsForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSItronGallusEventLogbookCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;


            Tsm.Dlms.Type.DlmsData eventLogbookCounterDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                            new Tsm.Dlms.Type.DlmsUnsigned(1),
                                                            new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)15, (byte)2, (byte)255 }),
                                                            new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                                            new Tsm.Dlms.Type.DlmsUnsigned(0)});

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{eventLogbookCounterDef,
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSItronGallusEventLogbookCaptureObjectSearch Value { get; protected set; }
    }
}
