using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class PacketKamstrupMulticalDataManager : MBusDataManager
    {
        private readonly TimeZoneHelper[] TzhDict;
        public PacketKamstrupMulticalDataManager(TimeZoneHelper.Zone Zona, TimeSpan OFG) : base(Zona, false, OFG)
        {
            ManufacturerCustomTableDiz = MulticalCustomTableDiz;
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
            // 3 byte Intestazione(CRC + CI)
            return BufferList.Skip(3).ToArray();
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


        protected override void MeasureToStore(string idtlt, DateTime timestamp, OutType entity, Drh drh, ValidityCheck validity, DateTime communicationTimestamp)
        {
            double NumericValue = drh.NumericValue;
            switch (entity)
            {
                case OutType.Qm:
                    NumericValue = NumericValue / 1000.0; //Simone§2 Da rivedere
                    break;
                case OutType.T:
                    NumericValue = NumericValue + 273.15; //Simone§2 Da rivedere
                    break;
            }
            LoggerManager.Debug($"Id {idtlt} - {timestamp} reading {entity} {drh.VIB.Description} of value {NumericValue}");
            base.StoreMeasure(timestamp, entity, Math.Round(NumericValue, 4), validity, drh.DIB.TARRIF, communicationTimestamp);
        }

        public override void SetClockDispByPushDateTime(DateTime message_time, IStrategyResult sr)
        {
            // Da completare quando il meter ci inviera l'ID3 (Timestamp)
        }

        protected override void StoreCustomUnstructured(Drh datarecord, IStrategyResult sr)
        {
            // 1- Hours Error Logged
            if (datarecord.VIB.Description.ToLower().Equals("error hours counter"))
                LoggerManager.Debug($"ID {sr.IDTLT} - Error Hours Counter: {datarecord.NumericValue}");
        }

        protected override bool CheckDiagnosticValue(Drh[] drh, IStrategyResult sr)
        {
            try
            {
                UInt32 StatusWord = Convert.ToUInt32(drh[0].DIB.DATA_FIELD);
                List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(StatusWord, MeterDiagFromMultical);
                sr.DiagnosticInformation = sr.DiagnosticInformation.Union(mInsDiag).ToList();
                LoggerManager.Debug($"ID {sr.IDTLT} - Add meter diagnostic data of storage: {drh[0].DIB.STORAGE_NUMBER} : {Convert.ToString(StatusWord, 2).PadLeft(8, '0')}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return true;
        }

        private static readonly MeterDiag?[] MeterDiagFromMultical = new MeterDiag?[]  // Gestire la Diag
        {
            null,                                           //0
            null,                                           //1
            MeterDiag.Allarme_generico,                     //2 Esternal Alarm
            null,                                           //3
            null,                                           //4
            null,                                           //5
            null,                                           //6
            MeterDiag.Temperatura_fuori_range,              //7 Wrong differential temperature (T1-T2)
            MeterDiag.Aria_Rilevata,                        //8 Air Detected
            MeterDiag.Flusso_inverso,                       //9 Reverse flow in flow sensor V1
            MeterDiag.Low_Signal_Alarm,                     //10 Signal too low in flow sensor V1
            MeterDiag.Portata_contatore_fuori_limite,       //11 Very high flow in flow sensor V1 for more than 1 hour
            MeterDiag.Perdita_rilevata,                     //12 Water leakage detected on Pulse input A (A1)
            MeterDiag.Perdita_rilevata,                     //13 Water leakage detected on Pulse input B (B1)
            MeterDiag.Allarme_generico,                     //14 External alarm on Pulse input A (A1)
            MeterDiag.Allarme_generico,                     //15 External alarm on Pulse input B (B1)
            MeterDiag.Sensore_Rimosso,                      //16 Flow sensor V1 communication error
            MeterDiag.Sensore_Rimosso,                      //17 Flow sensor V1 pulse error
            MeterDiag.Perdita_rilevata,                     //18 Water leakage detected on Pulse input A2
            MeterDiag.Perdita_rilevata,                     //19 Water leakage detected on Pulse input B2
            MeterDiag.Sensore_Rimosso,                      //22 Flow sensor V2 communication error
            MeterDiag.Sensore_Rimosso,                      //23 Flow sensor V2 pulse error
            MeterDiag.Aria_Rilevata,                        //24 Air detected in flow sensor V2,
            MeterDiag.Flusso_inverso,                       //25 Reverse flow in flow sensor V2
            MeterDiag.Low_Signal_Alarm,                     //26 Signal too low in flow sensor V2
            MeterDiag.Portata_contatore_fuori_limite,       //27 Very high flow in flow sensor V2 for more than 1 hour
            MeterDiag.Burst,                                //28 V1V2 burst out of the system
            MeterDiag.Burst,                                //29 V1V2 burst into the system
            MeterDiag.Perdita_rilevata,                     //30 V1V2 leakage out of the system
            MeterDiag.Perdita_rilevata,                     //31 V1V2 leakage into the system
        };


        // Compact Frame
        static readonly Tuple<int, byte[]>[] AddCompactFrameItem = new Tuple<int, byte[]>[] // Rivedere
        {
            Tuple.Create( 3, new byte[] { 0x04, 0x6D } ),            // DateTime Push
            Tuple.Create( 9, new byte[] { 0x41, 0xFD, 0x71 }),       // RSSI
            Tuple.Create( 13, new byte[] { 0x04, 0x06 } ),           // Heat Energy E1  --> Check
            Tuple.Create( 19, new byte[] { 0x04, 0xFF, 0x03 }),      // Heat Energy E3  --> Check
            Tuple.Create( 26, new byte[] { 0x04, 0x86, 0x3C }),      // Cooling Energy E3  --> Check
            Tuple.Create( 33, new byte[] { 0x04, 0xFF, 0x07 }),      // Energy E8  --> Check
            Tuple.Create( 40, new byte[] { 0x04, 0xFF, 0x08 }),      // Heat Energy E9  --> Check
            Tuple.Create( 47, new byte[] { 0x04, 0xFF, 0x05 }),      // Heat Energy E10  --> Check
            Tuple.Create( 54, new byte[] { 0x04, 0x14 }),            // Volume V1.
            Tuple.Create( 60, new byte[] { 0x04, 0x3B}),             // Flow V1 Actual
            Tuple.Create( 66, new byte[] { 0x04, 0x2E}),             // Power Actual
            Tuple.Create( 72, new byte[] { 0x04, 0xAE, 0xFF, 0x1D}), // Power Actual P1
            Tuple.Create( 80, new byte[] { 0x04, 0xAE, 0xFF, 0x2D}), // Power Actual P2
            Tuple.Create( 88, new byte[] { 0x02, 0x59 }),            // Temp T1 Actual
            Tuple.Create( 92, new byte[] { 0x02, 0x5D }),            // Temp T2 Actual
            Tuple.Create( 96, new byte[] { 0x04, 0x22 }),            // Operating Hours
            Tuple.Create( 102, new byte[] { 0x04, 0xFF, 0x22 }),     // Info Bits
            Tuple.Create( 109, new byte[] { 0x34, 0x22 }),           // Errors Hours Counter
            Tuple.Create( 115, new byte[] { 0x14, 0x3B }),           // Flow V1 Max Month
            Tuple.Create( 121, new byte[] { 0x14, 0x2E }),           // Power Max Month
        };

        // Full Frame
        static readonly Tuple<int, byte[]>[] AddFullFrameItem = new Tuple<int, byte[]>[]
        {
            Tuple.Create( 3, new byte[] { 0x04, 0x6D } ),            // DateTime Push
            Tuple.Create( 9, new byte[] { 0x41, 0xFD, 0x71 }),       // RSSI
        };

        private static readonly Dictionary<int, MBusValueCode> MulticalCustomTableDiz = new Dictionary<int, MBusValueCode>()
        {
            [0x143B] = new MBusValueCode("Flow V1 Max Month", OutType.Qm_max_pf, MBusOutType.OutType, 1),   // Portata Max Mensile
            [0x3422] = new MBusValueCode("Error Counter", OutType.None, MBusOutType.OutType, 1000.0),  // W/h

            #region Power W
            [0x042D] = new MBusValueCode("Power Actual", OutType.P_Att, 100.0), // Kw con 1 decimale
            [0x542D] = new MBusValueCode("Month Power ", OutType.None, 100.0),  // Kw con 1 decimale Mensile
            #endregion

            #region Volume flow m3/h => [m3/h]
            [0x043B] = new MBusValueCode("Flow rate", OutType.Qm, 0.001),
            [0x543B] = new MBusValueCode("Month Flow rate", OutType.None, 0.001),
            #endregion

            #region Cooling Energy, Heat Energy E8, E9, E10
            [0x04FF03] = new MBusValueCode("Cooling Energy E3", OutType.None, MBusOutType.OutType, 1),     // W/h 
            [0x04FF07] = new MBusValueCode("Energy E8", OutType.None, MBusOutType.OutType, 1.0),           // M3xC da prendere su richiesta del Cliente  
            [0x04FF08] = new MBusValueCode("Energy E9", OutType.None, MBusOutType.OutType, 1.0),           // M3xC da prendere su richiesta del Cliente
            [0x04FF05] = new MBusValueCode("Energy E10", OutType.None, MBusOutType.OutType, 1000.0),
            [0x0487FF02] = new MBusValueCode("Cooling Energy E3_HC", OutType.None, MBusOutType.OutType, 10000.0), // Mw 2 decimali
            #endregion

            #region Diag
            [0x04FF22] = new MBusValueCode("Info Bits", OutType.Diagnostica, MBusOutType.ErrorFlags, 1),
            #endregion

            #region Power Actual P1, P2
            [0x04AEFF1D] = new MBusValueCode("P1 Power Actual", OutType.None, MBusOutType.OutType, 1),  // Gestire P1 e P2
            [0x04AEFF2D] = new MBusValueCode("P2 Power Actual", OutType.None, MBusOutType.OutType, 1),  // Gestire P1 e P2
            #endregion

        };

    }
}
