using SACObjects.Abstractions.SharedHelpers;
using PersistentStore;
using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketMaddalena169DataManager : PacketMaddalenaDataManager
    {
        public PacketMaddalena169DataManager(string idtlt, TimeZoneHelper.Zone Zona, bool DSTenabled, TimeSpan OFG)
            : base(Zona, DSTenabled, OFG)
        {
            SetStandardDataRetention(idtlt, OutType.Tot_Vm_h);
        }

        public override bool EstraiCompactDati(object dataPack, IStrategyResult sr)
        {
            byte[] dataMessage = ((PushMessage)dataPack).Payload;
            byte[] newDataMessage = ComposeBuffer(dataMessage);
            ((PushMessage)dataPack).Payload = newDataMessage;
            return EstraiDati(dataPack, sr);
        }

        protected override void StoreCustomSManufactureString(Drh DataRecordHeader, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Data string received (hex): {DataRecordHeader.DIB.DATA_FIELD}");
        }

        protected override bool ExtractStorageDate(List<Drh> lista, Dictionary<int, DateTime> StoragesTimeStamps, Drh item)
        {
            try
            {
                DateTime? timestamp = base.DateTimeTypeConverter(item.DIB.DATA_FIELD, item.DIB.DataLenght);
                if (item.DIB.STORAGE_NUMBER == 8 || item.DIB.STORAGE_NUMBER == 9)
                    timestamp = timestamp.Value.AddDays(1); // Dal Sal con Valerio ed Alesandro (maaddalena) del 12/07/2021 al base time dello storage T8 bisogna aggiungere 24ore. (Rif: giorno precedente alle 23.59.59)  
                if (timestamp.HasValue)
                    StoragesTimeStamps[item.DIB.STORAGE_NUMBER] = timestamp.Value;
                lista.Remove(item);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static byte[] ComposeBuffer(byte[] buffer)
        {
            Tuple<int, byte[]>[] dict = (buffer[0] == 0xEC && buffer[1] == 0x15) ? AddHourlyItem : AddDailyItem;

            List<byte> BufferList = buffer.ToList();
            foreach (Tuple<int, byte[]> element in dict  )
            {
                BufferList.InsertRange(element.Item1, element.Item2);
            }
            return BufferList.Skip(4).ToArray();
        }

        static readonly Tuple<int, byte[]>[] AddHourlyItem = new Tuple<int, byte[]>[]
        {
            Tuple.Create(  4, new byte[] { 0x04, 0x6D } ),            // DateTime Push
            Tuple.Create( 10, new byte[] { 0x01, 0xFD, 0x17 }),       // Diagnostic
            Tuple.Create( 14, new byte[] { 0x0D, 0xFD, 0x11 }),       // Manufacturer (funzione per leggere i byte in base a lvar)
            Tuple.Create( 23, new byte[] { 0x02, 0xFD, 0x74 }),       // Remain Battery Time
            Tuple.Create( 28, new byte[] { 0x44, 0x6D }),             // RSSI DateTime
            Tuple.Create( 34, new byte[] { 0x41, 0xFD, 0x71 }),       // RSSI
            Tuple.Create( 38, new byte[] { 0x82, 0x04, 0x6C }),       // DateTime FlowBase
            Tuple.Create( 43, new byte[] { 0x84, 0x04, 0x13 }),       // Hourly Rate DayBeforeBase
            Tuple.Create( 50, new byte[] { 0x8D, 0x04, 0x93, 0x13 }), // Hourly Rate Of DailyBefore      //RIGHE IDENTICHE???
            Tuple.Create(103, new byte[] { 0x8D, 0x04, 0x93, 0x13 }), // Previous Day Totalizer_EndOfDay //RIGHE IDENTICHE???
            Tuple.Create(116, new byte[] { 0x92, 0x04, 0x3B }),       // Previous Day MaxFlow
            Tuple.Create(121, new byte[] { 0xA2, 0x04, 0x3B }),       // Previous Day MinFlow
            Tuple.Create(126, new byte[] { 0x83, 0x04, 0x93, 0x3C }), // Previous Day Backflow Totalizer
            Tuple.Create(133, new byte[] { 0x81, 0x04, 0xFD, 0x17 }), // Previous Day CumulativeDiagnostics
            Tuple.Create(138, new byte[] { 0xC2, 0x04, 0x6C }),       // Previous Monthly Date Totalizer
            Tuple.Create(143, new byte[] { 0xC4, 0x04, 0x13 }),       // Enf Of Previous MonthlyTotalizer
        };

        static readonly Tuple<int, byte[]>[] AddDailyItem = new Tuple<int, byte[]>[]
        {
            Tuple.Create(  4, new byte[] { 0x04, 0x6D }),                   // DateTimePush
            Tuple.Create( 10, new byte[] { 0x01, 0xFD, 0x17 }),             // Diagnostic
            Tuple.Create( 14, new byte[] { 0x0D, 0xFD, 0x11 }),             // Manufacturer  funzione per leggere i byte in base a lvar
            Tuple.Create( 23, new byte[] { 0x02, 0xFD, 0x74 }),             // Remain Battery Time
            Tuple.Create( 28, new byte[] { 0x44, 0x6D }),                   // RSSI Date Time
            Tuple.Create( 34, new byte[] { 0x41, 0xFD, 0x71 }),             // RSSI
            Tuple.Create( 38, new byte[] { 0x02, 0x3B }),                   // Portata Istantanea
            Tuple.Create( 42, new byte[] { 0x04, 0x13 }),                   // Totalizzatore Istantaneo
            Tuple.Create( 48, new byte[] { 0x03, 0x93, 0x3C }),             // Totalizzatore Istantaneo di backflow
            Tuple.Create( 54, new byte[] { 0x03, 0xFD, 0x0F }),             // Versione Firmware
            Tuple.Create( 60, new byte[] { 0xC2, 0x04, 0x6C }),             // Data T9 fine mese
            Tuple.Create( 65, new byte[] { 0xC4, 0x04, 0x13 }),             // Totalizzatore fine mese prec
            Tuple.Create( 72, new byte[] { 0xCD, 0x04, 0x93, 0x13 }),       // Totalizzatore di fine mese prec (-2, -3, -4)
            Tuple.Create( 88, new byte[] { 0xC3, 0x04, 0x93, 0x3C }),       // Totalizzatore a fine mese prec di backflow  --> 94
            Tuple.Create( 95, new byte[] { 0xCD, 0x04, 0x93, 0xBC, 0x13 }), // Totalizzatore a fine mese prec di backflow  --> 111
            Tuple.Create(112, new byte[] { 0xD2, 0x04, 0x3B }),             // Portata massimale mensile scorrevole --> 93
            Tuple.Create(117, new byte[] { 0xDD, 0x04, 0xBB, 0x13 }),       // Portata massimale mensile scorrevole (-2, -3, -4)--> 106
            Tuple.Create(130, new byte[] { 0xE2, 0x04, 0x3B }),             // Portata minima mensile calcolata tra le 2 e le 5 --> 111
            Tuple.Create(135, new byte[] { 0xED, 0x04, 0xBB, 0x13 }),       // Portata minima mensile calcolata tra le 2 e le 5 (-2, -3, -4) --> 124
            Tuple.Create(148, new byte[] { 0xC1, 0x04, 0xFD, 0x17 }),       // Diagnostica mensile --> 152
            Tuple.Create(153, new byte[] { 0xCD, 0x04, 0xFD, 0x97, 0x13 })  // Diagnostica mensile (-2,-3,-4)
        };
    }
}
