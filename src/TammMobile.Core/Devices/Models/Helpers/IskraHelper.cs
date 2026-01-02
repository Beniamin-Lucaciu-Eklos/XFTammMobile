using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Helpers
{
    public static class IskraHelper
    {
        private const string IskraMT880ProductCode = "MT880";
        //private const string IskraMT831ProductCode = "MT831";

        public static bool IsIskraModel(string ldn)
        {
            return IsCompliantLDN(ldn) && KnownDeviceModels.ManufacturerIskra == GetManufacturerIDBySerialNumber(ldn);
        }

        public static string GetManufacturerIDBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            LdnSystemTitle ldn = new LdnSystemTitle();
            ldn.SetValue(serialNumber);
            return ldn.ManufacturerID;
        }

        public static string GetProductCodeBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(3, 7);
        }

        public static bool IsIskraMT880(string ldn)
        {
            return IsIskraModel(ldn) && IskraMT880ProductCode == GetProductCodeBySerialNumber(ldn);
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel is null || !IsCompliantLDN(ldn) || !IsIskraModel(ldn))
                return false;

            if (targetModel.Kind == DeviceModelKind.IskraMT880)
                return IsIskraMT880(ldn);

            return true;
        }

        public static bool IsCompliantLDN(string ldn)
        {
            return ldn?.Length == 16;
        }
    }
}
