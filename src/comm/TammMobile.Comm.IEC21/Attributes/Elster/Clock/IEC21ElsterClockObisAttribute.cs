using System;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Clock
{
    public class IEC21ElsterClockObisAttribute : IEC21TMDeviceField<DateTime>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public IEC21ElsterClockObisAttribute(ITMDevice device)
            : base("861001", "07", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterClockObisAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            string retValData = value[0];
            DateTime dtResult = DateTime.MaxValue;

            try
            {
                string retValOra = retValData.Substring(4, 2) + retValData.Substring(2, 2) + retValData.Substring(0, 2);

                int m;
                if (int.TryParse(retValData.Substring(8, 1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out m) == false)
                {
                    //TrnLogger.Instance.WriteTrace("Date object invalid or not received, unable to adjust clock: {0}" + retValData);
                    dtResult = DateTime.MinValue;
                }
                m &= 0x1;
                int n;
                if (int.TryParse(retValData.Substring(6, 1), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out n) == false)
                {
                    //TrnLogger.Instance.WriteTrace("Date object invalid or not received, unable to adjust clock: {0}" + retValData);
                    dtResult = DateTime.MinValue;
                }
                n &= 0x3;
                retValData = retValData.Substring(12, 2) + m.ToString() + retValData.Substring(9, 1) + n.ToString() + retValData.Substring(7, 1);

                DateTime dtDate = ElsterHelper.ExtractClockDate(retValData);
                if (dtDate == DateTime.MinValue)
                    dtResult = DateTime.MinValue;

                TimeSpan dtTime = ElsterHelper.ExtractClockTime(retValOra);
                if (dtTime == TimeSpan.MinValue)
                    dtResult = DateTime.MinValue;

                if (dtResult != DateTime.MinValue)
                    Value = dtDate + dtTime;
                else
                    Value = dtResult;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalDateTime.Value);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string dt = Value.ToString("ssmmHHddMM00yy");

                return new IEC21TypedValue
                {
                    { Register, dt }
                };
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
        }

        public override DateTime Value { get; protected set; }
    }
}
