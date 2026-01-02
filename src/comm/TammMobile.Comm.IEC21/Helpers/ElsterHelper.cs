using System;
using TammMobile.Core.Devices.Values.Historical;

namespace TammMobile.Comm.IEC21.Helpers
{
    public static class ElsterHelper
    {
        public static DeviceHistoricalScheme DecodeSchIdent(string schData)
        {
            DeviceHistoricalScheme schId = DeviceHistoricalScheme.Default;

            if (schData == "4D554E4C6D6F6432")
            {
                schId = DeviceHistoricalScheme.ElsterMUNLmod2;
            }
            else if (schData == "464E4C333457422D" || schData == "535441323231392D" || schData == "4D554E4C6D6F6433")
            {   //Il nuovo modello MUNLmod3 è compatibile con FNL34WB- e STA2219-
                schId = DeviceHistoricalScheme.ElsterFNL34WB;
            }
            return schId;
        }

        public static DateTime ExtractClockDate(string date)
        {
            if (date is null || date.Length != 6)
                return DateTime.MinValue;

            int iYear, iMonth, iDay;

            if (int.TryParse(date.Substring(0, 2), out iYear) &&
                int.TryParse(date.Substring(2, 2), out iMonth) &&
                int.TryParse(date.Substring(4, 2), out iDay))
            {
                if (IsValidDate(iYear, iMonth, iDay))
                {
                    return new DateTime(iYear + 2000, iMonth, iDay);
                }
            }
            return DateTime.MinValue;
        }

        private static bool IsValidDate(int year, int month, int day)
        {
            if (0 <= year && year <= 99 && 1 <= month && month <= 12 && 1 <= day && day <= 31)
                return true;
            else
                return false;
        }

        public static TimeSpan ExtractClockTime(string time)
        {
            if (time is null || time.Length != 6)
                return TimeSpan.MinValue;

            int iHour, iMinute, iSecond;

            if (int.TryParse(time.Substring(0, 2), out iHour) &&
             int.TryParse(time.Substring(2, 2), out iMinute) &&
            int.TryParse(time.Substring(4, 2), out iSecond))
            {
                if (IsValidTime(iHour, iMinute, iSecond))
                {
                    //Attenzione sono accettati anche valori apparentemente anomali (tipo 120 secondi)
                    return new TimeSpan(iHour, iMinute, iSecond);
                }
            }
            return TimeSpan.MinValue;
        }

        private static bool IsValidTime(int hour, int minute, int second)
        {
            if (0 <= hour && hour <= 24 && 0 <= minute && minute <= 59 && 0 <= second && second <= 59)
                return true;
            else
                return false;
        }

        public static int ExtractNumberOfPacketToBeRead(string p)
        {
            int num = int.Parse(p, System.Globalization.NumberStyles.HexNumber);
            return num;
        }

        public static bool ExtractMaximumDemandPower(string sData, out double dPMax, out DateTime timePMax, out double dPMaxExp, out DateTime timePMaxExp, out string sError)
        {
            dPMax = dPMaxExp = 0;
            timePMax = timePMaxExp = DateTime.MinValue;
            sError = "";

            // si ricercano le misure con register source 01 PotenzaAttivaImportata, 02 PotenzaAttivaEsportata
            for (byte iRs = 1; iRs <= 2; iRs++)
            {
                // scandisce tutte i valori ed estrae il massimo per il source register corrente
                int off = 0;
                double d, maxVal = -1;
                DateTime maxDate = DateTime.MinValue;
                string s, s1;
                for (int i = 0; i < 24; i++, off += 24)     // 24 valori di maximum demand, 24 caratteri per ogni item
                {
                    s = sData.Substring(off + 8, 2);
                    if (!byte.TryParse(s, out byte rs))
                    {
                        sError = string.Format("Error decoding maximum demand register source, data = {0}", s);
                        return false;
                    }

                    if (rs != iRs)
                    {
                        continue;
                    }

                    s = sData.Substring(off + 10, 14);
                    s1 = SwapByte(s);
                    if (ConvertMis(s1, 3, out d) == false)
                    {
                        sError = string.Format("Error decoding {0} MaximumDemand value, data = {1}", iRs == 0 ? "Imported" : "Exported", s);
                        return false;
                    }
                    if (d > maxVal)
                    {
                        maxVal = d;

                        s = sData.Substring(off, 8);
                        DateTime dt;
                        if (DecodeTST(s, out dt) == false)
                        {
                            sError = string.Format("Error decoding {0} MaximumDemand timestamp, data = {1}", iRs == 0 ? "Imported" : "Exported", s);
                            return false;
                        }
                        maxDate = dt;
                    }
                }
                if (maxDate != DateTime.MinValue)
                {
                    if (iRs == 1)
                    {
                        dPMax = maxVal;
                        timePMax = maxDate;
                    }
                    else
                    {
                        dPMaxExp = maxVal;
                        timePMaxExp = maxDate;
                    }
                }
            }
            return true;
        }

        public static string SwapByte(string s)
        {
            string swapped = string.Empty;
            int nByte = s.Length / 2;

            for (int i = 0; i < nByte; i++)
            {
                swapped += s.Substring((nByte - 1 - i) * 2, 2);
            }

            return swapped;
        }

        public static bool ConvertMis(string s, int nDecimal, out double d)
        {
            d = double.MinValue;

            if (ulong.TryParse(s, out ulong n))
            {
                d = n;
                for (int i = 0; i < nDecimal; i++)
                {
                    d /= 10;
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool DecodeTST(string sTst, out DateTime dt)
        {
            dt = DateTime.MinValue;

            string ts = sTst.Substring(6, 2) + sTst.Substring(4, 2) + sTst.Substring(2, 2) + sTst.Substring(0, 2);
            uint idata;
            if (uint.TryParse(ts, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out idata) == false)
            {
                return false;
            }
            dt = new DateTime(1970, 1, 1, 0, 0, 0);
            dt = dt.AddSeconds(idata);
            return true;
        }
    }
}
