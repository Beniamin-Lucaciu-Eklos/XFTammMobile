using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Attributes.Cewe.Energy
{
    public class IEC21CeweIstantEnergyValuesAttribute : IEC21StringAttribute
    {
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.ENERGY_INSTANTANEOUS };

        public IEC21CeweIstantEnergyValuesAttribute(ITMDevice device)
            : base("015200", device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweIstantEnergyValuesAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            SetEnergyValues(valuesForReading);

            valuesForReading.InstantaneousVoltageL1.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.InstantaneousVoltageL2.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.InstantaneousVoltageL3.ApplyDeviceValueConversionIfNeeded();

            valuesForReading.InstantaneousCurrentL1.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.InstantaneousCurrentL2.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.InstantaneousCurrentL3.ApplyDeviceValueConversionIfNeeded();

            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL1.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL2.ApplyDeviceValueConversionIfNeeded();
            valuesForReading.InstantaneousVoltageCurrentDisplacementAngleL3.ApplyDeviceValueConversionIfNeeded();
        }

        private void SetEnergyValues(IDeviceValues values)
        {
            string[] splitValue = Value.Split(',');
            if (splitValue?.Length >= 12)
            {
                double? InstantaneousVoltageL1 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousVoltageL1.SetValue(InstantaneousVoltageL1 ?? 0, ValueToException(InstantaneousVoltageL1));
                values.InstantaneousVoltageL1.UnitMeasure = UnitMeasure.V;

                double? InstantaneousVoltageL2 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousVoltageL2.SetValue(InstantaneousVoltageL2 ?? 0, ValueToException(InstantaneousVoltageL2));
                values.InstantaneousVoltageL2.UnitMeasure = UnitMeasure.V;

                double? InstantaneousVoltageL3 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousVoltageL3.SetValue(InstantaneousVoltageL3 ?? 0, ValueToException(InstantaneousVoltageL3));
                values.InstantaneousVoltageL3.UnitMeasure = UnitMeasure.V;

                double? InstantaneousCurrentL1 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousCurrentL1.SetValue(InstantaneousCurrentL1 ?? 0, ValueToException(InstantaneousCurrentL1));
                values.InstantaneousCurrentL1.UnitMeasure = UnitMeasure.A;

                double? InstantaneousCurrentL2 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousCurrentL2.SetValue(InstantaneousCurrentL2 ?? 0, ValueToException(InstantaneousCurrentL2));
                values.InstantaneousCurrentL2.UnitMeasure = UnitMeasure.A;

                double? InstantaneousCurrentL3 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousCurrentL3.SetValue(InstantaneousCurrentL3 ?? 0, ValueToException(InstantaneousCurrentL3));
                values.InstantaneousCurrentL3.UnitMeasure = UnitMeasure.A;

                double? InstantaneousVoltageCurrentDisplacementAngleL1 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousVoltageCurrentDisplacementAngleL1.SetValue(InstantaneousVoltageCurrentDisplacementAngleL1 ?? 0, ValueToException(InstantaneousVoltageCurrentDisplacementAngleL1));
                values.InstantaneousVoltageCurrentDisplacementAngleL1.UnitMeasure = UnitMeasure.deg;

                double? InstantaneousVoltageCurrentDisplacementAngleL2 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousVoltageCurrentDisplacementAngleL2.SetValue(InstantaneousVoltageCurrentDisplacementAngleL2 ?? 0, ValueToException(InstantaneousVoltageCurrentDisplacementAngleL2));
                values.InstantaneousVoltageCurrentDisplacementAngleL2.UnitMeasure = UnitMeasure.deg;

                double? InstantaneousVoltageCurrentDisplacementAngleL3 = splitValue?[0].TryParseAsDoubleInvariant();
                values.InstantaneousVoltageCurrentDisplacementAngleL3.SetValue(InstantaneousVoltageCurrentDisplacementAngleL3 ?? 0, ValueToException(InstantaneousVoltageCurrentDisplacementAngleL3));
                values.InstantaneousVoltageCurrentDisplacementAngleL3.UnitMeasure = UnitMeasure.deg;
            }
        }

        private TammDeviceValueException ValueToException(double? value) => value is null ? new TammMissingDeviceValueException() : null;

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InstantaneousVoltageL1.Invalidate(exInvalidate);
            valuesForReading.InstantaneousVoltageL2.Invalidate(exInvalidate);
            valuesForReading.InstantaneousVoltageL3.Invalidate(exInvalidate);

            valuesForReading.InstantaneousCurrentL1.Invalidate(exInvalidate);
            valuesForReading.InstantaneousCurrentL2.Invalidate(exInvalidate);
            valuesForReading.InstantaneousCurrentL3.Invalidate(exInvalidate);

            valuesForReading.InstantaneousVoltageDisplacementAngleL3L1.Invalidate(exInvalidate);
            valuesForReading.InstantaneousVoltageDisplacementAngleL3L2.Invalidate(exInvalidate);
            valuesForReading.InstantaneousVoltageDisplacementAngleL2L1.Invalidate(exInvalidate);
        }
    }
}