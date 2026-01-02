using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class NmsDlmsUniTsDataManagerTnv : DlmsUniTsDataManagerTnv
    {
        public NmsDlmsUniTsDataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST)
        {
            BaseTime = new TimeZoneHelper(OFG, TimeZoneCode, AutomaticDST);
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard);
        }

        public class GdMCommandTnv
        {
            public enum PM1RequestPriority : byte
            {
                High = 1,
                Normal = 2,
                Low = 3
            }

            //public DateTime Timestamp;
            public byte[] MACAddress;
            public PM1RequestPriority RequestPriority;
            public UInt32 Id;
            public byte[] Payload;
            public UInt32 ExpirationTime; //sostituisce             public UInt32 TimeToLive;
        }

        #region Post Processing ===============================================================================================

        protected override void ProcessElements(IStrategyResult sr)
        {
            //Dbase_Billing_Period_Schema1
            LoggerManager.Debug("ID {0} - Starting postprocessing phase for Pushed Data", sr.IDTLT);
            if (ElementsForPostProcess == null)
            {
                LoggerManager.Warn("ID {0} - No elements to Post Process!", sr.IDTLT);
                return;
            }
            foreach (DlmsPostProcessUnitTnv item in ElementsForPostProcess)
            {
                //object obj = ExtractObjectValueFromNormalResponse(item.docXmlResponse, "//Data");
                //Store_Dbase_Billing_Period_Schema1(sr, obj);
                ProcessPushes(item.dlmsReceivedData, sr);
            }
        }

        public bool ProcessPushes(DlmsReceivedData receivedData, IStrategyResult sr)
        {
            object obj = receivedData.dlmsValueAndType.value;
            return Store_Dbase_Billing_Period_Schema1(sr, obj);
        }

        #endregion

        #region Derivazioni di classi e metodi per Log Eventi specifico UNI/TS ================================================

        //Con la versione 2016 della norma, l'attributo 3 della current_association è sostituito dall'attributo 11. Dal momento che uso solo la descrizione comee InfoAggiuntiva1 sfrutto la classe astratta con metodo "Description"
        public abstract class CurrentAssociation
        {
            public abstract string description { get; }
        }

        public class AssociatedPartnersType : CurrentAssociation
        {
            public sbyte client_SAP;
            public UInt16 server_SAP;
            public override string description
            {
                get
                {
                    return string.Format("Client SAP = {0} [0x{1:X2}] - Server SAP = {2} [0x{3:X4}]", client_SAP, client_SAP, server_SAP, server_SAP);
                }
            }
        }
        public class UserListEntry : CurrentAssociation
        {
            public byte user_id;
            public string user_name;
            public override string description
            {
                get
                {
                    string result = "User-id: " + user_id.ToString();
                    if (!string.IsNullOrEmpty(user_name))
                        result += " [" + user_name + "]";
                    return result;
                }
            }
        }

        public enum PackedSwitchedStatus
        {
            inactive = 0,
            GPRS = 1,
            EDGE = 2,
            UMTS = 3,
            HSDPA = 4,
        }
        public class CellInfoType
        {
            public UInt16 cell_ID;
            public UInt16 location_ID;
            public byte signal_quality;
            public byte ber;
            public override string ToString()
            {
                int segnale = -119 + 2 * signal_quality;
                return string.Format("Cell_ID={0:X4}, Location_ID={1:X4}, Signal={2}dBm, Ber={3}", cell_ID, location_ID, segnale, ber);
            }
        }

        protected class UniTsGwEventLog : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public ushort IdEvent { get; set; }
            public ushort Counter { get; set; }
            public CurrentAssociation CurrentApplicationAssociation { get; set; }
            public PackedSwitchedStatus PP3NetworkStatus_ps_status { get; set; }
            public CellInfoType PP3NetworkStatus_cell_info { get; set; }
        }

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType nodeStructure, List<EventLog> eventLogs)
        {
            UniTsGwEventLog eventLog = new UniTsGwEventLog();
            try
            {
                DlmsValueAndType[] ElementsList = nodeStructure.GetAllChildren();

                eventLog.DateTime = UnixTimeStampToUtcDateTime((uint)ElementsList[0].value); //UTC
                eventLog.DateTime = BaseTime.ConvertLocalToRemoteTime(eventLog.DateTime);
                eventLog.Counter = (ushort)ElementsList[1].value;
                eventLog.IdEvent = (byte)ElementsList[2].value;
                eventLog.CurrentApplicationAssociation = GetCurrentApplicationAssociationFrom(ElementsList[3]);
                eventLog.PP3NetworkStatus_ps_status = Get_PP3NetworkStatus_ps_status_From(ElementsList[4]);
                eventLog.PP3NetworkStatus_cell_info = GetPP3NetworkStatusCellInfoFrom(ElementsList[5]);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception extracting event logs: {0}", ex, ex.Message);
                return;
            }
            eventLogs.Add(eventLog);
        }

        protected virtual CurrentAssociation GetCurrentApplicationAssociationFrom(DlmsValueAndType sTxt)
        {
            if (sTxt == null)
                return null;
            DlmsValueAndType[] TmpVector = (DlmsValueAndType[])sTxt.value;
            //La nuova versione 2016 prevede che l'event logbook registri l'attributo 11 anziché il 3
            //La differenza è nei tipi degli elementi della struttura
            /*
              associated_partners_type ::= structure       |       user_list_entry::= structure
              {                                            |       {
                client_SAP: integer,                       |           user_id: unsigned,
                server_SAP: long-unsigned                  |           user_name: visible-string
              }                                            |       }
                                                           |
            */
            if (TmpVector[1].value is UInt16)
                return BuildAssociatedPartnersId(TmpVector[0].value, TmpVector[1].value);
            else
                return BuildUserListEntry(TmpVector[0].value, TmpVector[1].value);
        }

        protected virtual CurrentAssociation BuildAssociatedPartnersId(object a, object b)
        {
            AssociatedPartnersType result = new AssociatedPartnersType();
            result.client_SAP = (sbyte)(byte)a;
            result.server_SAP = (UInt16)b;
            return result;
        }

        protected CurrentAssociation BuildUserListEntry(object a, object b)
        {
            UserListEntry result = new UserListEntry();
            result.user_id = (byte)a;
            result.user_name = (string)b;
            return result;
        }

        private PackedSwitchedStatus Get_PP3NetworkStatus_ps_status_From(DlmsValueAndType sTxt)
        {
            object Tmp = sTxt.value;
            if (Tmp == null)
                return 0;
            return (PackedSwitchedStatus)(byte)Tmp;
        }

        protected virtual CellInfoType GetPP3NetworkStatusCellInfoFrom(DlmsValueAndType sTxt)
        {
            if (sTxt == null)
                return null;
            DlmsValueAndType[] TmpVector = (DlmsValueAndType[])sTxt.value;
            return new CellInfoType() { cell_ID = (UInt16)TmpVector[0].value, location_ID = (UInt16)TmpVector[1].value, signal_quality = (byte)TmpVector[2].value, ber = (byte)TmpVector[3].value };
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            UniTsGwEventLog specificEvent = (UniTsGwEventLog)eventLog;

            meterEvent.DataEvento = specificEvent.DateTime;
            meterEvent.ProgressivoEvento = specificEvent.Counter;
            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X2");
            meterEvent.InfoAggiuntive1 = specificEvent.CurrentApplicationAssociation.description;
            meterEvent.InfoAggiuntive2 = string.Format("{0} - On {1} network", specificEvent.PP3NetworkStatus_cell_info, specificEvent.PP3NetworkStatus_ps_status);
            meterEvent.SourceQueue = (int)logSrc;

            EgId.EInfoBase tmp = GetEventDescription(specificEvent.IdEvent, logSrc);
            meterEvent.Descrizione = tmp.description;
            meterEvent.InizioFine = tmp.fase;
            meterEvent.GlobalID = tmp.globalID;

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        #endregion

        #region OBJECTVALUES ==================================================================================================

        public override bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrIDforLog, object oResult)
        {
            if (oResult == null)
                return false;
            try
            {
                switch (oID)
                {
                    case DlmsObjectId.ActiveFirmwareIdentifier0:
                        return Store_ActiveFirmwareIdentifier0(sr, oResult);
                    case DlmsObjectId.Dbase_Billing_Period_Schema1: //PUSH_DATA_QUEUE
                        return Store_Dbase_Billing_Period_Schema1(sr, oResult);
                    case DlmsObjectId.AdditionalReadoutProfile7:    //RESPONSE_QUEUE
                        return StoreAdditionalReadoutProfile7(sr, oResult);
                    default:
                        return base.StoreObject(sr, oID, attrIDforLog, oResult);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception retrieving value for {oID}/{attrIDforLog} - Possible different implementation: {ex.Message}");
            }
            return false;
        }

        protected bool Store_ActiveFirmwareIdentifier0(IStrategyResult sr, object oResult)
        {
            sr.MeterInfo.VF = GetSpecificVF((byte[])oResult);
            LoggerManager.Debug($"ID {sr.IDTLT} - Firmware version: {sr.MeterInfo.VF}");
            return true;
        }

        protected virtual string GetSpecificVF(byte[] buffer)
        {
            return GetVfAsOctetString(buffer);
        }

        protected static string GetVfAsOctetString(byte[] buffer)
        {
            return StringByteHelper.ByteArrayToString(buffer);
        }

        protected static string GetVfAsAsciiString(byte[] buffer)
        {
            return Encoding.ASCII.GetString(buffer);
        }

        protected static string GetVfAsDottedNumbers(byte[] buffer)
        {
            return (buffer != null) ? string.Join(".", buffer.Select(t => t.ToString())) : string.Empty;
        }

        protected bool Store_Dbase_Billing_Period_Schema1(IStrategyResult sr, object oResult)
        {
            //Array of
            //  UInt32    - UNIX time                        0.0.1.1.0.255       (2)
            //  byte[]    - PM1 Peer MAC Address             0.1.25.2.0.255      (2)
            //  byte[]    - PM1 DataLink Payload             1.0.0.94.39.25.255  (2)
            //  structure - PM1 DataLink Frame Information   1.0.0.94.39.23.255  (2)
            //  byte      - PM1 RSSI                         0.0.94.39.24.255    (2)
            DlmsValueAndType[] Vector = (DlmsValueAndType[])oResult;
            int nData = Vector.Length;
            if (sr.InternalInfo.Network.ComunicazioniGdM == null)
                sr.InternalInfo.Network.ComunicazioniGdM = new List<PushMessage>(nData);
            if (nData == 0)
                return false;
            foreach (DlmsValueAndType Item in Vector)
            {
                DlmsValueAndType[] Tmp = (DlmsValueAndType[])Item.value;
                PushMessage tmp = new PushMessage();
                tmp.UtcTimestamp = UnixTimeStampToUtcDateTime((UInt32)Tmp[0].value);        //UTC, andrebbe convertito in RemoteTime (del GW) ma è più comodo lasciare l'UTC per i confronti con i Timestamp dei Device
                tmp.IDTLT = MacAddress.ConvertFromMACWithUNITS((byte[])Tmp[1].value);
                tmp.Payload = (byte[])Tmp[2].value;
                tmp.Info169 = new RadioInfo();
                DlmsValueAndType[] VVector = (DlmsValueAndType[])Tmp[3].value;
                tmp.Info169.Status = (byte)VVector[0].value;
                tmp.Info169.ConfWord = (UInt16)VVector[1].value;
                tmp.Info169.RSSI = (byte)Tmp[4].value;
                tmp.Collector = sr.IDTLT;
                sr.InternalInfo.Network.ComunicazioniGdM.Add(tmp);
            }
            return true;
        }

        protected bool StoreAdditionalReadoutProfile7(IStrategyResult sr, object oResult)
        {
            //Array of
            //  UInt32    - UNIX time                        0.0.1.1.0.255       (2)
            //  byte[]    - PM1 Peer MAC Address             0.1.25.2.0.255      (2)
            //  UInt32    - PM1 Request Identifier           0.0.94.39.27.255    (2)
            //  byte      - PM1 Response Status              0.0.94.39.29.255    (2)
            //  byte[]    - PM1 DataLink Payload             1.0.0.94.39.25.255  (2)
            //  structure - PM1 DataLink Frame Information   1.0.0.94.39.23.255  (2)
            //  byte      - PM1 RSSI                         0.0.94.39.24.255    (2)
            if (oResult == null)
                return false;
            DlmsValueAndType[] Structures = (DlmsValueAndType[])oResult;
            LoggerManager.Debug($"ID {sr.IDTLT} - The RESPONSE_QUEUE contains {Structures.Length} element(s)");
            if (Structures.Length == 0)
                return false;

            sr.InternalInfo.Network.EsitiComandiGdM = new List<CommandResponseMessage>(Structures.Length);
            foreach (DlmsValueAndType Struct in Structures)
            {
                DlmsValueAndType[] Fields = (DlmsValueAndType[])Struct.value;
                CommandResponseMessage tmp = new CommandResponseMessage();
                tmp.UtcTimestamp = UnixTimeStampToUtcDateTime((uint)Fields[0].value);        //UTC, andrebbe convertito in RemoteTime (del GW) ma è più comodo lasciare l'UTC per i confronti con i Timestamp dei Device
                //tmp.MACAddress = AnagraficaMeter.GetOrAdd((byte[])item[1]);
                tmp.IDTLT = MacAddress.ConvertFromMACWithUNITS((byte[])Fields[1].value);
                uint RequestIdentifier = (uint)Fields[2].value;

                //Per evitare rallentamenti dovuti all'accesso al DB salvo il 'RequestIdentifier' nel 'FC' per poi riusarlo in fase di PP
                tmp.FC = (int)RequestIdentifier;

                switch ((byte)Fields[3].value)
                {
                    case 1:     //SUCCESS
                        tmp.ResponseStatus = StatoComando.Ok;
                        tmp.Payload = (byte[])Fields[4].value;
                        break;
                    case 2:     //TIME_TO_LIVE_EXPIRED
                        tmp.ResponseStatus = StatoComando.Ko;
                        tmp.Payload = Encoding.ASCII.GetBytes("delivery failure (TTL expired)"); //ATTENZIONE!! Non cambiare la parola delivery perchè usata in una ricerca per stringa
                        break;
                    case 3:     //NO_ANSWER_FROM_PEER            //Di fatto è un TO, il meter potrebbe avere ricevuto il comando
                        tmp.ResponseStatus = StatoComando.Timeout;
                        tmp.Payload = Encoding.ASCII.GetBytes("delivery failure (Timeout)");
                        break;
                    case 4:     //FAILED
                        tmp.ResponseStatus = StatoComando.Ko;
                        tmp.Payload = Encoding.ASCII.GetBytes("delivery failure (Failed)");
                        break;
                    case 255:   //UNDEFINED
                        tmp.ResponseStatus = StatoComando.Ko;
                        tmp.Payload = Encoding.ASCII.GetBytes("delivery failure (Undefined)");
                        break;
                    default:
                        LoggerManager.Error($"ID {sr.IDTLT} - Response status value of {(byte)Fields[3].value} is undefined");
                        tmp.ResponseStatus = StatoComando.Ko;
                        tmp.Payload = Encoding.ASCII.GetBytes($"Response status value of {(byte)Fields[3].value} is undefined");
                        break;
                        //continue; Meglio proseguire
                }
                //tmp.Payload = (byte[])item[4];    <-- Capita che il Metergate reinserisca qui il comando inviato facendo fallire la decodifica, meglio lasciare vuoto
                tmp.Info169 = new RadioInfo();
                DlmsValueAndType[] InternalFields = (DlmsValueAndType[])Fields[5].value;
                tmp.Info169.Status = (byte)InternalFields[0].value;
                tmp.Info169.ConfWord = (ushort)InternalFields[1].value;
                tmp.Info169.RSSI = (byte)Fields[6].value;
                tmp.Collector = sr.IDTLT;
                LoggerManager.Debug($"ID {sr.IDTLT} - Adding to EsitiComandiGdM: UtcTimestamp {tmp.UtcTimestamp} - LDN {tmp.IDTLT} - Id {(uint)tmp.FC:X8} - ResponseStatus {tmp.ResponseStatus}");
                sr.InternalInfo.Network.EsitiComandiGdM.Add(tmp);
            }
            return true;
        }

        /// <summary>
        /// Costruisce l'Id concatenando i primi 3 byte del ticket ed il byte meno significativo del FrameCounter
        /// Ad es. 599169c1-059e-48fe-af87-3c6b526c38a9 e 259 generano l'Id 1502701827 (0x59916903)
        /// </summary>
        /// <param name="tckt">Ticket del comando</param>
        /// <param name="FrameCounter">contatore del comando</param>
        /// <returns>Request Identifier</returns>
        public static UInt32 EncodeRequestIdentifier(Guid tckt, Int32 FrameCounter)
        {
            byte[] tmp1 = tckt.ToByteArray();
            byte[] tmp2 = BitConverter.GetBytes(FrameCounter);
            tmp1[0] = tmp2[0];
            return BitConverter.ToUInt32(tmp1, 0);
        }

        public static (string PreTkt, byte FrameCounterLowByte) DecodeRequestIdentifier(UInt32 Id)
        {
            byte[] tmp1 = BitConverter.GetBytes(Id);
            byte FrameCounterLowByte = tmp1[0];
            string PreTkt = tmp1[3].ToString("x2") + tmp1[2].ToString("x2") + tmp1[1].ToString("x2");
            return (PreTkt, FrameCounterLowByte);
        }
        #endregion

        #region Post Processing

        public override void ProcessDati(IStrategyResult sr, DeviceParameters dp)
        {
            ProcessEventi(sr);
        }

        #endregion

        public static List<INetworkDetections> ExtractDetectionsList(object oResult, FSAType FSA)
        {
            if (oResult == null)
            {
                LoggerManager.Error("Detection list is invalid");
                return new List<INetworkDetections>();
            }
            DlmsValueAndType[] Vector = (DlmsValueAndType[])oResult;
            if (Vector.Length == 0)    //Numero di detection
                return new List<INetworkDetections>();
            List<INetworkDetections> result = new List<INetworkDetections>(Vector.Length);
            foreach (DlmsValueAndType Detection in Vector)
            {
                INetworkDetections tmp = ExtractDetectionValues((DlmsValueAndType[])Detection.value, FSA);
                if (IsNetworkDetectionValid(tmp))
                    result.Add(tmp);
            }
            return result;
        }


        private static INetworkDetections ExtractDetectionValues(DlmsValueAndType[] oVector, FSAType FSA)
        {
            if (FSA == FSAType.BlackListed)
                return ExtractBlackListValues(oVector);
            else
                return ExtractRealDetectionValues(oVector, FSA);
        }
        private static INetworkDetections ExtractBlackListValues(DlmsValueAndType[] oVector)
        {
            if (oVector == null || oVector.Length != 2)
            {
                LoggerManager.Error("Invalid length for Black List values");
                return null;
            }

            INetworkDetections tmp = SacApplication.Current.GetNetworkDetections();

            //1 -> UnixTime d'inserimento in Black list
            tmp.FirstDetection = UnixTimeStampToUtcDateTime((UInt32)oVector[0].value); //Questa è l'ora UTC

            //tmp.mID = new MacAddress((byte[])oVector[2]);
            tmp.mID = new MacAddress((byte[])oVector[1].value); //Non viene inserito nell'AlboMisuratori

            tmp.LastDetection = DateTime.UtcNow;

            //Tutto il resto prende il valore di default

            tmp.RSSICNT = 1;
            tmp.RSSIMIN = 0;
            tmp.RSSIMAX = 0;
            tmp.RSSIAVG = 0;
            tmp.STATW = 0;
            tmp.CFGW = 0;
            tmp.RFOF = 0;
            tmp.DES = 0;

            tmp.FSA = FSAType.BlackListed;
            tmp.FSAC = FSAType.BlackListed;
            return tmp;
        }


        private static INetworkDetections ExtractRealDetectionValues(DlmsValueAndType[] oVector, FSAType FSA)
        {
            if (oVector == null || oVector.Length != 7)
            {
                LoggerManager.Error("Invalid length for Network Detection");
                return null;
            }
            INetworkDetections tmp = SacApplication.Current.GetNetworkDetections();
            //0 -> UNIX Time (Ultimo timestamp rilevato) 0-0:1.1.0.255
            tmp.LastDetection = UnixTimeStampToUtcDateTime((UInt32)oVector[0].value);  //Questa è l'ora UTC
            //1 -> PM1 first detected UNIX Time 0-0:94.39.36.255
            tmp.FirstDetection = UnixTimeStampToUtcDateTime((UInt32)oVector[1].value); //Questa è l'ora UTC
            //2 -> PM1 Peer MAC Address 0-1:25.2.0.255
            //tmp.mID = new MacAddress((byte[])oVector[2]);
            tmp.mID = AnagraficaMeter.GetOrAdd((byte[])oVector[2].value);
            if ((tmp.mID.Indirizzo[1] & 0x80) != 0)
            {
                LoggerManager.Warn($"Wrong bit set for MAC_Address, detection rejected: {tmp.mID} [{tmp.mID.AsIDTLT}] at {tmp.LastDetection} UTC");
                return null;
                //tmp.mID.Indirizzo[1] &= 0x7F;
            }
            //3 -> PM1 RSSI Statistics 0-0:94.39.35.255
            DlmsValueAndType[] oCanali = (DlmsValueAndType[])oVector[3].value;

            //Prendo il primo elemento dell'array con contatore non nullo
            DlmsValueAndType[] rssi_statistics = (DlmsValueAndType[])(oCanali.FirstOrDefault(t => t != null && (uint)((DlmsValueAndType[])t.value)[0].value != 0).value);
            if (rssi_statistics != null)
            {
                tmp.RSSICNT = (UInt32)rssi_statistics[0].value;
                tmp.RSSIMIN = (byte)rssi_statistics[1].value;
                tmp.RSSIMAX = (byte)rssi_statistics[2].value;
                tmp.RSSIAVG = (byte)rssi_statistics[3].value;
            }
            else
            {
                LoggerManager.Warn($"No RSSI statistics for device {tmp.mID} (LDN: {tmp.mID.AsIDTLT})");
                return null;
            }

            //Normalizzazione dei livelli
            tmp.RSSIMIN /= 63.0; //Volendo convertire in dBm: RSSI * 2 - 130
            tmp.RSSIMAX /= 63.0;
            tmp.RSSIAVG /= 63.0;
            //4 -> PM1 DataLink Frame Information 0-0:94.39.23.255
            if (oVector[4] != null)
            {
                DlmsValueAndType[] oVVector = (DlmsValueAndType[])oVector[4].value;
                tmp.STATW = (byte)oVVector[0].value;
                tmp.CFGW = (UInt16)oVVector[1].value;
            }
            //5 -> PM1 Detected Transmission Frequency Offset 0-0:94.39.34.255
            if (oVector[5] != null)
                tmp.RFOF = (Int32)oVector[5].value;
            //6 -> Detected Entry Status 0-0:94.39.38.255
            if (oVector[6] != null)
                tmp.DES = (byte)oVector[6].value;
            //
            tmp.FSA = FSA; //DBEnum<FSAType>.ParseDBValue(FSA.ToString());
            tmp.FSAC = FSA; //DBEnum<FSAType>.ParseDBValue(FSA.ToString());
            return tmp;
        }
        private static bool IsNetworkDetectionValid(INetworkDetections detect)
        {
            if (detect == null)
                return false;
            if (detect.RSSICNT == 0)
            {
                LoggerManager.Error($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: count = 0");
                return false;
            }
            if (detect.RSSIMAX > 1)
            {
                LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: MAX unsupported max value of {detect.RSSIMAX}");
                detect.RSSIMAX = 1;
            }
            if (detect.RSSIMIN > 1)
            {
                LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: MIN unsupported min value of {detect.RSSIMIN}");
                detect.RSSIMIN = 1;
            }
            if (detect.RSSIAVG > 1)
            {
                LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: AVG unsupported value of {detect.RSSIAVG}");
                detect.RSSIAVG = 1;
            }

            // 09/10/2024 Simone
            // Evito di ritoccare i valori riportati dal concentratore perché, in effetti, non ho le necessarie informazioni per farlo nel modo corretto
            //
            //if (detect.RSSIAVG > 1)
            //{
            //    LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: AVG unsupported value (rebuilt)");
            //    detect.RSSIAVG = (detect.RSSIMAX + detect.RSSIMIN) / 2;
            //}
            //if (detect.RSSIMAX < detect.RSSIMIN)
            //{
            //    LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: MIN MAX swapped");
            //    double tmp = detect.RSSIMAX;
            //    detect.RSSIMAX = detect.RSSIMIN;
            //    detect.RSSIMIN = tmp;
            //}
            //if (detect.RSSIAVG < detect.RSSIMIN)
            //{
            //    LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: AVG < MIN");
            //    detect.RSSIAVG = (detect.RSSIMIN + detect.RSSIMAX) / 2;
            //}
            //if (detect.RSSIAVG > detect.RSSIMAX)
            //{
            //    LoggerManager.Warn($"Invalid Detection for {detect.mID.AsIDTLT} [{detect.mID}] RSSI: AVG > MAX");
            //    //detect.RSSIAVG = (detect.RSSIMIN + detect.RSSIMAX)/2;
            //}
            return true;
        }

        private const byte MAX_TX_POWER = 63;
        private const ushort PHYSICAL_CHANNEl_INFORMATION_PLAN = 0;
        private const byte WHITE_LIST_CONTROL_INFORMATION = 0;

        public static List<DlmsDataParameter> BuildWhiteList(List<byte[]> pio)
        {
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.OpenArray();
            foreach (byte[] item in pio)
            {
                paramListBuilder.OpenStructure();
                paramListBuilder.Add(item);
                paramListBuilder.Add(MAX_TX_POWER);                     //BYTE
                paramListBuilder.Add(PHYSICAL_CHANNEl_INFORMATION_PLAN);//UINT16
                paramListBuilder.Add(WHITE_LIST_CONTROL_INFORMATION);   //BYTE
                paramListBuilder.CloseStructure();
            }
            paramListBuilder.CloseArray();
            return paramListBuilder.Lista;
        }


        public static DateTime UnixTimeStampToUtcDateTime(double unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            //dtDateTime = dtDateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp);
            return dtDateTime;
        }
    }
}
