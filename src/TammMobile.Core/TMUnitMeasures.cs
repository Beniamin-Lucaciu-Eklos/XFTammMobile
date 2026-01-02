using DBEnum;

namespace TammMobile.Core
{
    public enum UnitMeasure
    {
        Undefined,
        TemperatureC,
        TemperatureK,
        TemperatureF,
        TemperatureR,
        PressureBar,
        PressureMbar,
        psi, 
        Mc,
        Mch,
        SMc,
        SMch,
        ML,
        L,
        W,
        kW,
        VA,
        VAr,
        kVAr,
        VAh,
        kVAh,
        Wh,
        kWh,
        varh,
        kVArh,
        A,
        V,
        Hz,
        Percent,
        sec,
        rad,
        deg,
        cf,
        ccf,
        cfh,
        ccfh,
    }

    public static class UnitMeasureExtensions
    {
        public static string FormatAsUISensorWithPressureUnitCaptionFormat(this ushort sensorType, string pressureUnitMeasure)
        {
            return sensorType > 0 ?
                        ((sensorType == 3) ? " (°K)" : string.Format(" ({0})", pressureUnitMeasure))
                        : string.Empty;
        }
    }
}
