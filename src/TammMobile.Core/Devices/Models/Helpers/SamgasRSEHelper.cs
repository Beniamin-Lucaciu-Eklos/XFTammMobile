using System.Linq;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public static class SamgasRSEHelper
    {
        public static bool IsSamgasModel(string ldn)
        {
            Calibro calibro = GetCalibroBySerialNumber(ldn);
            CommunicationProfile comm = GetCommProfileBySerialNumber(ldn);
            int? year = GetYearBySerialNumber(ldn);
            bool isGdM = IsGdM(ldn);

            return IsCompliantLDN(ldn)
                    && isGdM
                    && calibro <= Calibro.G6
                    && (comm == CommunicationProfile.RF || comm == CommunicationProfile.Gprs || comm == CommunicationProfile.NBIoT)
                    && year.HasValue
                    && year.Value > 2012;
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel is null || !IsCompliantLDN(ldn) || !IsSamgasModel(ldn))
                return false;

            var calibriSupportati = targetModel.Calibri;
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            Calibro deviceCalibro = GetCalibroBySerialNumber(ldn);

            return (targetModel.CommProfile == deviceComm
                    && calibriSupportati is not null
                    && calibriSupportati.Contains(deviceCalibro)
                    || (targetModel.Kind == DeviceModelKind.SamgasRseNBIoT && IsSamgasRseNBIoT(ldn)));
        }

        public static bool IsSamgasRseNBIoT(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            string pgn = GetProgressiveNumberBySerialNumber(ldn);
            return IsSamgasModel(ldn)
                    && (
                            (deviceComm == CommunicationProfile.Gprs
                                && !pgn.IsNullOrWhiteSpace()
                                && pgn.Length > 3
                                && pgn.Substring(0, 3) == "999"
                            )
                            || deviceComm == CommunicationProfile.NBIoT
                        );
        }

        public static bool IsSamgasRseGSM(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            return IsSamgasModel(ldn) && deviceComm == CommunicationProfile.Gprs;
        }

        public static bool IsSamgasRse169(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            return IsSamgasModel(ldn) && deviceComm == CommunicationProfile.RF;
        }

        public static bool IsCompliantLDN(string ldn)
        {
            return ldn?.Length == 16;
        }

        public static Calibro ConvertToCalibro(string calibroCode)
        {
            switch (calibroCode)
            {
                case "1":
                    return Calibro.G1_6;
                case "2":
                    return Calibro.G2_5;
                case "4":
                    return Calibro.G4;
                case "6":
                    return Calibro.G6;
            }

            return Calibro.Undefined;
        }

        public static CommunicationProfile ConvertToCommunicationProfile(string commCode)
        {
            switch (commCode)
            {
                case "0":
                    return CommunicationProfile.RF;
                case "1":
                    return CommunicationProfile.Gprs;
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                    return CommunicationProfile.NBIoT;
            }

            return CommunicationProfile.Undefined;
        }

        public static string GetManufacturerIDBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(0, 3);
        }

        public static Calibro GetCalibroBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return Calibro.Undefined;

            string calibroCode = serialNumber.Substring(6, 1);

            return ConvertToCalibro(calibroCode);
        }

        public static CommunicationProfile GetCommProfileBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return CommunicationProfile.Undefined;

            string version = serialNumber.Substring(7, 1);
            return ConvertToCommunicationProfile(version);
        }

        public static bool IsGdM(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return false;

            string type = serialNumber.Substring(4, 2);
            return type == "03";
        }

        public static int? GetYearBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            string yearCode = serialNumber.Substring(8, 2);
            int intYear = 0;
            if (int.TryParse(yearCode, out intYear))
                return 2000 + intYear;
            else
                return null;
        }

        public static string GetProgressiveNumberBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            return serialNumber.Substring(10);
        }

        public static bool IsFiorentiniFW(string ldn, string fwNM)
        {
            return IsSamgasRseGSMWithFiorentiniFW(ldn, fwNM) || IsSamgasRse169WithFiorentiniFW(ldn, fwNM);
        }

        private static int safeFwConversion(string fw)
        {
            int intFw = 0;
            if (!int.TryParse(fw, out intFw))
                intFw = 0;

            return intFw;
        }

        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
        {
            IDeviceModel newVersionedModel = null;

            var baseModel = device.Model;
            KnownDeviceModels modelsManager = KnownDeviceModels.Instance;

            if (baseModel.Kind == DeviceModelKind.SamgasRseGsm)
            {
                if (SamgasRSEHelper.IsSamgasRseGSMWithDigicomFW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    if (SamgasRSEHelper.IsSamgasRseGSMWith200OrLatestDigicomFW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                        newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseGsm, DeviceModelVersionKind.DigicomFW200OrLatest);
                    else
                        newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseGsm, DeviceModelVersionKind.Digicom);
                }
                else if (SamgasRSEHelper.IsSamgasRseGSMWith301FW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseGsm, DeviceModelVersionKind.FW301);
                }
                else if (SamgasRSEHelper.IsSamgasRseGSMWith302FW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseGsm, DeviceModelVersionKind.FW302);
                }
                else if (SamgasRSEHelper.IsSamgasRseGSMWith500OrLatestFW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseGsm, DeviceModelVersionKind.FW500OrLatest);
                }
                else
                {
                    //Versione sconosciuta
                    //Per ora la gestisco come l'ultima rel Fiorentini conosciuta ad oggi
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseGsm, DeviceModelVersionKind.FW500OrLatest);
                }
            }
            else if (baseModel.Kind == DeviceModelKind.SamgasRse169)
            {
                if (SamgasRSEHelper.IsSamgasRse169WithDigicomFW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    if (IsSamgasRse169With300OrLatestDigicomFW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                        newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.DigicomFW300OrLatest);
                    else
                        newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.Digicom);
                }
                else if (SamgasRSEHelper.IsSamgasRse169With400FW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.FW400);
                }
                else if (SamgasRSEHelper.IsSamgasRse169With401FW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.FW401);
                }
                else if (SamgasRSEHelper.IsSamgasRse169With402FW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.FW402);
                }
                else if (SamgasRSEHelper.IsSamgasRse169With601OrLatestFW(device.SerialNumber.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.FW601OrLatest);
                }
                else
                {
                    //Versione sconosciuta
                    //Per ora la gestisco come l'ultima rel Fiorentini conosciuta ad oggi
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRse169, DeviceModelVersionKind.FW601OrLatest);
                }
            }
            else if (baseModel.Kind == DeviceModelKind.SamgasRseNBIoT)
            {
                if (FiorentiniHelper.IsFiorentiniRseNBIoTGen2FW(device.SerialNumber.Value, device.MetrologicalFirmwareVersion.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseNBIoT, DeviceModelVersionKind.FiorentiniNBIoTGen2);
                }
                else if (FiorentiniHelper.IsFiorentiniRseNBIoTGen3FW(device.SerialNumber.Value, device.MetrologicalFirmwareVersion.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseNBIoT, DeviceModelVersionKind.FiorentiniNBIoTGen3);
                }
                else
                {
                    //Versione sconosciuta
                    //Per ora la gestisco come l'ultima rel Fiorentini conosciuta ad oggi
                    newVersionedModel = modelsManager.Find(DeviceModelKind.SamgasRseNBIoT, DeviceModelVersionKind.FiorentiniNBIoTGen3);
                }
            }

            return newVersionedModel;
        }

        private const int FirstFiorentiniGsmFw = 301;
        private const int FirstFiorentini169Fw = 400;

        public static bool IsSamgasRseGSMWithDigicomFW(string ldn, string fwNM)
        {
            return IsSamgasRseGSM(ldn) && safeFwConversion(fwNM) < FirstFiorentiniGsmFw;
        }

        public static bool IsSamgasRseGSMWith200OrLatestDigicomFW(string ldn, string fwNM)
        {
            return IsSamgasRseGSMWithDigicomFW(ldn, fwNM) && safeFwConversion(fwNM) >= 200;
        }

        public static bool IsSamgasRseGSMWithFiorentiniFW(string ldn, string fwNM)
        {
            return IsSamgasRseGSM(ldn) && safeFwConversion(fwNM) >= FirstFiorentiniGsmFw;
        }

        public static bool IsSamgasRseGSMWith301FW(string ldn, string fwNM)
        {
            return IsSamgasRseGSMWithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) == 301;
        }

        public static bool IsSamgasRseGSMWith302FW(string ldn, string fwNM)
        {
            return IsSamgasRseGSMWithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) == 302;
        }

        public static bool IsSamgasRseGSMWith500OrLatestFW(string ldn, string fwNM)
        {
            return IsSamgasRseGSMWithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) >= 500;
        }

        public static bool IsSamgasRse169WithDigicomFW(string ldn, string fwNM)
        {
            return IsSamgasRse169(ldn) && safeFwConversion(fwNM) < FirstFiorentini169Fw;
        }

        public static bool IsSamgasRse169With300OrLatestDigicomFW(string ldn, string fwNM)
        {
            return IsSamgasRse169WithDigicomFW(ldn, fwNM) && safeFwConversion(fwNM) >= 300;
        }

        public static bool IsSamgasRse169WithFiorentiniFW(string ldn, string fwNM)
        {
            return IsSamgasRse169(ldn) && safeFwConversion(fwNM) >= FirstFiorentini169Fw;
        }

        public static bool IsSamgasRse169With400FW(string ldn, string fwNM)
        {
            return IsSamgasRse169WithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) == 400;
        }

        public static bool IsSamgasRse169With401FW(string ldn, string fwNM)
        {
            return IsSamgasRse169WithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) == 401;
        }

        public static bool IsSamgasRse169With402FW(string ldn, string fwNM)
        {
            return IsSamgasRse169WithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) == 402;
        }

        public static bool IsSamgasRse169With601OrLatestFW(string ldn, string fwNM)
        {
            return IsSamgasRse169WithFiorentiniFW(ldn, fwNM) && safeFwConversion(fwNM) >= 601;
        }
    }
}
