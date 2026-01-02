using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class WakeUpModemInListeningModeAttribute : CtrDeviceField<List<TimeSpan>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WAKE_UP_IN_LISTENING_MODE };

        public WakeUpModemInListeningModeAttribute(ITMDevice device)
            : base(CtrObj.WakeUp, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.Register;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WakeUpModemInListeningModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            Value = new List<TimeSpan>();
            StrategyWindow sw = value.CurrentDeviceConfiguration.WakeUpConfiguration;
            if (sw != null)
            {
                int hours = sw.TimeON / 3600;
                int mins = (sw.TimeON - hours * 3600) / 60;
                Value.Add(new TimeSpan(hours, mins, 0));
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<TimeSpan> newValue = new List<TimeSpan>();

            List<TimeSpan?> timeSpanList = new List<TimeSpan?>
            {
                valuesForWriting.AwakeningTime1.Value,
                valuesForWriting.AwakeningTime2.Value,
                valuesForWriting.AwakeningTime3.Value,
                valuesForWriting.AwakeningTime4.Value
            };

            foreach (TimeSpan? ts in timeSpanList)
            {
                if (ts != null)
                    newValue.Add(ts.Value);
            }

            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            int count = Value != null ? Value.Count : 0;
            valuesForReading.AwakeningTime1.SetValue(count > 0 ? Value[0] : (TimeSpan?)null, ValueException);
            valuesForReading.AwakeningTime2.SetValue(count > 1 ? Value[1] : (TimeSpan?)null, ValueException);
            valuesForReading.AwakeningTime3.SetValue(count > 2 ? Value[2] : (TimeSpan?)null, ValueException);
            valuesForReading.AwakeningTime4.SetValue(count > 3 ? Value[3] : (TimeSpan?)null, ValueException);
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

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sb = new StringBuilder();
            int count = Value != null ? Value.Count : 0;

            for (int i = 0; i < count; i++)
            {
                sb.Append(string.Format("AwakeningTime{0}={1}", i + 1, Value[i].ToString()));
                if (i < count - 1)
                    sb.Append(", ");
            }

            return sb.ToString();
        }

        public override List<TimeSpan> Value { get; protected set; }

    }
}