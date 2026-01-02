using System.Runtime.CompilerServices;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Helpers
{
    public static class ItronHelper
    {
        private static string[] ItronGallusCellProductCodes = new string[] { "G" };

        private static string[] ItronGallusNetProductCodes = new string[] { "H", "K" };

        private static string[] ItronGallusRF1RF2ProductCodes = new string[] { "F" };

        public static bool isItronModel(string ldn)
        {
            return IsCompliantLDN(ldn) && KnownDeviceModels.ManufacturerItron == GetManufacturerIDBySerialNumber(ldn);
        }

        public static string GetManufacturerIDBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            LdnSystemTitle ldn = new LdnSystemTitle();
            ldn.SetValue(serialNumber);
            return ldn.ManufacturerID;
        }

        public static bool IsItronGallusNet(string ldn)
        {
            return isItronModel(ldn) && (IsItronGallusNetH(ldn) ||
                isItronGallusNetK(ldn));
        }

        public static bool IsItronGallusNetH(string ldn)
        {
            return IsCompliantLDN(ldn) && ItronGallusNetProductCodes[0].Equals(ldn.Substring(3, 1));
        }

        public static bool isItronGallusNetK(string ldn)
        {
            return IsCompliantLDN(ldn) && ItronGallusNetProductCodes[1].Equals(ldn.Substring(3, 1));
        }

        public static bool IsItronGallusCell(string ldn)
        {
            return IsCompliantLDN(ldn) && ItronGallusCellProductCodes[0].Equals(ldn.Substring(3, 1));
        }

        public static bool IsItronGallusSVG(string ldn)
        {
            return IsCompliantLDN(ldn) && ItronGallusRF1RF2ProductCodes[0].Equals(ldn.Substring(3, 1));
        }

        public static bool IsItronGallusSVGR1(string ldn, string fwNM)
        {
            return IsItronGallusSVG(ldn) && TryConvertFirmwareVersion(fwNM) < 2;

        }

        //TMBL [SALVATORE] ItronGallusDatamanager

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel is null || !IsCompliantLDN(ldn) || !isItronModel(ldn))
                return false;

            if (targetModel.Kind == DeviceModelKind.ItronGallusNet)
                return IsItronGallusNet(ldn);
            else if (targetModel.Kind == DeviceModelKind.ItronGallusCell)
            {
                return IsItronGallusCell(ldn);
            }
            else if (targetModel.Kind == DeviceModelKind.ItronGallusSvg || targetModel.Kind == DeviceModelKind.ItronRf1Svg)
            {
                return IsItronGallusSVG(ldn);
            }


            return true;
        }

        public static bool IsCompliantLDN(string ldn)
        {
            return ldn?.Length == 16;
        }

        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
        {
            IDeviceModel newVersionedModel = null;

            var baseModel = device.Model;
            IDeviceValue<string> serialNumber = device.SerialNumber;
            string ldn = serialNumber.Value;
            IDeviceValue<string> fwNM = device.NonMetrologicalFirmwareVersion;
            string fwNMVersion = fwNM.Value;
            KnownDeviceModels modelsManager = KnownDeviceModels.Instance;

            if (baseModel.Kind == DeviceModelKind.ItronGallusNet)
            {
                if (IsItronGallusNetH(ldn))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.ItronGallusNet, DeviceModelVersionKind.ItronGallusNetH);
                }
                else if (isItronGallusNetK(ldn))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.ItronGallusNet, DeviceModelVersionKind.ItronGallusNetK);
                }
                else
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.ItronGallusNet, DeviceModelVersionKind.ItronGallusNetH);
                }
            }
            else if (baseModel.Kind == DeviceModelKind.ItronGallusSvg)
            {
                if (IsItronGallusSVGR1(ldn, fwNMVersion))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.ItronGallusSvg, DeviceModelVersionKind.ItronGallusSVGR1);                   
                }
                else
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.ItronGallusSvg, DeviceModelVersionKind.ItronGallusSVGR2);
                }
            }

            return newVersionedModel;
        }

        private static int TryConvertFirmwareVersion(string fw)
        {
            int intFw = 0;
            if (!int.TryParse(fw.Substring(0, 1), out intFw))
                intFw = 0;

            return intFw;
        }
    }
}
