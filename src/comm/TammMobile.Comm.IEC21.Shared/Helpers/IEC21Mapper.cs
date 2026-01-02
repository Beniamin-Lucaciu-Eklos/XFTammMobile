using System.Globalization;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Tsm;

namespace TammMobile.Comm.IEC21
{
    public static class IEC21Mapper
    {
        public const char IECFieldsSeparator = '*';
        public const int MajorMetersitFirmwareVersion191 = 191;

        public static int GetMajorFromMetersitFirmwareVersion(string firmwareVersion)
        {
            int major = firmwareVersion.SubstringSafe(1, 3)?.TryParseAsUshort(CultureInfo.InvariantCulture) ?? 0;
            return major;
        }

        public static void ApplyDeviceValueConversionIfNeededForElster(this IDeviceValue<double> value)
        {
            if (value?.IsValid ?? false)
            {
                value.Value = ApplyDeviceValueConversionIfNeededForElster(value.Value, value.UnitMeasure).Value;
            }
        }

        public static void ApplyDeviceValueConversionIfNeededForElster(this DeviceMeasureSample sample)
        {
            if (sample is null)
            {
                sample.Value = ApplyDeviceValueConversionIfNeededForElster(sample.Value, sample.UnitMeasure);
            }
        }

        private static double? ApplyDeviceValueConversionIfNeededForElster(double? value, UnitMeasure unitMeasure)
        {
            if (value is null)
                return null;

            return unitMeasure switch
            {
                UnitMeasure.Wh => value / 1000,

                UnitMeasure.varh => value / 1000,

                UnitMeasure.W => value / 1000,

                _ => value
            };
        }
    }
}
