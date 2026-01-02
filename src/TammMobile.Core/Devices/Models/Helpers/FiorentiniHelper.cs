using SACObjects.Abstractions;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public static class FiorentiniHelper
    {
        public const string ReservedSerialNumberCodeForHme = "R";
        public const string ReservedSerialNumberCodeForRse = "R";
        public const string ReservedSerialNumberCodeForRsv = "R";
        public const string ReservedSerialNumberCodeForHMIcon = "O";
        public const string ReservedSerialNumberCodeForSsmIconNBIoT = "N";
        public const string ReservedSerialNumberCodeForSsmIcon250Lte = "U";
        public const string ReservedSerialNumberCodeForSsmNtc = "N";
        public const string ReservedSerialNumberCodeForSsmIcon169 = "N";

        private static readonly List<string> ReservedNumberCodes = new List<string>
        {
            ReservedSerialNumberCodeForHme,
            ReservedSerialNumberCodeForRse,
            ReservedSerialNumberCodeForRsv,
            ReservedSerialNumberCodeForHMIcon,
            ReservedSerialNumberCodeForSsmIconNBIoT,
            ReservedSerialNumberCodeForSsmIcon250Lte,
            ReservedSerialNumberCodeForSsmNtc,
            ReservedSerialNumberCodeForSsmIcon169
        };

        public const string WSerialNumberCodeForSSMIcon250Lte = "E";

        public static bool IsFiorentiniModel(string ldn)
        {
            CommunicationProfile comm = GetCommProfileBySerialNumber(ldn);
            bool isGdM = IsGdM(ldn);

            bool outcome = IsCompliantLDN(ldn)
                            && isGdM
                            && (comm == CommunicationProfile.RF
                                || comm == CommunicationProfile.Gprs
                                || comm == CommunicationProfile.NBIoT)
                            && ReservedNumberCodes.Contains(GetReservedBySerialNumber(ldn));
            return outcome;
        }

        public static bool IsFiorentiniHmeGsm(string ldn)
        {
            Calibro deviceCalibro = GetCalibroBySerialNumber(ldn);
            CommunicationProfile comm = GetCommProfileBySerialNumber(ldn);

            return IsFiorentiniModel(ldn)
                    && comm == CommunicationProfile.Gprs
                    && deviceCalibro >= Calibro.G10
                    && GetReservedBySerialNumber(ldn) == ReservedSerialNumberCodeForHme;
        }

        public static bool IsFiorentiniRseNBIoT(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            string pgn = GetProgressiveNumberBySerialNumber(ldn);
            return IsFiorentiniModel(ldn)
                    && (
                            (deviceComm == CommunicationProfile.Gprs
                                && !pgn.IsNullOrWhiteSpace()
                                && pgn.Length > 3
                                && pgn.Substring(0, 3) == "999"
                            )
                            || deviceComm == CommunicationProfile.NBIoT
                        );
        }

        public static bool IsFiorentiniRsvNBIoT(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            return IsFiorentiniModel(ldn)
                    && deviceComm == CommunicationProfile.NBIoT
                    && GetReservedBySerialNumber(ldn) == ReservedSerialNumberCodeForRsv
                    && GetCodeVersionWBySerialNumber(ldn) == "4";
        }

        public static bool IsFiorentiniSsmIcon169(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            return IsFiorentiniModel(ldn)
                    && deviceComm == CommunicationProfile.RF
                    && GetReservedBySerialNumber(ldn) == ReservedSerialNumberCodeForSsmIcon169
                    && ldn.Substring(7, 1) == "0";
        }

        public static bool IsFiorentiniSsmIconNBIoT(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            string reserved = GetReservedBySerialNumber(ldn);

            return IsFiorentiniModel(ldn)
                    && deviceComm == CommunicationProfile.NBIoT
                    && (reserved == ReservedSerialNumberCodeForSsmIconNBIoT
                        || reserved == ReservedSerialNumberCodeForRse);
        }

        public static bool IsFiorentiniHMIconNBIoT(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            string reserved = GetReservedBySerialNumber(ldn);

            return IsFiorentiniModel(ldn)
                    && deviceComm == CommunicationProfile.NBIoT
                    && (reserved == ReservedSerialNumberCodeForHMIcon || reserved == ReservedSerialNumberCodeForRse);
        }

        public static bool IsFiorentiniSsmNtcNBIoT(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            string reserved = GetReservedBySerialNumber(ldn);

            return IsFiorentiniModel(ldn)
                    && deviceComm == CommunicationProfile.NBIoT
                    && reserved == ReservedSerialNumberCodeForSsmNtc
                    && GetCodeVersionWBySerialNumber(ldn) == "C";
        }

        public static bool IsFiorentiniSsmIcon250Lte(string ldn)
        {
            string reserved = GetReservedBySerialNumber(ldn);
            string codeWVersion = GetCodeVersionWBySerialNumber(ldn);

            bool outcome = IsFiorentiniModel(ldn) &&
                           GetCommProfileBySerialNumber(ldn) == CommunicationProfile.NBIoT
                           &&
                           (
                            reserved == ReservedSerialNumberCodeForSsmIcon250Lte || codeWVersion == WSerialNumberCodeForSSMIcon250Lte
                           );
            return outcome;
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel is null || !IsCompliantLDN(ldn) || !IsFiorentiniModel(ldn))
                return false;

            switch (targetModel.Kind)
            {
                case DeviceModelKind.FiorentiniSsmIcon250Lte:
                    return IsFiorentiniSsmIcon250Lte(ldn);

                case DeviceModelKind.FiorentiniHMIconNBIoT:
                    return IsFiorentiniHMIconNBIoT(ldn);

                case DeviceModelKind.FiorentiniSsmIconNBIoT:
                    return IsFiorentiniSsmIconNBIoT(ldn);

                case DeviceModelKind.FiorentiniRsvNBIoT:
                    return IsFiorentiniRsvNBIoT(ldn);

                case DeviceModelKind.FiorentiniSsmNtcNBIoT:
                    return IsFiorentiniSsmNtcNBIoT(ldn);

                case DeviceModelKind.FiorentiniSsmIcon169:
                    return IsFiorentiniSsmIcon169(ldn);

                default:
                    var calibriSupportati = targetModel.Calibri;
                    CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
                    Calibro deviceCalibro = GetCalibroBySerialNumber(ldn);

                    return (targetModel.CommProfile == deviceComm
                            && calibriSupportati is not null
                            && calibriSupportati.Contains(deviceCalibro));
            }
        }

        public static bool IsCompliantLDN(string ldn)
        {
            return !ldn.IsNullOrWhiteSpace() && ldn.Length == 16;
        }

        public static Calibro ConvertToCalibro(string calibroCode)
        {
            switch (calibroCode)
            {
                case "1":
                case "A":
                    return Calibro.G1_6;
                case "2":
                case "B":
                    return Calibro.G2_5;
                case "4":
                case "C":
                case "E":
                    return Calibro.G4;
                case "5":
                    return Calibro.C250_400;
                case "6":
                case "D":
                    return Calibro.G6;
                case "7":
                    return Calibro.G10;
                case "8":
                    return Calibro.G16;
                case "9":
                    return Calibro.G25;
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
                case "8":
                case "9":
                case "A":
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

        public static string GetReservedBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            string code = serialNumber.Substring(3, 1);

            return code;
        }

        public static string GetCodeVersionWBySerialNumber(string serialNumber)
        {
            if (!IsCompliantLDN(serialNumber))
                return null;

            string code = serialNumber.Substring(6, 1);

            return code;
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

        private static int TryConvertFirmwareVersion(string fw)
        {
            int intFw = 0;
            if (!int.TryParse(fw, out intFw))
                intFw = 0;

            return intFw;
        }

        public static bool IsFiorentiniRseNBIoTGen2FW(string ldn, string fwM, string fwNM)
        {
            return !IsFiorentiniRseNBIoTGen3FW(ldn, fwM, fwNM);
        }

        public static bool IsFiorentiniRseNBIoTGen3FW(string ldn, string fwM, string fwNM)
        {
            return IsFiorentiniRseNBIoT(ldn) && TryConvertFirmwareVersion(fwM) >= 302 && TryConvertFirmwareVersion(fwNM) >= 1004;
        }

        public static bool IsFiorentiniSsmIcon250LteGen1FW(string fwM, string fwNM)
        {
            return TryConvertFirmwareVersion(fwM) < 260 && TryConvertFirmwareVersion(fwNM) < 248;
        }

        public static bool IsFiorentiniSsmIcon250LteGen2_260_248_FW(string fwM, string fwNM)
        {
            return TryConvertFirmwareVersion(fwM) == 260 && TryConvertFirmwareVersion(fwNM) == 248;
        }

        public static bool IsFiorentiniSsmIcon250LteLatestGen2FW(string fwM, string fwNM)
        {
            int metrologicalFirmwareVersion = TryConvertFirmwareVersion(fwM);
            int nonMetrologicalFirmwareVersion = TryConvertFirmwareVersion(fwNM);

            return 260 < metrologicalFirmwareVersion && metrologicalFirmwareVersion < 271
                   &&
                   248 < nonMetrologicalFirmwareVersion && nonMetrologicalFirmwareVersion < 256;
        }

        public static bool IsFiorentiniSsmIcon250LteGen3FW(string fwM, string fwNM)
        {
            return TryConvertFirmwareVersion(fwM) >= 271 && TryConvertFirmwareVersion(fwNM) >= 256;
        }

        public static IDeviceModel TryApplyVersioning(IDeviceIdentity device)
        {
            IDeviceModel newVersionedModel = null;

            var baseModel = device.Model;
            KnownDeviceModels modelsManager = KnownDeviceModels.Instance;

            if (baseModel.Kind == DeviceModelKind.FiorentiniSsmIcon250Lte)
            {
                if (IsFiorentiniSsmIcon250LteGen1FW(device.MetrologicalFirmwareVersion.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.FiorentiniSsmIcon250Lte, DeviceModelVersionKind.FiorentiniSsmIcon250Gen1);
                }
                else if (IsFiorentiniSsmIcon250LteGen2_260_248_FW(device.MetrologicalFirmwareVersion.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.FiorentiniSsmIcon250Lte, DeviceModelVersionKind.FiorentiniSsmIcon250Gen2_260_248);
                }
                else if (IsFiorentiniSsmIcon250LteLatestGen2FW(device.MetrologicalFirmwareVersion.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.FiorentiniSsmIcon250Lte, DeviceModelVersionKind.FiorentiniSsmIcon250LatestGen2);
                }
                else if (IsFiorentiniSsmIcon250LteGen3FW(device.MetrologicalFirmwareVersion.Value, device.NonMetrologicalFirmwareVersion.Value))
                {
                    newVersionedModel = modelsManager.Find(DeviceModelKind.FiorentiniSsmIcon250Lte, DeviceModelVersionKind.FiorentiniSsmIcon250Gen3);
                }
                else
                {
                    //La gestisco come l'ultima release Fiorentini conosciuta ad oggi
                    newVersionedModel = modelsManager.Find(DeviceModelKind.FiorentiniSsmIcon250Lte, DeviceModelVersionKind.FiorentiniSsmIcon250Gen3);
                }
            }

            return newVersionedModel;
        }

        public static double ConvertCcfToSMcVolumeForSSMIcon250Lte(double value)
        {
            //TMBL [SHARED_SAC]: E' UNA COPIA DEL METODO DlmsUniTspp4SamgasSsmDataManagerTn.ConvertToM3 del SAC, da rendere accessibile sulla shared


            //Qbc_curr: SCALER (155) cu ft/ h [volume flux: cubic foot per hour]
            //double FromFt3ToM3 = 0.02831684659;
            //[11:54] Federico Avellina
            //Il valore del volume inviato a fine giorno gas è x * (10 ^ -1) CF oppure x * (10 ^ -3) CCF
            //Inoltre le CF riportano litri quindi il coefficiente deve essere moltiplicato per mille
            //From dFt3_To_L = FromFt3ToM3 * 1000 / 10;

            //Il dato è quello letto direttamente dal meter quindi sono ft3 (cubi feet) / 10
            // Se leggo 123 il dato è 12,3 ft3  ->  12,3 * 28.31684659 litri = 12,3 * 0.02831684659 m3
            //Quindi 123 * 0,002831684659 -> m3 

            return (value * SACUtils.FromFt3ToL / 1000.0) * 0.1;
        }
    }
}
