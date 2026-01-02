using System;
using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core
{
    public static class NetExtensions
    {
        public static string ToIPAddress(this uint ip)
        {
            StringBuilder sb = new StringBuilder(15);

            for (int i = 0; i < 4; i++)
            {
                sb.Insert(0, Convert.ToString(ip & 0xff, CultureInfo.InvariantCulture));
                if (i < 3)
                    sb.Insert(0, '.');

                ip = ip >> 8;
            }

            return sb.ToString();
        }

        public static uint ToUintIPAddress(this string ipAddress)
        {
            uint result = 0;

            if (!ipAddress.IsNullOrWhiteSpace())
            {
                string[] elements = ipAddress.Split('.');
                for (int i = 3; i >= 0; i--)
                {
                    uint part = Convert.ToUInt32(elements[3 - i], CultureInfo.InvariantCulture);
                    result |= part << (i * 8);
                }
            }

            return result;
        }
    }
}