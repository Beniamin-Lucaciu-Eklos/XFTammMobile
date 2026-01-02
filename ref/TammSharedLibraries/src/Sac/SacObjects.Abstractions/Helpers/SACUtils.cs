using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions
{
    public static class SACUtils
    {
        public const string MAXSTRINGDATE8 = "99999999"; // per campi senza orario
        public const string MAXSTRINGDATE12 = "999999999999"; // per campi senza secondi
        public const string MINSTRINGDATE12 = "000000000000"; // per campi senza secondi
        public const string MAXSTRINGDATE14 = "99999999999999"; // per campi con secondi (es. tab eventi)
        public const string MINSTRINGDATE14 = "00000000000000"; // per campi con secondi (es. tab eventi)
        public const string PLUS = "+";
        public const string DOUBLEZERO = "00";
        public const string ITACODE = "39";

        /// <summary>
        /// Costante di conversione da volumi imperiali a litri
        /// </summary>
        public const double FromFt3ToL = 28.31684659;
        private static DateTime? UnpackDateTime(string value, string format)
        {

            if (string.IsNullOrEmpty(value))
                return null;

            string packed = value.Trim();

            if (packed.ToLower() == "null")
                return null;

            DateTime ret;
            if (!DateTime.TryParseExact(packed, format, CultureInfo.CurrentCulture, DateTimeStyles.None, out ret))
            {
                //Perché scomodare REGEX??
                if (packed == new string('9', packed.Length))
                    ret = DateTime.MaxValue;
                else if (packed == new string('0', packed.Length))
                    ret = DateTime.MinValue;
                //Regex onlyNine = new Regex("^9+$");
                //Regex onlyZero = new Regex("^0+$");
                //if (onlyNine.IsMatch(packed))
                //{
                //    ret = DateTime.MaxValue;
                //}
                //else if (onlyZero.IsMatch(packed))
                //{
                //    ret = DateTime.MinValue;
                //}
                else
                {
                    throw new ArgumentException($"Impossibile convertire {value} in datetime");
                }
            }
            return ret;

        }

        public static DateTime? UnpackDate(string value)
        {
            return UnpackDateTime(value, "yyyyMMdd");
        }

        public static DateTime? UnpackDateTime(string value)
        {
            return UnpackDateTime(value, "yyyyMMddHHmm");
        }

        public static DateTime? UnpackDateTimeSec(string value)
        {
            return UnpackDateTime(value, "yyyyMMddHHmmss");
        }

        public static DateTime DecodeFullDateTime(string value)
        {
            if (value.Length >= 14)
            {
                return SACUtils.UnpackDateTimeSec(value) ?? DateTime.MinValue;
            }
            else
            {
                int iMillenniumTime;
                iMillenniumTime = int.Parse(value);
                return new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddSeconds(iMillenniumTime);
            }
        }

        private static string PackDateTime(DateTime? value, int numChars)
        {
            if (!value.HasValue)
            {
                return string.Empty;
            }
            else if (value.Value == DateTime.MaxValue)
            {
                return new string('9', numChars);
            }
            else if (value.Value == DateTime.MinValue)
            {
                return new string('0', numChars);
            }
            else
            {
                return value.Value.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture).Substring(0, numChars);
            }
        }

        public static string PackDateTime(DateTime? value)
        {
            return PackDateTime(value, 12);
        }

        public static string PackDate(DateTime? value)
        {
            return PackDateTime(value, 8);
        }

        public static string PackDateTimeSec(DateTime? value)
        {
            return PackDateTime(value, 14);
        }

        public static string mapLanguageToCulture(string languageCode)
        {
            switch (languageCode.ToUpper())
            {
                case "IT":
                    return "it-IT";
                case "EN":
                    return "en-US";
                case "FR":
                    return "fr-FR";
                case "ES":
                    return "es-ES";
                case "CN":
                    return "zh-CN";
                case "AR":
                    return "ar-LY";
                case "SR":
                    return "sr-Cyrl-CS";
                case "RU":
                    return "ru-RU";
                case "PT":
                    return "pt-PT";
                default:
                    return languageCode;
            }
        }

        public static string AddServiceFilter(string service, string table, bool coalesce = false)
        {
            string res = string.Empty;
            if (!string.IsNullOrEmpty(service))
            {
                string serviceList = service.Insert(service.Length, "'").Insert(0, "'");
                serviceList = serviceList.Replace("$", "', '");
                if (coalesce)
                    res = " AND coalesce(" + table + ".KS,'A') IN ('A', " + serviceList + ") ";
                else
                    res = " AND " + table + ".KS IN ('A', " + serviceList + ") ";
            }
            return res;
        }

        public static string CreateKPDR(Guid g)
        {
            return g.ToString().Replace("-", "").Substring(0, 16);
        }

        #region String Encryption/Decryption

        private static readonly string MYKEY = "hcxilkqbbhczfeultgbskdmaunivmfuo";
        private static readonly string MYIV = "ryojvlzmdalyglrj";

        public static string EncryptString(string ClearText)
        {

            byte[] clearTextBytes = Encoding.UTF8.GetBytes(ClearText);
            SymmetricAlgorithm myAlg = SymmetricAlgorithm.Create();
            MemoryStream ms = new MemoryStream();
            byte[] rgbIV = Encoding.ASCII.GetBytes(MYIV);
            byte[] key = Encoding.ASCII.GetBytes(MYKEY);
            CryptoStream cs = new CryptoStream(ms, myAlg.CreateEncryptor(key, rgbIV), CryptoStreamMode.Write);
            cs.Write(clearTextBytes, 0, clearTextBytes.Length);
            cs.Close();
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string DecryptString(string EncryptedText)
        {
            byte[] encryptedTextBytes = Convert.FromBase64String(EncryptedText);
            SymmetricAlgorithm myAlg = SymmetricAlgorithm.Create();
            MemoryStream ms = new MemoryStream();
            byte[] rgbIV = Encoding.ASCII.GetBytes(MYIV);
            byte[] key = Encoding.ASCII.GetBytes(MYKEY);
            CryptoStream cs = new CryptoStream(ms, myAlg.CreateDecryptor(key, rgbIV), CryptoStreamMode.Write);
            cs.Write(encryptedTextBytes, 0, encryptedTextBytes.Length);
            cs.Close();
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        public static string TryDecryptString(string EncryptedText)
        {
            try
            {
                return DecryptString(EncryptedText);
            }
            catch (Exception)
            {
                return EncryptedText;
            }
        }

        #endregion


        //public static bool CreateInternationalPhoneNumber(string areaCode, string inputTel, out string outputTel)
        //{
        //    if (!string.IsNullOrEmpty(areaCode) && inputTel.StartsWith(areaCode))
        //        outputTel = inputTel;
        //    else if (inputTel.StartsWith(PLUS) || inputTel.StartsWith(DOUBLEZERO))
        //        outputTel = inputTel;
        //    else if (!string.IsNullOrEmpty(areaCode) && !inputTel.StartsWith(PLUS) && !inputTel.StartsWith(DOUBLEZERO))
        //        outputTel = areaCode + inputTel;
        //    else
        //        outputTel = null;

        //    return (outputTel != null);
        //}

        //public static bool CheckInternationalPhoneNumber(string checkTel, bool mustStartWithPlus, bool mustStartWith00)
        //{
        //    try
        //    {
        //        if (string.IsNullOrEmpty(checkTel))
        //            return false;

        //        #region Validate: Prefix Area Code
        //        /* prefix is valide if
        //           1) prefix starts with '+' or '00'
        //           2) prefix starts with '+' and it must starts with '+'
        //           3) prefix starts with '00' and it must starts with '00' 
        //           Note: if mustStartWithPlus mustStartWith00 are both true then mustStartWithPlus has priority */
        //        if (mustStartWithPlus && mustStartWith00)
        //            mustStartWith00 = false;

        //        if (!checkTel.StartsWith(PLUS) && !checkTel.StartsWith(DOUBLEZERO))
        //            return false;

        //        if (mustStartWithPlus && !checkTel.StartsWith(PLUS))
        //            return false;

        //        if (mustStartWith00 && !checkTel.StartsWith(DOUBLEZERO))
        //            return false;
        //        #endregion

        //        #region Validate: prefix + tel generic controls 
        //        /* generic controls:
        //           1) phone composed only of numbers (note: not considered plus of +39)
        //           2) minimum length: 4 numbers after prefix */

        //        if (checkTel.StartsWith(PLUS))
        //        {
        //            string cellRegEx = "^[0-9]{6,}$";
        //            Regex cellValidator = new Regex(cellRegEx);
        //            if (!cellValidator.IsMatch(checkTel.Substring(1)))
        //                return false;
        //        }
        //        else if (checkTel.StartsWith(DOUBLEZERO))
        //        {
        //            string cellRegEx = "^[0-9]{8,}$";
        //            Regex cellValidator = new Regex(cellRegEx);
        //            if (!cellValidator.IsMatch(checkTel))
        //                return false;
        //        }
        //        #endregion

        //        #region Validate: prefix + tel specifc controls 
        //        /* For Italy:
        //           1) minimum length: 7 numbers after prefix */
        //        if (checkTel.StartsWith(PLUS + ITACODE) || checkTel.StartsWith(DOUBLEZERO + ITACODE))
        //        {
        //            /* Test1: lunghezza dopo il prefisso minimo */
        //            if (checkTel.StartsWith(PLUS + ITACODE) && checkTel.Length < 10)
        //                return false;

        //            if (checkTel.StartsWith(DOUBLEZERO + ITACODE) && checkTel.Length < 11)
        //                return false;
        //        }
        //        #endregion

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        LoggerManager.Error("CheckInternationalTelephoneNumber" + ex.Message, ex);
        //        return false;
        //    }
        //}

        public static class MdmCommandCategoryDict
        {
            //TODO #1: use enum MDMCommand and no string for key of dictionary
            private static readonly System.Collections.ObjectModel.ReadOnlyDictionary<string, MdmCommandCategory> DicCmdCategory;

            static MdmCommandCategoryDict()
            {
                Dictionary<string, MdmCommandCategory> tmp = new Dictionary<string, MdmCommandCategory>()
                {
                    //DeviceConfiguration
                    ["PDR"] = MdmCommandCategory.DeviceConfiguration,
                    ["GASPARAMS"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL10"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL20"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL30"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL40"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL50"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL60"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL70"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTEL80"] = MdmCommandCategory.DeviceConfiguration,
                    ["RIFTELP"] = MdmCommandCategory.DeviceConfiguration,
                    ["FRMW"] = MdmCommandCategory.DeviceConfiguration,
                    ["PHONENUMBER"] = MdmCommandCategory.DeviceConfiguration,
                    ["SIG"] = MdmCommandCategory.DeviceConfiguration,
                    ["DISCONNECT_CONTROL"] = MdmCommandCategory.DeviceConfiguration,
                    ["AUTOCONNECT"] = MdmCommandCategory.DeviceConfiguration,
                    ["GPRSAPN"] = MdmCommandCategory.DeviceConfiguration,
                    ["METERSITGPRSAPN"] = MdmCommandCategory.DeviceConfiguration,
                    ["RAWDATA"] = MdmCommandCategory.DeviceConfiguration,
                    ["RILT"] = MdmCommandCategory.DeviceConfiguration,
                    ["CLEARDETECTIONLISTS"] = MdmCommandCategory.DeviceConfiguration,
                    ["KEYS"] = MdmCommandCategory.DeviceConfiguration,
                    ["OFG"] = MdmCommandCategory.DeviceConfiguration,
                    ["AUDIO_PARAMS"] = MdmCommandCategory.DeviceConfiguration,
                    ["DIMMING"] = MdmCommandCategory.DeviceConfiguration,
                    ["SUNRISE_SUNSET"] = MdmCommandCategory.DeviceConfiguration,
                    ["SUNRISE_SUNSET_OFFSET"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_COMMON"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_FLOWLIMIT"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_MODSTATUS"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_COMPENSATION"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_SETPOINT"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_SETPROFILING"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_CUSTOMDISCONNECTION"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_FLOWMEASUREMENT"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_CNT"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_ANALOGINPUTS_1"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_ANALOGINPUTS_2"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_ANALOGINPUTS_3"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_ANALOGINPUTS_4"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_ANALOGINPUTS_5"] = MdmCommandCategory.DeviceConfiguration,
                    ["FIOECU_ANALOGINPUTS_6"] = MdmCommandCategory.DeviceConfiguration,
                    ["PC_LOG"] = MdmCommandCategory.DeviceConfiguration,
                    ["PC_CHANNEL"] = MdmCommandCategory.DeviceConfiguration,
                    ["PC_OFF"] = MdmCommandCategory.DeviceConfiguration,
                    ["MODEMCONFIG"] = MdmCommandCategory.DeviceConfiguration,
                    ["PC_LOG_READ"] = MdmCommandCategory.DeviceConfiguration,
                    ["RADIO_CHANNEL"] = MdmCommandCategory.DeviceConfiguration,
                    ["PUSH_SETUP"] = MdmCommandCategory.DeviceConfiguration,
                    ["PUSH_UNITS12_RF"] = MdmCommandCategory.DeviceConfiguration,
                    ["PUSH_UNITS34_RF"] = MdmCommandCategory.DeviceConfiguration,
                    ["PGV"] = MdmCommandCategory.DeviceConfiguration,
                    ["PGV_USA"] = MdmCommandCategory.DeviceConfiguration,
                    ["PGV_SAGEMCOM"] = MdmCommandCategory.DeviceConfiguration,
                    ["ALARMMASK"] = MdmCommandCategory.DeviceConfiguration,
                    ["READINGS_SETUP"] = MdmCommandCategory.DeviceConfiguration,
                    ["NBIOT_TIMEOUTS"] = MdmCommandCategory.DeviceConfiguration,
                    ["NBIOTBANDS"] = MdmCommandCategory.DeviceConfiguration,
                    ["PLMN"] = MdmCommandCategory.DeviceConfiguration,
                    ["CATMNBPRIORITY"] = MdmCommandCategory.DeviceConfiguration,
                    ["PROVERPULSE"] = MdmCommandCategory.DeviceConfiguration,
                    ["NBIOT_SETUP"] = MdmCommandCategory.DeviceConfiguration,

                    //DeviceCommand
                    ["RESET_EVE_MET"] = MdmCommandCategory.DeviceCommand,
                    ["DATA_REQ"] = MdmCommandCategory.DeviceCommand,
                    ["SET_CLOCK"] = MdmCommandCategory.DeviceCommand,
                    ["TODAY_LOAD_PROFILE"] = MdmCommandCategory.DeviceCommand,

                    //SACConfiguration
                    ["OUTBOUNDWINDOW"] = MdmCommandCategory.SACConfiguration,
                    ["RPD"] = MdmCommandCategory.SACConfiguration,
                    ["PERIODIC_INTERVAL"] = MdmCommandCategory.SACConfiguration,

                    //SACCommand
                    ["CALL"] = MdmCommandCategory.SACCommand,
                };
                DicCmdCategory = new System.Collections.ObjectModel.ReadOnlyDictionary<string, MdmCommandCategory>(tmp);
            }

            public static MdmCommandCategory Get(string key)
            {
                if (key.StartsWith("CUS_CFG_"))
                    return MdmCommandCategory.DeviceConfiguration;
                if (key.StartsWith("CUS_CMD_"))
                    return MdmCommandCategory.DeviceCommand;
                if (DicCmdCategory.TryGetValue(key, out MdmCommandCategory tmp))
                    return tmp;
                LoggerManager.Warn($"Unknown category for command {key}: assuming default category of 'DeviceConfiguration'");
                return MdmCommandCategory.DeviceConfiguration;
            }
        }

        private static DateTime? GetNetworkTime(string ntpServer)
        {
            if (string.IsNullOrEmpty(ntpServer))
                ntpServer = "pool.ntp.org";

            var ntpData = new byte[48];
            ntpData[0] = 0x1B; //LeapIndicator = 0 (no warning), VersionNum = 3 (IPv4 only), Mode = 3 (Client Mode)

            var addresses = new List<IPAddress>();
            try
            {
                addresses = Dns.GetHostEntry(ntpServer).AddressList.ToList();
            }
            catch
            {
                if (IPAddress.TryParse(ntpServer, out IPAddress tmp))
                    addresses.Add(tmp);
                else
                {
                    LoggerManager.Error($"Invalid ip address for NTP server: {ntpServer}");
                    return null;
                }
            }

            try
            {
                IPEndPoint ipEndPoint = new IPEndPoint(addresses[0], 123);
                Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
                socket.ReceiveTimeout = 30000; //set 30 sec. timeout
                socket.Connect(ipEndPoint);
                socket.Send(ntpData);
                socket.Receive(ntpData);
                socket.Close();

                ulong intPart = (ulong)ntpData[40] << 24 | (ulong)ntpData[41] << 16 | (ulong)ntpData[42] << 8 | (ulong)ntpData[43];
                ulong fractPart = (ulong)ntpData[44] << 24 | (ulong)ntpData[45] << 16 | (ulong)ntpData[46] << 8 | (ulong)ntpData[47];

                ulong milliseconds = (intPart * 1000) + ((fractPart * 1000) / 0x100000000L);
                return (new DateTime(1900, 1, 1)).AddMilliseconds((long)milliseconds);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception: " + ex.Message, ex);
            }
            return null;
        }

        private static DateTime? GetNetworkTime(string[] ntpServers)
        {
            foreach (string server in ntpServers)
            {
                DateTime? network_time = GetNetworkTime(server);
                if (network_time.HasValue)
                    return network_time;
            }
            return null;
        }

        public static bool? CheckNetworkTime(string[] ntpServers, TimeSpan tolerance, string name, out TimeSpan delta)
        {
            DateTime? network_time = GetNetworkTime(ntpServers);
            if (network_time.HasValue)
            {
                delta = DateTime.UtcNow - network_time.Value;
                LoggerManager.Info($"[{name}] Time offset is {delta}");
                return delta.Duration() < tolerance;
            }
            delta = TimeSpan.Zero;
            return null;
        }

        public static DateTime? GetNextCheck(DateTime? last, int pup, MeterCommunicationResult communication_result)
        {
            if (last == null)
            {
                if (communication_result == MeterCommunicationResult.OK_OK)
                {
                    //Se la trasmissione è stata OK predispongo la prossima periodica con un random per sparpagliare i comandi
                    // -------------------------------------------------------------
                    // Es. 20     +                    ^                    ^       <--- Senza modifiche
                    //                                1°                   2°
                    //            +          |         |                            <--- Modifica per finestra di prima periodica
                    // Es. 20*    +               ^                    ^            <--- Esempio con modifica
                    //                           1°                   2°
                    return DateTime.Today - TimeSpan.FromDays(RandomGenerator.Next(0, pup / 2)); //Se non togliessi nulla la prossima sarebbe tra pup, così invece anticipo di un random
                }
            }
            else
            {
                if (last.Value.Year > 2100 && communication_result == MeterCommunicationResult.OK_OK)
                {
                    return last.Value.AddYears(-100);   //Riabilito la prossima periodica (che a questo punto potrebbe essere nel passato)
                }
                if (last.Value.Year < 2100 && (communication_result == MeterCommunicationResult.KO_SecurityError || communication_result == MeterCommunicationResult.KO_SecurityMissing))
                {
                    return last.Value.AddYears(100);    //Congelo la prossima periodica
                }
            }
            return null;
        }
    }
}
