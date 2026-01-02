using System;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Historical;

namespace TammMobile.Comm.IEC21.Attributes.Elster.Energy
{
    public class IEC21ElsterEnergySchemeIdentificationAttribute : IEC21TMDeviceField<DeviceHistoricalScheme>
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SCHEME_IDENTIFICATION_ELSTER };

        public IEC21ElsterEnergySchemeIdentificationAttribute(ITMDevice device)
            : base("795001", "08", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21ElsterEnergySchemeIdentificationAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            try
            {
                Value = ElsterHelper.DecodeSchIdent(value[0]);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.HistoricalScheme.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.HistoricalScheme.Invalidate(exInvalidate);
        }

        public override DeviceHistoricalScheme Value { get; protected set; }
    }
}
