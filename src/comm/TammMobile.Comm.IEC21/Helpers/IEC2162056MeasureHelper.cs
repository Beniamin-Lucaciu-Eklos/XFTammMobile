using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Helpers
{
    public static class IEC62056MeasureHelper
    {
        public static UnitMeasure ActiveEnergyUnitMeasure = UnitMeasure.Wh;
        public static UnitMeasure ReactiveEnergyUnitMeasure = UnitMeasure.varh;
        public static UnitMeasure ApparentEnergyUnitMeasure = UnitMeasure.VAh;
        public static UnitMeasure ActivePowerUnitMeasure = UnitMeasure.W;
        public static UnitMeasure CurrentUnitMeasure = UnitMeasure.A;
        public static UnitMeasure VoltageUnitMeasure = UnitMeasure.V;
        public static UnitMeasure PhaseAngleUnitMeasure = UnitMeasure.deg;

        public static void IEC62056ApplyDeviceValueConversionIfNeeded(this DeviceMeasureSample sample)
        {
            if (sample is null)
                return;

            switch (sample.UnitMeasure)
            {
                case UnitMeasure.kWh:
                    sample.Value = sample.Value / 10;
                    sample.UnitMeasure = UnitMeasure.Wh;
                    break;

                case UnitMeasure.kVArh:
                    sample.Value = sample.Value / 10;
                    sample.UnitMeasure = UnitMeasure.varh;
                    break;

                case UnitMeasure.kVAh:
                    sample.Value = sample.Value / 10;
                    sample.UnitMeasure = UnitMeasure.VAh;
                    break;

                case UnitMeasure.VAr:
                    sample.Value = sample.Value / 1000;
                    sample.UnitMeasure = UnitMeasure.kVAr;
                    break;


                case UnitMeasure.A:
                    sample.Value = sample.Value / 1000;
                    break;

                case UnitMeasure.V:
                    sample.Value = sample.Value / 1000;
                    break;

                case UnitMeasure.W:
                    sample.Value = sample.Value / 10;
                    break;

                case UnitMeasure.deg:
                    break;

                default:
                    break;
            }
        }

        public static void IEC62056ApplyDeviceValueConversionIfNeeded(this IDeviceValue<double> value)
        {
            if (value is null || !value.IsValid)
                return;

            switch (value.UnitMeasure)
            {
                case UnitMeasure.kWh:
                    value.Value = value.Value * 1000;
                    value.UnitMeasure = UnitMeasure.Wh;
                    break;

                case UnitMeasure.kVArh:
                    value.Value = value.Value * 1000;
                    value.UnitMeasure = UnitMeasure.varh;
                    break;

                case UnitMeasure.kVAh:
                    value.Value = value.Value * 1000;
                    value.UnitMeasure = UnitMeasure.VAh;
                    break;

                case UnitMeasure.kVAr:
                    value.Value = value.Value * 1000;
                    value.UnitMeasure = UnitMeasure.VAr;
                    break;

                case UnitMeasure.A:
                case UnitMeasure.V:
                case UnitMeasure.W:
                case UnitMeasure.deg:
                case UnitMeasure.rad:
                    break;

                default:
                    break;
            }
        }
    }
}

