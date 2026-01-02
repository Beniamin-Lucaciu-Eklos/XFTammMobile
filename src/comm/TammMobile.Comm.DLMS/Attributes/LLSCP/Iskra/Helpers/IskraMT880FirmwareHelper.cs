using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Helpers
{
    public static class IskraMT880FirmwareHelper
    {
        public static string Convert(byte[] rawData)
        {
            string textValue = rawData.ToASCIIDecodedStringEmptyIfNull();

            string convertedValue;

            if (textValue.Length >= 6)
            {
                int startIndex = textValue.Length > 6 ? textValue.Length - 6 : 0;
                convertedValue = textValue.SubstringSafe(startIndex);
                convertedValue = $"{convertedValue.Substring(0, 1)}.{convertedValue.Substring(1, 3)}.{convertedValue.Substring(4)}";
            }
            else
            {
                convertedValue = textValue;
            }

            return convertedValue;
        }
    }
}