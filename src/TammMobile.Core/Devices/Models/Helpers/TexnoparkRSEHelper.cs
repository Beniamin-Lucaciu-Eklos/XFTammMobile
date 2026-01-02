using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Models.Helpers
{
    public static class TexnoparkRSEHelper
    {
        public static bool IsTexnoparkModel(string ldn)
        {
            Calibro calibro = GetCalibroBySerialNumber(ldn);
            CommunicationProfile comm = GetCommProfileBySerialNumber(ldn);
            //int? year = GetYearBySerialNumber(ldn);
            bool isGdM = IsGdM(ldn);

            return IsCompliantLDN(ldn)
                    && isGdM
                    && calibro <= Calibro.G6
                    && (comm == CommunicationProfile.RF || comm == CommunicationProfile.Gprs || comm == CommunicationProfile.NBIoT);
            //Per il momento testano con matricole "...0000000"
            //&& year.HasValue
            //&& year.Value > 2012;
        }

        public static bool IsSameModel(IDeviceModel targetModel, string ldn)
        {
            if (targetModel is null || !IsCompliantLDN(ldn) || !IsTexnoparkModel(ldn))
                return false;

            List<Calibro> calibriSupportati = targetModel.Calibri.ToList();
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            Calibro deviceCalibro = GetCalibroBySerialNumber(ldn);

            return (targetModel.CommProfile == deviceComm
                    && calibriSupportati is not null
                    && calibriSupportati.Contains(deviceCalibro));
        }

        public static bool IsTexnoparkRseGSM(string ldn)
        {
            CommunicationProfile deviceComm = GetCommProfileBySerialNumber(ldn);
            return IsTexnoparkModel(ldn) && deviceComm == CommunicationProfile.Gprs;
        }

        public static bool IsCompliantLDN(string ldn)
        {
            return !ldn.IsNullOrEmpty() && ldn.Length == 16;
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
                case "3":
                case "4":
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

        private static int TryConvertFirmwareVersion(string fw)
        {
            int intFw = 0;
            if (!int.TryParse(fw, out intFw))
                intFw = 0;

            return intFw;
        }
    }
}
