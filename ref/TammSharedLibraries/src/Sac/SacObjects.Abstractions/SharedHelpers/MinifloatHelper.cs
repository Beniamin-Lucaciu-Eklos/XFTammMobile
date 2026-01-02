using System;

namespace SACObjects.Abstractions.SharedHelpers
{
    public static class MinifloatHelper
    {
        #region minifloat
        public static float HalfToSinglePrecision(byte[] src, int offset)
        {
            int value = (src[offset] << 8) + src[offset + 1];
            return HalfToSinglePrecision(value);
        }

        public static float HalfToSinglePrecision(byte b1, byte b0)
        {
            int value = (b1 << 8) + b0;
            return HalfToSinglePrecision(value);
        }

        public static float HalfToSinglePrecision(int value)
        {
            //IEEE 754-2008 binary16 to bynary32 conversion
            int sign = value & 0x8000;
            int exp = value & 0x7C00;
            int mant = (value & 0x3FF) << 13;

            int tmp = sign << 16;

            if (exp == 0x7C00)
            {
                if (mant > 0)
                    //not a number (quiet NaN)
                    tmp = tmp | 0x7FC00000;
                else
                    //infinity
                    tmp = tmp | 0x7F800000;
            }
            else if (exp == 0)
            {
                if (mant > 0)
                {
                    //subnormal
                    exp = 0x38800000;
                    while (mant < 0x800000)
                    {
                        exp -= 0x800000;
                        mant <<= 1;
                    }
                    mant = mant & 0x7fffff;
                    tmp = tmp | exp | mant;
                }
                else
                {
                    //zero
                }
            }
            else
            {
                //normal
                exp += 0x1C000;
                exp <<= 13;
                tmp = tmp | exp | mant;
            }
            return BitConverter.ToSingle(BitConverter.GetBytes(tmp), 0);
        }

        private static uint SingleToHalfPrecisionUint(float value)
        {
            //IEEE 754-2008 binary32 to bynary16 conversion
            byte[] valueBa = BitConverter.GetBytes(value);
            uint uiValue = BitConverter.ToUInt32(valueBa, 0);

            uint sign = uiValue & 0x80000000;
            uint exp = uiValue & 0x7F800000;
            uint mant = uiValue & 0x7FFFFF;

            uint tmp = sign >> 16;

            if (exp == 0x7F800000)
            {
                if (mant > 0)
                {
                    //not a number
                    tmp = tmp | 0x7E00;
                }
                else
                {
                    //infinity
                    tmp = tmp | 0x7C00;
                }
            }
            else if (exp < 0x33800000)
            {
                //zero o underflow
            }
            else if (exp < 0x38800000)
            {
                //subnormal
                mant = mant | 0x800000;
                while (exp < 0x38800000)
                {
                    exp += 0x800000;
                    mant >>= 1;
                }
                mant = mant >> 13;
                tmp = tmp | mant;
            }
            else if ((exp | mant) > 0x477FE000)
            {
                //overflow
                tmp = tmp | 0x7C00;
            }
            else
            {
                //normal
                exp = exp - 0x38000000;
                exp = exp >> 13;
                mant = mant >> 13;

                tmp = tmp | exp | mant;
            }
            return tmp;
        }

        public static ushort SingleToHalfPrecisionUshort(float value)
        {
            return (ushort)SingleToHalfPrecisionUint(value);
        }

        #endregion

        #region Three byte float

        public static class Float3
        {
            public static float FromByteArray(byte[] buffer)
            {
                return FromByteArray(buffer, 0);
            }
            public static float FromByteArray(byte[] buffer, int offset)
            {
                bool negativeM = (buffer[offset] & 0x80) != 0;
                int mant = ((buffer[offset] & 0x7F) << 8) + buffer[offset + 1];
                bool negativeE = (buffer[offset + 2] & 0x80) != 0;
                int exp = buffer[offset + 2] & 0x7F;

                //Da gestire NaN, +/- infinity
                double result = mant + 0x8000;
                if (negativeM)
                    result = -result;
                if (negativeE)
                    exp = -exp;
                result = result * Math.Pow(2, exp);
                return (float)(result / 0x10000);
            }

            public static bool ToByteArray(float x, byte[] buffer)
            {
                return ToByteArray(x, buffer, 0);
            }
            public static bool ToByteArray(float x, byte[] buffer, int offset)
            {
                throw new Exception("Not implemented yet");
            }
        }

        #endregion
    }
}
