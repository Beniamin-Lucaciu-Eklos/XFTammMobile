using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy
{
    public abstract class IECInstantaneousVoltageL3ObisBaseAttribute : IEC21StringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VOLTAGE_L3_INSTANTANEOUS };

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        protected IECInstantaneousVoltageL3ObisBaseAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageL3.SetValue(Convert.ToDouble(Value, CultureInfo.InvariantCulture), ValueException);
            valuesForReading.InstantaneousVoltageL3.UnitMeasure = GetDeviceUnitMeasure();
            ApplyDeviceValueConversionIfNeeded(valuesForReading.InstantaneousVoltageL3);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageL3.Invalidate(exInvalidate);
        }
    }
}
