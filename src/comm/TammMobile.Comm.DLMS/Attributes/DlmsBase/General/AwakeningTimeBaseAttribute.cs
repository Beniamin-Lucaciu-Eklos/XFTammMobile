using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class AwakeningTimeBaseAttribute : DLMSAttribute<List<DLMSPM1ExecutionTime>>
    {
        protected const int MaxAllowedElementsCount = 4;

        public AwakeningTimeBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, TammDeviceFieldModelParam[] modelParams)
           : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return GetTypedValue(); } }

        protected Tsm.Dlms.Type.DlmsData GetTypedValue()
        {
            Tsm.Dlms.Type.DlmsData typedArray;

            if (Value is not null && Value.Count > 0)
            {
                List<Tsm.Dlms.Type.DlmsData> typedStructures = new List<Tsm.Dlms.Type.DlmsData>();
                Value.Each(element => typedStructures.Add(element.GetTypedValue()));
                typedArray = new Tsm.Dlms.Type.DlmsArray(typedStructures.ToArray());
            }
            else
            {
                typedArray = new Tsm.Dlms.Type.DlmsArray();
            }

            return typedArray;
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSPM1ExecutionTime> elements = new List<DLMSPM1ExecutionTime>();

            foreach (Tsm.Dlms.Type.DlmsStruct arrayElement in (Tsm.Dlms.Type.DlmsData[])value)
            {
                /* DlmsStruct (arrayElement)
                       DlmsOctectString
                            byte[]
                       DlmsOctectString
                            byte[]
                */
                Tsm.Dlms.Type.DlmsOctetString date = (Tsm.Dlms.Type.DlmsOctetString)arrayElement.Value[1];
                Tsm.Dlms.Type.DlmsOctetString time = (Tsm.Dlms.Type.DlmsOctetString)arrayElement.Value[0];

                DLMSPM1ExecutionTime executionTime = new DLMSPM1ExecutionTime(date.Value, time.Value);
                elements.Add(executionTime);
            }

            SetValue(elements);
        }

        public void SetValue(IDeviceValues values)
        {
            List<DLMSPM1ExecutionTime> elements = ToPM1ExecutionTimes(values);
            base.SetValue(elements);
        }

        public static List<DLMSPM1ExecutionTime> ToPM1ExecutionTimes(IDeviceValues values)
        {
            List<DLMSPM1ExecutionTime> elements = new List<DLMSPM1ExecutionTime>();

            foreach (IDeviceValue<TimeSpan?> ts in values.AwakeningTimes)
            {
                if (ts.Value is not null)
                    elements.Add(DLMSPM1ExecutionTime.CreateForEveryDay(ts.Value.Value));
            }

            return elements;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Action<IDeviceValue<TimeSpan?>, DLMSPM1ExecutionTime> assignPushTime = new Action<IDeviceValue<TimeSpan?>, DLMSPM1ExecutionTime>((ts, et) =>
            {
                ts.SetValue(IsValid ? et?.Value.TryExtractTime() : null, ValueException);
            });

            assignPushTime(valuesForReading.AwakeningTime1, Value?.Count > 0 ? Value[0] : null);
            assignPushTime(valuesForReading.AwakeningTime2, Value?.Count > 1 ? Value[1] : null);
            assignPushTime(valuesForReading.AwakeningTime3, Value?.Count > 2 ? Value[2] : null);
            assignPushTime(valuesForReading.AwakeningTime4, Value?.Count > 3 ? Value[3] : null);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.AwakeningTime2.SetValue(valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime2.ValueException);
            valuesForReading.AwakeningTime3.SetValue(valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime3.ValueException);
            valuesForReading.AwakeningTime4.SetValue(valuesForWriting.AwakeningTime4.Value, valuesForWriting.AwakeningTime4.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime2.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime3.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime4.Invalidate(exInvalidate);
        }

        public override List<DLMSPM1ExecutionTime> Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException is null && Value is not null && Value.Count > 0 && Value.Count <= MaxAllowedElementsCount; } }
    }
}