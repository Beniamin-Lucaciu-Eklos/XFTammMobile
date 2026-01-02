using System;
using System.Globalization;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Helpers
{
    public static class IEC21MetersitHelper
    {
        public static DateTime ConvertHexStringToDateTime(string hexTimestamp)
        {
            uint unixtimestamp = hexTimestamp.TryParseHexStringAsUInt() ?? 0;

            var unixTime = unixtimestamp.UnixSecondsToUtcTime();

            var date = unixTime.AddYears(40);

            return date;
        }

        public static string ConvertToMetersitMbusLdn(string rawVal)
        {
            if (rawVal?.Length == 16)
            {
                var inverterdHex = rawVal.Substring(0, 8).ToInvertedHexString();
                var serial = inverterdHex.PadLeft(8, '0');
                string ldn = "MTSB" + rawVal.Substring(14) + rawVal.Substring(12, 2) + serial;

                return ldn;
            }

            return null;
        }

        public static string ConvertToMetersitGprsNBIoTLdn(string rawVal)
        {
            if (rawVal?.Length == 16)
            {
                var inverterdHex = rawVal.Substring(0, 8).ToInvertedHexString();
                var serial = (inverterdHex.TryParseHexStringAsInt() ?? 0).ToString(CultureInfo.InvariantCulture).PadLeft(8, '0');//nbiot
                string ldn = "MTSB" + rawVal.Substring(14) + rawVal.Substring(12, 2) + serial;

                return ldn;
            }

            return null;
        }

        public static double ConvertToVolumeFromLittleEndianHexString(string val)
        {
            return val.ToInvertedHexString().TryParseHexStringAsLong() ?? 0;
        }

        public static GsmStatus ParseMetersitGsmStatus(string signal)
        {
            GsmStatus status = GsmStatus.Undefined;

            if (signal.IsNullOrEmpty())
            {
                status = GsmStatus.CallInProgress;
            }
            else if (signal.StartsWith("-"))
            {
                if ("-111".Equals(signal))
                {
                    status = GsmStatus.SIMNotPresent;
                }
                else if ("-109".Equals(signal))
                {
                    status = GsmStatus.NoNetworkConnection;
                }
                else if ("-104".Equals(signal) || "-105".Equals(signal) || "-106".Equals(signal))
                {
                    status = GsmStatus.WrongSIMPIN;
                }
                else
                {
                    status = GsmStatus.CallInProgress;
                }
            }
            else
            {
                status = GsmStatus.CallSuccessful;
            }

            return status;
        }
    }
}
