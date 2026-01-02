using System;
using System.Collections.Generic;
using System.Globalization;
using TammMobile.Comm.IEC21.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPM1PushSchedulerAttribute : IEC21TMDeviceField<List<TimeSpan?>>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.RF_WAKE_UP1 };

        public override List<TimeSpan?> Value { get; protected set; }

        public IEC21MetersitPM1PushSchedulerAttribute(ITMDevice device)
            : base("7602", "1", 4, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPM1PushSchedulerAttribute), SupportedModelParams);
        }
        public override IEC21TypedValue TypedValue => GetTypedValue();

        protected override void OnAcquireValue(string[] value)
        {
            IEC21ExecutionTime wake1 = new IEC21ExecutionTime();
            wake1.InitializeValidExecutionTime(value[0].RemoveNullTerminator());
            IEC21ExecutionTime wake2 = new IEC21ExecutionTime();
            wake2.InitializeValidExecutionTime(value[1].RemoveNullTerminator());
            IEC21ExecutionTime wake3 = new IEC21ExecutionTime();
            wake3.InitializeValidExecutionTime(value[2].RemoveNullTerminator());
            IEC21ExecutionTime wake4 = new IEC21ExecutionTime();
            wake4.InitializeValidExecutionTime(value[3].RemoveNullTerminator());

            var wakeUps = new List<TimeSpan?>
            {
                wake1.ExecutionTime,
                wake2.ExecutionTime,
                wake3.ExecutionTime,
                wake4.ExecutionTime,
            };

            SetValue(wakeUps);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var wakeUps = new List<TimeSpan?>
            {
                valuesForWriting.AwakeningTime1.Value,
                valuesForWriting.AwakeningTime2.Value,
                valuesForWriting.AwakeningTime3.Value,
                valuesForWriting.AwakeningTime4.Value,
            };

            SetValue(wakeUps);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.SetValue(Value[0]);
            valuesForReading.AwakeningTime2.SetValue(Value[1]);
            valuesForReading.AwakeningTime3.SetValue(Value[2]);
            valuesForReading.AwakeningTime4.SetValue(Value[3]);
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
        private IEC21TypedValue GetTypedValue()
        {
            IEC21TypedValue tv = new IEC21TypedValue();

            for (int i = 0; i < RegistersCount; i++)
            {
                var registerNumber = int.Parse(Register, CultureInfo.InvariantCulture) + i;

                if (!Value[i].IsNullOrWhiteSpace())
                    tv.Add(registerNumber.ToString(CultureInfo.InvariantCulture), new IEC21ExecutionTime(Value[i]).GetFormatedExecutionTime());
                else
                    break;
            }

            return tv;
        }
    }
}