using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Helpers
{
    public static class GMEMeasureHelper
    {
        public static UnitMeasure ActiveEnergyUnitMeasure = UnitMeasure.Wh;
        public static UnitMeasure ReactiveEnergyUnitMeasure = UnitMeasure.varh;
        public static UnitMeasure ApparentEnergyUnitMeasure = UnitMeasure.VAh;
        public static UnitMeasure ActivePowerUnitMeasure = UnitMeasure.W;
        public static UnitMeasure CurrentUnitMeasure = UnitMeasure.A;
        public static UnitMeasure VoltageUnitMeasure = UnitMeasure.V;
        public static UnitMeasure PhaseAngleUnitMeasure = UnitMeasure.deg;        

        public static void ApplyGmeRawValueConversionByTargetUnitMeasureIfNeeded(this IDeviceValue<double> value)
        {
            //NOTA:  value.UnitMeasure è l'unità di misura VOLUTA

            if (value is null || !value.IsValid)
                return;

            double receivedValue = value.Value;

            switch (value.UnitMeasure)
            {
                case UnitMeasure.W:
                case UnitMeasure.Wh:
                    {
                        value.Value = value.Value / 10;
                    }
                    break;

                case UnitMeasure.varh:
                    {
                        value.Value = value.Value / 10;
                    }
                    break;

                case UnitMeasure.VAh:
                    {
                        value.Value = value.Value / 10;
                    }
                    break;

                case UnitMeasure.A:
                    {
                        value.Value = value.Value / 1000;
                    }
                    break;

                case UnitMeasure.V:
                    {
                        value.Value = value.Value / 1000;
                    }
                    break;
            }

            //double convertedValue = value.Value;
            //TrnLogger.Instance.WriteTrace($"Value received: {receivedValue} {value.UnitMeasure}, value stored: {convertedValue} {value.UnitMeasure}");
        }
    }
}
