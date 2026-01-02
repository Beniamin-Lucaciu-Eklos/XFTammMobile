using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;

namespace SACObjects.Communications.DataManagers
{

    public static class MyExtensionsForActaris
    {
        public static XmlNode CreateOctectStringNode(this XmlDocument xmlDoc, string Value = null)
        {
            XmlAttribute emptyValue = xmlDoc.CreateAttribute("Value");
            XmlNode emptyOctetString = xmlDoc.CreateElement("OctetString");
            emptyOctetString.Attributes.Append(emptyValue);
            if (Value != null)
                emptyOctetString.Attributes["Value"].Value = Value;
            return emptyOctetString;
        }

        public static XmlNode CreateBitStringNode(this XmlDocument xmlDoc, string Value=null)
        {
            XmlAttribute emptyValue = xmlDoc.CreateAttribute("Value");
            XmlNode emptyBitString = xmlDoc.CreateElement("BitString");
            emptyBitString.Attributes.Append(emptyValue);
            if (Value!=null)
                emptyBitString.Attributes["Value"].Value = Value;
            return emptyBitString;
        }
    }

    public class Dlms_Actaris_DataManager : Dlms_DataManager
    {
        readonly DlmsProfileElement ActarisQuarterProfileElement = new DlmsProfileElement(DataHelper.Period.QuarterHour, DlmsObjectId.LoadProfilePeriod15_ACTARIS, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,         DlmsDataType.BitString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.EP_15,            OutType.EP_15,        DlmsDataType.Long),
                    new CapturedEntityDescriptor(OutType.EQInd_15,         OutType.EQInd_15,     DlmsDataType.Long),
                    new CapturedEntityDescriptor(OutType.EQexpCap_15,      OutType.EQexpCap_15,  DlmsDataType.Long),
                    new CapturedEntityDescriptor(OutType.EPexp_15,         OutType.EPexp_15,     DlmsDataType.Long),
                    new CapturedEntityDescriptor(OutType.EQCap_15,         OutType.EQCap_15,     DlmsDataType.Long),
                    new CapturedEntityDescriptor(OutType.EQexpInd_15,      OutType.EQexpInd_15,  DlmsDataType.Long),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.None,             OutType.None,         DlmsDataType.OctetString),
                });
        readonly DateTime DTI;

        public Dlms_Actaris_DataManager(TimeZoneHelper.Zone Zona, DateTime dti)
            : base()
        {
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, Zona, true);    //Mezzanotte
            ActualLogSources.Insert(DlmsObjectId.EventLog1_ACTARIS, LogSource.standard);
            ActualDBases.Add(ActarisQuarterProfileElement);
            base.validity_for_missing_values = ValidityCheck.Ok;
            DTI = dti;
        }

        public bool IsDemand { get; set; }

        // L'actaris sl7000 ritorna un xml non utilizzabile dal meccanismo del datamanager, quindi questa funzione esegue una normalizzazione dell'xml
        protected override void FilterXmlPostProcessUnit(ref DlmsProfileElement elemento, ref XmlDocument docXmlResponse)
        {
            if (elemento.Obis == DlmsObjectId.LoadProfilePeriod15_ACTARIS)
            {
                XmlDataModificationRecordingPeriod1(ref docXmlResponse);
            }
            SetCorrectScaler(elemento);
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            object[] oArrayObject = (object[])oResult;
            byte[] bVF = new byte[2];
            bVF[0] = (byte)oArrayObject[0];
            bVF[1] = (byte)oArrayObject[1];
            return Store_VF_asDottedNumbers(sr, bVF, objId);
        }

    
        /// <summary>
        /// Traslazione dell'orario al quarto d'ora successivo (es. 11:13:25  -> 11:15:00;  11:15:00  -> 11:30:00)
        /// </summary>
        /// <param name="Dt"></param>
        /// <returns></returns>
        private DateTime TraslaAlQuartoSuccessivo(DateTime Dt)
        {
            int Seconds = (Dt.Minute % 15) * 60 + Dt.Second;
            int SecondiAlSuccessivoQuarto = 900 - Seconds;
            if (SecondiAlSuccessivoQuarto == 0)
                Dt = Dt.AddMinutes(15);
            else
                Dt = Dt.AddSeconds(SecondiAlSuccessivoQuarto);
            return Dt;
        }

        /// <summary>
        /// Gestione nel caso sia popolato il primo timestamp 
        /// </summary>
        /// <param name="Node"></param>
        /// <returns></returns>
        private DateTime First(XmlNode Node, ref DateTime DataRiferimento)
        {
            //Se primo timestamp con data è il primo campione della giornata, lo traslo al quarto d’ora successivo
            //Se primo timestamp ma senza data può essere un set del clock, un power up o un cambio ora legale
            //   - power up e set clock traslo al quarto d’ora successivo
            //   - FFFFFFFFFF030000FFFFFFFF traslo alle 03:15
            //   - FFFFFFFFFF020000FFFFFFFF traslo alle 02:15(torno indietro, saranno messi in coda)
            XmlNode DataLettura = Node.SelectSingleNode("OctetString");
            DateTime? dt = ExtractDateTime(DataLettura);
            if (dt != null)
            {
                //Primo campione con data, va traslato al quarto d'ora successivo
                DataRiferimento = dt.Value.Date;
                return TraslaAlQuartoSuccessivo(dt.Value);
            }
            //Power up o set del clock o cambio ora legale
            if (DataRiferimento != DateTime.MinValue)
            {
                DateTime? res = ExtractDateTime(DataLettura, DataRiferimento);
                if (res != null)
                    return TraslaAlQuartoSuccessivo(res.Value);
                else
                {
                    //Errore, data non valida
                    throw new FormatException("[First] Error extracting data");
                }

            }
            //Non dovrebbe mai capitare di arrivare qua
            throw new Exception("[First] Error extracting ref data");

        }

        /// <summary>
        /// Gestione nel caso sia popolato il secondo timestamp 
        /// </summary>
        /// <param name="Node"></param>
        /// <returns></returns>
        private DateTime Second(XmlNode Node, DateTime DataRiferimento)
        {
            //  Se secondo timestamp FFFFFFFFFF030000FFFFFFFF rimane 03:00
            //  Se secondo timestamp  FFFFFFFFFF020000FFFFFFFF diventa le 03:00
            //  Se secondo timestamp e è un power up o set clock traslo al quarto d’ora successivo

            if (DataRiferimento == DateTime.MinValue)
            {
                //Errore
                throw new Exception("[Second] DataRiferimento can't be MinValue");
            }
            XmlNode DataLettura = Node.SelectSingleNode("OctetString");
            string cosemString = DataLettura.Attributes["Value"].Value;

            //I due seguenti casi sono validi solo nei giorni di inizio e fine ora legale. Però è altamente improbabile che un set del clock
            //o un power down avvenga ESATTAMENTE alle 03:00:00 o 02:00:00 quindi ometto il controllo sul giorno. Rischio calcolato
            if (cosemString.StartsWith("FFFFFFFFFF030000"))   //Fine ora legale         
                return DataRiferimento.AddHours(3);
            if (cosemString.StartsWith("FFFFFFFFFF020000"))  //Inizio ora legale
                return DataRiferimento.AddHours(2);

            DateTime? res = ExtractDateTime(DataLettura, DataRiferimento);
            if (res != null)
                return TraslaAlQuartoSuccessivo(res.Value);
            else
            {
                //Errore, data non valida
                throw new FormatException("[Second] Error extracting data");
            }
        }

        /// <summary>
        /// Gestione nel caso sia popolato il terzo e quarto timestamp 
        /// </summary>
        /// <param name="Node"></param>
        /// <returns></returns>
        private DateTime ThirdFourth(XmlNode Node, DateTime DataRiferimento)
        {
            //	Se terzo e quarto timestamp traslo al quarto d’ora successivo il quarto timestamp.
            //	Potrei generare dei campioni in più perché il set del clock è tornato indietro oltre il quarto d’ora.
            //	In seguito dovrò sommare i campioni con lo stesso timestamp distinguendo quelli doppi per cambio ora legale

            if (DataRiferimento == DateTime.MinValue)
            {
                //Errore, sarebbe meglio lanciare eccezione
                return DateTime.MinValue;
            }
            XmlNode DataLettura = Node.SelectSingleNode("OctetString");
            DateTime? res = ExtractDateTime(DataLettura, DataRiferimento);
            if (res != null)
                return TraslaAlQuartoSuccessivo(res.Value);
            else
            {
                //Errore, data non valida, sarebbe meglio lanciare eccezione
                throw new FormatException("[ThirdFourth] Error extracting data");
            }
        }

        /// <summary>
        /// Trasforma l'XML Actaris in un formato compatibile con l'estrazione automatica dei DLMS
        /// </summary>
        /// <param name="xmlDocResponse"></param>
        protected void XmlDataModificationRecordingPeriod1(ref XmlDocument xmlDocResponse)
        {
            DateTime DataRiferimento = DateTime.MinValue;
            DateTime ProgressiveTime = DateTime.MinValue;

            XmlNodeList nodeList = xmlDocResponse.SelectNodes("//Data/Array/Structure");
            if (nodeList == null || nodeList.Count == 0)
                return;

            XmlNode Empty = xmlDocResponse.CreateOctectStringNode();


            foreach (XmlNode structure in nodeList)
            {
                XmlNode firstChild = structure.FirstChild;
                XmlNode secondChild = firstChild.NextSibling;
                XmlNode thirdChild = secondChild.NextSibling;
                XmlNode fourthChild = thirdChild.NextSibling;

                if (firstChild.SelectSingleNode("OctetString") != null)
                {
                    ProgressiveTime = First(firstChild, ref DataRiferimento);
                    
                    XmlNode dataLettura = xmlDocResponse.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                    XmlNode Status = firstChild.SelectSingleNode("BitString");                    
                    Replace(structure, dataLettura, Status, Empty);

                }
                else if (secondChild.SelectSingleNode("OctetString") != null)
                {
                    ProgressiveTime = Second(secondChild, DataRiferimento);
                    XmlNode dataLettura = xmlDocResponse.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                    XmlNode Status = secondChild.SelectSingleNode("BitString");
                    Replace(structure, dataLettura, Status, Empty);

                }
                else if ((thirdChild.SelectSingleNode("OctetString") != null) && (fourthChild.SelectSingleNode("OctetString") != null))
                {
                    ProgressiveTime = ThirdFourth(fourthChild, DataRiferimento);
                    XmlNode dataLettura = xmlDocResponse.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                    XmlNode Status = fourthChild.SelectSingleNode("BitString");
                    Replace(structure, dataLettura, Status, Empty);
                }
                else
                {
                    //Nessun timestamp, lo ricavo da quello precedente + 15
                    if (ProgressiveTime != DateTime.MinValue)
                    {
                        ProgressiveTime = ProgressiveTime.AddMinutes(15);
                        XmlNode dataLettura = xmlDocResponse.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                        XmlNode Status = xmlDocResponse.CreateBitStringNode("000000");
                        Replace(structure, dataLettura, Status, Empty);
                    }
                    else
                    { //Non era presente nessun timestamp di inizio giornata per cui non si può continuare
                        throw new Exception("[XmlDataModificationRecordingPeriod1] Error building normalize date for missing ProgressiveTime");
                    }
                }
            }

            //Il set del clock potrebbe aver generato dei campioni in più se avvenuto a cavallo di 2 quarti d'ora con spostamento delle lancette indietro.
            //I campioni con stesso timestamp verranno sommati in seguito tranne se appartengono ai campioni 2:15 2:30 2:45 e 3:00 del
            //giorno di fine ora legale perchè già previsti e spostati in fondo alla trace
        }


        /// <summary>
        /// Sostituisce i primi 4 nodi della struttura dell'XML Actaris con i 4 della struttura standard (Timestamp + status + null + null)
        /// </summary>
        /// <param name="Structure"></param>
        /// <param name="dataLettura"></param>
        /// <param name="Status"></param>
        /// <param name="emptyOctetString"></param>
        /// <returns></returns>
        private bool Replace(XmlNode Structure, XmlNode dataLettura, XmlNode Status, XmlNode emptyOctetString)
        {
            //Sostituisco al primo e secondo posto la data e lo status, al terzo e al quarto metto null
            Structure.ReplaceChild(dataLettura, Structure.FirstChild);
            Structure.ReplaceChild(Status, Structure.ChildNodes[1]);

            foreach (XmlNode subStructure in Structure.SelectNodes("Structure"))
            {
                Structure.ReplaceChild(emptyOctetString.Clone(), subStructure);
            }
            // anche tutti i nulldata
            foreach (XmlNode nullData in Structure.SelectNodes("NullData"))
            {
                Structure.ReplaceChild(emptyOctetString.Clone(), nullData);
            }
            return true;
        }

             
        protected DateTime? ExtractDateTime(XmlNode nodeData, DateTime? date = null)
        {
            string cosemString = nodeData.Attributes["Value"].Value;
            int iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo;

            if (int.TryParse(cosemString.Substring(0, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iAnno) &&
                int.TryParse(cosemString.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iMese) &&
                int.TryParse(cosemString.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iGiorno) &&
                int.TryParse(cosemString.Substring(10, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iOra) &&
                int.TryParse(cosemString.Substring(12, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iMinuto) &&
                int.TryParse(cosemString.Substring(14, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iSecondo))
            {
                if (iOra == 0xFF)
                    iOra = 0;
                if (iMinuto == 0xFF)
                    iMinuto = 0;
                if (iSecondo == 0xFF)
                    iSecondo = 0;

                if (date != null && (iAnno == 0xFFFF || iMese == 0xFF || iGiorno == 0xFF))
                {
                    iAnno = date.Value.Year;
                    iMese = date.Value.Month;
                    iGiorno = date.Value.Day;
                }

                if (CalendarHelper.IsAValidDate(iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo))
                {
                    return new DateTime(iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo);
                }
            }
            return null;
        }


        /// <summary>
        /// Recupera i dati registrati al momento del giorno di inizio DST
        /// </summary>
        /// <param name="dt_D">Timestamp del Device</param>
        /// <returns>Timestamp Remoto</returns>
        protected override DateTime TimeConversionError(DateTime dt_D)
        {
            //Se la data è inesistente è il campione delle ore 2 con valori validi 
            if (!BaseTime.Device.IsInvalidTime(dt_D))
                return DateTime.MinValue;
            dt_D += TimeSpan.FromHours(1);
            DateTime dt_R = BaseTime.ConvertDeviceToRemoteTime(dt_D);
            return dt_R - TimeSpan.FromHours(1);
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            if (obisId == DlmsObjectId.LoadProfilePeriod15_ACTARIS)
                return CheckValidita15_ACTARIS(status);

            return base.CheckRecordValidity(obisId, status);
        }

        protected ValidityCheck CheckValidita15_ACTARIS(byte[] status)
        {
            //LP_START_MEASURMENT_STATUS_BIT             0x1
            //LP_POWER_FAILURE_STATUS_BIT                0x2
            //LP_CLOCK_SETTING_STATUS_BIT                0x4
            //LP_EXT_CLOCK_SYNC_STATUS_BIT               0x8
            //LP_DST_STATUS_BIT                          0x10
            //LP_WDR_STATUS_BIT                          0x20

            if ((status[0] & 0x20) != 0)  //WDR_STATUS_BIT
                return ValidityCheck.Invalid;  //( da mail di Jorge: A watchdog is a major failure, and it should never occur, so if it occurs the values must be analyzed to decide if they are correct.)

            // Se decidiamo di introdurre dei flag che indicano
            // il power down è qui che vanno messi.

            //if ((status[0] & 0x04) != 0)  //CLOCK_SETTING_STATUS_BIT
            //    return ValidityCheck.Invalid;  

            return ValidityCheck.Ok;
        }

        /// <summary>
        /// Trasforma il formato dei Timestamp nel caso in cui non sia standard  
        /// </summary>
        /// <param name="nodeArrayOfStructures"></param>
        /// <returns></returns>
        protected override bool FixTimeStamp(XmlNodeList nodeArrayOfStructures)
        {
            DateTime? UltimaDataNota = null;

            for (int i = nodeArrayOfStructures.Count - 1; i >= 0; i--)
            {
                XmlNode dataLettura = nodeArrayOfStructures[i].LastChild;
                DateTime? dt = ExtractDateTime(dataLettura, UltimaDataNota);  // se non c'è FF nei campi data allora dt è la data nuova
                if (dt != null) // i primi eventi potrebbero non avere una data di riferimento e quindi si butteranno (la data rimane FFFFF...)
                {
                    ClockValue cv = new ClockValue();
                    cv.When = dt.Value;
                    cv.Gmt = BaseTime.RemoteTMZ;
                    cv.IsLegal = BaseTime.IsRemoteDst(dt.Value);
                    dataLettura.Attributes["Value"].Value = Dlms_DataManager.DateTimeToCosemString(cv);
                    if (UltimaDataNota != null)
                    {
                        if (UltimaDataNota.Value.DayOfYear != dt.Value.DayOfYear)
                            UltimaDataNota = dt;
                    }
                    else
                        UltimaDataNota = dt;
                }
            }
            return true;
        }

        /// <summary>
        /// Se il timestamp è maggiore dell'ora attuale significa che è la curva del giorno attuale chiesta con comando
        /// </summary>
        /// <param name="Grandezza"></param>
        /// <param name="Timestamp"></param>
        /// <param name="DTNow"></param>
        /// <returns></returns>
        protected override MeasureDescriptor InsertMeasure(OutType Grandezza, OutType GrandezzaTM, DateTime Timestamp, DateTime DTNow)
        {
            ValidityCheck Val = (GrandezzaTM == OutType.DFA) ? ValidityCheck.Null : validity_for_missing_values;
            if (Timestamp > DTNow)
                Val = ValidityCheck.Null;
            return new MeasureDescriptor() { Check = Val, Grandezza = Grandezza, Timestamp_R = Timestamp };
        }

        protected override void AcquireMeasures(IEnumerable<MeasureDescriptor> news)
        {
            MeasuresContainer.AddRange(news);
        }

        protected override void ReadingsAggregation(IStrategyResult sr)
        {
            //Se il meter è programmato per spedire i consumi (in Wh) e non la media dei W devo moltiplicare
            //il valore per 4 per uniformarlo agli altri GME

            if (IsDemand)
            {
                foreach (var item in MeasuresContainer.Where(lettura => IsTraceSample(lettura)))
                {
                    item.Valore *= 4;
                }
            }
            base.ReadingsAggregation(sr);

        }

        protected override int Compensate(int delta)
        {
            return delta - 1;
        }

        protected override void Insert(MeasureDescriptor item, MeterTrace mt, int n)
        {
            mt.Check[n] = (mt.Check[n] == ValidityCheck.Invalid) ? ValidityCheck.Invalid : item.Check;
            mt.Values[n] += item.Valore;
        }

        public override bool ForceMerge(DateTime dt)
        {
            return (dt.Date == DTI.Date);
        }

        public class EventLog_Actaris : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public byte IdEvent { get; set; }
            public ulong Counter { get; set; }
            public byte Param { get; set; }

        }

        protected override EventLog ExtractEventLogFromXmlNode(XmlNode nodeStructure)
        {
            EventLog_Actaris eventLog = new EventLog_Actaris();
            try
            {
                XmlNodeList xmlOctetStringList = nodeStructure.SelectNodes("OctetString/@Value");
                string DataStamp = xmlOctetStringList[0].Value;
                if (DataStamp.Substring(1, 1) == "F")
                    return null;
                eventLog.DateTime = CosemOctetStringToDateTime(DataStamp);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);

                xmlOctetStringList = nodeStructure.SelectNodes("Structure/Unsigned/@Value");
                eventLog.IdEvent = CosemHexStringToByte(xmlOctetStringList[0].Value);
                eventLog.Param = CosemHexStringToByte(xmlOctetStringList[1].Value);

                eventLog.Counter = CosemHexStringToUlong(nodeStructure.SelectSingleNode("LongUnsigned/@Value").Value);
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: {0}", ex.Message, ex);
                return null;
            }
            return eventLog;
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            DeviceEventInfoV1 item = DeviceEventsMapper.GetInfo(Costruttore.ACTARIS, eventLog.IdEvent, MdmDeviceEventQueue.NonMetrological);
            
            MeterEvent meterEvent = FillEventShared(item, eventLog, lme, logSrc);
          
            meterEvent.ProgressivoEvento =(uint) (eventLog as EventLog_Actaris).Counter; 
            meterEvent.InfoAggiuntive1 = "Param = " + (eventLog as EventLog_Actaris).Param.ToString("X2");
           
            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent?
                return false;

            lme.Add(meterEvent);
            return true;
        }


       

        protected string GetEventDescription(int iEventId)
        {
            switch (iEventId)
            {
                //Valori presi dal manuale

                case 0:
                    return "PERIODICAL_EOI";
                case 1:
                    return "ASYNCHRONOUS_EOI";
                case 2:
                    return "PERIODICAL_EOB";
                case 3:
                    return "PROGRAMMED_EOB";
                case 4:
                    return "ASYNCHRONOUS_EOB";
                case 5:
                    return "INDEX_DPM";
                case 6:
                    return "RESTORE_INTERNAL_INDEX";
                case 7:
                    return "INDEX_CI";
                case 8:
                    return "DAY_PROFILE_CL";
                case 9:
                    return "RESTORE_INTERNAL_DAY_PROFILE";
                case 10:
                    return "DAY_PROFILE_CI";
                case 11:
                    return "SEASON_SM";
                case 12:
                    return "RESTORE_INTERNAL_SEASON";
                case 13:
                    return "SEASON_CI";
                case 14:
                    return "DST_WITH_SEASON";
                case 15:
                    return "EXTERNAL_SYNCHRO_AND_DST_WITH_SEASON";
                case 16:
                    return "ENTER_DOWNLOAD_MODE";
                case 17:
                    return "NOT_USED";
                case 18:
                    return "ASSOCIATION_LN_PROGRAMMING";
                case 19:
                    return "DATA_PUSH_ACTIVATION";
                case 20:
                    return "SAVE_MANUFACTURER_PARAMETERS";
                case 21:
                    return "RESET_TER";
                case 22:
                    return "CLEAR_ONE_NON_FATAL_ALARM";
                case 23:
                    return "NON_FATAL_ALARM_APPEARANCE";
                case 24:
                    return "NON_FATAL_ALARM_DISAPPEARANCE";
                case 25:
                    return "FATAL_ALARM_APPEARANCE";
                case 26:
                    return "PARAMETERS_SAVING";
                case 27:
                    return "CLEAR_NON_FATAL_ALARMS";
                case 28:
                    return "CLEAR_FATAL_ALARMS";
                case 29:
                    return "INTERNAL_CLOCK_SYNCHRO";
                case 30:
                    return "EXTERNAL_CLOCK_SYNCHRO";
                case 31:
                    return "EV_EVENT_CLOCK_SETTING";
                case 32:
                    return "EXTERNAL_SYNCHRO_AND_DST_WITHOUT_SEASON";
                case 33:
                    return "DST_WITHOUT_SEASON";
                case 34:
                    return "AC_FAIL_APPEARANCE";
                case 35:
                    return "AC_FAIL_DISAPPEARANCE";
                case 36:
                    return "PWR_FAIL_APPEARANCE";
                case 37:
                    return "POWER_UP";
                case 38:
                    return "PROGRAMMING_CM";
                case 39:
                    return "PROGRAMMING_DI";
                case 40:
                    return "CANCEL_PROGRAMMING_DI";
                case 41:
                    return "RESET_MEASUREMENT_DATA";
                case 42:
                    return "START_MEASUREMENT";
                case 43:
                    return "STOP_MEASUREMENT";
                case 44:
                    return "START_TRIGGERED_TESTS";
                case 45:
                    return "STOP_TRIGGERED_TESTS";
                case 46:
                    return "END_OF_CURRENT_DATA_SAVING";
                case 47:
                    return "LOAD_PROFILE_RESET";
                case 48:
                    return "PASSWORD_RESTORATION";
                case 49:
                    return "INDEX_CLOCK_LOSS";
                case 50:
                    return "SUCCESSFUL_COMMUNICATION";
                case 51:
                    return "COMMUNICATION_WITH_CONTRACT";
                case 52:
                    return "PROGRAMMING_CM2";
                case 53:
                    return "THD_DEFECT";
                case 54:
                    return "START_WAVE_FORM";
                case 55:
                    return "MANUFACTURER_ALARM_APPEARANCE";
                case 56:
                    return "CLEAR_MANUFACTURER_ALARMS";
                case 57:
                    return "TRACE_UFER";
                case 58:
                    return "INDEX_PARAMETER";
                case 59:
                    return "TEST_WATCHDOG";
                case 60:
                    return "HW_RESET_NOT_PERFORMED_CAUSE_INHIBITION";
                case 61:
                    return "SERIAL_FLASH_ACTIONS";
                case 62:
                    return "RESET_DIPS_NUMBER";
                case 63:
                    return "RTC_FREQUENCY_TEST_OUTPUT";
                case 64:
                    return "END_OF_CURRENT_DATA_RESTORING";
                case 65:
                    return "TEST_MODE";
                case 255:
                    return "Undefined";
                default:
                    return "[UNKNOWN EVENT]";
            }
        }

    }
}
