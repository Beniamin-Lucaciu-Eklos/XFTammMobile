using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class NMS_Dlms_UNITS_DataManager : Dlms_UNITS_DataManager
    {
        public NMS_Dlms_UNITS_DataManager(TimeSpan OFG, TimeZoneHelper.Zone TimeZoneCode, bool AutomaticDST)
        {
            BaseTime = new TimeZoneHelper(OFG, TimeZoneCode, AutomaticDST);
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard);
        }

        public class GdMCommand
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
            foreach (DlmsPostProcessUnit item in ElementsForPostProcess)
            {
                //object obj = ExtractObjectValueFromNormalResponse(item.docXmlResponse, "//Data");
                //Store_Dbase_Billing_Period_Schema1(sr, obj);
                ProcessPushes(item.docXmlResponse, sr);
            }
        }

        public bool ProcessPushes(XmlDocument xDoc, IStrategyResult sr)
        {
            object obj = ExtractObjectValueFromNormalResponse(xDoc);
            return Store_Dbase_Billing_Period_Schema1(sr, obj);
        }

        #endregion

        #region Derivazioni di classi e metodi per Log Eventi specifico UNI/TS ================================================

        //Con la versione 2016 della norma, l'attributo 3 della current_association è sostituito dall'attributo 11. Dal momento che uso solo la descrizione comee InfoAggiuntiva1 sfrutto la classe astratta con metodo "Description"
        public abstract class current_association
        {
            public abstract string description { get; }
        }

        public class associated_partners_type : current_association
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
        public class user_list_entry : current_association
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

        public enum packed_switched_status
        {
            inactive = 0,
            GPRS = 1,
            EDGE = 2,
            UMTS = 3,
            HSDPA = 4,
        }
        public class cell_info_type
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

        protected class UNITS_GWEventLog : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public ushort IdEvent { get; set; }
            public ushort Counter { get; set; }
            public current_association CurrentApplicationAssociation { get; set; }
            public packed_switched_status PP3NetworkStatus_ps_status { get; set; }
            public cell_info_type PP3NetworkStatus_cell_info { get; set; }
        }

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            UNITS_GWEventLog eventLog = new UNITS_GWEventLog();
            try
            {
                XmlNodeList xmlElementsList = nodeStructure.SelectNodes("*");

                eventLog.DateTime = UnixTimeStampToUtcDateTime(CosemHexStringToUint(xmlElementsList[0].Attributes[0].Value)); //UTC
                eventLog.DateTime = BaseTime.ConvertLocalToRemoteTime(eventLog.DateTime);
                eventLog.Counter = CosemHexStringToUshort(xmlElementsList[1].Attributes[0].Value);
                eventLog.IdEvent = CosemHexStringToUshort(xmlElementsList[2].Attributes[0].Value);
                eventLog.CurrentApplicationAssociation = Get_CurrentApplicationAssociation_From(xmlElementsList[3]);
                eventLog.PP3NetworkStatus_ps_status = Get_PP3NetworkStatus_ps_status_From(xmlElementsList[4]);
                eventLog.PP3NetworkStatus_cell_info = Get_PP3NetworkStatus_cell_info_From(xmlElementsList[5]);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception extracting event logs: {0}", ex, ex.Message);
                return null;
            }
            return eventLog;
        }

        protected virtual current_association Get_CurrentApplicationAssociation_From(XmlNode sTxt)
        {
            object tmp = ObjectResultNode(sTxt);
            if (tmp == null)
                return null;
            object[] tmpV = (object[])tmp;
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
            if (tmpV[1] is UInt16)
                return BuildAssociatedPartnersId(tmpV[0], tmpV[1]);
            else
                return BuildUserListEntry(tmpV[0], tmpV[1]);
        }
        protected virtual current_association BuildAssociatedPartnersId(object a, object b)
        {
            associated_partners_type result = new associated_partners_type();
            result.client_SAP = (sbyte)a;
            result.server_SAP = (UInt16)b;
            return result;
        }
        protected current_association BuildUserListEntry(object a, object b)
        {
            user_list_entry result = new user_list_entry();
            result.user_id = (byte)a;
            result.user_name = (string)b;
            return result;
        }

        private packed_switched_status Get_PP3NetworkStatus_ps_status_From(XmlNode sTxt)
        {
            object tmp = ObjectResultNode(sTxt);
            if (tmp == null)
                return 0;
            return (packed_switched_status)((byte)tmp);
        }
        protected virtual cell_info_type Get_PP3NetworkStatus_cell_info_From(XmlNode sTxt)
        {
            object tmp = ObjectResultNode(sTxt);
            if (tmp == null)
                return null;
            object[] tmpV = (object[])tmp;
            return new cell_info_type() { cell_ID = (UInt16)tmpV[0], location_ID = (UInt16)tmpV[1], signal_quality = (byte)tmpV[2], ber = (byte)tmpV[3] };
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();
            UNITS_GWEventLog specificEvent = (UNITS_GWEventLog)eventLog;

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

        public override bool StoreObject(IStrategyResult sr, DlmsObjectId oID, DlmsAttributeId attrID, object oResult)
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
                        return Store_AdditionalReadoutProfile7(sr, oResult);
                    default:
                        return base.StoreObject(sr, oID, attrID, oResult);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("ID {0} - Exception retrieving value for {1} - Possible different implementation: {2}", sr.IDTLT, oID, ex.Message, ex);
            }
            return false;
        }

        //DlmsObjectId.ActiveFirmwareIdentifier0:
        protected bool Store_ActiveFirmwareIdentifier0(IStrategyResult sr, object oResult)
        {
            sr.MeterInfo.VF = GetSpecificVF((byte[])oResult);
            LoggerManager.Debug("ID {0} - Firmware version: {1}", sr.IDTLT, sr.MeterInfo.VF);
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
            return (buffer != null) ? string.Join(".", buffer.Select<byte, string>(t => t.ToString())) : string.Empty;
        }

        //DlmsObjectId.Dbase_Billing_Period_Schema1
        protected bool Store_Dbase_Billing_Period_Schema1(IStrategyResult sr, object oResult)
        {
            //Array of
            //  UInt32    - UNIX time                        0.0.1.1.0.255       (2)
            //  byte[]    - PM1 Peer MAC Address             0.1.25.2.0.255      (2)
            //  byte[]    - PM1 DataLink Payload             1.0.0.94.39.25.255  (2)
            //  structure - PM1 DataLink Frame Information   1.0.0.94.39.23.255  (2)
            //  byte      - PM1 RSSI                         0.0.94.39.24.255    (2)
            object[] oVector = (object[])oResult;
            int nData = oVector.Length;
            if (sr.InternalInfo.Network.ComunicazioniGdM == null)
                sr.InternalInfo.Network.ComunicazioniGdM = new List<PushMessage>(nData);
            if (nData == 0)
                return false;
            foreach (object[] item in oVector)
            {
                PushMessage tmp = new PushMessage();
                tmp.UtcTimestamp = UnixTimeStampToUtcDateTime((UInt32)item[0]);        //UTC, andrebbe convertito in RemoteTime (del GW) ma è più comodo lasciare l'UTC per i confronti con i Timestamp dei Device
                tmp.IDTLT = MacAddress.ConvertFromMACWithUNITS((byte[])item[1]);
                tmp.Payload = (byte[])item[2];
                tmp.Info169 = new RadioInfo();
                object[] oVVector = (object[])item[3];
                tmp.Info169.Status = (byte)oVVector[0];
                tmp.Info169.ConfWord = (UInt16)oVVector[1];
                tmp.Info169.RSSI = (byte)item[4];
                tmp.Collector = sr.IDTLT;
                sr.InternalInfo.Network.ComunicazioniGdM.Add(tmp);
            }
            return true;
        }
        //DlmsObjectId.AdditionalReadoutProfile7
        protected bool Store_AdditionalReadoutProfile7(IStrategyResult sr, object oResult)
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
            object[] oVector = (object[])oResult;
            LoggerManager.Debug("ID {0} - The RESPONSE_QUEUE contains {1} element(s)", sr.IDTLT, oVector.Length);
            if (oVector.Length == 0)
                return false;

            sr.InternalInfo.Network.EsitiComandiGdM = new List<CommandResponseMessage>(oVector.Length);
            foreach (object[] item in oVector)
            {
                CommandResponseMessage tmp = new CommandResponseMessage();
                tmp.UtcTimestamp = UnixTimeStampToUtcDateTime((UInt32)item[0]);        //UTC, andrebbe convertito in RemoteTime (del GW) ma è più comodo lasciare l'UTC per i confronti con i Timestamp dei Device
                //tmp.MACAddress = AnagraficaMeter.GetOrAdd((byte[])item[1]);
                tmp.IDTLT = MacAddress.ConvertFromMACWithUNITS((byte[])item[1]);
                UInt32 RequestIdentifier = (UInt32)item[2];

                //Per evitare rallentamenti dovuti all'accesso al DB salvo il 'RequestIdentifier' nel 'FC' per poi riusarlo in fase di PP
                tmp.FC = (int)RequestIdentifier;

                switch ((byte)item[3])
                {
                    case 1:     //SUCCESS
                        tmp.ResponseStatus = StatoComando.Ok;
                        tmp.Payload = (byte[])item[4];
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
                        LoggerManager.Error("ID {sr.IDTLT} - Response status value of {(byte)item[3]} is undefined");
                        tmp.ResponseStatus = StatoComando.Ko;
                        tmp.Payload = Encoding.ASCII.GetBytes($"Response status value of {(byte)item[3]} is undefined");
                        break;
                        //continue; Meglio proseguire
                }
                //tmp.Payload = (byte[])item[4];    <-- Capita che il Metergate reinserisca qui il comando inviato facendo fallire la decodifica, meglio lasciare vuoto
                tmp.Info169 = new RadioInfo();
                object[] oVVector = (object[])item[5];
                tmp.Info169.Status = (byte)oVVector[0];
                tmp.Info169.ConfWord = (UInt16)oVVector[1];
                tmp.Info169.RSSI = (byte)item[6];
                tmp.Collector = sr.IDTLT;
                LoggerManager.Debug("ID {0} - Adding to EsitiComandiGdM: UtcTimestamp {1} - LDN {2} - Id {3:X8} - ResponseStatus {4}", sr.IDTLT, tmp.UtcTimestamp, tmp.IDTLT, (uint)tmp.FC, tmp.ResponseStatus);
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

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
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
            object[] oVector = (object[])oResult;
            if (oVector.Length == 0)    //Numero di detection
                return new List<INetworkDetections>();
            List<INetworkDetections> result = new List<INetworkDetections>(oVector.Length);
            foreach (object detection in oVector)
            {
                INetworkDetections tmp = ExtractDetectionValues((object[])detection, FSA);
                if (IsNetworkDetectionValid(tmp))
                    result.Add(tmp);
            }
            return result;
        }

        private static INetworkDetections ExtractDetectionValues(object[] oVector, FSAType FSA)
        {
            if (oVector == null || oVector.Length != 7)
            {
                LoggerManager.Error("Invalid length for Network Detection");
                return null;
            }
            INetworkDetections tmp = SacApplication.Current.GetNetworkDetections();
            //0 -> UNIX Time (Ultimo timestamp rilevato) 0-0:1.1.0.255
            tmp.LastDetection = UnixTimeStampToUtcDateTime((UInt32)oVector[0]);  //Questa è l'ora UTC
            //1 -> PM1 first detected UNIX Time 0-0:94.39.36.255
            tmp.FirstDetection = UnixTimeStampToUtcDateTime((UInt32)oVector[1]); //Questa è l'ora UTC
            //2 -> PM1 Peer MAC Address 0-1:25.2.0.255
            //tmp.mID = new MacAddress((byte[])oVector[2]);
            tmp.mID = AnagraficaMeter.GetOrAdd((byte[])oVector[2]);
            if ((tmp.mID.Indirizzo[1] & 0x80) != 0)
            {
                LoggerManager.Warn("Wrong bit set for MAC_Address, detection rejected: {0} [{1}] at {2} UTC", tmp.mID, tmp.mID.AsIDTLT, tmp.LastDetection);
                return null;
                //LoggerManager.Warn("Wrong bit set for MAC_Address, forced a reset to continue");
                //tmp.mID.Indirizzo[1] &= 0x7F;
            }
            //3 -> PM1 RSSI Statistics 0-0:94.39.35.255
            object[] oCanali = (object[])oVector[3];

            //Prendo il primo elemento dell'array con contatore non nullo
            object[] rssi_statistics = (object[])oCanali.FirstOrDefault(t => t != null && (UInt32)((object[])t)[0] != 0);
            if (rssi_statistics != null)
            {
                tmp.RSSICNT = (UInt32)rssi_statistics[0];
                tmp.RSSIMIN = (byte)rssi_statistics[1];
                tmp.RSSIMAX = (byte)rssi_statistics[2];
                tmp.RSSIAVG = (byte)rssi_statistics[3];
            }
            else
            {
                LoggerManager.Warn("No RSSI statistics for device {0} (LDN: {1})", tmp.mID, tmp.mID.AsIDTLT);
                return null;
            }

            //Normalizzazione dei livelli
            tmp.RSSIMIN /= 63.0; //Volendo convertire in dBm: RSSI * 2 - 130
            tmp.RSSIMAX /= 63.0;
            tmp.RSSIAVG /= 63.0;
            //4 -> PM1 DataLink Frame Information 0-0:94.39.23.255
            if (oVector[4] != null)
            {
                object[] oVVector = (object[])oVector[4];
                tmp.STATW = (byte)oVVector[0];
                tmp.CFGW = (UInt16)oVVector[1];
            }
            //5 -> PM1 Detected Transmission Frequency Offset 0-0:94.39.34.255
            if (oVector[5] != null)
                tmp.RFOF = (Int32)oVector[5];
            //6 -> Detected Entry Status 0-0:94.39.38.255
            if (oVector[6] != null)
                tmp.DES = (byte)oVector[6];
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
            //    LoggerManager.Warn($"Invalid Detection for {0} [{1}] RSSI: AVG unsupported value (rebuilt)", detect.mID.AsIDTLT, detect.mID);
            //    detect.RSSIAVG = (detect.RSSIMAX + detect.RSSIMIN) / 2;
            //}
            //if (detect.RSSIMAX < detect.RSSIMIN)
            //{
            //    LoggerManager.Warn("Invalid Detection for {0} [{1}] RSSI: MIN MAX swapped", detect.mID.AsIDTLT, detect.mID);
            //    double tmp = detect.RSSIMAX;
            //    detect.RSSIMAX = detect.RSSIMIN;
            //    detect.RSSIMIN = tmp;
            //}
            //if (detect.RSSIAVG < detect.RSSIMIN)
            //{
            //    LoggerManager.Warn("Invalid Detection for {0} [{1}] RSSI: AVG < MIN", detect.mID.AsIDTLT, detect.mID);
            //    detect.RSSIAVG = (detect.RSSIMIN + detect.RSSIMAX) / 2;
            //}
            //if (detect.RSSIAVG > detect.RSSIMAX)
            //{
            //    LoggerManager.Warn("Invalid Detection for {0} [{1}] RSSI: AVG > MAX", detect.mID.AsIDTLT, detect.mID);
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
