using System;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Core.Devices.Models.Helpers
{
    public class MetersitDomusNextHelper
    {
        private const string Model_G4_G6_NBIoT = "O";
        private const string Model_G4_G6_Gprs = "O";
        private const string Model_G4_G6_Mbus = "U";
        private const string Model_G10_G16_G25_Gprs = "A";

        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
        {
            IDeviceModel newVersionedModel = null;

            var baseModel = device.Model;

            KnownDeviceModels modelsManager = KnownDeviceModels.Instance;

            if (baseModel.Kind == DeviceModelKind.MetersitDomusNextNBIoTDlms)
            {
                if (IsMetersitDnNBIoTFWO701OrPrevious(device.NonMetrologicalFirmwareVersion.Value))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextNBIoTDlms, DeviceModelVersionKind.MetersitDnNBIoTFWO701);
                else
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextNBIoTDlms, DeviceModelVersionKind.MetersitDnNBIoTFWO702OrLatest);
            }
            else if (baseModel.Kind == DeviceModelKind.MetersitDomusNextNBIoTIec)
            {
                var ldn = device.SerialNumber.Value;
                var firmwareVersion = device.NonMetrologicalFirmwareVersion.Value;

                if (IsMetersitDnNBIoTFWO701WithG6OrSmaller(ldn, firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextNBIoTIec, DeviceModelVersionKind.MetersitDnNBIoTFWO701WithG6OrSmaller);

                else if (IsMetersitDnNBIoTFWOO701WithG10OrGrater(ldn, firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextNBIoTIec, DeviceModelVersionKind.MetersitDnNBIoTFWO701WithG10OrGrater);

                else if (IsMetersitDnNBIoTFWOO702OrLatestWithG6OrSmaller(ldn, firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextNBIoTIec, DeviceModelVersionKind.MetersitDnNBIoTFWO702OrLatestWithG6OrSmaller);

                else if (IsMetersitDnNBIoTFWOO702OrLatestWithG10OrGrater(ldn, firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextNBIoTIec, DeviceModelVersionKind.MetersitDnNBIoTFWO702OrLatestWithG10OrGrater);
            }
            else if (baseModel.Kind == DeviceModelKind.MetersitDomusNextGprsIec)
            {
                var firmwareVersion = device.NonMetrologicalFirmwareVersion.Value;

                if (IsMetersitDnGprsFw190OrPrevious(firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextGprsIec, DeviceModelVersionKind.MetersitDnGprsIecFw190OrPrevious);
                else if (IsMetersitDnGprsFw191_399(firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextGprsIec, DeviceModelVersionKind.MetersitDnGprsIecFw191_399);
                else if (IsMetersitDnGprsFw400OrLatest(firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextGprsIec, DeviceModelVersionKind.MetersitDnGprsIecFw400OrLatest);
            }
            else if (baseModel.Kind == DeviceModelKind.MetersitDomusNextGprsDlms)
            {
                var firmwareVersion = device.NonMetrologicalFirmwareVersion.Value;

                if (IsMetersitDnGprsDlmsFw401OrLatest(firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextGprsDlms, DeviceModelVersionKind.MetersitDnGprsDlmsFw401OrLatest);
                else if (IsMetersitDnGprsDlmsFw400(firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextGprsDlms, DeviceModelVersionKind.MetersitDnGprsDlmsFw400);
                else if (IsMetersitDnGprsDlmsFw399OrPrevious(firmwareVersion))
                    newVersionedModel = modelsManager.Find(DeviceModelKind.MetersitDomusNextGprsDlms, DeviceModelVersionKind.MetersitDnGprsDlmsFw399OrPrevious);
            }

            return newVersionedModel;
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel is null || !IsCompliantLDN(ldn) || !IsMetersitModel(ldn))
                return false;

            return true;
        }

        public static bool IsCompliantLDN(string ldn)
        {
            return ldn?.Length == 16;
        }

        public static bool IsMetersitModel(string ldn)
        {
            return IsCompliantLDN(ldn) && KnownDeviceModels.ManufacturerMetersit == GetManufacturerIDBySerialNumber(ldn);
        }

        public static string GetManufacturerIDBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            LdnSystemTitle ldn = new LdnSystemTitle();
            ldn.SetValue(serialNumber);
            return ldn.ManufacturerID;
        }

        public static Calibro GetCalibroFromLdn(string ldn)
        {
            string cal = string.Empty;

            if (ldn.Length >= 14)
                cal = ldn.SubstringSafe(ldn.Length -8, 1);
            else
                cal = ldn.SubstringSafe(0, 1);

            return GetCalibro(cal);
        }

        public static Calibro GetCalibro(string calibro) => calibro switch
        {

            "0" => Calibro.G4,
            "1" => Calibro.G6,
            "2" => Calibro.G10,
            "3" => Calibro.G16,
            "4" => Calibro.G25,
            _ => Calibro.G40,
        };

        public static ushort GetFirmwareVersionNumber(string firmwareVersion)
        {
            return firmwareVersion.SubstringSafe(1, 3).TryParseAsUshort(CultureInfo.InvariantCulture) ?? 0;
        }

        private static bool IsMetersitDnNBIoTFWO701OrPrevious(string firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);

            return version <= 701;
        }

        private static bool IsMetersitDnNBIoTFWO701WithG6OrSmaller(string ldn, string firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var result = GetFirmwareVersionNumberAndCalibroFromLdn(ldn, firmwareVersion);

            return result.Version <= 701 && (result.Calibro == Calibro.G4 || result.Calibro == Calibro.G6);
        }

        private static bool IsMetersitDnNBIoTFWOO701WithG10OrGrater(string ldn, string firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var result = GetFirmwareVersionNumberAndCalibroFromLdn(ldn, firmwareVersion);

            return result.Version <= 701 && (result.Calibro == Calibro.G4 || result.Calibro == Calibro.G6);
        }

        private static bool IsMetersitDnNBIoTFWOO702OrLatestWithG6OrSmaller(string ldn, string firmwareVersion)
        {

            if (firmwareVersion?.Length < 4)
                return false;

            var result = GetFirmwareVersionNumberAndCalibroFromLdn(ldn, firmwareVersion);

            return result.Version >= 702 && (result.Calibro == Calibro.G4 || result.Calibro == Calibro.G6);
        }

        private static bool IsMetersitDnNBIoTFWOO702OrLatestWithG10OrGrater(string ldn, string firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var result = GetFirmwareVersionNumberAndCalibroFromLdn(ldn, firmwareVersion);

            return result.Version >= 702 && (result.Calibro >= Calibro.G10);
        }

        private static (ushort Version, Calibro Calibro) GetFirmwareVersionNumberAndCalibroFromLdn(string ldn, string firmwareVersion)
        {
            return (GetFirmwareVersionNumber(firmwareVersion), GetCalibroFromLdn(ldn));
        }

        private static bool IsMetersitDnGprsFw190OrPrevious(string firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);
            return version < 191;
        }

        private static bool IsMetersitDnGprsFw191_399(string firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);
            return version >= 191 && version < 400;
        }

        private static bool IsMetersitDnGprsFw400OrLatest(String firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);
            return version >= 400;        
        }

        private static bool IsMetersitDnGprsDlmsFw401OrLatest(String firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);
            return version > 400;
        }

        private static bool IsMetersitDnGprsDlmsFw400(String firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);
            return version == 400;
        }

        private static bool IsMetersitDnGprsDlmsFw399OrPrevious(String firmwareVersion)
        {
            if (firmwareVersion?.Length < 4)
                return false;

            var version = GetFirmwareVersionNumber(firmwareVersion);
            return version <= 399;
        }
        public static DeviceModelKind GetModelByFirmwareVersion(DeviceModelKind expectedModel, TammMobileDeviceProtocolKind protocol, string firmwareVersion)
        {
            if (firmwareVersion.IsNullOrEmpty())
                return DeviceModelKind.Undefined;

            string model = firmwareVersion.SubstringSafe(0, 1);
            if (model == Model_G4_G6_Mbus)
                return protocol == TammMobileDeviceProtocolKind.Iec ? DeviceModelKind.MetersitDomusNext169Iec : DeviceModelKind.MetersitDomusNext169Dlms;
            else if (expectedModel == DeviceModelKind.MetersitDomusNextNBIoTIec || expectedModel == DeviceModelKind.MetersitDomusNextNBIoTDlms)
                return protocol == TammMobileDeviceProtocolKind.Iec ? DeviceModelKind.MetersitDomusNextNBIoTIec : DeviceModelKind.MetersitDomusNextNBIoTDlms;
            else
                return protocol == TammMobileDeviceProtocolKind.Iec ? DeviceModelKind.MetersitDomusNextGprsIec : DeviceModelKind.MetersitDomusNextGprsDlms;
        }
    }
}
