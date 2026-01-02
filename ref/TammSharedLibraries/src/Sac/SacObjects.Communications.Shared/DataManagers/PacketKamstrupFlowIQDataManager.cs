using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketKamstrupFlowIQDataManager : MBusDataManager
    {
        private readonly TimeZoneHelper[] TzhDict;
        public PacketKamstrupFlowIQDataManager(TimeZoneHelper.Zone Zona, TimeSpan OFG) : base(Zona, false, OFG)
        {
            ManufacturerCustomTableDiz = FlowIQCustomTable;
            TzhDict = new TimeZoneHelper[]
            {
                new(OFG, Zona, TimeZoneHelper.Zone.UTC),
                new(OFG, Zona, false)
            };
            BaseTime = TzhDict[0];
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            byte[] msg = dataPack as byte[];
            BaseTime = TzhDict[msg[0]];
            byte[] newMessage = FillBuffer(msg.Skip(1).ToArray());
            return base.EstraiDati(new PushMessage() { Payload = newMessage }, sr);
        }

        private static byte[] FillBuffer(byte[] buffer)
        {
            //Controllo del CI
            Tuple<int, byte[]>[] dict = (buffer[2] == 0x79) ? AddCompactFrameItem : AddFullFrameItem;

            List<byte> BufferList = buffer.ToList();
            foreach (Tuple<int, byte[]> element in dict)
            {
                BufferList.InsertRange(element.Item1, element.Item2);
            }
            return BufferList.Skip(buffer[2] == 0x79 ? 7 : 3).ToArray();
        }

        protected override OutType CustomizeOutType(Drh item)  // Controllare visto che abbiamo aggiunto l'outtype
        {
            if (item.VIB.Out_Type == OutType.Qm)
            {
                return (item.DIB.FUNCTION_FIELD == FunctionField.Max) ? OutType.Qm_max_g : OutType.Qm_min_g;
            }
            return item.VIB.Out_Type;
        }


        protected override void MeasureToStore(string idtlt, DateTime timestamp, OutType entity, Drh drh, ValidityCheck validity, DateTime communicationTimestamp)
        {
            if (entity == OutType.T ||
                entity == OutType.T_max_g ||
                entity == OutType.T_min_g ||
                entity == OutType.Tenv_max_g ||
                entity == OutType.Tenv_min_g)
                drh.DIB.DATA_FIELD = (drh.NumericValue + 273.15) / drh.VIB.Kfactor;  // Trasformazione in Kelvin
            base.MeasureToStore(idtlt, timestamp, entity, drh, validity, communicationTimestamp);
            //double NumericValue = drh.NumericValue;
            //if (entity == OutType.T ||
            //    entity == OutType.T_max_g ||
            //    entity == OutType.T_min_g ||
            //    entity == OutType.Tenv_max_g ||
            //    entity == OutType.Tenv_min_g)
            //    NumericValue = NumericValue + 273.15;  // Trasformazione in Kelvin
            //LoggerManager.Debug($"Id {idtlt} - {timestamp} reading {entity} {drh.VIB.Description} of value {NumericValue}");
            //StoreMeasure(timestamp, entity, Math.Round(NumericValue, 4), validity, drh.DIB.TARRIF, communicationTimestamp);
        }


        protected override bool ExtractStorageDate(List<Drh> lista, Dictionary<int, DateTime> StoragesTimeStamps, Drh item)
        {
            DateTime? timestamp = (item.DIB.DataLenght != 4)
                ? DateTimeTypeConverter(item.DIB.DATA_FIELD, item.DIB.DataLenght)
                : EpochLibrary.Unix.ToDateTime(Convert.ToUInt32(item.DIB.DATA_FIELD));
            if (timestamp.HasValue) 
            {
                StoragesTimeStamps[item.DIB.STORAGE_NUMBER] = (item.DIB.DataLenght != 4) ? timestamp.Value : BaseTime.ConvertDeviceToRemoteTime(timestamp.Value);
            }
            lista.Remove(item);
            return true;
        }

        protected override void ExtractRSSISignal(IStrategyResult sr, Drh item)
        {
            if (item.VIB.Id == MBusOutType.AccousticNoise)
                LoggerManager.Debug($"Id {sr.IDTLT} - Accoustic Noise: {item.NumericValue}");
            else
                base.ExtractRSSISignal(sr, item);
        }

        public override void SetClockDispByPushDateTime(DateTime message_time, IStrategyResult sr)
        {
            // Da completare quando nella push ci sara l'orario
        }

        protected override bool CheckDiagnosticValue(Drh[] drh, IStrategyResult sr)
        {
            try
            {
                UInt16 sWord = Convert.ToUInt16(drh[0].DIB.DATA_FIELD);
                List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, MeterDiagFromKamstrup);
                sr.DiagnosticInformation = sr.DiagnosticInformation.Union(mInsDiag).ToList();
                LoggerManager.Debug($"ID {sr.IDTLT} - Add meter diagnostic data of storage: {drh[0].DIB.STORAGE_NUMBER} : {Convert.ToString(sWord, 2).PadLeft(8, '0')}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        // Compact Frame
        static readonly Tuple<int, byte[]>[] AddCompactFrameItem = new Tuple<int, byte[]>[]
        {
            Tuple.Create( 7, new byte[] { 0x04, 0x6D } ),         // DateTime Push
            Tuple.Create(13, new byte[] { 0x41, 0xFD, 0x71 }),    // RSSI
            Tuple.Create(17, new byte[] { 0x04, 0x13 } ),         // Volume
            Tuple.Create(23, new byte[] { 0x02, 0xFD, 0x74 }),    // Batteria Remain
            Tuple.Create(28, new byte[] { 0x02, 0xFF, 0x25 }),    // Alamr bit
            Tuple.Create(33, new byte[] { 0x42, 0xFF, 0x25 }),    // Acoustic noise during last day.
            Tuple.Create(38, new byte[] { 0x42, 0xFF, 0x1C }),    // Acoustic noise .
            Tuple.Create(43, new byte[] { 0x52, 0x3B }),          // Last Day Max Flow 
            Tuple.Create(47, new byte[] { 0x62, 0x3B }),          // Last Day Min Flow 
            Tuple.Create(51, new byte[] { 0x51, 0x67 }),          // Last Day Max Ambient Temp
            Tuple.Create(54, new byte[] { 0x61, 0x67 }),          // Last Day Min Ambient Temp 
            Tuple.Create(57, new byte[] { 0x51, 0x5B }),          // Last Day Max avg Temp
            Tuple.Create(60, new byte[] { 0x61, 0x5B }),          // Last Day Min avg Temp
            Tuple.Create(63, new byte[] { 0x42, 0x6C }),          // Lasted monthly logged value date
        };

        // Full Frame
        static readonly Tuple<int, byte[]>[] AddFullFrameItem = new Tuple<int, byte[]>[]
        {
            Tuple.Create( 3, new byte[] { 0x04, 0x6D } ),         // DateTime Push
            Tuple.Create( 9, new byte[] { 0x41, 0xFD, 0x71 }),    // RSSI
        };


        private static readonly MeterDiag?[] MeterDiagFromKamstrup = new MeterDiag?[]
        {
            MeterDiag.Asciuto,                              //0 Dry
            MeterDiag.Flusso_inverso,                       //1 Reverse
            MeterDiag.Perdita_rilevata,                     //2 Leak
            MeterDiag.Burst,                                //3 Burst
            MeterDiag.Tampering,                            //4 Tamper
            MeterDiag.Low_battery,                          //5 Low Battery
            MeterDiag.Temperatura_abiente_bassa,            //6 Low Ambiente Temp 
            MeterDiag.Temperatura_abiente_alta,             //7 High Ambient Temp  
            MeterDiag.Overflow,                             //8 Flow Above Q4 
            MeterDiag.No_Consumption,                       //9 No Consulption
        };

        static readonly Dictionary<int, MBusValueCode> FlowIQCustomTable = new Dictionary<int, MBusValueCode>()
        {
            //Temperature °C
            [0x5167] = new MBusValueCode("Temperature Ambiente Max", OutType.Tenv_max_g, MBusOutType.OutType, 1), // Gestire Max
            [0x6167] = new MBusValueCode("Temperature Ambiente Min", OutType.Tenv_min_g, MBusOutType.OutType, 1), // Gestire Min
            [0x515B] = new MBusValueCode("Temperature Max", OutType.T_min_g, MBusOutType.OutType, 1),
            [0x615B] = new MBusValueCode("Temperature Min", OutType.T_max_g, MBusOutType.OutType, 1),
            //
            [0x02FF25] = new MBusValueCode("Diagnostica", OutType.Diagnostica, MBusOutType.ErrorFlags, 1),
            [0x42FF1C] = new MBusValueCode("Acoustic noise", OutType.None, MBusOutType.AccousticNoise, 1),
            [0x42FF25] = new MBusValueCode("Acoustic noise last day", OutType.None, MBusOutType.None, 1),
        };
    }
}
