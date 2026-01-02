using System;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{
    public static class BcdHelper
    {
        //Wiki riporta che la codifica 'naturale' è big-endian nei byte e nei nibble quindi il rovescio dell MBus
        //Solitamente l'ultimo nibble contiene il segno: '0xC' per il segno + e '0xD' per il segno -

        //La specifica prEN13757-3:2011 negli annessi A e B dice che se l'ultimo nubble ha valore 0xF allora il segno è meno. 

        public static int? BCDUnpack(byte[] bcd, bool bigEndian)
        {
            int result = 0;
            try
            {
                bool neg = !SignExtract(bcd, bigEndian);
                if (!IsBCD(bcd))
                {
                    return null;
                }
                int index = (bigEndian) ? 0 : bcd.Length - 1;

                //while (true)
                //{
                //    result *= 100;
                //    result += BCDtoINT(bcd[index]);
                //    if (result < 0)
                //    {
                //        LoggerManager.Warn($"Overflow error in BCD unpack: {BitConverter.ToString(bcd, 0)}, big endian: {bigEndian}");
                //        return null;
                //    }
                //    if (bigEndian)
                //    {
                //        if (index == bcd.Length - 1)
                //            break;
                //        index++;
                //    }
                //    else
                //    {
                //        if (index == 0)
                //            break;
                //        index--;
                //    }
                //}
                do
                {
                    result *= 100;
                    result += BCDtoINT(bcd[index]);
                    if (result < 0)
                    {
                        LoggerManager.Warn($"Overflow error in BCD unpack: {BitConverter.ToString(bcd, 0)}, big endian: {bigEndian}");
                        return null;
                    }
                    if (bigEndian)
                    {
                        index++;
                    }
                    else
                    {
                        index--;
                    }
                } while (index >= 0 && index <= bcd.Length - 1);

                if (neg)
                    result = -result;
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Error in BCD unpack: {BitConverter.ToString(bcd, 0)}, big endian: {bigEndian}, error: " + ex.Message);
            }

            return result;
        }

        public static Int64? BcdLongUnpack(byte[] bcd, bool bigEndian)
        {
            Int64 ret = 0;
            try
            {
                int index = (bigEndian) ? 0 : bcd.Length - 1;
                bool neg = false;
                neg = !SignExtract(bcd, bigEndian);

                if (!IsBCD(bcd))
                {
                    return null;
                }

                while (true)
                {
                    ret *= 100;
                    ret += BCDtoINT(bcd[index]);
                    if (ret < 0)
                    {
                        LoggerManager.Error("Overflow error in BCD unpack: {0}, big endian: {1}, error {1}", BitConverter.ToString(bcd, 0), bigEndian);
                        return null;
                    }
                    if (bigEndian)
                    {
                        if (index == bcd.Length - 1)
                            break;
                        index++;
                    }
                    else
                    {
                        if (index == 0)
                            break;
                        index--;
                    }
                }

                if (neg)
                    ret = -ret;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Error in BCD unpack: {BitConverter.ToString(bcd, 0)}, big endian: {bigEndian}, error: " + ex.Message);
            }
            return ret;
        }



        public static byte[] BCDPack(int value, int size, bool bigEndian)
        {
            byte[] bcd = new byte[size];
            bool neg = false;
            int index = 0;

            try
            {
                if (value < 0)
                {
                    neg = true;
                    value = -value;
                }

                if (bigEndian)
                    index = size - 1;

                while (true)
                {
                    bcd[index] = INTtoBCD(value % 100);
                    value /= 100;
                    if (bigEndian)
                    {
                        if (index == 0)
                            break;
                        index--;
                    }
                    else
                    {
                        if (index == size - 1)
                            break;
                        index++;
                    }
                }

                if (neg)
                    bcd[index] |= 0xF0;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Error in BCD pack: {0}, big endian: {1}, error {1}", value, bigEndian, ex.Message);
            }

            return bcd;
        }


        /// <summary>
        /// true --> segno +       false --> segno -
        /// </summary>
        /// <param name="bcd"></param>
        /// <param name="bigEndian"></param>
        /// <returns></returns>
        private static bool SignExtract(byte[] bcd, bool bigEndian)
        {
            int index = (bigEndian) ? 0 : bcd.Length - 1;
            byte TestByte = bcd[index];
            //Wikipedia riporta che l'ultimo nibble può contenere il segno. 
            //Se l'ultimo nibble vale 0xC allora il segno è più
            //Se l'ultimo nibble vale 0xD allora il segno è meno
            //La specifica prEN13757-3:2011 negli annessi A e B dice che se l'ultimo nubble ha valore 0xF allora il segno è meno. 
            //altrimenti non c'è segno.

            //Gestisco il caso in cui il numero sia espresso in un numero pari di nibbles
            //ed il segno sia nel nibble basso dell'ultimo byte. 
            //In tal caso se cè il segno l'ultimo byte vale 0x0C, 0x0D o 0x0F.
            if (TestByte == 0x0D || TestByte == 0x0F)
            {
                //Una volta estratto il segno lo tolgo dall'array che devo processare
                bcd[index] = 0;
                return false;
            }

            if (TestByte == 0x0C)
            {
                //Una volta estratto il segno lo tolgo dall'array che devo processare
                bcd[index] = 0;
                return true;
            }

            //Gestisco il caso in cui il numero sia espresso in un numero dispari di nibbles
            //ed il segno sia nel nibble alto dell'ultimo byte. 
            //In tal caso se cè il segno l'ultimo byte vale 0xCn o 0xDn 0 0xFn.
            byte lastNibble = (byte)(TestByte & 0xF0);
            if (lastNibble == 0xD0 || lastNibble == 0xF0)
            {
                bcd[index] &= 0x0F;
                return false;
            }

            //Una volta estratto il segno lo tolgo dall'array che devo processare
            if (lastNibble == 0xC0)
            {
                bcd[index] &= 0x0F;
                return true;
            }
            return true;
        }

        /// <summary>
        /// Converte il byte BCD in un intero (numero di due cifre decimali)
        /// </summary>
        /// <param name="bcd"></param>
        /// <returns></returns>
        public static int BCDtoINT(byte bcd)
        {
            int ret = 0;
            try
            {
                ret = (bcd >> 4) * 10 + (bcd & 0x0F);
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Error deconding BCD to INT: {bcd}, error: " + ex.Message);
            }
            return ret;
        }

        public static byte INTtoBCD(int bcd)
        {
            return (byte)((bcd / 10) * 16 + bcd % 10);
        }

        private static bool IsBCD(byte[] bcd)
        {
            foreach (byte b in bcd)
            {
                if ((9 < (b & 0x0F)) || (9 < ((b & 0xF0) >> 4)))
                    return false;
            }
            return true;
        }

        public static class MBus
        {
            public static int Unpack(byte[] bcd)
            {
                if (bcd.Length > 5)
                    throw new OverflowException("BCD unpacking");
                int result = 0;
                for (int i = 0; i < bcd.Length; i++)
                {
                    int n1 = bcd[i] >> 4;
                    if (n1 > 9)
                        throw new ArgumentOutOfRangeException("BCD coding");
                    else
                        result = result * 10 + n1;

                    int n2 = bcd[i] & 0x0F;
                    if (n2 > 9)
                    {
                        if (i == bcd.Length - 1 && n2 == 15)
                            return -result;
                        throw new ArgumentOutOfRangeException("BCD coding");
                    }
                    else
                        result = result * 10 + n2;
                }
                return result;
            }
            public static long LongUnpack(byte[] bcd)  // continue if exception
            {
                if (bcd.Length > 8)
                    throw new OverflowException("BCD unpacking");
                long result = 0;
                for (int i = 0; i < bcd.Length; i++)
                {
                    int n1 = bcd[i] >> 4;
                    if (n1 > 9)
                    {
                        throw new ArgumentOutOfRangeException("BCD coding");
                    }
                    else
                        result = result * 10 + n1;

                    int n2 = bcd[i] & 0x0F;
                    if (n2 > 9)
                    {
                        if (i == bcd.Length - 1 && n2 == 15)
                            return -result;
                        throw new ArgumentOutOfRangeException("BCD coding");
                    }
                    else
                        result = result * 10 + n2;
                }
                return result;
            }

        }
    }
}
