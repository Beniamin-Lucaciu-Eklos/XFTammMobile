using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public class MBusHelper
    {
        public static byte[] ArraySlice(byte[] source, int Begin, int Size)
        {
            byte[] Result = new byte[Size];
            Array.Copy(source, Begin, Result, 0, Size);
            return Result;
        }

        public static bool IsBitSet(byte b, int pos)
        {
            return ((b >> pos) & 1) != 0;
        }

        public static Int32? DecodeInt32Bin(byte[] source, int Begin, int Size)
        {
            byte[] tmp = ArraySlice(source, Begin, Size);
            if (tmp[0] == 0x80)
            {
                if (tmp.Skip(1).All(t => t == 0))
                    return null;
            }
            Array.Reverse(tmp);
            return BitConverter.ToInt32(tmp, 0);
        }

        public static Int32? DecodeInt32Bcd(byte[] source, int Begin, int Size)
        {
            byte[] tmp = ArraySlice(source, Begin, Size);
            return BcdHelper.BCDUnpack(tmp, false);
        }

        /// <summary>
        /// Estrazione Data (MBus type G) come da 13757-3:2011 a pag 51
        /// </summary>
        /// <param name="byte0">LSB contenente il giorno</param>
        /// <param name="byte1">MSB contenente il mese</param>
        /// <returns>nullo in caso di fdata non valida</returns>
        public static DateTime? DecodeMBusDate(byte byte0, byte byte1)
        {
            int year;
            year = (byte0 >> 5) | ((byte1 & 0xF0) >> 1);
            if (year < 0 || year > 99)
            {
                LoggerManager.Error("Error deconding MBUS type G date, year: {0}", year);
                return null;
            }
            year += 2000;
            int month;
            month = byte1 & 0x0F;
            if (month < 1 || month > 12)
            {
                LoggerManager.Error("Error deconding MBUS type G date, month: {0}", month);
                return null;
            }
            int day;
            day = byte0 & 0x1F;
            if (day < 1 || day > DateTime.DaysInMonth(year, month))
            {
                LoggerManager.Error("Error deconding MBUS type G date, year: {0}, month: {1}, day: {2}", year, month, day);
                return null;
            }
            return new DateTime(year, month, day);
        }

        /// <summary>
        /// Estrazione Data e ora (Parte di MBus type I) come da 13757-3:2011 a pag 53
        /// </summary>
        /// <param name="byte0">LSB contenente i secondi</param>
        /// <param name="byte1">contenente i minuti</param>
        /// <param name="byte2">contenente le ore</param>
        /// <param name="byte3">contenente il giorno, parte dell'anno</param>
        /// <param name="byte4">MSB contenente il mese, parte dell'anno</param>
        /// <returns>nullo in caso di fdata non valida</returns>
        public static DateTime? DecodeMBusTimeStamp(byte byte0, byte byte1, byte byte2, byte byte3, byte byte4)
        {
            DateTime? ResultD = DecodeMBusDate(byte3, byte4);
            if (!ResultD.HasValue)
            {
                LoggerManager.Error("Error deconding MBUS type I date, no date");
                return null;
            }
            TimeSpan? ResultT = DecodeMBusTime(byte0, byte1, byte2);
            if (!ResultT.HasValue)
            {
                LoggerManager.Error("Error deconding MBUS type I date, no time");
                return null;
            }
            return ResultD + ResultT;
        }

        public static DateTime? DecodeDateTimeTypeI(byte[] buffer, int offset)
        {
            return DecodeMBusTimeStamp(buffer[offset], buffer[offset + 1], buffer[offset + 2], buffer[offset + 3], buffer[offset + 4]);
        }

        public static DateTime? DecodeDateTimeTypeF(byte[] buffer, int offset)
        {
            DateTime? ResultD = DecodeMBusDate(buffer[offset + 2], buffer[offset + 3]);
            if (!ResultD.HasValue)
            {
                LoggerManager.Error("Error deconding MBUS type I date, no date");
                return null;
            }
            TimeSpan? ResultT = DecodeTime(buffer[offset], buffer[offset + 1]);
            if (!ResultT.HasValue)
            {
                LoggerManager.Error("Error deconding MBUS type I date, no time");
                return null;
            }
            return ResultD + ResultT;
        }

        public static DateTime? DecodeDateTimeTypeG(byte[] buffer, int offset)
        {
            return DecodeMBusDate(buffer[offset], buffer[offset + 1]);
        }

        public static TimeSpan? DecodeDateTimeTypeJ(byte[] buffer, int offset)
        {
            return DecodeMBusTime(buffer[offset], buffer[offset + 1], buffer[offset + 2]);
        }

        /// <summary>
        /// Estrazione Time (Parte di MBus type J) come da 13757-3:2011 a pag 54
        /// </summary>
        /// <param name="byteM">LSB contenente il secondo</param>
        /// <param name="byteH">    contenente il minuto</param>
        /// <param name="byte2">MSB contenente l'ora</param>
        /// <returns>nullo in caso di time non valido</returns>
        public static TimeSpan? DecodeMBusTime(byte byteS, byte byteM, byte byteH)
        {
            int second, minute, hour;
            second = byteS & 0x3F;
            if (second > 59)
            {
                LoggerManager.Error("Error deconding MBUS type J time, second: {0}", second);
                return null;
            }
            minute = byteM & 0x3F;
            if (minute > 59)
            {
                LoggerManager.Error("Error deconding MBUS type J time, minute: {0}", minute);
                return null;
            }
            hour = byteH & 0x1F;
            if (hour > 23)
            {
                LoggerManager.Error("Error deconding MBUS type J time, hour: {0}", hour);
                return null;
            }
            return new TimeSpan(hour, minute, second);
        }

        /// <summary>
        /// Estrazione Time (Parte di MBus type J) 
        /// </summary>
        /// <param name="byteM"></param>
        /// <param name="byteH"></param>
        /// <returns></returns>
        public static TimeSpan? DecodeTime(byte byteM, byte byteH)
        {
            int minute, hour;
            minute = byteM & 0x3F;
            if (minute > 59)
            {
                LoggerManager.Error("Error deconding MBUS type J time, minute: {0}", minute);
                return null;
            }
            hour = byteH & 0x1F;
            if (hour > 23)
            {
                LoggerManager.Error("Error deconding MBUS type J time, hour: {0}", hour);
                return null;
            }
            return new TimeSpan(hour, minute, 00);
        }

        /// <summary>
        /// Estrazione VIF, Table 26 - Primary VIF-codes a pag 34
        /// </summary>
        /// <param name="vif">Codifica E0010nnn -> 10nnn - E0111nnn -> 111nnn</param>
        /// <returns>Volume m^3</returns>
        public static double? DecodeMBusVIFVolume(byte vif)
        {
            int VIFtype = vif & ~0x87;  //Azzero i bit che possono variare
            if (VIFtype == 0x10 || VIFtype == 0x38)
            {
                return Math.Pow(10, ((vif & 7) - 6));
            }
            else
            {
                LoggerManager.Error("Error deconding MBUS VIF volume: {0}", vif);
                return null;
            }
        }

        /// <summary>
        /// Estrazione VIF, Table 26 - Primary VIF-codes a pag 34
        /// </summary>
        /// <param name="vif">Codifica EXXXXnnn</param>
        /// <returns>Range coding</returns>
        public static double DecodeMBusVIF(byte vif)
        {
            double ret = 0;
            int VIFtype = vif & ~0x87;  //Azzero i bit che possono variare

            switch (VIFtype)
            {
                //Energy Wh / Mass Kg / Power W / Mass flow
                case 0x00:
                case 0x18:
                case 0x28:
                case 0x50:
                    ret = Math.Pow(10, ((vif & 7) - 3));
                    break;
                //Energy J / Power J/h
                case 0x08:
                case 0x30:
                    ret = Math.Pow(10, (vif & 7));
                    break;
                //Volume m^3 / Volume flow m^3/h
                case 0x10:
                case 0x38:
                    ret = Math.Pow(10, ((vif & 7) - 6));
                    break;
                //Volume flow ext m^3/min
                case 0x80:
                    ret = Math.Pow(10, ((vif & 7) - 7));
                    break;
                //Volume flow ext m^3/s
                case 0x48:
                    ret = Math.Pow(10, ((vif & 7) - 9));
                    break;
                default:
                    break;
            }

            if (ret == 0)
            {
                VIFtype = vif & ~0x103;  //Azzero i bit che possono variare

                switch (VIFtype)
                {
                    //Flow temperature °C / Return temperature °C / Temeprature difference K / External temperature °C / Pressure bar
                    case 0x58:
                    case 0x5C:
                    case 0x60:
                    case 0x64:
                    case 0x68:
                        ret = Math.Pow(10, ((vif & 3) - 3));
                        break;
                    default:
                        break;
                }
            }

            return ret;
        }
        public static byte CheckVifCode(byte vif, byte[] vife)
        {
            return (vif == 0xFD) ? vife[0] : vif;
        }

        public static DateTime? ExtractDateTimeByType(byte mtdif, byte[] mtDataBlock)
        {
            switch (mtdif & 0x0F)
            {
                case 0x02:
                    return MBusHelper.DecodeDateTimeTypeG(mtDataBlock, 0);
                case 0x04:
                    return MBusHelper.DecodeDateTimeTypeF(mtDataBlock, 0);
                case 0x06:
                    return MBusHelper.DecodeDateTimeTypeI(mtDataBlock, 0);
                default:
                    return null;
            }
        }

        public static T[] CopyPart<T>(T[] array, int index, int length)
        {
            T[] newArray = new T[length];
            Array.Copy(array, index, newArray, 0, length);
            return newArray;
        }

    }
}
