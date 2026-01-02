using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy
{
    public abstract class IECActiveEnergyExportL1ObisBaseAttribute : IEC21StringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.EXPORTED_ACTIVE_ENERGY_L1_TOTALIZER };

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        protected IECActiveEnergyExportL1ObisBaseAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActiveEnergyL1Totalizer.SetValue(Convert.ToDouble(Value, CultureInfo.InvariantCulture), ValueException);
            valuesForReading.ExportedActiveEnergyL1Totalizer.Timestamp = DateTime.Now;
            valuesForReading.ExportedActiveEnergyL1Totalizer.UnitMeasure = GetDeviceUnitMeasure();
            ApplyDeviceValueConversionIfNeeded(valuesForReading.ExportedActiveEnergyL1Totalizer);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActiveEnergyL1Totalizer.Invalidate(exInvalidate);
        }
    }
}
