using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Diagnostics
{
    public class FiorentiniAquoNightConsumptionAttribute : FiorentiniAquoAttribute<WaterNightConsumptionForFiorentiniAquo>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.NIGHT_CONSUMPTION };

        public FiorentiniAquoNightConsumptionAttribute(ITMDevice device)
            : base(0x57, device)
        {
            //TMBL [REMIRA] check if necessary
            Value = new WaterNightConsumptionForFiorentiniAquo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoNightConsumptionAttribute), SupportedModelParams);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                var value = new byte[] { (byte)Value.Threshold, (byte)Value.StartHour, (byte)Value.EndHour, (byte)Value.RemainingDaysOfLimitation };

                return new SsmAquoTypedValue()
                {
                    { Command, value }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            WaterNightConsumptionForFiorentiniAquo thresholds = new WaterNightConsumptionForFiorentiniAquo()
            {
                Threshold = valuesForWriting.Water.NightConsumptionThreshold.Value,
                StartHour = valuesForWriting.Water.NightConsumptionStartHour.Value,
                EndHour = valuesForWriting.Water.NightConsumptionEndHour.Value,
                RemainingDaysOfLimitation = valuesForWriting.Water.NightConsumptionRemainingDaysOfLimitation.Value,
            };

            SetValue(thresholds);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            Value.Threshold = Convert.ToByte(bytes[0]);
            Value.StartHour = Convert.ToByte(bytes[1]);
            Value.EndHour = Convert.ToByte(bytes[2]);
            Value.RemainingDaysOfLimitation = Convert.ToByte(bytes[3]);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.NightConsumptionThreshold.SetValue(Value.Threshold, ValueException);
            valuesForReading.Water.NightConsumptionStartHour.SetValue(Value.StartHour, ValueException);
            valuesForReading.Water.NightConsumptionEndHour.SetValue(Value.EndHour, ValueException);
            valuesForReading.Water.NightConsumptionRemainingDaysOfLimitation.SetValue(Value.RemainingDaysOfLimitation, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.NightConsumptionThreshold.SetValue(valuesForWriting.Water.NightConsumptionThreshold.Value, valuesForWriting.Water.NightConsumptionThreshold.ValueException);
            valuesForReading.Water.NightConsumptionStartHour.SetValue(valuesForWriting.Water.NightConsumptionStartHour.Value, valuesForWriting.Water.NightConsumptionStartHour.ValueException);
            valuesForReading.Water.NightConsumptionEndHour.SetValue(valuesForWriting.Water.NightConsumptionEndHour.Value, valuesForWriting.Water.NightConsumptionEndHour.ValueException);
            valuesForReading.Water.NightConsumptionRemainingDaysOfLimitation.SetValue(valuesForWriting.Water.NightConsumptionRemainingDaysOfLimitation.Value, valuesForWriting.Water.NightConsumptionRemainingDaysOfLimitation.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.NightConsumptionThreshold.Invalidate(exInvalidate);
            valuesForReading.Water.NightConsumptionStartHour.Invalidate(exInvalidate);
            valuesForReading.Water.NightConsumptionEndHour.Invalidate(exInvalidate);
            valuesForReading.Water.NightConsumptionRemainingDaysOfLimitation.Invalidate(exInvalidate);
        }
    }
}