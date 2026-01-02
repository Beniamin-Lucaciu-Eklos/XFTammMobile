using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Modbus.Helpers
{
    public static class ParseHelper
    {
        public static DateTime ParseMiniDLTimestamp(byte[] byValue)
        {
            byte[] byDateTime = new byte[] { byValue[1], byValue[0], byValue[3], byValue[2], byValue[5], byValue[4] };
            int year = 2000 + byDateTime[0];
            int month = byDateTime[1];
            int day = byDateTime[2];
            int daylightSavingsFlag = 0x7F;
            int hours = byDateTime[3] & daylightSavingsFlag;
            int minutes = byDateTime[4];
            int seconds = byDateTime[5];

            DateTime dt = new DateTime(year, month, day, hours, minutes, seconds);
            return dt;
        }

        public static bool IsFirmwareVersionSmallerThan(this byte[] version, byte[] other)
        {
            ushort versionNumber = BitConverter.ToUInt16(version, 0);
            ushort otherNumber = BitConverter.ToUInt16(other, 0);

            bool isSmaller = versionNumber < otherNumber;
            return isSmaller;
        }

        public static void ParseFIO2IdentificationAnswer(byte[] values, out string productID, out byte[] firmwareID, out string serialNumber, out byte[] cryptedFrameCounter)
        {
            var byProductId = values.Take(8).ToArray();
            productID = byProductId.ToASCIIDecodedStringEmptyIfNull();

            firmwareID = values.Skip(8).Take(4).ToArray();

            var bySerialNumber = values.Skip(12).Take(16).ToArray();
            serialNumber = bySerialNumber.ToASCIIDecodedStringEmptyIfNull();

            cryptedFrameCounter = values.Skip(28).Take(4).ToArray();
        }
    }
}
