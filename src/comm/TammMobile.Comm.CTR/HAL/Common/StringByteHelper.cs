using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public static class StringByteHelper
    {
        /// <summary>
        /// Funzione di utilità per convertire un byte array nella corrispondente
        /// stringa con il suo valore esadecimale
        /// </summary>
        /// <param name="ba">byte array da convertire</param>
        /// <returns>stringa con il valore esadecimale</returns>
        public static string ByteArrayToString(IEnumerable<byte> ba)
        {
            StringBuilder hex = new StringBuilder(ba.Count() * 2);
            foreach (byte b in ba)
                hex.AppendFormat("{0:X2}", b);
            return hex.ToString();
        }

        /// <summary>
        /// Funzione di utilità per convertire una stringa di un numero pari di
        /// cifre esadecimali in un byte array con i corrispondenti valori
        /// ATTENZIONE è diversa dalla Encoding.ASCII.GetBytes
        /// </summary>
        /// <param name="hex">stringa esadecimale da convertire</param>
        /// <returns>byte array risultante</returns>
        public static byte[] StringToByteArray(String hex)
        {
            int NumberChars = hex.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
                bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
            return bytes;
        }

        /// <summary>
        /// Conversione di una OctetString in una stringa ASCII
        /// </summary>
        /// <param name="sOctetString">Stringa composta da coppie di caratteri esadecimali che rappresentano il singolo byte</param>
        /// <returns>Stringa ASCII (eventuali caratteri di controllo vengono esclusi dalla stringa)</returns>
        public static string DecodeOctetStringAsAsciiString(string sOctetString, bool bOnlyValidFileNameChars)
        {
            if (string.IsNullOrEmpty(sOctetString))
                return sOctetString;
            byte[] hexBin = StringToByteArray(sOctetString);
            string s = Encoding.ASCII.GetString(hexBin, 0, hexBin.Length);

            //DUE possibili soluzioni:
            if (bOnlyValidFileNameChars == true)
            {
                //Soluzione 1:
                //Vengono mantenuti solo i caratteri ammissibili nei nomi dei file
                //PRO garanzia che se il testo ottenuto possa essere usato come parte di un nome di un file (ad es, il PDR è la parte iniziale del file dei risultati
                return StripInvalidChar(s);
            }
            else
            {
                //Soluzione 2:
                //Vengono mantenuti tutti caratteri stampabili
                //PRO nessun carattere utile viene scartato, solo i caratteri di controllo non 'stampabili' (ad esempio mantiene il '/' ed i ':'
                return StripNonVisibleChar(s);
            }
        }

        /// <summary>
        /// Rimozione da una stringa dei caratteri che impediscono il suo utilizzo come filename
        /// </summary>
        /// <param name="s">Stringa di partenza</param>
        /// <returns>Stringa usabile come filename</returns>
        public static string StripInvalidChar(string s)
        {
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            return new String(s.Where(c => !invalid.Contains(c)).ToArray());
        }

        /// <summary>
        /// Rimozione da una stringa dei caratteri che impediscono il suo utilizzo come filename
        /// </summary>
        /// <param name="s">Stringa di partenza</param>
        /// <returns>Stringa usabile come filename</returns>
        public static string StripNonVisibleChar(string s)
        {
            //char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            return new String(s.Where(c => c > 31).ToArray());
        }

        /// <summary>
        /// Rimozione da una stringa dei caratteri che impediscono il suo utilizzo come filename
        /// </summary>
        /// <param name="s">Stringa di partenza</param>
        /// <returns>Stringa usabile come filename</returns>
        public static byte[] StripNonVisibleChar(byte[] array)
        {
            return array.Where(b => b > 31 && b < 127).ToArray();
        }

        /// <summary>
        /// Funzione di utilità per convertire una stringa ASCII in una OctetString 
        /// </summary>
        /// <param name="sOctetString">Stringa ASCII</param>
        /// <returns>Stringa composta da coppie di caratteri esadecimali che rappresentano il singolo byte</returns>
        public static string EncodeAsciiStringAsOctetString(string sAsciiString)
        {
            return ByteArrayToString(Encoding.ASCII.GetBytes(sAsciiString));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static string ConvertHexToAscii(string hexString)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hexString.Length; i += 2)
            {
                string hs = hexString.Substring(i, 2);
                sb.Append(Convert.ToChar(Convert.ToUInt32(hs, 16)));
            }
            return sb.ToString();
        }

        public static bool IsHex(IEnumerable<char> chars)
        {
            //return !chars.Any(c => (c < '0' || c > '9') && (c < 'a' || c > 'f') && (c < 'A' || c > 'F'));
            return chars.All(c => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'));
            //foreach (var c in chars)
            //{
            //    if( ! ((c >= '0' && c <= '9') ||
            //           (c >= 'a' && c <= 'f') ||
            //           (c >= 'A' && c <= 'F')))
            //        return false;
            //}
            //return true;
        }

        public static byte[] NumericStringToBCD(string ns)
        {
            byte[] result = new byte[ns.Length / 2];
            for (int i = 0; i < result.Length; i++)
            {
                result[i] = (byte)((Convert.ToByte(ns[2 * i]) - 0x30) << 4);
                result[i] |= (byte)(Convert.ToByte(ns[2 * i + 1]) - 0x30);
            }
            return result;
        }
    }
}
