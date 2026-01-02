using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoWMbusCommunicationAttribute : FiorentiniAquoAttribute<byte[]>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.WMBUS_RADIO_MODULE };

        // TMBL [REMIRA] check static _config, InvalidateReading touches _config
        private static WMBusModuleConfig _config;

        public FiorentiniAquoWMbusCommunicationAttribute(ITMDevice device)
            : base(0x35, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoWMbusCommunicationAttribute), SupportedModelParams);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                return new SsmAquoTypedValue()
                {
                    { Command, Value }
                };
            }
        }

        protected override void OnAcquireValue(object value)
        {
            var values = (byte[])value;

            _config = WMBusModuleConfig.CreateFromRawValues(values);

            SetValue(values);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            var values = _config.PrepareForWriting(valuesForWriting);

            SetValue(values);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.WMbusRadioModuleEnabled.SetValue(_config.IsEnabled, ValueException);
            valuesForReading.Water.WMBusMonthsOfTransmission.SetValue(_config.MonthsOfTransmission, ValueException);
            valuesForReading.Water.WMBusDaysOfTransmission.SetValue(_config.DaysOfTransmission, ValueException);
            valuesForReading.Water.WMBusTransmissionInterval.SetValue(_config.TransmissionInterval, ValueException);
            valuesForReading.Water.WMBusTransmissionStartHour.SetValue(_config.TransmissionStartHour, ValueException);
            valuesForReading.Water.WMBusTransmissionEndHour.SetValue(_config.TransmissionEndHour, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.WMBusMonthsOfTransmission.SetValue(valuesForWriting.Water.WMBusMonthsOfTransmission.Value, valuesForWriting.Water.WMBusMonthsOfTransmission.ValueException);
            valuesForReading.Water.WMBusDaysOfTransmission.SetValue(valuesForWriting.Water.WMBusDaysOfTransmission.Value, valuesForWriting.Water.WMBusDaysOfTransmission.ValueException);
            valuesForReading.Water.WMBusTransmissionInterval.SetValue(valuesForWriting.Water.WMBusTransmissionInterval.Value, valuesForWriting.Water.WMBusTransmissionInterval.ValueException);
            valuesForReading.Water.WMBusTransmissionStartHour.SetValue(valuesForWriting.Water.WMBusTransmissionStartHour.Value, valuesForWriting.Water.WMBusTransmissionStartHour.ValueException);
            valuesForReading.Water.WMBusTransmissionEndHour.SetValue(valuesForWriting.Water.WMBusTransmissionEndHour.Value, valuesForWriting.Water.WMBusTransmissionEndHour.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            _config = null;

            valuesForReading.Water.WMbusRadioModuleEnabled.Invalidate(exInvalidate);
            valuesForReading.Water.WMBusMonthsOfTransmission.Invalidate(exInvalidate);
            valuesForReading.Water.WMBusDaysOfTransmission.Invalidate(exInvalidate);
            valuesForReading.Water.WMBusTransmissionInterval.Invalidate(exInvalidate);
            valuesForReading.Water.WMBusTransmissionStartHour.Invalidate(exInvalidate);
            valuesForReading.Water.WMBusTransmissionEndHour.Invalidate(exInvalidate);
        }
    }
}

