using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy
{
    public abstract class IECRectiveEnergyQIIIObisBaseAttribute : IEC21StringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.EXPORTED_REACTIVE_INDUCTIVE_ENERGY };

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        protected IECRectiveEnergyQIIIObisBaseAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.SetValue(Convert.ToDouble(Value, CultureInfo.InvariantCulture), ValueException);
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.UnitMeasure = GetDeviceUnitMeasure();
            ApplyDeviceValueConversionIfNeeded(valuesForReading.ExportedReactiveInductiveEnergyTotalizer);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedReactiveInductiveEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
