using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Diagnostics
{
    public class FiorentiniAquoConsumptionAttribute : FiorentiniAquoAttribute<WaterConsumptionForFiorentiniAquo>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WATER_CONSUMPTION };

        public FiorentiniAquoConsumptionAttribute(ITMDevice device)
            : base(0x59, device)
        {
            Value = new WaterConsumptionForFiorentiniAquo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoConsumptionAttribute), SupportedModelParams);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                byte[] hourlyConsumptionThreshold = BitConverter.GetBytes(Value.HourlyConsumptionThreshold);
                byte[] zeroConsumptionThreshold = BitConverter.GetBytes(Value.ZeroConsumptionThreshold);
                byte[] zeroConsumptionDays = BitConverter.GetBytes(Value.ZeroConsumptionDays);

                byte[] value = new byte[6];

                hourlyConsumptionThreshold.CopyTo(value, 0);
                zeroConsumptionThreshold.CopyTo(value, 2);
                zeroConsumptionDays.CopyTo(value, 4);

                return new SsmAquoTypedValue()
                {
                    { Command, value }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            WaterConsumptionForFiorentiniAquo thresholds = new WaterConsumptionForFiorentiniAquo()
            {
                HourlyConsumptionThreshold = valuesForWriting.Water.HourlyConsumptionThreshold.Value,
                ZeroConsumptionThreshold = valuesForWriting.Water.ZeroConsumptionThreshold.Value,
                ZeroConsumptionDays = valuesForWriting.Water.ZeroConsumptionDays.Value,
            };

            SetValue(thresholds);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            Value.HourlyConsumptionThreshold = BitConverter.ToUInt16(bytes, 0);
            Value.ZeroConsumptionThreshold = BitConverter.ToUInt16(bytes, 2);
            Value.ZeroConsumptionDays = BitConverter.ToUInt16(bytes, 4);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.HourlyConsumptionThreshold.SetValue(Value.HourlyConsumptionThreshold, ValueException);
            valuesForReading.Water.ZeroConsumptionThreshold.SetValue(Value.ZeroConsumptionThreshold, ValueException);
            valuesForReading.Water.ZeroConsumptionDays.SetValue(Value.ZeroConsumptionDays, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.HourlyConsumptionThreshold.SetValue(valuesForWriting.Water.HourlyConsumptionThreshold.Value, valuesForWriting.Water.HourlyConsumptionThreshold.ValueException);
            valuesForReading.Water.ZeroConsumptionThreshold.SetValue(valuesForWriting.Water.ZeroConsumptionThreshold.Value, valuesForWriting.Water.ZeroConsumptionThreshold.ValueException);
            valuesForReading.Water.ZeroConsumptionDays.SetValue(valuesForWriting.Water.ZeroConsumptionDays.Value, valuesForWriting.Water.ZeroConsumptionDays.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.HourlyConsumptionThreshold.Invalidate(exInvalidate);
            valuesForReading.Water.ZeroConsumptionThreshold.Invalidate(exInvalidate);
            valuesForReading.Water.ZeroConsumptionDays.Invalidate(exInvalidate);
        }
    }
}