using TammMobile.Comm.Dlms.Attributes.DlmsBase.Historical;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Types.Historical.LoadProfile;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Readings
{
    public class DailyLoadProfileCaptureObjectsForWaterTechUniTSAttribute
                    : DailyLoadProfileUIntCaptureObjectsForDlmsAttribute
                        <
                            DLMSDailyLoadProfileWaterTechWtCaptureObjects,
                            DLMSDailyLoadProfileWaterTechWtCaptureObjectsSearch
                        >
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DAILY_TOTALIZERS_DOWNLOAD_RECORDS_WATERTECH_NBIOT };

        public DailyLoadProfileCaptureObjectsForWaterTechUniTSAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 3, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DailyLoadProfileCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DLMSDailyLoadProfileWaterTechWtCaptureObjectsSearch value, TammDeviceValueException valueException, bool isExpected)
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
    }
}
