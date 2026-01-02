using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy
{
    public abstract class IECActiveEnergyImportObisBaseAttribute : IEC21StringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.IMPORTED_ACTIVE_ENERGY_TOTALIZER };

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        protected IECActiveEnergyImportObisBaseAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyTotalizer.SetValue(Convert.ToDouble(Value, CultureInfo.InvariantCulture), ValueException);
            valuesForReading.ImportedActiveEnergyTotalizer.UnitMeasure = GetDeviceUnitMeasure();
            valuesForReading.ImportedActiveEnergyTotalizer.Timestamp = DateTime.Now;
            ApplyDeviceValueConversionIfNeeded(valuesForReading.ImportedActiveEnergyTotalizer);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActiveEnergyTotalizer.Invalidate(exInvalidate);
        }
    }
}
