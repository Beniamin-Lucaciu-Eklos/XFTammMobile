using System;
using TammMobile.Comm.Dlms.Types.Historical.Events.ItronCorus;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.Events
{
    public class MetrologicalLogBookCaptureObjectsForItronCorusAttribute : DLMSAttribute<DLMSItronCorusMetrologicalEventLogbookCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.METROLOGICAL_EVENT_DOWNLOAD_RECORDS };

        public MetrologicalLogBookCaptureObjectsForItronCorusAttribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 0, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            ReadMode = TammDeviceFieldReadMode.Selector;
            WriteMode = TammDeviceFieldWriteMode.None;
            Value = new DLMSItronCorusMetrologicalEventLogbookCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookCaptureObjectsForItronCorusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.SetData((object[])value, Device.Model.DefaultScaler, Device.Logger);
        }

        public override void SetValue(DLMSItronCorusMetrologicalEventLogbookCaptureObjectSearch value, TammDeviceValueException valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            const int selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

            DlmsOctetString from = BuildClockOctetString(value.FromIndex);

            DlmsOctetString to = BuildClockOctetString(value.ToIndex);

            DlmsData parameter = new DlmsStruct(new DlmsData[]{
                 new DlmsNull(),
                 from,
                 to
                });

            TSMSelector = new Tsm.Dlms.DlmsSelectiveAccessDescriptor(selector, parameter);
        }

        private static DlmsOctetString BuildClockOctetString(DateTime date)
        {
            DlmsDateTime dlmsDate = new DlmsDateTime(date);

            return new DlmsOctetString((byte)(dlmsDate.Value.Year >> 8),
                                       (byte)(dlmsDate.Value.Year & 0xff),
                                       (byte)dlmsDate.Value.Month,
                                       dlmsDate.Value.DayOfMonth,
                                       (byte)dlmsDate.Value.DayOfWeek,
                                       //(byte)DlmsDateTimeConstants.DayOfWeek.NotSpecified,//DayOfWeek
                                       dlmsDate.Value.Hour,
                                       dlmsDate.Value.Minute,
                                       dlmsDate.Value.Second,
                                       0,//Hundredths
                                       0,//Deviation
                                       60,//Deviation
                                       0);//Status
                                          //0x80,
                                          //0x00,
                                          //0x80);
                                          //(byte)DlmsDateTimeConstants.Status.NotSpecified,//Deviation
                                          //(byte)DlmsDateTimeConstants.Status.NotSpecified,//Deviation
                                          //(byte)DlmsDateTimeConstants.Status.NotSpecified);//Status
        }

        public override DLMSItronCorusMetrologicalEventLogbookCaptureObjectSearch Value { get; protected set; }
    }
}
