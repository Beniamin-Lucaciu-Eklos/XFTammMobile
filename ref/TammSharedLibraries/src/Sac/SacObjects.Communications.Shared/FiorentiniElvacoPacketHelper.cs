using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications
{

    // Interfaccia per decoder
    public interface IFiorentiniDecoder
    {
        string GetIdtltFromLine(string line);
        (DateTime timestamp, byte? rssi) GetTimeStampFromLine(string line);
        PushMessage GetPushMessageFromLine(string line);
        bool CheckLine(string line);
    }

    // Factory per ottenere decoder basati su reportTemplate
    public static class FiorentiniDecoderFactory
    {
        private static readonly Dictionary<string, IFiorentiniDecoder> Decoders = new()
        {
            ["2101"] = new FiorentiniDecoder2101(),
            ["2103"] = new FiorentiniDecoder2103()
        };

        public static IFiorentiniDecoder Get(string template) => Decoders.TryGetValue(template, out var decoder) ? decoder : null;
    }

    /// <summary>
    /// Helper class for decoding and validating Fiorentini/Elvaco communication packets.
    /// Provides static methods to extract device identifiers, timestamps, RSSI values, and to check packet validity
    /// based on the report template type. Uses a factory to select the appropriate decoder implementation.
    /// </summary>
    public static class FiorentiniElvacoPacketHelper
    {
        /// <summary>
        /// Extracts the device identifier (IDTLT) from a line using the specified report template.
        /// </summary>
        /// <param name="line">The input line containing the packet data.</param>
        /// <param name="reportTemplate">The report template identifier (e.g., "2101", "2103").</param>
        /// <returns>The extracted device identifier, or "Unknown" if not found or unsupported template.</returns>
        public static string GetIdtltFromLine(string line, string reportTemplate) => FiorentiniDecoderFactory.Get(reportTemplate)?.GetIdtltFromLine(line) ?? "Unknown";

        /// <summary>
        /// Extracts the timestamp and RSSI value from a line using the specified report template.
        /// </summary>
        /// <param name="line">The input line containing the packet data.</param>
        /// <param name="reportTemplate">The report template identifier.</param>
        /// <returns>A tuple containing the timestamp and RSSI value (if available).</returns>
        public static (DateTime timestamp, byte? rssi) GetTimeStampAndRssiFromLine(string line, string reportTemplate) => FiorentiniDecoderFactory.Get(reportTemplate)?.GetTimeStampFromLine(line) ?? (DateTime.MinValue, null);

        public static PushMessage GetPushMessageFromLine(string line, string reportTemplate) => FiorentiniDecoderFactory.Get(reportTemplate)?.GetPushMessageFromLine(line) ?? null;

        /// <summary>
        /// Checks if a line is valid for the specified report template.
        /// </summary>
        /// <param name="line">The input line containing the packet data.</param>
        /// <param name="reportTemplate">The report template identifier.</param>
        /// <returns>True if the line is valid, otherwise false.</returns>
        public static bool CheckLine(string line, string reportTemplate) => FiorentiniDecoderFactory.Get(reportTemplate)?.CheckLine(line) ?? false;

        /// <summary>
        /// Extracts the device identifier, timestamp, and RSSI value from a line using the specified report template.
        /// </summary>
        /// <param name="line">The input line containing the packet data.</param>
        /// <param name="reportTemplate">The report template identifier.</param>
        /// <returns>A tuple containing the device identifier, timestamp, and RSSI value.</returns>
        public static (string idtlt, DateTime timestamp, byte? rssi) GetIdtltTimestampAndRssiFromLine(string line, string reportTemplate)
        {
            var decoder = FiorentiniDecoderFactory.Get(reportTemplate);
            if (decoder == null)
                return ("Unknown", DateTime.MinValue, null);

            var idtlt = decoder.GetIdtltFromLine(line);
            var (timestamp, rssi) = decoder.GetTimeStampFromLine(line);
            return (idtlt, timestamp, rssi);
        }

        /// <summary>
        /// Validates a WMBus packet by checking its structure and specific byte values.
        /// </summary>
        /// <param name="packet">The hexadecimal string representation of the WMBus packet.</param>
        /// <param name="offset">The offset in bytes to start validation from.</param>
        /// <returns>True if the packet is valid and contains the expected byte at the given offset, otherwise false.</returns>
        public static bool CheckWmBusPacket(string packet, int offset)
        {
            if (string.IsNullOrWhiteSpace(packet) || offset < 0)
                return false;

            int byteLength = packet.Length / 2;
            if (offset >= byteLength)
                return false;

            Span<byte> bytes = StringByteHelper.StringToByteArray(packet);
            return bytes.Length > offset && bytes[offset] == 0x3B;
        }
    }

    // Decoder per template 2101
    public class FiorentiniDecoder2101 : IFiorentiniDecoder
    {
        public string GetIdtltFromLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length == 0) return string.Empty;

            string frame = fields[fields.Length - 1];
            string syst = frame.Substring(4, 16);
            var systBa = StringByteHelper.StringToByteArray(syst);
            return MacAddress.ConvertFromMACWithUNITS(systBa);
        }

        public (DateTime, byte?) GetTimeStampFromLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length < 3) return (DateTime.MinValue, null);

            if (!DateTime.TryParseExact(fields[2], "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out var dt))
                LoggerManager.Error($"Can't extract communication time from line field {fields[2]}");

            byte? rssi = TryParseRssi(fields[fields.Length - 2]);
            return (dt, rssi);
        }

        public PushMessage GetPushMessageFromLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length < 3) return null;

            if (!DateTime.TryParseExact(fields[2], "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out var dt))
                LoggerManager.Error($"Can't extract communication time from line field {fields[2]}");

            PushMessage result = new PushMessage();
            byte? rssi = TryParseRssi(fields[fields.Length - 2]);
            if (rssi.HasValue)
                result.Info169 = new RadioInfo() { RSSI = rssi.Value };
            result.Payload = StringByteHelper.StringToByteArray(fields.Last());
            result.Collector = fields[0];
            result.UtcTimestamp = dt;

            return result;
        }


        public bool CheckLine(string line)
        {
            var fields = ParseFields(line);
            return fields.Length >= 3 && FiorentiniElvacoPacketHelper.CheckWmBusPacket(fields[fields.Length - 1], 0);
        }

        private static byte? TryParseRssi(string rssiStr) => !string.IsNullOrEmpty(rssiStr) && sbyte.TryParse(rssiStr, out var parsed) ? unchecked((byte)parsed) : null;

        private static string[] ParseFields(string line) => line.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
    }

    // Decoder per template 2103
    public class FiorentiniDecoder2103 : IFiorentiniDecoder
    {
        public string GetIdtltFromLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length == 0) return string.Empty;

            string frame = fields[fields.Length - 1];
            int index = frame.IndexOf("3B3C3B");
            if (index == -1 || index + 24 > frame.Length) return string.Empty;

            string syst = frame.Substring(index + 8, 16);
            var systBa = StringByteHelper.StringToByteArray(syst);
            return MacAddress.ConvertFromMACWithUNITS(systBa);
        }

        public (DateTime, byte?) GetTimeStampFromLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length < 3) return (DateTime.MinValue, null);

            if (!DateTime.TryParseExact(fields[2], "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var dt))
                LoggerManager.Error($"Can't extract communication time from line field {fields[2]}");

            return (dt, null); // RSSI non disponibile
        }

        public PushMessage GetPushMessageFromLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length < 3) return null;

            if (!DateTime.TryParseExact(fields[2], "yyyy-MM-dd HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out var dt))
                LoggerManager.Error($"Can't extract communication time from line field {fields[2]}");

            PushMessage result = new PushMessage();
            //string p = fields[fields.Length - 1];
            ////Get last 60 char of p
            //if (p.Length < 60)
            //{
            //    LoggerManager.Error($"Payload too short in line: {line}");
            //    return null;
            //}
            //if (p.Length > 60)
            //    p = p.Substring(p.Length - 60);

            //result.Payload = StringByteHelper.StringToByteArray(p);
            result.Payload = StringByteHelper.StringToByteArray(fields.Last());
            result.Collector = fields[0];
            result.UtcTimestamp = dt;

            return result;
        }

        public bool CheckLine(string line)
        {
            var fields = ParseFields(line);
            if (fields.Length < 3) return false;

            string hexPayload = fields[fields.Length - 1];
            const int requiredLength = 122;
            int offset = (hexPayload.Length - requiredLength) / 2;

            return hexPayload.Length >= requiredLength && FiorentiniElvacoPacketHelper.CheckWmBusPacket(hexPayload, offset);
        }

        private static string[] ParseFields(string line) => line.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
    }
}
