using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Types.Historical.ItronGallus;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.ItronGallus.Readings.DailyLoadProfile
{
    //TMBL [DailyLoadProfile] done 2
    public class DailyLoadProfileCaptureObjectsForItronGallusAttribute
                : DailyLoadProfileUIntCaptureObjectsForDlmsAttribute<DLMSItronGallusDailyLoadProfileCaptureObjects, DLMSItronGallusDailyLoadProfileCaptureObjectsSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS };

        public DailyLoadProfileCaptureObjectsForItronGallusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileCaptureObjectsForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DLMSItronGallusDailyLoadProfileCaptureObjectsSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData unixTimeDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                 new Tsm.Dlms.Type.DlmsUnsigned(1),
                                                 new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                                 new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                                 new Tsm.Dlms.Type.DlmsUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                               unixTimeDef,
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(this.Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        protected override DLMSItronGallusDailyLoadProfileCaptureObjectsSearch OnSetSearchCriteriaValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            //skip device values
            return new DLMSItronGallusDailyLoadProfileCaptureObjectsSearch();
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            //skip device values
        }
    }
}