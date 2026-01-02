//**********************************************************************
//  DLMS/COSEM components
//
//  i-cube, 1376 Goumoens-la-Ville, Switzerland
//          infos@icube.ch
//
// (C)Copyright 2004-2010
//**********************************************************************

using System;
using System.Collections.Generic;
using System.Text;

namespace ICube.XmlPdu.Infra
{
    class ValueBox
    {

        // Data is stored MSB in data[0] and LSB in data[size-1]

        byte[] data;
        int size, type;

        public const int BOOLEAN = 0;
        public const int SIGNED_INTEGER = 1;
        public const int UNSIGNED_INTEGER = 2;
        public const int FLOAT = 3;

        public ValueBox(int size, int type)
        {
            this.size = size;
            this.type = type;
            data = new byte[size];
        }

        public void setValue(byte[] s)
        {
            if (s.Length == size)
                for (int i = 0; i < size; i++)
                    data[i] = s[i];
            else
                throw new XmlPduException("ValueBox.setValue");
        }


        public bool asbool()
        {
            return data[0] == 1;
        }

        public void setValue(bool value)
        {
            if (value)
                data[0] = 1;
            else
                data[0] = 0;
        }

        public void setValue(byte value)
        {
            data[0] = value;
        }

        public byte asbyte()
        {
            return (byte)asint();
        }

        public void setValue(sbyte value)
        {
            data[0] = (byte)value;
        }

        public sbyte assbyte()
        {
            return (sbyte)asint();
        }

        public void setValue(short value)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                data[i] = (byte)(value & 0xFF);
                value = (short)(value >> 8);
            }
        }

        public short asshort()
        {
            return (short)asint();
        }

        public void setValue(ushort value)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                data[i] = (byte)(value & 0xFF);
                value = (ushort)(value >> 8);
            }
        }

        public ushort asushort()
        {
            return (ushort)asint();
        }

        public void setValue(int value)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                data[i] = (byte)(value & 0xFF);
                value = value >> 8;
            }
        }

        public int asint()
        {
            int result = 0;
            for (int i = 0; i < size; i++)
                result = (result << 8) + (data[i] & 0xFF);
            return result;
        }

        public uint asuint()
        {
            return (uint)asint();
        }

        public void setValue(uint value)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                data[i] = (byte)(value & 0xFF);
                value = value >> 8;
            }
        }

        public long aslong()
        {
            long result = 0;
            for (int i = 0; i < size; i++)
                result = (result << 8) + (data[i] & 0xFF);
            return result;
        }

        public void setValue(long value)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                data[i] = (byte)(value & 0xFF);
                value = value >> 8;
            }
        }

        public ulong asulong()
        {
            long result = 0;
            for (int i = 0; i < size; i++)
                result = (result << 8) + (data[i] & 0xFF);
            return (ulong)result;
        }

        public void setValue(ulong value)
        {
            for (int i = size - 1; i >= 0; i--)
            {
                data[i] = (byte)(value & 0xFF);
                value = value >> 8;
            }
        }

        public float asfloat()
        {
            float result = BitConverter.ToSingle(data, 0);
            return result;
        }

        public void setValue(float value)
        {
            setValue(BitConverter.GetBytes(value));
        }

        public double asdouble()
        {
            double result = BitConverter.ToDouble(data, 0);
            return result;
        }

        public void setValue(double value)
        {
            setValue(BitConverter.GetBytes(value));
        }

        public void toPdu(PduOutputStream pdu)
        {
            for (int i = 0; i < size; i++)
                pdu.WriteByte(data[i]);
        }

        public void fromPdu(PduInputStream pdu)
        {
            for (int i = 0; i < size; i++)
                data[i] = (byte)pdu.Read();
        }

        public StringBuilder toHexStr()
        {
            return Misc.byteArraytoHexStr(data);
        }



    }
}
