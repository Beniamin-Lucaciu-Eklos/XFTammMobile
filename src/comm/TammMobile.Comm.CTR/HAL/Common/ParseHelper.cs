using System;
using System.Globalization;
using System.Net;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    /// <summary>
    /// Contains methods to assist with parsing one value into another.
    /// </summary>
    public static class ParseHelper
    {
        /// <summary>
        /// Attempts to parse the string provided into an integer value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out int result)
        {
            bool retVal = false;
            retVal = int.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into an integer value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out uint result)
        {
            bool retVal = false;
            retVal = uint.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a byte value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out byte result)
        {
            bool retVal = false;
            retVal = byte.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into an Int16 value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out Int16 result)
        {
            bool retVal = false;
            retVal = Int16.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into an Int64 value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out Int64 result)
        {
            bool retVal = false;
            retVal = Int64.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a decimal value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out decimal result)
        {
            bool retVal = false;
            retVal = decimal.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a float value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out float result)
        {
            bool retVal = false;
            retVal = float.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a double value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out double result)
        {
            bool retVal = false;
            retVal = double.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into an sbyte value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out sbyte result)
        {
            bool retVal = false;
            retVal = sbyte.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a uint value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, NumberStyles style, CultureInfo culture, out uint result)
        {
            bool retVal = false;
            retVal = uint.TryParse(s, style, culture, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a ulong value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out ulong result)
        {
            bool retVal = false;
            retVal = ulong.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a ushort value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, NumberStyles style, CultureInfo culture, out ulong result)
        {
            bool retVal = false;
            retVal = ulong.TryParse(s, style, culture, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a ushort value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, NumberStyles style, CultureInfo culture, out ushort result)
        {
            bool retVal = false;
            retVal = ushort.TryParse(s, style, culture, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into a ushort value. 
        /// </summary>
        /// <remarks>Returns 0 in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or zero if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out ushort result)
        {
            bool retVal = false;
            retVal = ushort.TryParse(s, out result);
            return retVal;
        }
        /// <summary>
        /// Attempts to parse the string provided into an <see cref="System.DateTime"/> value. 
        /// </summary>
        /// <remarks>Returns <see cref="System.DateTime.MinValue"/> in the result parameter if the parse fails.</remarks>
        /// <param name="s">The string to attempt to parse.</param>
        /// <param name="result">The result of the parsed string, or <see cref="System.DateTime.MinValue"/> if parsing failed.</param>
        /// <returns>A boolean value indicating whether or not the parse succeeded.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out DateTime result)
        {
            bool retVal = false;
            retVal = DateTime.TryParse(s, out result);
            return retVal;
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out IPAddress result)
        {
            bool retVal = false;
            retVal = IPAddress.TryParse(s, out result);
            return retVal;
        }


        // Handles IPv4 and IPv6 notation.
        public static bool TryParse(string endPoint, out IPEndPoint ipep)
        {
            string[] ep = endPoint.Split(':');
            if (ep.Length < 2)
            {
                //throw new FormatException("Invalid endpoint format");
                ipep = null;
                return false;
            }
            IPAddress ip;
            if (ep.Length > 2)
            {
                if (!IPAddress.TryParse(string.Join(":", ep, 0, ep.Length - 1), out ip))
                {
                    //throw new FormatException("Invalid ip-adress");
                    ipep = null;
                    return false;
                }
            }
            else
            {
                if (!IPAddress.TryParse(ep[0], out ip))
                {
                    //throw new FormatException("Invalid ip-adress");
                    ipep = null;
                    return false;
                }
            }
            int port;
            if (!int.TryParse(ep[ep.Length - 1], NumberStyles.None, NumberFormatInfo.CurrentInfo, out port))
            {
                //throw new FormatException("Invalid port");
                ipep = null;
                return false;
            }
            ipep = new IPEndPoint(ip, port);
            return true;
        }

        //bool: se lo standard fallisce fa un tentativo sullo 0/1 dell'XML
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "s")]
        public static bool TryParse(string s, out bool result)
        {
            if (bool.TryParse(s, out result))
                return true;
            int baseValue;
            if (TryParse(s, out baseValue))
            {
                result = (baseValue != 0);
                return true;
            }
            result = false;
            return false;
        }
    }
}
