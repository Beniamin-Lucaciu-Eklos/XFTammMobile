using System;
using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Energy
{
    public abstract class VoltageCurrentDisplacementL1BaseShortAttribute : DLMSShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.VOLTAGE_CURRENT_DISPLACEMENT_L1_ANGLE_INSTANTANEOUS };

        protected abstract UnitMeasure GetDeviceUnitMeasure();

        protected abstract void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> deviceValue);

        public VoltageCurrentDisplacementL1BaseShortAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1.SetValue(Convert.ToDouble(Value, CultureInfo.InvariantCulture), ValueException);
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1.UnitMeasure = GetDeviceUnitMeasure();
            ApplyDeviceValueConversionIfNeeded(valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1.Invalidate(exInvalidate);
        }
    }
}
