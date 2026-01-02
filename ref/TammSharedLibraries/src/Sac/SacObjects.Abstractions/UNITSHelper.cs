using System;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Abstractions
{
    public static class UNITSHelper
    {
        private static readonly byte[] HEX_VALUE = new byte[]
        {  48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 65, 66, 67, 68, 69, 70 };

        public static readonly string[] DeviceType = new string[]
        {
            "Other",
            "Oil",
            "Electricity",
            "Gas",
            "Heat",
            "Steam",
            "Warm water",
            "Water",
            "Heat cost allocator",
            "Compressed air",
            "Cooling load meter (outlet)",
            "Cooling load meter (inlet)",
            "Heat (inlet)",
            "Heat/Cooling load meter",
            "Bus/System component",
            "Unknown medium",
            "Reserved for consumption meter",
            "Reserved for consumption meter",
            "Reserved for consumption meter",
            "Reserved for consumption meter",
            "Calorific value",
            "Hot water",
            "Cold water",
            "Dual register water neter",
            "Pressure",
            "A/D converter",
            "Smoke detector",
            "Room sensor",
            "Gas detector",
            "Reserved for sensors",
            "Reserved for sensors",
            "Reserved for sensors",
            "Breaker (electricity)",
            "Valve (gas meter)",
            "Reserved for switching device",
            "Reserved for switching device",
            "Reserved for switching device",
            "Customer unit",
            "Reserved for customer units",
            "Reserved for customer units",
            "Waste water",
            "Garbage",
            "Reserved for Carbon dioxide",
            "Reserved for environmental meter",
            "Reserved for environmental meter",
            "Reserved for environmental meter",
            "Reserved for environmental meter",
            "Reserved for environmental meter",
            "Reserved for system devices",
            "Reserved for communication controller",
            "Reserved for unidirectional repeater",
            "Reserved for bidirectional repeater",
            "Reserved for system devices",
            "Reserved for system devices",
            "Radio converter (system side)",
            "Radio converter (meter side)",
            "Reserved for system devices",
            "Reserved for system devices",
            "Reserved for system devices",
            "Reserved for system devices",
            "Reserved for system devices",
            "Reserved for system devices",
            "Reserved for system devices",
            "Reserved for system devices"
        };

        public static byte[] GetSysT(string LDN)
        {
            if (LDN == null || LDN.Trim().Length != 16)
                return null;
            try
            {
                byte[] bytes = Encoding.ASCII.GetBytes(LDN.ToUpper());
                ushort num = (ushort)(((bytes[0] - 64) << 5 | (bytes[1] - 64)) << 5 | (bytes[2] - 64));
                byte[] array = new byte[8];
                array[0] = (byte)num;
                array[1] = (byte)(num >> 8);
                int[] array2 = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 0, 0, 0, 0, 0, 0, 0, 10, 11, 12, 13, 14, 15 };
                array[2] = (byte)(array2[bytes[14] - 48] << 4 | array2[bytes[15] - 48]);
                array[3] = (byte)(array2[bytes[12] - 48] << 4 | array2[bytes[13] - 48]);
                array[4] = (byte)(array2[bytes[10] - 48] << 4 | array2[bytes[11] - 48]);
                array[5] = (byte)(array2[bytes[8] - 48] << 4 | array2[bytes[9] - 48]);
                array[6] = (byte)(array2[bytes[6] - 48] << 4 | array2[bytes[7] - 48]);
                array[7] = (byte)(array2[bytes[4] - 48] << 4 | array2[bytes[5] - 48]);
                //Corrispondenti a
                //byte.Parse(LDN.Substring(14, 2), NumberStyles.HexNumber); \
                //byte.Parse(LDN.Substring(12, 2), NumberStyles.HexNumber);  \ Serial #
                //byte.Parse(LDN.Substring(10, 2), NumberStyles.HexNumber);  /
                //byte.Parse(LDN.Substring(8, 2), NumberStyles.HexNumber);  /
                //byte.Parse(LDN.Substring(6, 2), NumberStyles.HexNumber);  > Versione
                //byte.Parse(LDN.Substring(4, 2), NumberStyles.HexNumber);  > Tipo
                return array;
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"Bad IDTLT '{LDN}': {ex.Message}");
                return null;
            }
        }

        public static string GetLDN(byte[] st)
        {
            try
            {
                byte[] array = new byte[16];
                ushort num = (ushort)(st[1] << 8 | st[0]);
                array[0] = (byte)((num >> 10 & 31) + 64);
                array[1] = (byte)((num >> 5 & 31) + 64);
                array[2] = (byte)((num & 31) + 64);
                array[3] = 82;
                array[4] = HEX_VALUE[st[7] >> 4];
                array[5] = HEX_VALUE[(st[7] & 15)];
                array[6] = HEX_VALUE[st[6] >> 4];
                array[7] = HEX_VALUE[(st[6] & 15)];
                array[8] = HEX_VALUE[st[5] >> 4];
                array[9] = HEX_VALUE[(st[5] & 15)];
                array[10] = HEX_VALUE[st[4] >> 4];
                array[11] = HEX_VALUE[(st[4] & 15)];
                array[12] = HEX_VALUE[st[3] >> 4];
                array[13] = HEX_VALUE[(st[3] & 15)];
                array[14] = HEX_VALUE[st[2] >> 4];
                array[15] = HEX_VALUE[(st[2] & 15)];
                return Encoding.ASCII.GetString(array);
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public static string FromSystToLDN(string sysT)
        {
            string res;
            if (sysT.Length == 16)
            {
                byte[] array = StringByteHelper.StringToByteArray(sysT);
                if (array == null)
                {
                    //SHOW SOME WARNING
                    res = string.Empty;
                }
                else
                {
                    res = GetLDN(array);
                }
            }
            else
            {
                //SHOW SOME WARNING
                res = string.Empty;
            }

            return res;
        }

        /// <summary>
        /// Convert LDN to SysT
        /// </summary>
        /// <param name="ldn">IDTLT of the device</param>
        /// <returns></returns>
        public static string FromLDNToSysT(string ldn)
        {
            if (string.IsNullOrEmpty(FormatVerified(ldn)))
            {
                byte[] sysT = GetSysT(ldn);
                return StringByteHelper.ByteArrayToString(sysT);
            }
            return string.Empty;
        }

        /// <summary>
        /// Validated LDN
        /// </summary>
        /// <param name="ldn">LDN to validate</param>
        /// <returns>Null string if LDN is valid, otherwise a string with message error</returns>
        public static string FormatVerified(string ldn)
        {
            string result = null;

            if (ldn.Length != 16)
            {
                return "Invalid LDN of lenght " + ldn.Length;
            }
            if (!char.IsLetter(ldn[0]) || !char.IsUpper(ldn[0]) || !char.IsLetter(ldn[1]) || !char.IsUpper(ldn[1]) || !char.IsLetter(ldn[2]) || !char.IsUpper(ldn[2]))
            {
                return "Manufacturer ID (xxx - -- -- --------) allow only capital chars";
            }
            if (ldn[3] != '*')
            {
                return "Please add '*' as 4th place in LDN";
            }
            uint num;
            if (!uint.TryParse(ldn.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num))
            {
                return "Type (--- - xx -- --------) allow only hexadecimal chars";
            }
            if (!uint.TryParse(ldn.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num))
            {
                return "Version (--- - -- xx --------) allow only hexadecimal chars";
            }
            if (!ldn.Substring(8, 8).All(new Func<char, bool>(char.IsDigit)))
            {
                return "Serial number (--- - -- -- xxxxxxxx) allow only digits";
            }

            return result;
        }
    }
}