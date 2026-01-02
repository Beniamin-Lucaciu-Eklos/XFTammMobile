using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Comm.Shared;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.DailyLoadProfile
{
    public class DailyLoadProfileCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute
        : DailyLoadProfileUIntCaptureObjectsForDlmsAttribute
            <
                DLMSFiorentiniSsmIcon250LteDailyLoadProfileCaptureObjects,
                DLMSFiorentiniSsmIcon250LteDailyLoadProfileCaptureObjectsSearch
            >
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS_FIORENTINI_SSM_ICON250_LTE };

        public DailyLoadProfileCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 98, 128, 8 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DLMSFiorentiniSsmIcon250LteDailyLoadProfileCaptureObjectsSearch value, TammDeviceValueException valueException, bool isExpected)
        {            
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData unixTimeDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(1),
                                                 new Tsm.Dlms.Type.DlmsOctetString(new byte[] { 0, 0, 1, 1, 0, 255 }),
                                                 new Tsm.Dlms.Type.DlmsInteger(2),
                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(0) });

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{unixTimeDef,
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }
    }
}