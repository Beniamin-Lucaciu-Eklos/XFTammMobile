using SACObjects.Abstractions;
using SharedDataStore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{

    public static class MyExtensionsForActarisTnv
    {
        //////public static XmlNode CreateOctectStringNode(this XmlDocument xmlDoc, string Value = null)
        //////{
        //////    XmlAttribute emptyValue = xmlDoc.CreateAttribute("Value");
        //////    XmlNode emptyOctetString = xmlDoc.CreateElement("OctetString");
        //////    emptyOctetString.Attributes.Append(emptyValue);
        //////    if (Value != null)
        //////        emptyOctetString.Attributes["Value"].Value = Value;
        //////    return emptyOctetString;
        //////}

        public static DlmsValueAndType CreateOctectStringNode(string value = null)
        {
            object ObjValue = null;
            if (value != null)
            {
                byte[] Value = StringByteHelper.StringToByteArray(value);
                ObjValue = Value;
            }

            return new DlmsValueAndType(DlmsDataType.OctetString, ObjValue);
        }

        public static DlmsValueAndType CreateBitStringNode(string value = null)
        {
            object ObjValue = null;
            if (value != null)
            {
                BitArray Value = BitArrayHelper.StringToBitArray(value);
                ObjValue = Value;
            }

            return new DlmsValueAndType(DlmsDataType.BitString, ObjValue);
        }
    }

    public class DlmsActarisDataManagerTnv : DlmsDataManagerTnv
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

        public bool IsDemand { get; set; }

        public DlmsActarisDataManagerTnv(TimeZoneHelper.Zone Zona, DateTime dti)
            : base()
        {
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, Zona, true);    //Mezzanotte
            ActualLogSources.Insert(DlmsObjectId.EventLog1_ACTARIS, LogSource.standard);
            ActualDBases.Add(ActarisQuarterProfileElement);
            base.validity_for_missing_values = ValidityCheck.Ok;
            DTI = dti;
        }

        // L'actaris sl7000 ritorna un xml non utilizzabile dal meccanismo del datamanager, quindi questa funzione esegue una normalizzazione dell'xml
        protected override void FilterPostProcessUnit(ref DlmsProfileElement elemento, DlmsReceivedData dlmsReceivedData)
        {
            if (elemento.Obis == DlmsObjectId.LoadProfilePeriod15_ACTARIS)
            {
                DataModificationRecordingPeriod15(dlmsReceivedData.dlmsValueAndType);
            }
            SetCorrectScaler(elemento);
        }


        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            DlmsValueAndType[] oArrayObject = (DlmsValueAndType[])oResult;
            byte[] bVF = new byte[2];
            bVF[0] = (byte)oArrayObject[0].value;
            bVF[1] = (byte)oArrayObject[1].value;
            return StoreVFDottedNumbers(sr, bVF, objId);
        }


        /// <summary>
        /// Ritorna un DateTime traslato al quarto d'ora successivo (es. 11:13:25  -> 11:15:00;  11:15:00  -> 11:30:00)
        /// </summary>
        /// <param name="Dt">DateTime da traslare</param>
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

        /// Gestione nel caso sia popolato il primo timestamp 
        private DateTime First(DlmsValueAndType Nodes, ref DateTime DataRiferimento)
        {
            //Se primo timestamp con data è il primo campione della giornata, lo traslo al quarto d’ora successivo
            //Se primo timestamp ma senza data può essere un set del clock, un power up o un cambio ora legale
            //   - power up e set clock traslo al quarto d’ora successivo
            //   - FFFFFFFFFF030000FFFFFFFF traslo alle 03:15
            //   - FFFFFFFFFF020000FFFFFFFF traslo alle 02:15(torno indietro, saranno messi in coda)
            DlmsValueAndType DataLetturaNode = Nodes.SelectSingleNode(DlmsDataType.OctetString);
            byte[] DataLettura = (byte[])DataLetturaNode.value;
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
                    throw new FormatException("[First]: Error extracting data");
                }

            }
            //Non dovrebbe mai capitare di arrivare qua
            throw new FormatException("[First]: Error extracting ref data");
        }

        /// <summary>
        /// Gestione nel caso sia popolato il secondo timestamp 
        /// </summary>
        /// <param name="Node"></param>
        /// <returns></returns>
        private DateTime Second(DlmsValueAndType Nodes, DateTime DataRiferimento)
        {
            //  Se secondo timestamp FFFFFFFFFF030000FFFFFFFF rimane 03:00
            //  Se secondo timestamp  FFFFFFFFFF020000FFFFFFFF diventa le 03:00
            //  Se secondo timestamp e è un power up o set clock traslo al quarto d’ora successivo

            if (DataRiferimento == DateTime.MinValue)
            {
                //Errore
                throw new ArgumentOutOfRangeException("DataRiferimento", "[Second]: DataRiferimento can't be MinValue");
            }
            DlmsValueAndType DataLetturaNode = Nodes.SelectSingleNode(DlmsDataType.OctetString);
            byte[] DataLettura = (byte[])DataLetturaNode.value;
            string CosemString = StringByteHelper.ByteArrayToString(DataLettura);

            //I due seguenti casi sono validi solo nei giorni di inizio e fine ora legale. Però è altamente improbabile che un set del clock
            //o un power down avvenga ESATTAMENTE alle 03:00:00 o 02:00:00 quindi ometto il controllo sul giorno. Rischio calcolato
            if (CosemString.StartsWith("FFFFFFFFFF030000"))   //Fine ora legale         
                return DataRiferimento.AddHours(3);
            if (CosemString.StartsWith("FFFFFFFFFF020000"))  //Inizio ora legale
                return DataRiferimento.AddHours(2);

            DateTime? res = ExtractDateTime(DataLettura, DataRiferimento);
            if (res != null)
                return TraslaAlQuartoSuccessivo(res.Value);
            else
            {
                //Errore, data non valida
                throw new FormatException("[Second]: Error extracting data");
            }
        }

        /// <summary>
        /// Gestione nel caso sia popolato il terzo e quarto timestamp 
        /// </summary>
        /// <param name="Node"></param>
        /// <returns></returns>
        private DateTime ThirdFourth(DlmsValueAndType Nodes, DateTime DataRiferimento)
        {
            //	Se terzo e quarto timestamp traslo al quarto d’ora successivo il quarto timestamp.
            //	Potrei generare dei campioni in più perché il set del clock è tornato indietro oltre il quarto d’ora.
            //	In seguito dovrò sommare i campioni con lo stesso timestamp distinguendo quelli doppi per cambio ora legale

            if (DataRiferimento == DateTime.MinValue)
            {
                //Errore, sarebbe meglio lanciare eccezione
                return DateTime.MinValue;
            }
            DlmsValueAndType DataLetturaNode = Nodes.SelectSingleNode(DlmsDataType.OctetString);
            byte[] DataLettura = (byte[])DataLetturaNode.value;
            DateTime? res = ExtractDateTime(DataLettura, DataRiferimento);
            if (res != null)
                return TraslaAlQuartoSuccessivo(res.Value);
            else
            {
                //Errore, data non valida, sarebbe meglio lanciare eccezione
                throw new FormatException("[ThirdFourth]: Error extracting data");
            }
        }

        /// <summary>
        /// Trasforma la struttura ottenuta dall'Actaris in un formato compatibile con l'estrazione automatica dei DLMS
        /// </summary>
        protected void DataModificationRecordingPeriod15(DlmsValueAndType dlmsValueAndType)
        {
            DateTime DataRiferimento = DateTime.MinValue;
            DateTime ProgressiveTime = DateTime.MinValue;

            if (dlmsValueAndType == null || dlmsValueAndType.dlmsDataType != DlmsDataType.Array)
                return;

            DlmsValueAndType[] StructureList = dlmsValueAndType.SelectNodes(DlmsDataType.Structure);
            if (StructureList.Length == 0)
                return;

            DlmsValueAndType EmptyOctetString = MyExtensionsForActarisTnv.CreateOctectStringNode();

            foreach (DlmsValueAndType Structure in StructureList)
            {
                DlmsValueAndType FirstChild = Structure.GetChildNode(0);
                DlmsValueAndType SecondChild = Structure.GetChildNode(1);
                DlmsValueAndType ThirdChild = Structure.GetChildNode(2);
                DlmsValueAndType FourthChild = Structure.GetChildNode(3);

                if (FirstChild.SelectSingleNode(DlmsDataType.OctetString) != null)
                {
                    ProgressiveTime = First(FirstChild, ref DataRiferimento);

                    DlmsValueAndType DataLettura = MyExtensionsForActarisTnv.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                    DlmsValueAndType Status = FirstChild.SelectSingleNode(DlmsDataType.BitString);
                    Replace(Structure, DataLettura, Status, EmptyOctetString);
                }
                else if (SecondChild.SelectSingleNode(DlmsDataType.OctetString) != null)
                {
                    ProgressiveTime = Second(SecondChild, DataRiferimento);
                    DlmsValueAndType DataLettura = MyExtensionsForActarisTnv.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                    DlmsValueAndType Status = SecondChild.SelectSingleNode(DlmsDataType.BitString);
                    Replace(Structure, DataLettura, Status, EmptyOctetString);
                }
                else if ((ThirdChild.SelectSingleNode(DlmsDataType.OctetString) != null) && (FourthChild.SelectSingleNode(DlmsDataType.OctetString) != null))
                {
                    ProgressiveTime = ThirdFourth(FourthChild, DataRiferimento);
                    DlmsValueAndType DataLettura = MyExtensionsForActarisTnv.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                    DlmsValueAndType Status = FourthChild.SelectSingleNode(DlmsDataType.BitString);
                    Replace(Structure, DataLettura, Status, EmptyOctetString);
                }
                else
                {
                    //Nessun timestamp, lo ricavo da quello precedente + 15
                    if (ProgressiveTime != DateTime.MinValue)
                    {
                        ProgressiveTime = ProgressiveTime.AddMinutes(15);
                        DlmsValueAndType DataLettura = MyExtensionsForActarisTnv.CreateOctectStringNode(DateTimeToCosemString(ProgressiveTime));
                        DlmsValueAndType Status = MyExtensionsForActarisTnv.CreateBitStringNode("000000");
                        Replace(Structure, DataLettura, Status, EmptyOctetString);
                    }
                    else
                    { //Non era presente nessun timestamp di inizio giornata per cui non si può continuare
                        throw new ArgumentException("[DataModificationRecordingPeriod1]: Error building normalized date for missing ProgressiveTime");
                    }
                }
            }

            //Il set del clock potrebbe aver generato dei campioni in più se avvenuto a cavallo di 2 quarti d'ora con spostamento delle lancette indietro.
            //I campioni con stesso timestamp verranno sommati in seguito tranne se appartengono ai campioni 2:15 2:30 2:45 e 3:00 del
            //giorno di fine ora legale perchè già previsti e spostati in fondo alla trace
        }


        /// <summary>
        /// Sostituisce i primi 4 nodi della struttura dell'Actaris con i 4 della struttura standard (Timestamp + status + null + null)
        /// </summary>
        private void Replace(DlmsValueAndType structure, DlmsValueAndType dataLettura, DlmsValueAndType status, DlmsValueAndType emptyOctetString)
        {
            //Sostituisco al primo e secondo posto la data e lo status, al terzo e al quarto metto null
            structure.ReplaceChild(0, dataLettura);
            structure.ReplaceChild(1, status);

            //Sostituisce tutte le sottostrutture e tutti i tag NullData
            int index = 0;
            foreach (DlmsValueAndType Tag in (DlmsValueAndType[])structure.value)
            {
                if (Tag.dlmsDataType == DlmsDataType.Structure || Tag.dlmsDataType == DlmsDataType.NullData)
                    structure.ReplaceChild(index, emptyOctetString);
                index++;
            }

            return;
        }


        protected DateTime? ExtractDateTime(byte[] Date, DateTime? date = null)
        {
            //byte[] Date = (byte[])dlmsValueAndType.value;
            string CosemString = StringByteHelper.ByteArrayToString(Date);
            int iAnno, iMese, iGiorno, iOra, iMinuto, iSecondo;

            if (int.TryParse(CosemString.Substring(0, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iAnno) &&
                int.TryParse(CosemString.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iMese) &&
                int.TryParse(CosemString.Substring(6, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iGiorno) &&
                int.TryParse(CosemString.Substring(10, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iOra) &&
                int.TryParse(CosemString.Substring(12, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iMinuto) &&
                int.TryParse(CosemString.Substring(14, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out iSecondo))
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
        /// Trasforma il formato dei Timestamp nel caso in cui non sia standard. Negli Actaris cambia i timestamp degli eventi.  
        /// </summary>
        public override void FixTimeStamp(DlmsValueAndType[] Structures)
        {
            //Actaris restituisce un array di 500 strutture di questo tipo:
            ////<Structure Qty = '0003' >
            ////    <Structure Qty = '0002' >
            ////        <Unsigned Value = '2E' />
            ////        <Unsigned Value = '00' />
            ////    </Structure >
            ////    <LongUnsigned Value = 'B381' />
            ////    <OctetString Value = 'FFFFFFFFFF150004FF8000FF' />
            //// </Structure >

            DlmsValueAndType UltimaDataNota = null;

            for (int i = Structures.Length - 1; i >= 0; i--)
            {
                DlmsValueAndType[] x = (DlmsValueAndType[])Structures[i].value;
                DlmsValueAndType DataLettura = x[x.Length - 1]; //gli eventi più recenti sono in fondo alla struttura, per cui si scorre dal basso

                if (((byte[])DataLettura.value)[0] != 0xFF) //Se il timestamp è significativo (e quindi non inizia con FF), allore devo aggiornare l'ultima data nota
                    UltimaDataNota = DataLettura;
                else if (UltimaDataNota != null)            //Se invece il timestamp comincia con FF, allora non ha la data e devo aggiornarlo con il valore dell'ultima data nota. Nota che è solamente la parte della data: l'ora è inidicata correttamente
                {
                    Array.Copy((byte[])UltimaDataNota.value, (byte[])DataLettura.value, 4); //Copio dunque solamente i primi 4 byte
                    x[x.Length - 1] = new DlmsValueAndType(DataLettura);
                }
            }
        }


        //Se il timestamp è maggiore dell'ora attuale significa che è la curva del giorno attuale chiesta con comando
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
                    item.Valore = item.Valore * 4;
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

        public class EventLogActaris : EventLog
        {
            //public DateTime DateTime { get; set; }    Definiti nel base
            //public byte IdEvent { get; set; }
            public ulong Counter { get; set; }
            public byte Param { get; set; }

        }

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            EventLogActaris eventLog = new EventLogActaris();
            try
            {
                //DlmsValueAndType Nodes = (DlmsValueAndType)dlmsValueAndType.value;
                DlmsValueAndType[] OctetStringList = dlmsValueAndType.SelectNodes(DlmsDataType.OctetString);
                string DataStamp = StringByteHelper.ByteArrayToString((byte[])OctetStringList[0].value);
                if (DataStamp.Substring(1, 1) == "F")
                    return;
                eventLog.DateTime = CosemOctetStringToDateTime(DataStamp);
                eventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);

                DlmsValueAndType Structure = dlmsValueAndType.SelectSingleNode(DlmsDataType.Structure);
                DlmsValueAndType[] UnsignedList = Structure.SelectNodes(DlmsDataType.Unsigned);
                eventLog.IdEvent = (byte)UnsignedList[0].value;
                eventLog.Param = (byte)UnsignedList[1].value;

                DlmsValueAndType CounterNode = dlmsValueAndType.SelectSingleNode(DlmsDataType.LongUnsigned);
                eventLog.Counter = (ushort)CounterNode.value;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error while extracting event logs: {0}", ex.Message, ex);
                return;
            }
            eventLogs.Add(eventLog);
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            var item = DeviceEventsMapper.GetInfo(Costruttore.ACTARIS, eventLog.IdEvent, MdmDeviceEventQueue.NonMetrological);

            MeterEvent meterEvent = FillEventShared(item, eventLog, lme, logSrc);

            meterEvent.ProgressivoEvento = (uint)(eventLog as EventLogActaris).Counter;
            meterEvent.InfoAggiuntive1 = "Param = " + (eventLog as EventLogActaris).Param.ToString("X2");

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent?
                return false;

            lme.Add(meterEvent);
            return true;
        }



        ////NOTA: commentato per zero reference
        //protected string GetEventDescription(int iEventId)
        //{
        //    switch (iEventId)
        //    {
        //        //Valori presi dal manuale
        //        case 0:
        //            return "PERIODICAL_EOI";
        //        case 1:
        //            return "ASYNCHRONOUS_EOI";
        //        case 2:
        //            return "PERIODICAL_EOB";
        //        case 3:
        //            return "PROGRAMMED_EOB";
        //        case 4:
        //            return "ASYNCHRONOUS_EOB";
        //        case 5:
        //            return "INDEX_DPM";
        //        case 6:
        //            return "RESTORE_INTERNAL_INDEX";
        //        case 7:
        //            return "INDEX_CI";
        //        case 8:
        //            return "DAY_PROFILE_CL";
        //        case 9:
        //            return "RESTORE_INTERNAL_DAY_PROFILE";
        //        case 10:
        //            return "DAY_PROFILE_CI";
        //        case 11:
        //            return "SEASON_SM";
        //        case 12:
        //            return "RESTORE_INTERNAL_SEASON";
        //        case 13:
        //            return "SEASON_CI";
        //        case 14:
        //            return "DST_WITH_SEASON";
        //        case 15:
        //            return "EXTERNAL_SYNCHRO_AND_DST_WITH_SEASON";
        //        case 16:
        //            return "ENTER_DOWNLOAD_MODE";
        //        case 17:
        //            return "NOT_USED";
        //        case 18:
        //            return "ASSOCIATION_LN_PROGRAMMING";
        //        case 19:
        //            return "DATA_PUSH_ACTIVATION";
        //        case 20:
        //            return "SAVE_MANUFACTURER_PARAMETERS";
        //        case 21:
        //            return "RESET_TER";
        //        case 22:
        //            return "CLEAR_ONE_NON_FATAL_ALARM";
        //        case 23:
        //            return "NON_FATAL_ALARM_APPEARANCE";
        //        case 24:
        //            return "NON_FATAL_ALARM_DISAPPEARANCE";
        //        case 25:
        //            return "FATAL_ALARM_APPEARANCE";
        //        case 26:
        //            return "PARAMETERS_SAVING";
        //        case 27:
        //            return "CLEAR_NON_FATAL_ALARMS";
        //        case 28:
        //            return "CLEAR_FATAL_ALARMS";
        //        case 29:
        //            return "INTERNAL_CLOCK_SYNCHRO";
        //        case 30:
        //            return "EXTERNAL_CLOCK_SYNCHRO";
        //        case 31:
        //            return "EV_EVENT_CLOCK_SETTING";
        //        case 32:
        //            return "EXTERNAL_SYNCHRO_AND_DST_WITHOUT_SEASON";
        //        case 33:
        //            return "DST_WITHOUT_SEASON";
        //        case 34:
        //            return "AC_FAIL_APPEARANCE";
        //        case 35:
        //            return "AC_FAIL_DISAPPEARANCE";
        //        case 36:
        //            return "PWR_FAIL_APPEARANCE";
        //        case 37:
        //            return "POWER_UP";
        //        case 38:
        //            return "PROGRAMMING_CM";
        //        case 39:
        //            return "PROGRAMMING_DI";
        //        case 40:
        //            return "CANCEL_PROGRAMMING_DI";
        //        case 41:
        //            return "RESET_MEASUREMENT_DATA";
        //        case 42:
        //            return "START_MEASUREMENT";
        //        case 43:
        //            return "STOP_MEASUREMENT";
        //        case 44:
        //            return "START_TRIGGERED_TESTS";
        //        case 45:
        //            return "STOP_TRIGGERED_TESTS";
        //        case 46:
        //            return "END_OF_CURRENT_DATA_SAVING";
        //        case 47:
        //            return "LOAD_PROFILE_RESET";
        //        case 48:
        //            return "PASSWORD_RESTORATION";
        //        case 49:
        //            return "INDEX_CLOCK_LOSS";
        //        case 50:
        //            return "SUCCESSFUL_COMMUNICATION";
        //        case 51:
        //            return "COMMUNICATION_WITH_CONTRACT";
        //        case 52:
        //            return "PROGRAMMING_CM2";
        //        case 53:
        //            return "THD_DEFECT";
        //        case 54:
        //            return "START_WAVE_FORM";
        //        case 55:
        //            return "MANUFACTURER_ALARM_APPEARANCE";
        //        case 56:
        //            return "CLEAR_MANUFACTURER_ALARMS";
        //        case 57:
        //            return "TRACE_UFER";
        //        case 58:
        //            return "INDEX_PARAMETER";
        //        case 59:
        //            return "TEST_WATCHDOG";
        //        case 60:
        //            return "HW_RESET_NOT_PERFORMED_CAUSE_INHIBITION";
        //        case 61:
        //            return "SERIAL_FLASH_ACTIONS";
        //        case 62:
        //            return "RESET_DIPS_NUMBER";
        //        case 63:
        //            return "RTC_FREQUENCY_TEST_OUTPUT";
        //        case 64:
        //            return "END_OF_CURRENT_DATA_RESTORING";
        //        case 65:
        //            return "TEST_MODE";
        //        case 255:
        //            return "Undefined";
        //        default:
        //            return "[UNKNOWN EVENT]";
        //    }
        //}
    }
}
