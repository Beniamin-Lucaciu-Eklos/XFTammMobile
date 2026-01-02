using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Events
{
    public class FiorentiniAquoLoraThresholdsAttribute : FiorentiniAquoAttribute<WaterFlowThresholdForFiorentiniAquo>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.THRESHOLDS };

        public FiorentiniAquoLoraThresholdsAttribute(ITMDevice device)
            : base(0x20, device)
        {
            //TMBL [REMIRA] check if necessary
            Value = new WaterFlowThresholdForFiorentiniAquo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoLoraThresholdsAttribute), SupportedModelParams);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                var value = new byte[] { (byte)Value.LeakageThreshold, (byte)Value.InverseFluxThreshold };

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
            };

            SetValue(thresholds);
        }

        protected override void OnAcquireValue(object value)
        {
            var bytes = (byte[])value;

            Value.LeakageThreshold = Convert.ToByte(bytes[0]);
            Value.InverseFluxThreshold = Convert.ToByte(bytes[1]);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.LeakageThreshold.SetValue(Value.LeakageThreshold, ValueException);
            valuesForReading.Water.InverseFluxThreshold.SetValue(Value.InverseFluxThreshold, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.LeakageThreshold.SetValue(valuesForWriting.Water.LeakageThreshold.Value, valuesForWriting.Water.LeakageThreshold.ValueException);
            valuesForReading.Water.InverseFluxThreshold.SetValue(valuesForWriting.Water.InverseFluxThreshold.Value, valuesForWriting.Water.InverseFluxThreshold.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.LeakageThreshold.Invalidate(exInvalidate);
            valuesForReading.Water.InverseFluxThreshold.Invalidate(exInvalidate);
        }
    }
}