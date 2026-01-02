using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Clock
{
    //TMBL: da ripristinare da wpf
    public class ClockTimeForUniTSAttribute : DLMSDateTimeAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public ClockTimeForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 1, 0, 0, 255 }, 8, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ClockTimeForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam SupportedMicroOpeParam, TammDeviceFieldModelParam[] SupportedModelParams)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            //TMBL: da ripristinare da wpf


            byte[] octString = (byte[])value;

            //hundred..
            if (octString[8] > 99)
                octString[8] = 0;


            //deviation...
            octString[9] = 0;
            octString[10] = 0;

            Value = new DlmsDateTime((ushort)((octString[0] << 8) | octString[1]),
                                     (DlmsDateTimeConstants.Month)octString[2],
                                     octString[3],
                                     (DlmsDateTimeConstants.DayOfWeek)octString[4],
                                     octString[5],
                                     octString[6],
                                     octString[7],
                                     octString[8],
                                     (short)((octString[9] << 8) | octString[10]),
                                     (DlmsDateTimeConstants.Status)octString[11]);

        }

        public override DlmsData TypedValue
        {
            get
            {
                return new DlmsOctetString(new byte[]{(byte)(Value.Value.Year >> 8),
                                                      (byte)(Value.Value.Year & 0xff),
                                                      (byte)Value.Value.Month,
                                                      Value.Value.DayOfMonth,
                                                      0xff,//DayOfWeek
                                                      Value.Value.Hour,
                                                      Value.Value.Minute,
                                                      Value.Value.Second,
                                                      0xff,//Hundredths, not specified
                                                      0x80,//Deviation, 0x8000 not specified (see BB pag.46)
                                                      0x00,//Deviation
                                                      0xff});//Status, not specified
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(new DlmsDateTime(valuesForWriting.LocalDateTime.ActualLocalDateTimeValue));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(this.Value.Value.ToDateTime(), this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.LocalDateTime.Value);
        }
    }
}