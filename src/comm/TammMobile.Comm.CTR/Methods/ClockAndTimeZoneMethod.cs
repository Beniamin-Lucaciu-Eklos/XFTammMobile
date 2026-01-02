using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Helpers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Methods
{
    public class ClockAndTimeZoneMethod : CtrDeviceField<ClockAndTimeZone>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.CLOCK_DATE_TIME };

        public ClockAndTimeZoneMethod(ITMDevice device)
            : base(CtrObj.ClockLongFormat, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            WriteMode = TammDeviceFieldWriteMode.ExecuteByPreparing;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockAndTimeZoneMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            var clockAnTimeZone = new ClockAndTimeZone();
            clockAnTimeZone.Clock = value.InternalInfo.clockValue;

            switch (value.InternalInfo.clockValue.Gmt)
            {
                case -4:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.PacificSAStandardTime;
                    break;
                case 0:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.GMTStandardTime;
                    break;
                case 1:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.WEuropeStandardTime;
                    break;
                case 2:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.FLEStandardTime;
                    break;
                case 3:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.RussianStandardTime;
                    break;
                case 5:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.WestAsiaStandardTime;
                    break;
                case 8:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.ChinaStandardTime;
                    break;
                default:
                    clockAnTimeZone.TimeZone = KnownTimeZoneValue.WEuropeStandardTime;
                    break;
            }

            SetValue(clockAnTimeZone);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.TimeZone.Value == null)
                valuesForWriting.TimeZone.Value = KnownTimeZoneValue.WEuropeStandardTime;

            ClockAndTimeZone newValue = new ClockAndTimeZone();
            newValue.Clock.When = valuesForWriting.LocalDateTime.Value;
            newValue.TimeZone = valuesForWriting.TimeZone.Value;

            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.SetValue(Value.Clock.When, ValueException);
            valuesForReading.TimeZone.SetValue(Value.TimeZone, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalDateTime.SetValue(valuesForWriting.LocalDateTime.Value, valuesForWriting.LocalDateTime.ValueException);
            valuesForReading.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalDateTime.Invalidate(exInvalidate);
            valuesForReading.TimeZone.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.TimeZone.ValueToString(false);
            return descriptiveValue;
        }

        public override ClockAndTimeZone Value { get; protected set; }

        public override object GetTypedValue(ICtrLayer layer)
        {
            var sacZone = SacHelper.KnownTimeZoneValueToSacZone(Value.TimeZone.Value);

            ICtrBaseStrategy strategy = layer.GetStrategy(sacZone);

            Value.Clock = strategy.BuildClockValue(Value.Clock.When);

            return Value.Clock;
        }
    }
}