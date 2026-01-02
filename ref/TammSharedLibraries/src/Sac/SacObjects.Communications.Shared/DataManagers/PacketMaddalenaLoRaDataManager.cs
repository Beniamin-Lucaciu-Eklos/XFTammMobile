using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketMaddalenaLoRaDataManager : MBusDataManager  // PacketMaddalenaDataManager
    {
        public PacketMaddalenaLoRaDataManager(string idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG) 
        {
            ManufacturerCustomTableDiz = MaddalenaArrowCustomTable;
            SetStandardDataRetention(idtlt, OutType.Tot_Vm_h);
            DataStore.ReportLastIncompleteTrace = true;
        }

        /// <summary>
        /// Extracts and processes compact data from the provided data pack.
        /// </summary>
        /// <param name="dataPack">The data pack containing the payload to be processed.</param>
        /// <param name="sr">The strategy result object used for logging and additional processing.</param>
        /// <returns>True if data extraction and processing is successful; otherwise, false.</returns>

        public override bool EstraiCompactDati(object dataPack, IStrategyResult sr)
        {
            byte[] dataMessage = ((PushMessage)dataPack).Payload;
            byte[] newDataMessage = ComposeBuffer(((PushMessage)dataPack), sr);
            ((PushMessage)dataPack).Payload = newDataMessage;
            return EstraiDati(dataPack, sr);
        }

        /// <summary>
        /// Composes a buffer by inserting predefined byte arrays at specific positions based on the configuration word.
        /// </summary>
        /// <param name="dataPack">The PushMessage containing the payload to be processed.</param>
        /// <param name="sr">The strategy result object used for logging and additional processing.</param>
        /// <returns>A new byte array with the inserted data, excluding the format signature and full frame CRC.</returns>

        private static byte[] ComposeBuffer(PushMessage dataPack, IStrategyResult sr)
        {
            Tuple<int, byte[]>[] dict = null;
            byte[] buffer = ((PushMessage)dataPack).Payload;
            bool isCompact = buffer.Length >= 2 && buffer[0] == 0x33 && buffer[1] == 0x27;
            dict = dataPack.Info169.ConfWord switch
            {
                16 => isCompact ? CompactFrame : FullFrame,
                48 => StatusFrame,
                32 => LogAndReturnEmpty(sr, dataPack.Info169.ConfWord), // Restituisce array vuoto
                _ => LogAndReturnEmpty(sr, dataPack.Info169.ConfWord)   // Restituisce array vuoto per default
            };
            List<byte> BufferList = buffer.ToList();
            foreach (Tuple<int, byte[]> element in dict)
            {
                BufferList.InsertRange(element.Item1, element.Item2);
            }
            // Rimuovo il Format Signature e il CRC
            return BufferList.Skip(4).ToArray();
        }

        // Metodo per gestire il log e restituire un array vuoto
        private static Tuple<int, byte[]>[] LogAndReturnEmpty(IStrategyResult sr, int confWord)
        {
            LoggerManager.Error($"{sr.IDTLT} - Frame not handled for port {confWord}");
            return Array.Empty<Tuple<int, byte[]>>();
        }

        protected override void StoreMetrologicalFirmwareVersion(IStrategyResult sr, object DataField)
        {
            int val = Convert.ToInt32(DataField);
            sr.MeterInfo.VF = FormatFirmwareVersion(val, 2); // Usa helper per evitare ripetizione
            LoggerManager.Debug($"Id {sr.IDTLT} - Hardware version: {sr.MeterInfo.VF}");
        }

        protected override void StoreNonMetrologicalFirmwareVersion(IStrategyResult sr, object DataField)
        {
            int val = Convert.ToInt32(DataField);
            string firmwareVersion = FormatFirmwareVersion(val, 3);
            sr.MeterInfo.VF = $"{sr.MeterInfo.VF}/{firmwareVersion}";

            LoggerManager.Debug($"Id {sr.IDTLT} Firmware/Hardware version: {sr.MeterInfo.VF}");
        }

        /// <summary>
        /// Formats the firmware version from an integer value by extracting the specified number of bytes.
        /// </summary>
        /// <param name="value">The integer value representing the firmware version.</param>
        /// <param name="byteCount">The number of bytes to extract from the integer value.</param>
        /// <returns>A string representation of the firmware version in the format "byte1.byte2.byte3...".</returns>

        private static string FormatFirmwareVersion(int value, int byteCount)
        {
            byte[] bytes = new byte[byteCount];
            for (int i = 0; i < byteCount; i++)
            {
                bytes[byteCount - 1 - i] = (byte)(value >> (8 * i) & 0xFF); 
            }
            return string.Join(".", bytes.Select(b => b.ToString()));
        }

        protected override void ExtractRSSISignal(IStrategyResult sr, Drh item)
        {
            sr.MeterInfo.RadioSignal1 = -item.NumericValue;
            LoggerManager.Debug($"Id {sr.IDTLT} - Last RSSI Signal: {item.NumericValue}");
        }

        static readonly Tuple<int, byte[]>[] CompactFrame = new Tuple<int, byte[]>[]
        {
            Tuple.Create(  4, new byte[] { 0x84, 0x04, 0x6D } ),      // Youngest profile date
            Tuple.Create( 11, new byte[] { 0x84, 0x04, 0x13 }),       // Youngest profile volume
            Tuple.Create( 18, new byte[] { 0x8D, 0x04, 0x93, 0x13 }), // Compact rpofile inverse 
        };

        static readonly Tuple<int, byte[]>[] StatusFrame = new Tuple<int, byte[]>[]
        {
            Tuple.Create(  4, new byte[] { 0x04, 0xFD, 0x97, 0X1D } ),// Error Flags
            Tuple.Create( 12, new byte[] { 0x02, 0x6C }),              // Date
            Tuple.Create( 16, new byte[] { 0x02, 0xFD, 0x0D }),       // Hardware Version 
            Tuple.Create( 21, new byte[] { 0x03, 0xFD, 0x0F }),       // Firmware Version 
            Tuple.Create( 27, new byte[] { 0x02, 0xFD, 0x60 }),       // Reset Counter 
            Tuple.Create( 32, new byte[] { 0x02, 0xFD, 0x74 }),       // Battery 
            Tuple.Create( 37, new byte[] { 0x01, 0xFD, 0xF1, 0x10 }),       // Average Signal RSSI 
            Tuple.Create( 42, new byte[] { 0x01, 0xFD, 0xF1, 0x11 }),       // Tx Power 
            //Tuple.Create( 46, new byte[] { 0x0D, 0xFD, 0x9A, 0x11 }),       // Tx Mode 
            //Tuple.Create( 53, new byte[] { 0x0D, 0xFD, 0x9B, 0x10 }),       // Rx Mode 
            //Tuple.Create( 60, new byte[] { 0x04, 0xFD, 0xE1, 0x11 }),       // Radio Tx Count
            //Tuple.Create( 68, new byte[] { 0x01, 0xFD, 0x17 }),       // Status
        };

        static readonly Tuple<int, byte[]>[] FullFrame = new Tuple<int, byte[]>[]
        {
        };


        #region Overrides

        protected override bool ExtractStorageDate(List<Drh> lista, Dictionary<int, DateTime> StoragesTimeStamps, Drh item)
        {
            try
            {
                DateTime? timestamp = base.DateTimeTypeConverter(item.DIB.DATA_FIELD, item.DIB.DataLenght);
                StoragesTimeStamps[item.DIB.STORAGE_NUMBER] = timestamp ?? DateTime.MinValue; 
                lista.Remove(item);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        protected override bool CheckDiagnosticValue(Drh[] drh, IStrategyResult sr)
        {
            try
            {
                UInt32 StatusWord = Convert.ToUInt32(drh[0].DIB.DATA_FIELD);
                List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(StatusWord, MaddalenaLoRaStatusByte);
                sr.DiagnosticInformation = sr.DiagnosticInformation.Union(mInsDiag).ToList();
                LoggerManager.Debug($"ID {sr.IDTLT} - Add meter diagnostic data of storage: {drh[0].DIB.STORAGE_NUMBER} : {Convert.ToString(StatusWord, 2).PadLeft(8, '0')}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        protected override void StoreCompactProfile(string idtlt, Drh drh, Dictionary<int, DateTime> StoragesTimeStamps, List<Drh> lista, DateTime communicationTimestamp, bool reverse = false)
        {
            reverse = true;
            base.StoreCompactProfile(idtlt, drh, StoragesTimeStamps, lista, communicationTimestamp, reverse);
        }

        static readonly Dictionary<int, MBusValueCode> MaddalenaArrowCustomTable = new Dictionary<int, MBusValueCode>()
        {
            [0x02FD0D] = new MBusValueCode("Hardware Version", OutType.None, MBusOutType.MFW, 1), // Gestire Max
            [0x03FD0F] = new MBusValueCode("Firmware Version", OutType.None, MBusOutType.NFW, 1), // Gestire Min
            [0x02FD60] = new MBusValueCode("Reset Counter", OutType.None, MBusOutType.None, 1),
            [0x02FD74] = new MBusValueCode("Battery Remain", OutType.None, MBusOutType.BatteryRemain, 1),
            [0x01FDF110] = new MBusValueCode("Average Signal", OutType.None, MBusOutType.RSSISignal, 1),
        };

        #endregion

        private static readonly MeterDiag?[] MaddalenaLoRaStatusByte = new MeterDiag?[]
        {
            null,
            null,
            MeterDiag.Low_battery,
            MeterDiag.Permanent_Error,
            MeterDiag.Temporary_Error,
            MeterDiag.Perdita_rilevata,
            MeterDiag.Flusso_inverso,
            MeterDiag.Tampering
        };
    }
}
