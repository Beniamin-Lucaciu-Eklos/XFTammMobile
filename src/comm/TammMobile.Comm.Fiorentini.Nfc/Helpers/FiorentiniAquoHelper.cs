using System;
using System.Collections;
using System.Linq;
using TammMobile.Core.Devices.Values.Water.Fiorentini.SSMAquo;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Fiorentini.Nfc.SSMAquo.Helpers
{
    public static class FiorentiniAquoHelper
    {
        /// <summary>
        /// Open cmd MSB byte is 00000000.
        /// </summary>
        public static readonly byte[] VALVE_OPEN_CMD = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00 };
        /// <summary>
        /// Close cmd MSB byte is 00000001.
        /// </summary>
        public static byte[] VALVE_CLOSE_CMD = new byte[] { 0x01, 0x00, 0x00, 0x00, 0x00 };

        /// <summary>
        /// Convert a Byte Vector of DEC value in a single BIN BitArray.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static BitArray ConvertByteArrayValueToBitArray(byte[] value)
        {
            bool[] bits = new bool[value.Length * 8];

            for (int i = 0; i < value.Length; i++)
            {
                var num = value[i];

                for (int j = 0; j < 8; j++)
                {
                    var bit = num % 2;
                    num /= 2;

                    if (bit == 1)
                        bits[j + i * 8] = true;
                    else
                        bits[j + i * 8] = false;
                }
            }

            return new BitArray(bits);
        }

        public static bool? ToValveOutputState(this FiorentiniSsmAquoValveStatus ssmValveStatus)
        {
            return ssmValveStatus switch
            {
                FiorentiniSsmAquoValveStatus.Open => true,

                FiorentiniSsmAquoValveStatus.Close => false,

                _ => null
            };
        }

        /// <summary>
        /// Get valve status from input bit array (only nibble).
        /// </summary>
        /// <param name="bitArray"></param>
        /// <param name="from">Nibble bit start.</param>
        /// <param name="to">Nibble bit end.</param>
        /// <returns></returns>
        public static FiorentiniSsmAquoValveStatus GetValveStatusFromNibbleBitArray(BitArray bitArray, int from, int to)
        {
            FiorentiniSsmAquoValveStatus status;

            //Check if is a nibble...
            if (to - from + 1 == 4)
            {
                int statusValue = 0;
                int exp = 0;

                for (int i = from; i <= to; i++)
                {
                    if (bitArray[i])
                        statusValue += Convert.ToInt16(Math.Pow(2, exp));

                    exp++;
                }

                status = statusValue switch
                {
                    0 => FiorentiniSsmAquoValveStatus.Undefined,
                    1 => FiorentiniSsmAquoValveStatus.Close,
                    2 => FiorentiniSsmAquoValveStatus.Open,
                    3 => FiorentiniSsmAquoValveStatus.ErrOpening,
                    4 => FiorentiniSsmAquoValveStatus.ErrClosing,
                    5 => FiorentiniSsmAquoValveStatus.ErrOpeningBlock,
                    6 => FiorentiniSsmAquoValveStatus.ErrClosingBlock,
                    7 => FiorentiniSsmAquoValveStatus.ErrOpenedBlock,
                    8 => FiorentiniSsmAquoValveStatus.ErrClosedBlock,
                    9 => FiorentiniSsmAquoValveStatus.ErrReopen,
                    10 => FiorentiniSsmAquoValveStatus.Operating,
                    _ => FiorentiniSsmAquoValveStatus.Undefined,
                };
            }
            else
                status = FiorentiniSsmAquoValveStatus.Undefined;

            return status;
        }

        /// <summary>
        /// Convert byte[] vector read from AQUO meter to DateTime.
        /// </summary>
        /// <param name="arrayValue"></param>
        /// <returns></returns>
        public static DateTime ConvertByteArrayValueToDateTime(byte[] arrayValue)
        {
            //YYMMDD-HHMM
            int year = Convert.ToInt32(arrayValue[0]) + 2000; //TODO?
            int month = Convert.ToInt32(arrayValue[1]);
            int day = Convert.ToInt32(arrayValue[2]);
            int hour = Convert.ToInt32(arrayValue[3]);
            int minute = Convert.ToInt32(arrayValue[4]);

            return new DateTime(year, month, day, hour, minute, 0);
        }

        /// <summary>
        /// Safely Convert byte[] vector read from AQUO meter to DateTime.
        /// </summary>
        /// <param name="arrayValue">Datetime vector</param>
        /// <returns>Null if the vector read from Aquo meter is out of bound</returns>
        public static DateTime? SafeConvertByteArrayValueToDateTime(byte[] arrayValue)
        {
            byte[] upperLimit = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
            byte[] lowerLimit = new byte[] { 0x0, 0x0, 0x0, 0x0, 0x0 };

            if (arrayValue.SequenceEqual(upperLimit) || arrayValue.SequenceEqual(lowerLimit))
                return null;

            return ConvertByteArrayValueToDateTime(arrayValue);
        }

        public static byte[] ConvertNumericPasswordToByteArray(string password, bool reverse = true)
        {
            byte[] bytes = password.Select(c => (byte)(c - '0')).ToArray();

            if (reverse)
                Array.Reverse(bytes);

            return bytes;
        }
    }
}
