using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Energy
{
    public abstract class IECMaxDemandActivePowerExportObisBaseAttribute : IEC21StringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.EXPORTED_ACTIVE_PEAK_POWER };

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        protected IECMaxDemandActivePowerExportObisBaseAttribute(string register, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ImportedActivePeakPower.SetValue(Value.TryParseAsDoubleInvariant() ?? 0, ValueException);
            valuesForReading.ImportedActivePeakPower.UnitMeasure = GetDeviceUnitMeasure();
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ExportedActivePeakPower.Invalidate(exInvalidate);
        }
    }
}
