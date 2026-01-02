using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy
{
    public abstract class InstantaneousVoltageL3BaseUIntAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VOLTAGE_L3_INSTANTANEOUS };

        protected abstract UnitMeasure GetDeviceUnitMeasure();
        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        public InstantaneousVoltageL3BaseUIntAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageL3.SetValue(Value, ValueException);
            valuesForReading.InstantaneousVoltageL3.UnitMeasure = GetDeviceUnitMeasure();
            ApplyDeviceValueConversionIfNeeded(valuesForReading.InstantaneousVoltageL3);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageL3.Invalidate(exInvalidate);
        }
    }
}
