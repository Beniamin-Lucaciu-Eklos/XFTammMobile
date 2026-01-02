using System;
using System.Collections.Generic;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class PushSchedulerBaseExecutionTimeForUniTS12Attribute : DLMSAttribute<List<DLMSPushSchedulerExecutionTime>>
    {
        protected const int MaxAllowedElementsCount = 4;

        public PushSchedulerBaseExecutionTimeForUniTS12Attribute(byte[] obis, ushort classID, byte id, ITMDevice device, MicroOperationParam microOpeParam, TammDeviceFieldModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override DlmsData TypedValue { get { return GetTypedValue(); } }

        protected virtual DlmsData GetTypedValue()
        {
            DlmsData typedArray;

            if (Value is not null && Value.Count > 0)
            {
                List<DlmsData> typedStructures = new List<DlmsData>();
                Value.Each(element => typedStructures.Add(element.GetTypedValue()));
                typedArray = new DlmsArray(typedStructures.ToArray());
            }
            else
            {
                typedArray = new DlmsArray();
            }

            return typedArray;
        }

        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting);
        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting);
        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting);
        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting);

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<DLMSPushSchedulerExecutionTime> values = new List<DLMSPushSchedulerExecutionTime>();
            IDeviceValue<PushSchedulerExecutionTime> et1 = GetExecutionTime1(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> et2 = GetExecutionTime2(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> et3 = GetExecutionTime3(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> et4 = GetExecutionTime4(valuesForWriting, true);

            if (et1 is not null && et1.IsValid)
                values.Add(new DLMSPushSchedulerExecutionTime(et1.Value));

            if (et2 is not null && et2.IsValid)
                values.Add(new DLMSPushSchedulerExecutionTime(et2.Value));

            if (et3 is not null && et3.IsValid)
                values.Add(new DLMSPushSchedulerExecutionTime(et3.Value));

            if (et4 is not null && et4.IsValid)
                values.Add(new DLMSPushSchedulerExecutionTime(et4.Value));

            SetValue(values);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsOctetString date;
            DlmsOctetString time;

            try
            {
                List<DLMSPushSchedulerExecutionTime> elements = new List<DLMSPushSchedulerExecutionTime>();

                foreach (DlmsStruct arrayElement in (DlmsData[])value)
                {
                    date = (DlmsOctetString)arrayElement.Value[1];
                    time = (DlmsOctetString)arrayElement.Value[0];

                    DLMSPushSchedulerExecutionTime executionTime = new DLMSPushSchedulerExecutionTime(date.Value, time.Value);
                    if (executionTime.IsSpecified())
                        elements.Add(executionTime);
                }

                SetValue(elements);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Action<IDeviceValue<PushSchedulerExecutionTime>, DLMSPushSchedulerExecutionTime> assignExecutionTime = new Action<IDeviceValue<PushSchedulerExecutionTime>, DLMSPushSchedulerExecutionTime>((ts, et) =>
            {
                ts.SetValue(IsValid ? et?.Value : null, ValueException);
            });
            IDeviceValue<PushSchedulerExecutionTime> et1 = GetExecutionTime1(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> et2 = GetExecutionTime2(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> et3 = GetExecutionTime3(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> et4 = GetExecutionTime4(valuesForReading, false);

            assignExecutionTime(et1, Value?.Count > 0 ? Value[0] : null);
            assignExecutionTime(et2, Value?.Count > 1 ? Value[1] : null);
            assignExecutionTime(et3, Value?.Count > 2 ? Value[2] : null);
            assignExecutionTime(et4, Value?.Count > 3 ? Value[3] : null);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            IDeviceValue<PushSchedulerExecutionTime> ret1 = GetExecutionTime1(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> ret2 = GetExecutionTime2(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> ret3 = GetExecutionTime3(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> ret4 = GetExecutionTime4(valuesForReading, false);

            IDeviceValue<PushSchedulerExecutionTime> wet1 = GetExecutionTime1(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> wet2 = GetExecutionTime2(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> wet3 = GetExecutionTime3(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> wet4 = GetExecutionTime4(valuesForWriting, true);

            ret1.SetValue(wet1.Value, wet1.ValueException);
            ret2.SetValue(wet2.Value, wet2.ValueException);
            ret3.SetValue(wet3.Value, wet3.ValueException);
            ret4.SetValue(wet4.Value, wet4.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            GetExecutionTime1(valuesForReading, false).Invalidate(exInvalidate);
            GetExecutionTime2(valuesForReading, false).Invalidate(exInvalidate);
            GetExecutionTime3(valuesForReading, false).Invalidate(exInvalidate);
            GetExecutionTime4(valuesForReading, false).Invalidate(exInvalidate);
        }

        public override List<DLMSPushSchedulerExecutionTime> Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException is null && Value is not null && Value.Count > 0 && Value.Count <= MaxAllowedElementsCount; } }
    }
}