//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//
// 24/05/2013 Simone    Modificata la gestione per consentire BITSTRING di lunghezza 0
//    09/2013 Francesco Modifiche per la Cifratura
//    11/2017 Simone    Modifiche per prestazioni (hexStrToByteArray)
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Infra
{
#if(ALLPUBLIC)
    public
#else
    internal
#endif
    class Misc
    {

        public static StringBuilder AXDRBitStringToBinHexStr(byte[] bytes, int bitQty)
        {
            int m = 0, nextCharIndex = 0;
            byte inByte = 0;
            StringBuilder result = new StringBuilder();
            if ((bitQty < 0) || ((bytes.Length != (bitQty + 7) / 8)))       //Modifica per permettere le Bitstring dilunghezza 0
            //if ((bitQty <= 0) || ((bytes.Length != (bitQty + 7) / 8)))
                throw new XmlPduException("AXDRBitStringToBinHexStr: Illegal byte qty");

            for (int i = 1; i <= bitQty; i++)
            {
                if (m == 0)
                {
                    m = 0x80;
                    inByte = bytes[nextCharIndex++];
                }
                if ((m & inByte) != 0)
                    result.Append("1");
                else
                    result.Append("0");
                m = m >> 1;
            }
            return result;
        }

        public static byte[] binHexStrToAXDRBitString(StringBuilder binHexStr)
        {
            byte outByte = 0;
            int outByteIndex = 0;
            int i, m;
            if (binHexStr.Length == 0)
                return new byte[0];                                 //Simone 05/2013
                //throw new XmlPduException("Empty BinHexStr");     Modifica per permettere le Bitstring dilunghezza 0
            byte[] result = new byte[(binHexStr.Length + 7) / 8];
            m = 0x80;
            for (i = 0; i < binHexStr.Length; i++)
            {
                switch (binHexStr[i])
                {
                    case '0':
                        break;
                    case '1':
                        outByte |= (byte)m;
                        break;
                    default:
                        throw new XmlPduException("Illegal character in BinHexStr");
                }
                m = m >> 1;
                if (m == 0)
                {
                    result[outByteIndex++] = outByte;
                    outByte = 0;
                    m = 0x80;
                }
            }
            if (m != 0x80)
                result[outByteIndex++] = outByte;
            return result;
        }

        public static StringBuilder byteArraytoHexStr(byte[] s)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                result.Append(toHexChar((s[i] >> 4) & 0x0F));
                result.Append(toHexChar(s[i] & 0x0F));
            }
            return result;
        }

        public static String byteToHex(byte data)
        {
            StringBuilder buf = new StringBuilder();
            buf.Append(toHexChar((data >> 4) & 0x0F));
            buf.Append(toHexChar(data & 0x0F));
            return buf.ToString();
        }

        public static StringBuilder decodeBERBitStringHexStr(PduInputStream pdu)
        {
            int remainder, unusedInLastByte, bitsToProcess, b;
            StringBuilder Result = new StringBuilder();
            remainder = pdu.Read();
            unusedInLastByte = pdu.Read();
            remainder--;
            while (remainder > 0)
            {
                b = pdu.Read();
                remainder--;
                if (remainder == 0)
                {
                    bitsToProcess = 8 - unusedInLastByte;
                }
                else
                {
                    bitsToProcess = 8;
                }
                while (bitsToProcess > 0)
                {
                    if ((b & 0x80) != 0)
                        Result.Append('1');
                    else
                        Result.Append('0');
                    b = (b & 0x7F) >> 1;
                    bitsToProcess--;
                }
            }
            return Result;
        }

        public static StringBuilder decodeGraphicByteStringStr(PduInputStream pdu)
        {
            char c;
            int byteQty = pdu.Read();
            StringBuilder Result = new StringBuilder();
            while (byteQty > 0)
            {
                c = (char)pdu.Read();
                Result.Append(c);
                byteQty--;
            }
            return Result;
        }

        public static StringBuilder decodeObjectStr(PduInputStream pdu,
                bool withTag)
        {
            if (withTag)
                pdu.Expect(0x6); // Ignore tag (must be 6)
            pdu.Expect(0x7); // Length
            pdu.Expect(0x60);
            pdu.Expect(0x85);
            pdu.Expect(0x74);
            pdu.Expect(0x05);
            pdu.Expect(0x08);
            switch (pdu.Read())
            {
                case 1:
                    // context
                    switch (pdu.Read())
                    {
                        case 1:
                            return new StringBuilder("LN");
                        case 2:
                            return new StringBuilder("SN");
                        case 3:
                            //return new StringBuilder("LN_CIPHER");
                            return new StringBuilder("Logical_Name_Referencing_With_Ciphering");
                        default:
                            throw new XmlPduException("Unknown context name encoding");
                    }

                case 2:
                    switch (pdu.Read())
                    {
                        case 1:
                            return new StringBuilder("LOW_SECURITY");
                        //case 2: Francesco. la HLS è 5 e non 2
                        case 5:
                            //return new StringBuilder("HIGH_SECURITY");
                            return new StringBuilder("COSEM_High_Level_Security_Mechanism_Name_Using_GMAC");
                        default:
                            throw new XmlPduException("Unknown mechanism name encoding");
                    }

                default:
                    throw new XmlPduException("Unknown object identifier");
            }
        }

        /// <summary>
        /// Supplisce la differente implementazione degli Array all'interno di Compact Array nelle librerie Terranova.
        /// </summary>
        /// <param name="pdu"></param>
        /// <returns></returns>
        /// <remarks>Si basa sul pesupposto che gli Array all'interno dei Compact Array hanno in UNI/TS lunghezza ridotta</remarks>
        public static int decodeSmartLength(PduInputStream pdu)
        {
            int b;
            b = pdu.Read();
            if (b == 0)
            {
                //Piccola lunghezza su due byte .. il primo è 0, il secondo contiene la lunghezza
                return pdu.Read();
            }
            if ((b & 0x80) == 0)
            {
                //Piccola lunghezza con metodo variabile .. è tutto qui
                return b;
            }
            return decodeFixLength(b & 0x7F, pdu);
        }


        public static int decodeVarLength(PduInputStream pdu)
        {
            byte b;
            b = (byte)pdu.Read();
            if ((b & 0x80) != 0)
            {
                return decodeFixLength(b & 0x7F, pdu);
                //switch (b & 0x7F)
                //{
                //    case 1:
                //        return pdu.Read();
                //    case 2:
                //        int n = pdu.Read();
                //        return (n << 8) + pdu.Read();
                //    default:
                //        //throw new XmlPduException("Length " + String.valueOf(b)
                //        //        + " of variable-length integer is not implemented");
                //        throw new XmlPduException("Length " + b.ToString()
                //                + " of variable-length integer is not implemented");
                //}
            }
            else
            {
                return b;
            }
        }
        public static int decodeFixLength(int ByteNumber, PduInputStream pdu)
        {
            if (ByteNumber > 3)
                throw new XmlPduException("Length " + ByteNumber.ToString() + " is not implemented");
            int result = 0;
            for (int i = 0; i < ByteNumber; i++)
            {
                int tmp = pdu.Read();
                result = (result << 8) + tmp;
            }
            return result;
        }

        public static void encodeBitStringByteStr(StringBuilder data,
                PduOutputStream pdu, bool withTag)
        {
            if (withTag)
                pdu.WriteByte((byte)3);
            packBERBitString(data, pdu);
        }

        public static void encodeGraphicByteStr(StringBuilder data,
                PduOutputStream pdu, bool withTag)
        {
            if (withTag)
                pdu.WriteByte((byte)19); // Visible string
            pdu.WriteByte((byte)data.Length);
            for (int i = 0; i < data.Length; i++)
            {
                pdu.WriteByte((byte)data[i]);
            }
        }

        public static void encodeObjectByteStr(StringBuilder data,
                PduOutputStream pdu, bool withTag)
        {
            // tag
            if (withTag)
                pdu.WriteByte((byte)0x6);
            // Length + constant part
            pdu.WriteByte((byte)0x07);
            pdu.WriteByte((byte)0x60);
            pdu.WriteByte((byte)0x85);
            pdu.WriteByte((byte)0x74);
            pdu.WriteByte((byte)0x05);
            pdu.WriteByte((byte)0x08);
            String s = data.ToString();
            //application-context-name
            if (s.Equals("LN"))
            {
                pdu.WriteByte((byte)1);
                pdu.WriteByte((byte)1);
            }
            else if (s.Equals("SN"))
            {
                pdu.WriteByte((byte)1);
                pdu.WriteByte((byte)2);
            }
            else if (s.Equals("Logical_Name_Referencing_With_Ciphering"))
            {
                pdu.WriteByte((byte)1);
                pdu.WriteByte((byte)3);
            }
            else if (s.Equals("Short_Name_Referencing_With_Ciphering"))
            {
                pdu.WriteByte((byte)1);
                pdu.WriteByte((byte)4);
            }
            //Authentication mechanism-name
            else if (s.Equals("LOW_SECURITY"))
            {
                pdu.WriteByte((byte)2);
                pdu.WriteByte((byte)1);
            }
            else if (s.Equals("HIGH_SECURITY"))
            {
                pdu.WriteByte((byte)2);
                pdu.WriteByte((byte)2);
            }
            else if (s.Equals("COSEM_High_Level_Security_Mechanism_Name_Using_GMAC"))
            {
                pdu.WriteByte((byte)2);
                pdu.WriteByte((byte)5);
            }
            else
                throw new XmlPduException("Unknown identifier " + s);
        }

        public static void encodeVarLengthUnsignedInteger(PduOutputStream pdu,
                int value)
        {
            if (value <= 127)
                // One byte coding
                pdu.WriteByte((byte)value);
            else if (value <= 255)
            {
                // Two bytes coding (1 + 1)
                pdu.WriteByte(0x80 + 1);
                pdu.WriteByte((byte)value);
            }
            else if (value <= 65535)
            {
                // Three bytes coding (1 + 2)
                pdu.WriteByte(0x80 + 2);
                pdu.WriteByte((byte)(value / 256));
                pdu.WriteByte((byte)(value % 256));
            }
            else if (value <= 16777215)
            {
                // Four bytes coding (1 + 3)
                pdu.WriteByte(0x80 + 3);
                pdu.WriteByte((byte)(value >> 16));
                pdu.WriteByte((byte)(value >> 8));
                pdu.WriteByte((byte)(value));
            }                
            else
            {
                throw new XmlPduException("Coding of variable-lenght integer "
                    //+ String.valueOf(value) + " not implemented");
                        + value.ToString() + " not implemented");
            }

        }
        //public static void encodeFixLengthUnsignedInteger(PduOutputStream pdu, int size, int value)
        //{
        //    if (size == 0 || size > 3)
        //        throw new XmlPduException("Coding of variable-lenght integer " + value.ToString() + " not implemented");
        //    //pdu.WriteByte((byte)(size | 0x80)); Lo uso nel compact array dove non si deve scrivere
        //    byte[] tmp = BitConverter.GetBytes(value);
        //    for (int i = 0; i < size; i++)
        //    {
        //        pdu.WriteByte(tmp[size - 1 - i]);
        //    }
        //}

        public static byte[] hexStrToByteArray(StringBuilder ss)
        {
            string s = ss.ToString();
            byte[] result = new byte[s.Length / 2];
            int i = 0;
            int j = 0;
            int h = 0;
            int k = 0;
            while (i < s.Length)
            {
                int tmp = s[i];
                if ((tmp >= '0') && (tmp <= '9'))
                {
                    h = (h << 4) + tmp - '0';
                    j++;
                }
                else if ((tmp >= 'A') && (tmp <= 'F'))
                {
                    h = (h << 4) + tmp - 'A' + 10;
                    j++;
                }
                else if ((tmp >= 'a') && (tmp <= 'f'))
                {
                    h = (h << 4) + tmp - 'a' + 10;
                    j++;
                }
                else if (tmp == ' ')
                {
                }
                else
                {
                    throw new XmlPduException("HexStrToByteStr: Illegal character");
                }
                if (j == 2)
                {
                    result[k++] = (byte)h;
                    h = 0;
                    j = 0;
                }
                i++;
            }
            return result;
        }

        public static StringBuilder hexStrToVisibleStr(StringBuilder s)
        {
            StringBuilder result = new StringBuilder();
            int i = 0;
            int j = 0;
            int h = 0;
            while (i < s.Length)
            {
                int tmp = s[i];
                if ((tmp >= '0') && (tmp <= '9'))
                {
                    h = (h << 4) + tmp - '0';
                    j++;
                }
                else if ((tmp >= 'a') && (tmp <= 'f'))
                {
                    h = (h << 4) + tmp - 'a' + 10;
                    j++;
                }
                else if ((tmp >= 'A') && (tmp <= 'F'))
                {
                    h = (h << 4) + tmp - 'A' + 10;
                    j++;
                }
                else if (tmp == ' ')
                {
                }
                else
                {
                    throw new XmlPduException("HexStrToByteStr: Illegal character");
                }
                if (j == 2)
                {
                    result.Append((char)h);
                    h = 0;
                    j = 0;
                }
                i++;
            }
            return result;
        }

        public static int hexToInt(StringBuilder s)
        {
            int result = 0;
            //int i;
            //char c;
            //for (i = 0; i < s.Length; i++)
            //{
            //    result = (result << 4);
            //    c = s[i];
            //    if ((c >= '0') && (c <= '9'))
            //        result += (c - '0');
            //    else if ((c >= 'A') && (c <= 'F'))
            //        result += (c - 'A' + 10);
            //    else if ((c >= 'a') && (c <= 'f'))
            //        result += (c - 'a' + 10);
            //    else
            //        throw new XmlPduException("hexToInt: illegal character");
            //}
            if (!int.TryParse(s.ToString(), System.Globalization.NumberStyles.HexNumber, null, out result))
                throw new XmlPduException("hexToInt: illegal character");
            return result;
        }

        public static StringBuilder intToHex(int n)
        {
            StringBuilder result = new StringBuilder(4);
            //result.Append(toHexChar((n >> 12) & 0x0F));
            //result.Append(toHexChar((n >> 8) & 0x0F));
            //result.Append(toHexChar((n >> 4) & 0x0F));
            //result.Append(toHexChar(n & 0x0F));
            result.AppendFormat("{0:X4}", n);
            return result;
        }

        public static void packBERBitString(StringBuilder data, PduOutputStream pdu)
        {
            byte[] masks = new byte[] { (byte)0x80, 0x40, 0x20, 0x10, 0x8, 0x4, 0x2, 0x1 };
            int i;
            int bitQty = 0;
            int bitQtyInCurrentByte = 0;
            int currentDataByte = 0;
            int start = (int)pdu.Length; // size();
            pdu.WriteByte((byte)0); // length
            pdu.WriteByte((byte)0); // unused in last byte;
            for (i = 0; i < data.Length; i++)
            {
                if ((data[i] == '0') || (data[i] == '1'))
                {
                    if (bitQtyInCurrentByte == 8)
                    {
                        pdu.WriteByte((byte)currentDataByte);
                        bitQtyInCurrentByte = 0;
                        currentDataByte = 0;
                    }

                    if (data[i] == '1')
                        currentDataByte |= masks[bitQtyInCurrentByte];
                    bitQtyInCurrentByte++;
                    bitQty++;
                }
                else
                    throw new XmlPduException("packBERBitString: illegal character");
            }

            if (bitQtyInCurrentByte > 0)
            {
                pdu.WriteByte((byte)currentDataByte);
            }
            //pdu.setValueAt(start, pdu.size() - start - 1);
            pdu.setValueAt(start, (int)pdu.Length - start - 1);
            pdu.setValueAt(start + 1, 8 - bitQtyInCurrentByte);
        }

        public static char toHexChar(int i)
        {
            if ((0 <= i) && (i <= 9))
            {
                return (char)('0' + i);
            }
            else
            {
                return (char)('A' + (i - 10));
            }
        }

        public static StringBuilder visibleStrtoHexStr(StringBuilder s)
        {
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                result.Append(toHexChar((s[i] >> 4) & 0x0F));
                result.Append(toHexChar(s[i] & 0x0F));
            }
            return result;
        }


    }
}
