using System;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Readings.HourlyLoadProfile
{
    public class HourlyLoadProfileEntriesInUseForUniTS13Attribute : DLMSNumericAttribute<uint>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.QB_TRACE_DOWNLOADABLE_RECORDS_UNITS_13 };

        public HourlyLoadProfileEntriesInUseForUniTS13Attribute(ITMDevice device)
            : base(new byte[] { 7, 0, 99, 99, 2, 255 }, 7, 7, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(HourlyLoadProfileEntriesInUseForUniTS13Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            var counter = Convert.ToUInt32(value);

            // i dati vengono calcolati per differenza su due elementi consecutivi memorizzati
            // per cui, dato X il numero dei record memorizzati,
            // il massimo numero Y di elementi leggibili risulta Y = X-1.
            if (counter > 0) counter--;

            Value = counter;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.HourlyLoadProfileInUse.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.HourlyLoadProfileInUse.Invalidate(exInvalidate);
        }
    }
}
