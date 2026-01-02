using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Comm.Fiorentini.Nfc.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication
{
    public class FiorentiniAquoLoRaCommunicationAttribute : FiorentiniAquoAttribute<LoraModuleConfig>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.LORA_RADIO_MODULE };

        // TMBL [REMIRA] check static _storedValues, PrepareForWriting on static 
        private static byte[] _storedValues;

        public FiorentiniAquoLoRaCommunicationAttribute(ITMDevice device)
            : base(0x37, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoLoRaCommunicationAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var values = (byte[])value;

            _storedValues = values;

            SetValue(FromByteArrayToLoraModuleConfig(values));
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                return new SsmAquoTypedValue()
                {
                    { Command, _storedValues }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            PrepareForWriting(valuesForWriting);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.LoRaRadioModuleEnabled.SetValue(Value.IsLoraModuleEnabled, ValueException);
            valuesForReading.Water.LoraHourlyDataTransmissionEnabled.SetValue(Value.IsHourlyDataTransmissionEnabled, ValueException);
            valuesForReading.Water.LoraSpreadingFactorEnabled.SetValue(Value.IsSpreadingFactorEnabled, ValueException);
            valuesForReading.Water.LoraDailyTransmission.SetValue(Value.DailyTransmission, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.LoRaRadioModuleEnabled.SetValue(valuesForWriting.Water.LoRaRadioModuleEnabled.Value, valuesForWriting.Water.LoRaRadioModuleEnabled.ValueException);
            valuesForReading.Water.LoraHourlyDataTransmissionEnabled.SetValue(valuesForWriting.Water.LoraHourlyDataTransmissionEnabled.Value, valuesForWriting.Water.LoraHourlyDataTransmissionEnabled.ValueException);
            valuesForReading.Water.LoraSpreadingFactorEnabled.SetValue(valuesForWriting.Water.LoraSpreadingFactorEnabled.Value, valuesForWriting.Water.LoraSpreadingFactorEnabled.ValueException);
            valuesForReading.Water.LoraDailyTransmission.SetValue(valuesForWriting.Water.LoraDailyTransmission.Value, valuesForWriting.Water.LoraDailyTransmission.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            Value = new LoraModuleConfig();

            valuesForReading.Water.LoRaRadioModuleEnabled.Invalidate(exInvalidate);
            valuesForReading.Water.LoraHourlyDataTransmissionEnabled.Invalidate(exInvalidate);
            valuesForReading.Water.LoraSpreadingFactorEnabled.Invalidate(exInvalidate);
            valuesForReading.Water.LoraDailyTransmission.Invalidate(exInvalidate);
        }

        protected LoraModuleConfig FromByteArrayToLoraModuleConfig(byte[] bytes)
        {
            var config = new LoraModuleConfig();

            var content = BitConverter.ToUInt16(bytes, 5);

            config.IsLoraModuleEnabled = ((content >> 0) & 1) != 0;
            config.IsSpreadingFactorEnabled = ((content >> 4) & 1) != 0;
            config.IsHourlyDataTransmissionEnabled = ((content >> 11) & 1) != 0;
            config.DailyTransmission = ((content >> 1) & 1) != 0 ? 2
                : ((content >> 2) & 1) != 0 ? 4
                : 1;

            config.Payload = bytes;

            return config;
        }

        protected void PrepareForWriting(IDeviceValues valuesForWriting)
        {
            _storedValues[5] = _storedValues[5].SetBit(0, valuesForWriting.Water.LoRaRadioModuleEnabled.Value);

            _storedValues[5] = _storedValues[5].SetBit(4, valuesForWriting.Water.LoraSpreadingFactorEnabled.Value);

            switch (valuesForWriting.Water.LoraDailyTransmission.Value)
            {
                case 2:
                    {
                        _storedValues[5] = _storedValues[5].SetBit(1, true);
                        _storedValues[5] = _storedValues[5].SetBit(2, false);
                        break;
                    }
                case 4:
                    {
                        _storedValues[5] = _storedValues[5].SetBit(1, false);
                        _storedValues[5] = _storedValues[5].SetBit(2, true);
                        break;
                    }
                default:
                    {
                        _storedValues[5] = _storedValues[5].SetBit(1, false);
                        _storedValues[5] = _storedValues[5].SetBit(2, false);
                        break;
                    }
            }

            _storedValues[6] = _storedValues[6].SetBit(3, valuesForWriting.Water.LoraHourlyDataTransmissionEnabled.Value);
        }
    }
}
