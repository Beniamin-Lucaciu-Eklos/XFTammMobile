
using System;

namespace SACObjects.Abstractions.SharedHelpers
{
    [Obsolete("This class is deprecated. Use the PacketStream where possible.")]
    public static class ValueExtractionHelper
    {
        #region Estrazione valori

        /// <summary>
        /// Estrazione valore da buffer a partire dall'offset specificato
        /// </summary>
        /// <param name="buffer">Buffer  di dati da estrarre</param>
        /// <param name="iOffset">Offset da cui cominciare l'estrazione</param>
        /// <param name="usResult">Variabile di ritorno che specifica anche il tipo di estrazione</param>
        /// <returns>Nuovo offset dopo l'estrazione</returns>
        public static int EstraiValore(byte[] buffer, int iOffset, out short sResult)
        {
            if (buffer == null || buffer.Length < iOffset + 2)
            {
                sResult = 0;
                return iOffset;
            }
            sResult = buffer[iOffset++];
            sResult = (short)((sResult << 8) + buffer[iOffset++]);
            return iOffset;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out short sResult)
        {
            int offset = EstraiValore(buffer, iOffset, out sResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer?.Length >= iOffset + 4)
            {
                uiResult = (uint)buffer[iOffset++] << 24;
                uiResult += (uint)buffer[iOffset++] << 16;
                uiResult += (uint)buffer[iOffset++] << 8;
                uiResult += buffer[iOffset++];
            }
            else
                uiResult = 0;
           return iOffset;


        }

        //private static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        //{
        //    if (buffer == null || buffer.Length < iOffset + 4)
        //    {
        //        uiResult = 0;
        //        return iOffset;
        //    }
        //    uiResult = buffer[iOffset++];
        //    uiResult = (uiResult << 8) + buffer[iOffset++];
        //    uiResult = (uiResult << 8) + buffer[iOffset++];
        //    uiResult = (uiResult << 8) + buffer[iOffset++];
        //    return iOffset;
        //}

        public static int EstraiValoreLe(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer?.Length >= iOffset + 4)
            {
                uiResult = buffer[iOffset++];
                uiResult += (uint)buffer[iOffset++] << 8;
                uiResult += (uint)buffer[iOffset++] << 16;
                uiResult += (uint)buffer[iOffset++] << 24;
            }
            else
            {
                uiResult = 0;
            }
            return iOffset;
        }

        public static int EstraiValoreSwapWord(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer?.Length >= iOffset + 4)
            {
                uiResult = (uint)buffer[iOffset++] << 8;
                uiResult += buffer[iOffset++];
                uiResult += (uint)buffer[iOffset++] << 24;
                uiResult += (uint)buffer[iOffset++] << 16;
            }
            else
            {
                uiResult = 0;
            }
            return iOffset;
        }



        public static int EstraiValore(byte[] buffer, int iOffset, out float fResult)
        {
            if (buffer?.Length >= iOffset + 4)
            {
                fResult = (uint)buffer[iOffset++] << 24;
                fResult += (uint)buffer[iOffset++] << 16;
                fResult += (uint)buffer[iOffset++] << 8;
                fResult += buffer[iOffset++];
            }
            else
            {
                fResult = 0;
            }
            return iOffset;
        }

        public static int EstraiValoreSwapWord(byte[] buffer, int iOffset, out float fResult)
        {
            if (buffer?.Length >= iOffset + 4)
            {
                fResult = (uint)buffer[iOffset++] << 8;
                fResult += buffer[iOffset++];
                fResult += (uint)buffer[iOffset++] << 24;
                fResult += (uint)buffer[iOffset++] << 16;
            }
            else
            {
                fResult = 0;
            }
            return iOffset;
        }

        //public static int EstraiValore(byte[] buffer, int iOffset, out float fResult)
        //{
        //    if (buffer == null || buffer.Length < iOffset + 4)
        //    {
        //        fResult = 0;
        //        return iOffset;
        //    }
        //    byte[] swapped = new byte[4];
        //    swapped[1] = buffer[iOffset++];
        //    swapped[0] = buffer[iOffset++];
        //    swapped[3] = buffer[iOffset++];
        //    swapped[2] = buffer[iOffset++];
        //    fResult = BitConverter.ToSingle(swapped, 0);
        //    return iOffset;
        //}


        #region Estrazione Ushort

        public static bool EstraiValoreBe(byte[] buffer, ref int iOffset, out ushort usResult)
        {
            int offset = EstraiValoreBe(buffer, iOffset, out usResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValoreLe(byte[] buffer, ref int iOffset, out ushort usResult)
        {
            int offset = EstraiValoreLe(buffer, iOffset, out usResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        /// <summary>
        /// Estrazione Big Endian di un valore ushort da un buffer a partire dall'offset specificato 
        /// </summary>
        /// <param name="buffer">Buffer  di dati da estrarre</param>
        /// <param name="iOffset">Offset da cui cominciare l'estrazione</param>
        /// <param name="usResult">Variabile di ritorno che specifica anche il tipo di estrazione</param>
        /// <returns>Nuovo offset dopo l'estrazione</returns>
        public static int EstraiValoreBe(byte[] buffer, int iOffset, out ushort usResult)
        {
            if (buffer?.Length >= iOffset + 2)
            {
                usResult = buffer[iOffset++];
                usResult = (ushort)((usResult << 8) + buffer[iOffset++]);
            }
            else
            {
                usResult = 0;
            }
            return iOffset;
        }

        /// <summary>
        /// Estrazione Little Endian di un valore ushort da un buffer a partire dall'offset specificato 
        /// </summary>
        /// <param name="buffer">Buffer  di dati da estrarre</param>
        /// <param name="iOffset">Offset da cui cominciare l'estrazione</param>
        /// <param name="usResult">Variabile di ritorno che specifica anche il tipo di estrazione</param>
        /// <returns>Nuovo offset dopo l'estrazione</returns>
        public static int EstraiValoreLe(byte[] buffer, int iOffset, out ushort usResult)
        {
            if (buffer?.Length >= iOffset + 2)
            {
                usResult = buffer[iOffset++];
                usResult += (ushort)(buffer[iOffset++] << 8);
            }
            else
            {
                usResult = 0;
            }
            return iOffset;
        }

        #endregion Estrazione Ushort


        public static bool EstraiValore(byte[] buffer, ref int iOffset, out uint uResult)
        {
            int offset = EstraiValore(buffer, iOffset, out uResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValoreLe(byte[] buffer, ref int iOffset, out uint uResult)
        {
            int offset = EstraiValoreLe(buffer, iOffset, out uResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out float fResult)
        {
            int offset = EstraiValore(buffer, iOffset, out fResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        #endregion Estrazione valori
    }
}
