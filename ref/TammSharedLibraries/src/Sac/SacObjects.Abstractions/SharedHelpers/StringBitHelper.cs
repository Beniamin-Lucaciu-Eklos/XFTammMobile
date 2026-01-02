using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Abstractions.SharedHelpers
{
    public static class StringBitHelper
    {
        /// <summary>
        /// Ritorna una stringa composta da una selezione delle voci nell'array basata sulla presenza di bit settati nella maskera
        /// </summary>
        /// <param name="uiMask">I bit settati indicano la stringa da inserire. Il bit meno significativo (0) corrisponde alla stringa di indice minore (0) nell'array</param>
        /// <param name="sDescrizione">Array di stringhe da selezionare</param>
        /// <returns>La concatenazione delle stringhe selezionate separate da spazi</returns>
        //public static string DecodeBitMask(uint uiMask, string[] sDescrizione)
        //{
        //    return DecodeBitMask(uiMask, sDescrizione, " ");
        //}

        public static string DecodeBitMask(uint uiMask, string[] sDescrizione, char cSeparatore)
        {
            return DecodeBitMask(uiMask, sDescrizione, new string(cSeparatore,1));
        }

        public static string DecodeBitMask(uint uiMask, string[] sDescrizione, string sSeparatore)
        {
            return string.Join(sSeparatore, DecodeBitMask(uiMask, sDescrizione).ToArray());
        }

        public static List<string> DecodeBitMask(ulong uiMask, string[] sDescrizione)
        {
            if (sDescrizione.Length > 64)
                throw new Exception("Vettore descrizioni troppo grande: gestione maschere limitata a 64 bit");
            List<string> slResult = new List<string>();
            if (uiMask == 0)
                return slResult;
            uint m = 1;
            for (int i = 0; i < sDescrizione.Length; i++)
            {
                if ((uiMask & m) != 0)
                    if (sDescrizione[i] != null)
                        slResult.Add(sDescrizione[i]);
                m = m << 1;
            }
            return slResult;

        }

        public static string PrintSpaced(byte num)
        {
            return Convert.ToString(num >> 4, 2).PadLeft(4, '0') + " " + Convert.ToString(num & 0xF, 2).PadLeft(4, '0');
        }
        public static string PrintSpaced(ushort num)
        {
            return PrintSpaced((byte)(num >> 8)) + " " + PrintSpaced((byte)(num & 0xFF));
        }

        /// <summary>
        /// Check to see if a flags enumeration has a specific flag set.
        /// </summary>
        /// <param name="variable">Flags enumeration to check</param>
        /// <param name="value">Flag to check for</param>
        /// <returns></returns>
        /// <remarks>from http://stackoverflow.com/questions/4108828/generic-extension-method-to-see-if-an-enum-contains-a-flag</remarks>
        public static bool HasFlag(this Enum variable, Enum value)
        {
            if (variable == null)
                return false;

            if (value == null)
                throw new ArgumentNullException("value");

            // Not as good as the .NET 4 version of this function, but should be good enough
            if (!Enum.IsDefined(variable.GetType(), value))
            {
                throw new ArgumentException(string.Format(
                    "Enumeration type mismatch.  The flag is of type '{0}', was expecting '{1}'.",
                    value.GetType(), variable.GetType()));
            }

            ulong num = Convert.ToUInt64(value);
            return (Convert.ToUInt64(variable) & num) == num;
        }

        /// <summary>
        /// Ricava una lista di T dai bit di un intero
        /// </summary>
        /// <param name="uiValue">Valore intero in cui a ogni bit corrisponde un T</param>
        /// <param name="elenco">Vettore di elementi T</param>
        /// <returns>Lista di T inserite in funzione dei bit settati</returns>
        public static List<T> BitmappedFlagsToList<T>(ulong uiValue, T?[] elenco) where T : struct
        {
            List<T> lmd = new List<T>();
            ulong bitMask = 1;
            int iMax = elenco.Length;
            for (int i = 0; i < iMax; bitMask <<= 1, i++)
            {
                if ((uiValue & bitMask) != 0 && elenco[i].HasValue)
                {
                    lmd.Add(elenco[i].Value);
                }
            }
            return lmd;
        }

        /// <summary>
        /// Ricava una lista di T dai bit di un intero
        /// </summary>
        /// <param name="uiValue">Valore intero in cui a ogni bit corrisponde un T</param>
        /// <param name="elenco">Vettore di elementi T</param>
        /// <returns>Lista di T inserite in funzione dei bit settati</returns>
        public static List<T> BitmappedFlagsList<T>(byte bValue, T?[] elenco) where T : struct
        {
            List<T> lmd = new List<T>();
            ulong bitMask = 1;
            int iMax = elenco.Length;
            for (int i = 0; i < iMax; bitMask = bitMask << 1, i++)
            {
                if ((bValue & bitMask) != 0 && elenco[i].HasValue)
                {
                    lmd.Add(elenco[i].Value);
                }
            }
            return lmd;
        }

        /// <summary>
        /// Trasforma una stringa in blocchi di n elementi
        /// </summary>
        /// <param name="str"></param>
        /// <param name="chunkSize"></param>
        /// <returns></returns>
        public static IEnumerable<string> Split(string str, int chunkSize)
        {
            return Enumerable.Range(0, str.Length / chunkSize)
                .Select(i => str.Substring(i * chunkSize, chunkSize));
        }
    }
}
