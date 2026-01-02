using SACObjects.Abstractions;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class Gsm7Encoding
    {

        private static string strGSMTable =
            "@£$¥èéùìòÇ`Øø`Åå"
            + "Δ_ΦΓΛΩΠΨΣΘΞ`ÆæßÉ"
            + " !\"#¤%&'()*+,-./"
            + "0123456789:;<=>?"
            + "¡ABCDEFGHIJKLMNO"
            + "PQRSTUVWXYZÄÖÑÜ`"
            + "¿abcdefghijklmno"
            + "pqrstuvwxyzäöñüà";


        private static string strExtendedTable =
            "````````````````"
            + "````^```````````"
            + "````````{}`````\\"
            + "````````````[~]`"
            + "|```````````````"
            + "````````````````"
            + "`````€``````````"
            + "````````````````";

        public static string gsm7Encode(string unencodedString)
        {
            LoggerManager.Debug("Stringa non codificata: {0}", unencodedString);
            // ` is not a conversion, just a untranslatable letter
            string strGSMOutput = string.Empty;
            foreach (char cPlainText in unencodedString)
            {
                int intGSMTable = strGSMTable.IndexOf(cPlainText);
                if (intGSMTable != -1)
                {
                    strGSMOutput = strGSMOutput + intGSMTable.ToString("X2");
                    //LoggerManager.Debug("cPlainText = {0},  intGSMTable = {1}", cPlainText, intGSMTable));
                    continue;
                }
                int intExtendedTable = strExtendedTable.IndexOf(cPlainText);
                if (intExtendedTable != -1)
                {
                    strGSMOutput = strGSMOutput + (27).ToString("X2");
                    strGSMOutput = strGSMOutput + intExtendedTable.ToString("X2");
                }
            }
            LoggerManager.Debug("Stringa codificata: {0}", strGSMOutput);
            return strGSMOutput;
        }

        //public static byte[] gsm7Encode(string unencodedString)
        //{
        //    // ` is not a conversion, just a untranslatable letter
        //    char cPlainText;
        //    byte[] encodedByteArray = new byte[unencodedString.Length];
        //    for(int i = 0; i < unencodedString.Length; i++)
        //    {
        //        cPlainText = unencodedString.ToCharArray()[i];
        //        int intGSMTable = strGSMTable.IndexOf(cPlainText);
        //        if (intGSMTable != -1)
        //        {
        //            encodedByteArray[i] = (byte)intGSMTable;
        //            continue;
        //        }
        //        int intExtendedTable = strExtendedTable.IndexOf(cPlainText);
        //        if (intExtendedTable != -1)
        //        {
        //            encodedByteArray[i] = 27;
        //            encodedByteArray[i] = (byte)intExtendedTable;
        //        }
        //    }
        //    return encodedByteArray;
        //}

        public static string gsm7Decode(string encodedString)
        {
            string unencodedString = string.Empty;

            byte[] encodedBytes = new byte[encodedString.Length / 2];

            int i = 0;
            for (i = 0; i < encodedString.Length / 2; i++)
            {
                encodedBytes[i] = Convert.ToByte(encodedString.Substring(i * 2, 2), 16);
            }

            i = 0;
            while (i < encodedBytes.Length)
            {
                if (encodedBytes[i] < 128)
                {
                    if (encodedBytes[i] != 27)
                    {
                        //se non è un carattere di escape cerco nella prima tabella
                        unencodedString = unencodedString + (strGSMTable.ToCharArray()).ElementAt((int)(encodedBytes[i]));
                    }
                    else
                    {
                        //se è un caratere di escape lo aggiungo alla stringa, avanzo al carattere successivo e lo cerco nella seconda tabella
                        unencodedString = unencodedString + '\x001B';
                        i++;
                        unencodedString = unencodedString + (strExtendedTable.ToCharArray()).ElementAt((int)(encodedBytes[i]));
                    }
                    i++;
                }
                else
                {
                    LoggerManager.Error("Errore nella decodifica: valore su 8 bit = 0x{0}", encodedBytes[i].ToString("X2"));
                    unencodedString = string.Empty;
                    break;
                }
            }

            return unencodedString;
        }

        //Nella stringa ci sono 2 caratteri numerici per ogni carattere codificato.
        //Quindi devo considerare un byte per ogni coppia di caratteri della stringa non impacchettata
        //ma poi per restituire una stringa devo di nuovo
        public static string gsm7PackInString(string unpackedString)
        {
            string packedString = string.Empty;
            byte[] packedBytes = null;

            if (unpackedString.Length % 2 == 0)
            {
                packedBytes = gsm7PackInBytes(unpackedString);

                if (packedBytes != null)
                {
                    for (int i = 0; i < packedBytes.Length; i++)
                    {
                        packedString = packedString + packedBytes[i].ToString("X2");
                    }
                }
                else
                {
                    LoggerManager.Error("Errore nella funzione di pack");
                }
            }
            else
            {
                LoggerManager.Warn("stringa {0} di lunghezza dispari", unpackedString);
                throw new Exception(string.Format("stringa {0} di lunghezza dispari", unpackedString));
            }
            LoggerManager.Debug("unpackedString = {0}", unpackedString);
            LoggerManager.Debug("packedString = {0}", packedString);

            return packedString;
        }


        public static byte[] gsm7PackInBytes(string unpackedString)
        {
            byte[] packedBytes = null;

            if (unpackedString.Length % 2 == 0)
            {
                packedBytes = new byte[(unpackedString.Length / 2) - (unpackedString.Length / 2) / 8];
                byte currByte;
                byte mask = 0;
                byte mask2 = 0;
                byte shift = 0;
                int ui = 0;
                int pi = 0;

                try
                {
                    LoggerManager.Debug("unpackedString = {0}", unpackedString);
                    for (ui = 0; ui < unpackedString.Length / 2; ui++)
                    {
                        pi = ui == 0 ? 0 : ui - ui / 8;
                        currByte = Convert.ToByte(unpackedString.Substring(ui * 2, 2), 16);

                        mask = (byte)(Math.Pow(2, (8 - (ui % 8))) - 1);
                        mask2 = (byte)(Math.Pow(2, (ui % 8)) - 1);
                        shift = ui % 8 == 0 ? (byte)0 : (byte)(8 - (ui % 8));
                        if (pi < packedBytes.Length)
                        {
                            packedBytes[pi] = (byte)((byte)(currByte >> (ui % 8)) & mask);
                        }
                        //else
                        //{
                        //    LoggerManager.Debug("Ho sforato"));
                        //}

                        // LoggerManager.Debug("currByte =  {0}", currByte));
                        // LoggerManager.Debug("mask =  {0}", mask)));
                        // LoggerManager.Debug("mask2 =  {0}", mask2));
                        // LoggerManager.Debug("currByte & mask2 =  {0}", currByte & mask2)));
                        // LoggerManager.Debug("ui = {0}, shift = {1}", ui, shift)));
                        // LoggerManager.Debug("(currByte & mask2) << shift =  {0}", (currByte & mask2) << shift)));
                        if (pi > 0)
                        {
                            packedBytes[pi - 1] = (byte)(packedBytes[pi - 1] | ((currByte & mask2) << shift));
                        }
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
                }

                //for (int i = 0; i < packedBytes.Length; i++)
                //{
                //     LoggerManager.Debug("packedBytes[{0}] {1}", i, packedBytes[i]));
                //}
            }
            else
            {
                LoggerManager.Error("stringa {0} di lunghezza dispari", unpackedString);
                throw new Exception(string.Format("stringa {0} di lunghezza dispari", unpackedString));
            }
            LoggerManager.Debug("packedBytes = {0}", packedBytes == null ? "NULL" : StringByteHelper.ByteArrayToString(packedBytes));

            return packedBytes;
        }

        public static string gsm7Unpack(string packedString)
        {
            string unpackedString = string.Empty;
            //La stringa impacchettata è più corta di quella non impacchettata. Di quanto?
            packedString = packedString.Substring(0, packedString.Length - 1);
            if (packedString.Length % 2 == 0)
            {
                byte[] unpackedBytes = new byte[((packedString.Length / 2) * 8) / 7];
                byte currByte;
                byte mask = 0;
                byte mask2 = 0;
                byte shift = 0;
                int ui = 0;
                int pi = 0;

                for (pi = 0; pi < packedString.Length / 2; pi++)
                {
                    ui = (pi * 8) / 7;
                    currByte = Convert.ToByte(packedString.Substring(pi * 2, 2), 16);

                    mask = (byte)(Math.Pow(2, (7 - (pi % 7))) - 1);
                    mask2 = pi % 7 == 0 ? (byte)128 : (byte)(mask2 + (byte)(Math.Pow(2, (7 - (pi % 7)))));
                    shift = (byte)(pi % 7);

                    unpackedBytes[ui] = (byte)(unpackedBytes[ui] | (byte)((byte)(currByte & mask) << shift));

                    // LoggerManager.Debug("currByte =  {0}", currByte)));
                    // LoggerManager.Debug("mask =  {0}", mask)));
                    // LoggerManager.Debug("mask2 =  {0}", mask2)));
                    // LoggerManager.Debug("shift =  {0}", shift)));
                    // LoggerManager.Debug("shift =  {0}", shift)));
                    // LoggerManager.Debug(""));
                    if (ui < unpackedBytes.Length - 1)
                    {
                        unpackedBytes[ui + 1] = (byte)((currByte & mask2) >> 7 - shift);
                    }
                }

                //for (int i = 0; i < unpackedBytes.Length; i++)
                //{
                //     LoggerManager.Debug("unpackedBytes[{0}] {1}", i, unpackedBytes[i])));
                //}

                for (int i = 0; i < unpackedBytes.Length; i++)
                {
                    unpackedString = unpackedString + unpackedBytes[i].ToString("X2");
                }
            }
            else
            {
                LoggerManager.Debug("stringa {0} di lunghezza dispari", unpackedString);
                throw new Exception(string.Format("stringa {0} di lunghezza dispari", unpackedString));
            }
            LoggerManager.Debug("packedString = {0}", packedString);
            LoggerManager.Debug("unpackedString = {0}", unpackedString);

            return unpackedString;
        }


        public static byte[] gsm7Unpack(byte[] packedByteArray)
        {
            string packedString = string.Empty;
            string unpackedString = string.Empty;
            byte[] unpackedBytes = new byte[((packedByteArray.Length) * 8) / 7];
            byte currByte;
            byte mask = 0;
            byte mask2 = 0;
            byte shift = 0;
            int ui = 0;
            int pi = 0;

            for (pi = 0; pi < packedByteArray.Length; pi++)
            {
                ui = (pi * 8) / 7;
                currByte = packedByteArray[pi];

                mask = (byte)(Math.Pow(2, (7 - (pi % 7))) - 1);
                mask2 = pi % 7 == 0 ? (byte)128 : (byte)(mask2 + (byte)(Math.Pow(2, (7 - (pi % 7)))));
                shift = (byte)(pi % 7);

                unpackedBytes[ui] = (byte)(unpackedBytes[ui] | (byte)((byte)(currByte & mask) << shift));

                //LoggerManager.Debug("currByte =  {0}", currByte));
                //LoggerManager.Debug("mask =  {0}", mask));
                //LoggerManager.Debug("mask2 =  {0}", mask2));
                //LoggerManager.Debug("shift =  {0}", shift));
                //LoggerManager.Debug("shift =  {0}", shift));
                if (ui < unpackedBytes.Length - 1)
                {
                    unpackedBytes[ui + 1] = (byte)((currByte & mask2) >> 7 - shift);
                }
            }

            LoggerManager.Debug("packedByteArray = {0}", StringByteHelper.ByteArrayToString(packedByteArray));
            LoggerManager.Debug("unpackedBytes = {0}", StringByteHelper.ByteArrayToString(unpackedBytes));

            return unpackedBytes;
        }

        /*
        public static string GSMChar(string PlainText)
        {
            // ` is not a conversion, just a untranslatable letter
            string strGSMTable ="";
            strGSMTable += "@£$¥èéùìòÇ`Øø`Åå";
            strGSMTable += "Δ_ΦΓΛΩΠΨΣΘΞ`ÆæßÉ";
            strGSMTable += " !\"#¤%&'()*=,-./";
            strGSMTable += "0123456789:;<=>?";
            strGSMTable += "¡ABCDEFGHIJKLMNO";
            strGSMTable += "PQRSTUVWXYZÄÖÑÜ`";
            strGSMTable += "¿abcdefghijklmno";
            strGSMTable += "pqrstuvwxyzäöñüà";

            string strExtendedTable = "";                                 
            strExtendedTable += "````````````````";
            strExtendedTable += "````^```````````";
            strExtendedTable += "````````{}`````\\";
            strExtendedTable += "````````````[~]`";
            strExtendedTable += "|```````````````";
            strExtendedTable += "````````````````";
            strExtendedTable += "`````€``````````";
            strExtendedTable += "````````````````";

            string strGSMOutput = "";
            foreach(char cPlainText in PlainText.ToCharArray())
            {
                int intGSMTable = strGSMTable.IndexOf(cPlainText);
                if (intGSMTable != -1)
                {
                    strGSMOutput += intGSMTable.ToString("X2");
                    continue;
                }
                int intExtendedTable = strExtendedTable.IndexOf(cPlainText);
                if (intExtendedTable !=-1)
                {
                    strGSMOutput += (27).ToString("X2");
                    strGSMOutput += intExtendedTable.ToString("X2");
                }
            }
            return strGSMOutput;
        }
        */
    }
}
