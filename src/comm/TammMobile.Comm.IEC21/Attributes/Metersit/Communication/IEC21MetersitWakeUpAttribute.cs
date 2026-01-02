using System;
using System.Globalization;
using TammMobile.Comm.IEC21.Types;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitWakeUpAttribute : IEC21TMDeviceField<IEC21WakeUpScheduler>
    {
        protected IEC21MetersitWakeUpAttribute(string register, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : this(register, DefaultRegisterArgument, registersCount, device, modelParams)
        {
        }

        protected IEC21MetersitWakeUpAttribute(string register, string registerArgument, int registersCount, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, registerArgument, registersCount, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            int secondsFrom2010ToNextCommunication = value[0].TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
            int secondsInterval = value[1].TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
            DateTime dtWakeUp = Constants.MetersitDomusNextGenesisDateTime.Date.AddSeconds(secondsFrom2010ToNextCommunication);

            Value = new IEC21WakeUpScheduler(dtWakeUp, secondsInterval);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();

                var registerNumber = int.Parse(Register, CultureInfo.InvariantCulture) + 1;

                string secondsFrom2010ToNextCommunication = (Value.WakeUp - Constants.MetersitDomusNextGenesisDateTime).TotalSeconds.ToString(CultureInfo.InvariantCulture);
                tv.Add(Register, secondsFrom2010ToNextCommunication);
                tv.Add(registerNumber.ToString(CultureInfo.InvariantCulture), Value.WakeUpIntervalSeconds.ToString(CultureInfo.InvariantCulture));

                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DateTime dtAwakeningTime = valuesForWriting.LocalDateTime.Value;
            dtAwakeningTime = dtAwakeningTime == DateTime.MinValue
                               ? (valuesForReading.LocalDateTime.Value == DateTime.MinValue ? DateTime.Now : valuesForReading.LocalDateTime.Value)
                               : dtAwakeningTime;

            int aDayAfter = 1;
            dtAwakeningTime = dtAwakeningTime.AddDays(aDayAfter);

            TimeSpan tsAwakeningTime = valuesForWriting.AwakeningTime1.Value ?? new TimeSpan(0, 0, 0);
            dtAwakeningTime = dtAwakeningTime.Date + tsAwakeningTime;

            int allDaysIntervalSeconds = 86400;

            IEC21WakeUpScheduler scheduler = new IEC21WakeUpScheduler(dtAwakeningTime, allDaysIntervalSeconds);

            SetValue(scheduler);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.SetValue(Value.WakeUp.TimeOfDay, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
        }

        public override IEC21WakeUpScheduler Value { get; protected set; }
    }
}