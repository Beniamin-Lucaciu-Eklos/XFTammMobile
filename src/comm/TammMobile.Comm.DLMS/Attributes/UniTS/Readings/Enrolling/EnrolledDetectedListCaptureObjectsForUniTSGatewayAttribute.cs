using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using TammMobile.Comm.DLMS.Types.Historical.Enrolling;

namespace TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling
{
    public class EnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute : DLMSAttribute<DLMSEnrolledDetectedListCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENROLLED_DETECTED_LIST_DOWNLOAD_RECORDS };

        public EnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute(ITMDevice device)
            : base(new byte[] { 0, 1, 21, 0, 1, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSEnrolledDetectedListCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NotEnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSEnrolledDetectedListCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            Tsm.Dlms.Type.DlmsData unixTimeDef = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{
                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(1),
                                                 new Tsm.Dlms.Type.DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                                 new Tsm.Dlms.Type.DlmsInteger((sbyte)2),
                                                 new Tsm.Dlms.Type.DlmsLongUnsigned(0)});

            Tsm.Dlms.Type.DlmsData parameter = new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[]{unixTimeDef,
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(this.Value.FromIndex),
                                               new Tsm.Dlms.Type.DlmsLongUnsigned(this.Value.ToIndex),
                                               new Tsm.Dlms.Type.DlmsArray() });

            TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        public override DLMSEnrolledDetectedListCaptureObjectSearch Value { get; protected set; }
    }
}
