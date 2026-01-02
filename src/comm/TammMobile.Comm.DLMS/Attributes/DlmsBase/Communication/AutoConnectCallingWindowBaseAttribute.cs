using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Communication
{
    public abstract class AutoConnectCallingWindowBaseAttribute : DLMSAttribute<List<DLMSWindowElement>>
    {
        private const int MaxAllowedWindowElementsCount = 4;
        private int _duration = 5;

        public AutoConnectCallingWindowBaseAttribute(ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 5, device, microOpeParam, modelParams)
        {
        }

        public AutoConnectCallingWindowBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return GetTypedValue(); } }

        protected virtual Tsm.Dlms.Type.DlmsData GetTypedValue()
        {
            Tsm.Dlms.Type.DlmsData typedArray;

            if (Value is not null && Value.Count > 0)
            {
                List<Tsm.Dlms.Type.DlmsData> typedWindowElements = new List<Tsm.Dlms.Type.DlmsData>();

                for (int i = 0; i < Value.Count; i++)
                    typedWindowElements.Add(GetTypedWindowElement(Value[i]));

                for (int i = Value.Count; i < MaxAllowedWindowElementsCount; i++)
                    typedWindowElements.Add(GetTypedWindowElement(CreateDisabledWindowElement()));

                typedArray = new Tsm.Dlms.Type.DlmsArray(typedWindowElements.ToArray());
            }
            else
            {
                typedArray = new Tsm.Dlms.Type.DlmsArray();
            }

            return typedArray;
        }

        protected abstract DLMSWindowElement CreateDisabledWindowElement();

        private Tsm.Dlms.Type.DlmsData GetTypedWindowElement(DLMSWindowElement windowElement)
        {
            Tsm.Dlms.Type.DlmsData startTimeOctets = windowElement.StartTime.GetBytes().ToOctetString();
            Tsm.Dlms.Type.DlmsData endTimeOctets = windowElement.EndTime.GetBytes().ToOctetString();
            Tsm.Dlms.Type.DlmsData weStructure = new Tsm.Dlms.Type.DlmsStruct(startTimeOctets, endTimeOctets);
            return weStructure;
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSWindowElement> windowElements = new List<DLMSWindowElement>();

            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object)value) as Tsm.Dlms.Type.DlmsData[];

            foreach (Tsm.Dlms.Type.DlmsStruct dlmsStruct in dlmsData)
            {
                DLMSDateTime dtStart = new DLMSDateTime((byte[])dlmsStruct.Value[0].Value);
                DLMSDateTime dtEnd = new DLMSDateTime((byte[])dlmsStruct.Value[1].Value);

                if (IsValidCallingWindow(dtStart) && IsValidCallingWindow(dtEnd))
                {
                    windowElements.Add(new DLMSWindowElement(dtStart, dtEnd));
                }
            }

            SetValue(windowElements);
        }

        public void SetValue(int wakeUpDurationMinutes, params TimeSpan?[] times)
        {
            List<DLMSWindowElement> elements = new List<DLMSWindowElement>();

            foreach (TimeSpan? ts in times)
            {
                if (ts is not null)
                    elements.Add(DLMSWindowElement.CreateForEveryDay(ts.Value, wakeUpDurationMinutes));
            }

            for (int i = elements.Count; i < MaxAllowedWindowElementsCount; i++)
            {
                elements.Add(CreateDisabledWindowElement());
            }

            base.SetValue(elements);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            _duration = valuesForWriting.WakeUpDurationMinutes.Value ?? valuesForWriting.Model.WakeUpDurationMinutesOrDefault;
            SetValue(_duration, valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime4.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.WakeUpDurationMinutes.SetValue(IsValid ? FirstWindowDurationOrDefault(valuesForReading.Model) : (int?)null, ValueException);

            Action<IDeviceValue<TimeSpan?>, DLMSWindowElement> assignAwakeningTime = (ts, we) =>
            {
                ts.SetValue(IsValid ? we?.AsTimeSpan : null, ValueException);
            };

            assignAwakeningTime(valuesForReading.AwakeningTime1, Value.IfNotNull(x => x.Count > 0 ? x[0] : null));
            assignAwakeningTime(valuesForReading.AwakeningTime2, Value.IfNotNull(x => x.Count > 1 ? x[1] : null));
            assignAwakeningTime(valuesForReading.AwakeningTime3, Value.IfNotNull(x => x.Count > 2 ? x[2] : null));
            assignAwakeningTime(valuesForReading.AwakeningTime4, Value.IfNotNull(x => x.Count > 3 ? x[3] : null));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.AwakeningTime2.SetValue(valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime2.ValueException);
            valuesForReading.AwakeningTime3.SetValue(valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime3.ValueException);
            valuesForReading.AwakeningTime4.SetValue(valuesForWriting.AwakeningTime4.Value, valuesForWriting.AwakeningTime4.ValueException);
            valuesForReading.WakeUpDurationMinutes.SetValue(_duration, null);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime2.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime3.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime4.Invalidate(exInvalidate);
            valuesForReading.WakeUpDurationMinutes.Invalidate(exInvalidate);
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

        public override bool IsValid { get { return ValueException is null && Value is not null && Value.Count > 0 && Value.Count <= MaxAllowedWindowElementsCount; } }

        private static bool IsValidCallingWindow(DLMSDateTime cw)
        {
            return cw.IsNotSpecifiedYear
                && cw.IsNotSpecifiedMonth
                && cw.IsNotSpecifiedDay
                && !cw.Missing.HasFlag(DLMSDateTimesMissing.Hour)
                && !cw.Missing.HasFlag(DLMSDateTimesMissing.Minute);
        }
    }
}