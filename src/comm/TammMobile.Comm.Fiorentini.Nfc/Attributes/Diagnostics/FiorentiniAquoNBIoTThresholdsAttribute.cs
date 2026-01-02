using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoNBIoTThresholdsAttribute : FiorentiniAquoLoraThresholdsAttribute
    {
        protected new static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.THRESHOLDS_FIORENTINI_AQUO_NBIOT };

        public FiorentiniAquoNBIoTThresholdsAttribute(ITMDevice device)
            : base(device)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoNBIoTThresholdsAttribute), SupportedModelParams);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                var value = new byte[] { (byte)Value.LeakageThreshold, (byte)Value.InverseFluxThreshold, (byte)Value.FreezingThreshold };

                return new SsmAquoTypedValue()
                {
                    { Command, value }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            WaterFlowThresholdForFiorentiniAquo thresholds = new WaterFlowThresholdForFiorentiniAquo()
            {
                LeakageThreshold = valuesForWriting.Water.LeakageThreshold.Value,
                InverseFluxThreshold = valuesForWriting.Water.InverseFluxThreshold.Value,
                FreezingThreshold = valuesForWriting.Water.FreezingThreshold.Value,
            };

            SetValue(thresholds);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);

            var bytes = (byte[])value;

            Value.FreezingThreshold = Convert.ToByte(bytes[2]);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            base.OnAcknowledgeReading(valuesForReading);

            valuesForReading.Water.FreezingThreshold.SetValue(Value.FreezingThreshold, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.OnAcknowledgeWriting(valuesForReading, valuesForWriting);

            valuesForReading.Water.FreezingThreshold.SetValue(valuesForWriting.Water.FreezingThreshold.Value, valuesForWriting.Water.FreezingThreshold.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            base.InvalidateReading(exInvalidate, valuesForReading);

            valuesForReading.Water.FreezingThreshold.Invalidate(exInvalidate);
        }
    }
}