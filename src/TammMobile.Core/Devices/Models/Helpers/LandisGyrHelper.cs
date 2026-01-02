using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Core.Devices.Models.Helpers
{
    //TMBL [GME_CODE_REVIEW] to be removed
    public static class LandisGyrHelper
    {
        private const string LandisGyrZMD405ProductCode = "ZMD405";
        private const string LandisGyrZMD410ProductCode = "ZMD410";
        private const string LandisGyrZMD310ProductCode = "ZMD310";

        public static bool IsLandisGyrModelById(string identification)
        {
            return IsCompliantIdentification(identification) && KnownDeviceModels.ManufacturerLandisGyr == GetManufacturerIDByIdentification(identification);
        }

        public static bool IsLandisGyrModelByManufacturer(string manufacturerId)
        {
            if (manufacturerId == KnownDeviceModels.ManufacturerLandisGyr)
                return true;
            else
                return false;
        }

        public static string GetManufacturerIDByIdentification(string identification)
        {
            if (!IsCompliantIdentification(identification))
                return null;

            return identification.Substring(0, 3);
        }

        public static string GetFirmwareVersionByIdentification(string identification)
        {
            if (!IsCompliantIdentification(identification))
                return null;

            int pointIndex = identification.IndexOf('.');

            return identification.Substring(pointIndex + 1, identification.Length - pointIndex);
        }

        public static bool IsCompliantIdentification(string identification)
        {
            if (identification is not null &&
                identification.Contains(KnownDeviceModels.ManufacturerLandisGyr) && (identification.Contains(LandisGyrZMD405ProductCode) ||
                                                                                     identification.Contains(LandisGyrZMD410ProductCode) ||
                                                                                     identification.Contains(LandisGyrZMD310ProductCode)))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //TMBL [GME_CODE_REVIEW] to be removed
        public static void ApplyDeviceValueConversionIfNeeded(IDeviceValue<double> value, ITrnLogger logger)
        {
            if (value is null || !value.IsValid)
                return;

            switch (value.UnitMeasure)
            {
                case UnitMeasure.kWh:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.kWh}, value stored: {value.Value / 10} {UnitMeasure.Wh}");

                        value.Value = value.Value / 10;
                        value.UnitMeasure = UnitMeasure.Wh;
                    }
                    break;

                case UnitMeasure.kVArh:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.kVArh}, value stored: {value.Value / 10} {UnitMeasure.varh}");

                        value.Value = value.Value / 10;
                        value.UnitMeasure = UnitMeasure.varh;
                    }
                    break;

                case UnitMeasure.kVAh:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.kVAh}, value stored: {value.Value / 10} {UnitMeasure.VAh}");

                        value.Value = value.Value / 10;
                        value.UnitMeasure = UnitMeasure.VAh;
                    }
                    break;

                case UnitMeasure.VAr:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.VAr}, value stored: {value.Value / 1000} {UnitMeasure.kVAr}");

                        value.Value = value.Value / 1000;
                        value.UnitMeasure = UnitMeasure.kVAr;
                    }
                    break;

                case UnitMeasure.A:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.A}, value stored: {value.Value / 1000} {UnitMeasure.A}");

                        value.Value = value.Value / 100;
                    }
                    break;

                case UnitMeasure.V:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.V}, value stored: {value.Value / 1000} {UnitMeasure.V}");

                        value.Value = value.Value / 100;
                    }
                    break;

                case UnitMeasure.W:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.W}, value stored: {value.Value / 10} {UnitMeasure.W}");

                        value.Value = value.Value / 10;
                    }
                    break;

                case UnitMeasure.deg:
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.deg}, value stored: {value.Value} {UnitMeasure.deg}");

                        value.Value = value.Value / 1000;
                    }
                    break;

                case UnitMeasure.Undefined: //Power Factor...
                    {
                        logger.WriteTrace($"Value received: {value.Value} {UnitMeasure.Undefined}, value stored: {value.Value} {UnitMeasure.Undefined}");

                        value.Value = value.Value / 1000;
                    }
                    break;
            }
        }
    }
}
