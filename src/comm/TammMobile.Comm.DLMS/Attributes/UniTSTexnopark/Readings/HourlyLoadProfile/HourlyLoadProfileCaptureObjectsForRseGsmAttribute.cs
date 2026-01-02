using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSTexnopark.Readings.HourlyLoadProfile
{
    public class HourlyLoadProfileCaptureObjectsForRseGsmAttribute : DLMSAttribute<DLMSFiorentiniRseHourlyLoadProfileCaptureObjectsSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_DOWNLOAD_RECORDS_FIORENTINI_RSE };
        public HourlyLoadProfileCaptureObjectsForRseGsmAttribute(ITMDevice device)
            : base(new byte[] { 7, 1, 99, 99, 2, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSFiorentiniRseHourlyLoadProfileCaptureObjectsSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileCaptureObjectsForRseGsmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSFiorentiniRseHourlyLoadProfileCaptureObjectsSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData unixTimeDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(1),
                                                 new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                                 new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{unixTimeDef,
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSFiorentiniRseHourlyLoadProfileCaptureObjectsSearch Value { get; protected set; }
    }
}
