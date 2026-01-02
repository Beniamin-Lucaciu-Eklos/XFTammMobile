using System;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy
{
    public abstract class InstantaneousActivePowerImportBaseAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.IMPORTED_ACTIVE_POWER_INSTANTANEOUS };

        protected abstract UnitMeasure GetDeviceUnitMeasure();
        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        public InstantaneousActivePowerImportBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }


        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousActivePowerImport.SetValue(Value, ValueException);
            valuesForReading.InstantaneousActivePowerImport.Timestamp = DateTime.Now;
            valuesForReading.InstantaneousActivePowerImport.UnitMeasure = GetDeviceUnitMeasure();
            ApplyDeviceValueConversionIfNeeded(valuesForReading.InstantaneousActivePowerImport);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousActivePowerImport.Invalidate(exInvalidate);
        }
    }
}