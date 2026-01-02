using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Communication;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Communication
{
    public class AutoConnectCallingWindowForMetersitDnGprsAttribute : AutoConnectCallingWindowBaseAttribute
    {
        private const int dailyRepetitionPeriod = 86400;

        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP1 };

        public AutoConnectCallingWindowForMetersitDnGprsAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectCallingWindowForMetersitDnGprsAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMSWindowElement CreateDisabledWindowElement()
        {
            return DLMSWindowElement.CreateDisabledForUniTS();
        }

        public override DlmsData TypedValue { get { return GetTypedValue(); } }

        protected override DlmsData GetTypedValue()
        {
            DlmsOctetString typedWindowElements = new DlmsOctetString();

            if (Value is not null && Value.Count > 0)
            {
                byte[] startTimeOctets = Value[0].StartTime.GetBytes();

                DateTime dtToday = DateTime.Today;

                typedWindowElements = new DlmsOctetString(new byte[]{(byte)(dtToday.Year >> 8),
                                                      (byte)(dtToday.Year & 0xff),
                                                      (byte)dtToday.Month,
                                                      (byte)dtToday.Day,
                                                      0xff,//DayOfWeek
                                                      startTimeOctets[5],
                                                      startTimeOctets[6],
                                                      0x00,
                                                      0xff,//Hundreds, not specified
                                                      0x80,//Deviation, 0x8000 not specified (see BB pag.46)
                                                      0x00,//Deviation
                                                      0xff});
            }
            else
            {
                typedWindowElements = new DlmsOctetString(new byte[]{(byte)(DLMSDateTime.LastJudgmentYear >> 8),
                                                      (byte)(DLMSDateTime.LastJudgmentYear  & 0xff),
                                                      0x08,
                                                      0x08,
                                                      0x08,//DayOfWeek
                                                      0x08,
                                                      0x08,
                                                      0x08,
                                                      0x00,//Hundreds, not specified
                                                      0x80,//Deviation, 0x8000 not specified (see BB pag.46)
                                                      0x00,//Deviation
                                                      0xff});
            }
            DlmsData weStructure = new DlmsStruct(new DlmsData[] { typedWindowElements, new DlmsDoubleLongUnsigned(dailyRepetitionPeriod) });
            return weStructure;
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSWindowElement> windowElements = new List<DLMSWindowElement>();

            DlmsData[] dlmsData = ((object)value) as DlmsData[];
            DlmsOctetString _dlmsData = (DlmsOctetString)dlmsData[0];

            DLMSDateTime dtStart = new DLMSDateTime(_dlmsData.Value);
            uint repetitionPeriod = (uint)dlmsData[1].Value;

            if (IsValidCallingWindow(dtStart, repetitionPeriod))
            {
                windowElements.Add(new DLMSWindowElement(dtStart, dtStart));
            }

            SetValue(windowElements);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<DLMSWindowElement> elements = new List<DLMSWindowElement>();
            DLMSWindowElement windowElement = DLMSWindowElement.CreateForDay(valuesForWriting.AwakeningTime1.Value.Value);

            if (windowElement is not null)
                elements.Add(windowElement);
            SetValue(elements);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.WakeUpDurationMinutes.SetValue(IsValid ? FirstWindowDurationOrDefault(valuesForReading.Model) : (int?)null, ValueException);

            Action<IDeviceValue<TimeSpan?>, DLMSWindowElement> assignAwakeningTime = (ts, we) =>
            {
                ts.SetValue(IsValid ? we?.AsTimeSpan : null, ValueException);
            };
            assignAwakeningTime(valuesForReading.AwakeningTime1, Value.IfNotNull(x => x.Count > 0 ? x[0] : null));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sbValue = new StringBuilder();

            values.AwakeningTimes.Each(x =>
            {
                if (x is not null)
                    sbValue.AppendWithSeparator(x.IfNotNull(y => y.ToString()), DLMSDescriptionsHelper.ValuesSeparator);
            });

            return sbValue.ToString();
        }

        public override List<DLMSWindowElement> Value { get; protected set; }

        private TimeSpan? FirstWindowStartValue
        {
            get
            {
                TimeSpan? firstValue = Value.IfNotNull(x => x.FirstOrDefault()).IfNotNull(x => new TimeSpan(x.StartTime.Value.Hour, x.StartTime.Value.Minute, x.StartTime.Value.Second));
                return firstValue;
            }
        }

        private TimeSpan? FirstWindowEndValue
        {
            get
            {
                TimeSpan? endValue = Value.IfNotNull(x => x.FirstOrDefault()).IfNotNull(x => new TimeSpan(x.EndTime.Value.Hour, x.EndTime.Value.Minute, x.EndTime.Value.Second));
                return endValue;
            }
        }

        private int FirstWindowDurationOrDefault(IDeviceModel model)
        {
            int duration;

            TimeSpan? startValue = FirstWindowStartValue;
            TimeSpan? endValue = FirstWindowEndValue;

            if (startValue is not null && endValue is not null)
                duration = Convert.ToInt32((endValue.Value - startValue.Value).TotalMinutes, CultureInfo.InvariantCulture);
            else
                duration = model.WakeUpDurationMinutesOrDefault;

            return duration;
        }

        public override bool IsValid { get { return ValueException is null && Value is not null && Value.Count > 0; } }

        private static bool IsValidCallingWindow(DLMSDateTime cw, uint repetitionPeriod)
        {
            return !cw.Missing.HasFlag(DLMSDateTimesMissing.Hour)
                && !cw.Missing.HasFlag(DLMSDateTimesMissing.Minute)
                && repetitionPeriod == dailyRepetitionPeriod;
        }
    }
}