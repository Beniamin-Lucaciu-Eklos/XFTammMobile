using System;
using TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Types;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Dto;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.Attributes.General
{
    public class FiorentiniAquoDisplayDataVisualizationAttribute : FiorentiniAquoAttribute<bool>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.DISPLAY_DATA_VISUALIZATION_WATER };

        public FiorentiniAquoDisplayDataVisualizationAttribute(ITMDevice device)
            : base(0x32, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniAquoDisplayDataVisualizationAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] values = (byte[])value;

            var content = BitConverter.ToInt16(values, 0);

            var flags = new DataVisualizationFlags();

            //TMBL: flag per ora non utilizzati
            flags.SetFlag(AquoDataVisualizationValues.BackLiters, (content & (1 << 0)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.InfoRadio, (content & (1 << 1)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.ToggleAllSegments, (content & (1 << 2)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.Temperature, (content & (1 << 3)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.FirmwareVersion, (content & (1 << 4)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.FirmwareCrc, (content & (1 << 5)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.MemDay1, (content & (1 << 6)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.MemDay2, (content & (1 << 7)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.InstantFlow1, (content & (1 << 8)) != 0);
            flags.SetFlag(AquoDataVisualizationValues.InstantFlow2, (content & (1 << 9)) != 0);

            foreach (byte b in values)
            {
                if (b != 0)
                {
                    Value = true;
                    break;
                }
                else
                {
                    Value = false;
                }
            }

            SetValue(Value);
        }

        public override SsmAquoTypedValue TypedValue
        {
            get
            {
                byte[] value;

                if (Value) value = new byte[] { 255, 255 };
                else value = new byte[] { 0, 0 };

                return new SsmAquoTypedValue()
                {
                    { Command, value }
                };
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Water.DisplayDataVisualization.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Water.DisplayDataVisualization.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Water.DisplayDataVisualization.SetValue(valuesForWriting.Water.DisplayDataVisualization.Value, valuesForWriting.Water.DisplayDataVisualization.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Water.DisplayDataVisualization.Invalidate(exInvalidate);
        }

        //TMBL: classe per ora non utilizzata
        public class DataVisualizationFlags : TrnEnumFlagsDictionary<AquoDataVisualizationValues>
        {
            public bool NoIssues
            {
                get
                {
                    foreach (var item in Flags)
                    {
                        if (item.Value)
                            return false;
                    }
                    return true;
                }
            }

            public new DataVisualizationFlags Clone()
            {
                DataVisualizationFlags cloned = new DataVisualizationFlags();

                foreach (var item in Flags)
                    cloned.SetFlag(item.Key, item.Value);

                return cloned;
            }
        }
    }
}
