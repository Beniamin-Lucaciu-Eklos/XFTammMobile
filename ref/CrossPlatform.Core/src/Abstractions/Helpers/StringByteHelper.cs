using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Terranova.CrossPlatform.Core.Abstractions;

/// <summary>
/// String/Byte Helper from Sac
/// </summary>
public static class StringByteHelper
{
    //Interessante approfondimento in https://stackoverflow.com/questions/311165/how-do-you-convert-a-byte-array-to-a-hexadecimal-string-and-vice-versa/24343727#24343727

    /// <summary>
    /// Funzione di utilità per convertire un byte array nella corrispondente
    /// stringa con il suo valore esadecimale
    /// </summary>
    /// <param name="ba">byte array da convertire</param>
    /// <returns>stringa con il valore esadecimale</returns>
    public static string ByteArrayToString(IEnumerable<byte> ba)
    {
        if (ba == null)
            return null;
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
        if (hex == null)
            return null;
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
        if (bOnlyValidFileNameChars)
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
            //PRO nessun carattere utile viene scartato, solo i caratteri di controllo non 'stampabili' (ad esempio mantiene il '/' ed i )
            return StripNonVisibleChar(s);
        }
    }

    /// <summary>
    /// Sostituzione dei caratteri che impediscono il suo utilizzo come filename in una stringa
    /// </summary>
    /// <param name="s">Stringa di partenza</param>
    /// <param name="r">Carattere di rimpiazzo</param>
    /// <returns>Stringa usabile come filename</returns>
    public static string ReplaceInvalidChars(string s, char r)
    {
        char[] invalid = System.IO.Path.GetInvalidFileNameChars();
        return new String(s.Select(c => invalid.Contains(c) ? r : c).ToArray());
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


    public static byte[] StripNonVisibleCharExtended(byte[] array)
    {
        return array.Where(b => b > 31 && b != 127 && b < 255).ToArray();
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
        //return chars.All(c => (c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'));
        //Without LINQ it is faster
        foreach (char c in chars)
        {
            if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F')))
                return false;
        }
        return true;
    }

    public static bool IsDigitsOnly(IEnumerable<char> s)
    {
        //return s.All(c => (c >= '0' && c <= '9'));
        //Without LINQ it is faster
        foreach (char c in s)
        {
            if (c < '0' || c > '9')
                return false;
        }
        return true;
    }


    //Usato per codificare una stringa secondo la codifica ASCII estesa (codici fino a 255). 
    //In pratica prendo il byte meno significativo della codifica unicode.
    //Utile per poter codificare su un solo byte i caratteri accentati (è é ò à ù ed altri.)
    //Inserito per poter codificare le label dello smartlog per GrDF che usa li lettere accentate.
    public static byte[] ExtendedAsciiGetBytes(string strValue)
    {
        byte[] unicodeBytes = Encoding.Unicode.GetBytes(strValue);
        byte[] bytes = new byte[unicodeBytes.Length / 2];
        for (int i = 0; i < unicodeBytes.Length; i++)
        {
            if (i % 2 == 0)
            {
                bytes[i / 2] = unicodeBytes[i];
            }
        }
        return bytes;
    }


    //Usato per decodificare un array di bytes secondo la codifica ASCII estesa: (codici fino a 255). 
    //In pratica prendo il byte meno significativo della codifica unicode.
    //Utile per poter decodificare su un solo byte i caratteri accentati (è é ò à ù ed altri.)
    //Inserito per poter decodificare le label dello smartlog per GrDF che usa li lettere accentate.
    public static string ExtendedAsciiGetString(byte[] bytes)
    {
        string retString = string.Empty;
        byte[] unicodeBytes = new byte[bytes.Length * 2];
        for (int i = 0; i < bytes.Length; i++)
        {
            unicodeBytes[2 * i] = bytes[i];
        }
        retString = Encoding.Unicode.GetString(unicodeBytes);
        return retString;
    }

    public static string ExtendedAsciiGetString(byte[] bytes, int offset, int len)
    {
        string retString;
        byte[] unicodeBytes = new byte[len * 2];
        for (int i = 0; i < len; i++)
        {
            unicodeBytes[2 * i] = bytes[offset + i];
        }
        retString = Encoding.Unicode.GetString(unicodeBytes);
        return retString;
    }

    public static string FixStringLength(string txt, int size)
    {
        if (txt.Length > size)
            return txt.Substring(0, size);
        else if (txt.Length < size)
            return txt.PadRight(size, '\x0');
        return txt;
    }

    public static string GetLastPart(string s, char separator)
    {
        int i = s.LastIndexOf(separator);
        if (i < 0)
            return s;
        return s.Substring(i + 1);
    }

    public static string ReverseArrayToString(string x)
    {
        //char[] charArray = new char[x.Length];
        //int len = x.Length - 1;
        //for (int i = 0; i <= len; i++)
        //    charArray[i] = x[len - i];
        //return new string(charArray);
        char[] charArray = x.ToCharArray();
        Array.Reverse(charArray);
        return new string(charArray);
    }

    public static byte Reverse(this byte b)
    {
        int a = 0;
        for (int i = 0; i < 8; i++)
            if ((b & (1 << i)) != 0)
                a |= 1 << (7 - i);
        return (byte)a;
    }

    public static string ReplaceNonAsciiWith(this string txt, string replacement)
    {
        if (txt.Any(t => t > 127))
        {
            Encoding enc = Encoding.GetEncoding(Encoding.ASCII.CodePage,
                new EncoderReplacementFallback(replacement),
                new DecoderReplacementFallback(replacement));
            return enc.GetString(enc.GetBytes(txt));
        }
        return txt;
    }
    public static byte[] GetAsciiBytes(this string txt, string ReplaceForNonAscii)
    {
        Encoding enc = Encoding.GetEncoding(Encoding.ASCII.CodePage,
            new EncoderReplacementFallback(ReplaceForNonAscii),
            new DecoderReplacementFallback(ReplaceForNonAscii));
        return enc.GetBytes(txt);
    }

    public static string StripChars(string txt, params char[] remove)
    {
        return string.Concat(txt.Split(remove));
    }
    public static string StripChars(string txt, string remove)
    {
        return StripChars(txt, remove.ToCharArray());
    }

    /// <summary>
    /// Funzione di utilità per convertire un IEnuberable di byte nella corrispondente
    /// stringa con il suo valore esadecimale. Suddiviso in coppie di bytes per facilitare 
    /// la lattura dei registri modbus.
    /// </summary>
    /// <param name="ba">L' IEnuberable di bytes da convertire</param>
    /// <returns>Stringa con il valore esadecimale suddivisa in coppie di bytes per facilitare 
    /// la lattura dei registri modbus</returns>
    public static string ByteArrayToModbusRegisters(IEnumerable<byte> ba)
    {
        if (ba == null)
            return null;
        StringBuilder hex = new StringBuilder(ba.Count() * 2);
        byte[] baArray = ba.ToArray();
        for (int i = 0; i < baArray.Length; i++)
        {
            hex.AppendFormat("{0:X2}", baArray[i]);
            if ((i % 2 != 0) && (i != baArray.Length - 1))
                hex.Append(" ");
        }
        return hex.ToString();
    }

    /// <summary>
    /// Elimina tutti i caratteri che non sono cifre decimali dall'inizio della stringa
    /// </summary>
    /// <param name="input"></param>
    /// <returns>La stringa ripulita</returns>
    public static string TrimNonDecimalStart(string input)
    {
        return string.IsNullOrEmpty(input) ?
            input :
            new string(input.SkipWhile(c => c != '.' && !char.IsDigit(c)).ToArray());
    }

    /// <summary>
    /// Codificauna stringa in byte, mettendo un terminatore alla fine
    /// </summary>
    /// <param name="str">Stringa da trasformare in byte</param>
    /// <param name="terminator">Terminatore da aggiungere alla stringa codificata</param>
    /// <returns>Un array di byte che contiene la stringa codificata con il terminatore aggiunto in coda</returns>
    public static byte[] EncodeUTF8WithTerminator(string str, byte terminator)
    {
        byte[] RetVal = new byte[str.Length + 1];

        byte[] UTF8Bytes = Encoding.UTF8.GetBytes(str);

        Array.Copy(UTF8Bytes,0,RetVal,0,UTF8Bytes.Length);
        RetVal[RetVal.Length-1] = terminator;
        
        return RetVal;
    }
}
