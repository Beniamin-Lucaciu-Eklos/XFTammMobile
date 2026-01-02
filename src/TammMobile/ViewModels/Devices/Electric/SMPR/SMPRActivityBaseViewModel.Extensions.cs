namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public static class SMPRActivityBaseViewModelExtensions
    {
        public static string ConvertWattToStringKiloWatt(this double? value)
        {
            return value.ConvertWattToKiloWatt()?.ToString();
        }

        public static double? ConvertWattToKiloWatt(this uint? value)
        {
            double? valueInkW = value is not null ? value / 1000d : null;
            return valueInkW;
        }

        public static uint? ConvertWattToUintKiloWatt(this double? value)
        {
            return value >= 0 ? (uint?)value.ConvertWattToKiloWatt() : null;
        }

        public static double ConvertWattToKiloWatt(this double value)
        {
            return ((double?)value).ConvertWattToKiloWatt().Value;
        }

        public static double? ConvertWattToKiloWatt(this double? value)
        {
            double? valueInkW = value is not null && value != double.NaN ? value / 1000d : null;
            return valueInkW;
        }

        public static uint? ConvertKiloWattToUintWatt(this double? value)
        {
            return value >= 0 ? (uint?)value.ConvertKiloWattToWatt() : null;
        }

        public static double? ConvertKiloWattToWatt(this double? value)
        {
            double? valueInW = value is not null && value != double.NaN ? value * 1000d : null;
            return valueInW;
        }

        public static double? ConvertKiloWattToWatt(this uint? value)
        {
            double? valueInW = value is not null ? value * 1000d : null;
            return valueInW;
        }
    }
}