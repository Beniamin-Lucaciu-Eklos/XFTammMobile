using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsIskraDataManagerTnv : DlmsDataManagerTnv
    {
        readonly DlmsProfileElement IskraQuarterProfileElement = new DlmsProfileElement(DataHelper.Period.QuarterHour, DlmsObjectId.LoadProfileRecordingPeriod1, new CapturedEntityDescriptor[]
                {
                    new CapturedEntityDescriptor(OutType.Clock,            OutType.None,         DlmsDataType.OctetString),
                    new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,         DlmsDataType.LongUnsigned),
                    new CapturedEntityDescriptor(OutType.EP_15,            OutType.EP_15,        DlmsDataType.DoubleLongUnsigned,         -1),
                    new CapturedEntityDescriptor(OutType.EQInd_15,         OutType.EQInd_15,     DlmsDataType.DoubleLongUnsigned,         -1),
                    new CapturedEntityDescriptor(OutType.EQexpCap_15,      OutType.EQexpCap_15,  DlmsDataType.DoubleLongUnsigned,         -1),
                    new CapturedEntityDescriptor(OutType.EPexp_15,         OutType.EPexp_15,     DlmsDataType.DoubleLongUnsigned,         -1),
                    new CapturedEntityDescriptor(OutType.EQCap_15,         OutType.EQCap_15,     DlmsDataType.DoubleLongUnsigned,         -1),
                    new CapturedEntityDescriptor(OutType.EQexpInd_15,      OutType.EQexpInd_15,  DlmsDataType.DoubleLongUnsigned,         -1),
                });

        // Nota: chiedendo l'attributo 3 del LoadProfileRecordingPeriod1 abbiamo scopeto l'ordine degli oggetti misurati:
        // Clock 0-0:1.0.0*255
        // Stato – Curva di carico con periodo 10-0:96.10.1*255
        // Ultima potenza media – Energia attiva importata (+A),(QI+QIV) 1-0:1.5.0*255
        // Ultima potenza media – Energia reattiva (QI),(+Ri) 1-0:5.5.0*255
        // Ultima potenza media – Energia reattiva (QIV),(-Rc) 1-0:8.5.0*255
        // Ultima potenza media – Energia attiva esportata (-A),(QII+QIII)1-0:2.5.0*255
        // Ultima potenza media – Energia reattiva (QII),(+Rc) 1-0:6.5.0*255
        // Ultima potenza media – Energia reattiva (QIII),(-Ri) 1-0:7.5.0*255

        private readonly DateTime DTI;

        public DlmsIskraDataManagerTnv(TimeZoneHelper.Zone Zona, DateTime dti)
            : base()
        {
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, Zona, true);    //Mezzanotte
            ActualLogSources.Insert(DlmsObjectId.EventLog1_ACTARIS, LogSource.standard);
            ActualDBases.Add(IskraQuarterProfileElement);
            base.validity_for_missing_values = ValidityCheck.Ok;
            DTI = dti;
        }

        static public bool Check_LoadProfileRecordingPeriod1(DlmsValueAndType[] oResult)
        {
            string[] OBISAspected = new string[] { "0000010000FF", "0000600A01FF", "0100010500FF", "0100050500FF", "0100080500FF", "0100020500FF", "0100060500FF", "0100070500FF" };

            if (oResult.Length == 8)
            {
                for (int i = 0; i < 8; i++)
                {
                    DlmsValueAndType[] aa = (DlmsValueAndType[])oResult[i].value;
                    string OBISFromMeter = StringByteHelper.ByteArrayToString((byte[])aa[1].value);
                    if (OBISFromMeter != OBISAspected[i])
                    {
                        return false;
                    }
                }
            }
            else
            {
                return false;
            }
            return true;
        }

        #region dbases

        //// L'ISKRA MT880 ritorna un xml non utilizzabile dal meccanismo del datamanager
        // perchè mancano i timestamp su tutte le misure tranne la prima e casi particolari, 
        // quindi questa funzione inserisce i timestamp in ogni lettura
        protected override void FilterPostProcessUnit(ref DlmsProfileElement elemento, DlmsReceivedData dlmsReceivedData)
        {
            if (elemento.Obis == DlmsObjectId.LoadProfileRecordingPeriod1)
            {
                DataModificationRecordingPeriod1(dlmsReceivedData);
            }
            SetCorrectScaler(elemento);
        }

        /// <summary>
        /// Inserisce i timestamp mancanti in ogni lettura
        /// </summary>
        protected void DataModificationRecordingPeriod1(DlmsReceivedData dlmsReceivedData)
        {
            if (dlmsReceivedData == null || dlmsReceivedData.ArrayElements <= 0)
                return;           //Meglio tornare null per indicare che qualcosa è andato storto e non è possibile sapere se i dati fossero comunque presenti

            DlmsValueAndType[] fields = dlmsReceivedData.dlmsValueAndType.value as DlmsValueAndType[];
            DlmsValueAndType[] structFields = fields[0].value as DlmsValueAndType[];
            ClockValue Timestamp = CosemOctetStringToClockValue((byte[])structFields[0].value);
            DlmsDataType DataType = structFields[0].dlmsDataType;
            if (Timestamp.IsLegal)  // cambio segno per compatibilità con gli altri dispositivi
            {                       //Per equivalenza con ExtractDeviation del Dlms_Iskra_DataManager
                Timestamp.Gmt *= -60;
                Timestamp.Gmt -= 120;
                Timestamp.Gmt /= 60;
            }

            bool IsDTSChangeDay = false;

            Timestamp = NormalizeDateTime(Timestamp, 0); //Normalizza il primo timestamp
            structFields[0] = new DlmsValueAndType(structFields[0].dlmsDataType, ClockValueToCosemOctetString(Timestamp));
            int increment = 0;

            bool FirstSample = true;
            foreach (DlmsValueAndType field in fields)
            {
                structFields = field.value as DlmsValueAndType[];

                if (!FirstSample)
                {
                    if (structFields[0].value != null && (CosemOctetStringToClockValue((byte[])structFields[0].value) != null))
                    {
                        //Se non è il primo elemento ma comunque è presente il timestamp
                        Timestamp = CosemOctetStringToClockValue((byte[])structFields[0].value); //Prende Timestamp della misurazione
                        DataType = structFields[0].dlmsDataType;
                        if (Timestamp.IsLegal)  // cambio segno per compatibilità con gli altri dispositivi
                        {                       //Per equivalenza con ExtractDeviation del Dlms_Iskra_DataManager
                            Timestamp.Gmt *= -60;
                            Timestamp.Gmt -= 120;
                            Timestamp.Gmt /= 60;
                        }
                        increment = 0; //Era presente il timestamp, questa volta non si deve incrementare
                    }
                    else
                    {
                        if (IsDTSChangeDay)
                        {
                            // La precedente lettura aveva lo stato  0008 (cambio DST) quindi questo campione va marcato o 2:15 
                            // se finisce ora legale (avremo 25 ore) o 3:15 se inizia ora legale 
                            IsDTSChangeDay = false;
                            DateTime? ThisDay = ExtractDateTime(Timestamp, 0);
                            bool IsStartOfDaylightSaving = ThisDay.Value.Date == CalendarHelper.GetStartOfDaylightSaving(ThisDay.Value.Year).Date;
                            if (IsStartOfDaylightSaving)
                            {
                                // Il timestamp riporta le ore 2 quindi sommo un'ora e un quarto. Caso delle 23 ore
                                increment = 75;
                            }
                            else
                            {
                                // Il timestamp riporta le ore 3. Sposto l'orologio in dietro di un'ora (e sommo un quarto d'ora)
                                increment = -45;
                            }
                        }
                        else
                            increment = 15;
                    }
                }
                else
                {
                    FirstSample = false;
                }

                /* Add 15 minutes only when time is not explicitly returned by device */
                Timestamp = NormalizeDateTime(Timestamp, increment); //Normalizza il timestamp e lo rimette nella struttura
                structFields[0] = new DlmsValueAndType(DataType, ClockValueToCosemOctetString(Timestamp));

                IsDTSChangeDay = FindDSTChangeDST(structFields);
            }
        }

        /// <summary>
        /// Ricava dallo stato l'informazione se è o no il campione di cambio DST (influenzerà il timestamp del campione successivo)
        /// </summary>
        /// <param name="Status"></param>
        /// <returns></returns>
        protected bool FindDSTChangeDST(DlmsValueAndType[] structFields)
        {
            // Nota!! Il comportamento del bit visto leggendo una trace reale è diverso da quanto descritto nel manuale.
            // Sembra che il bit segnali solo il cambio di DST quindi solo il campione delle 3 (consumi tra le 2:45 e 3:00)
            // ha il bit alzato (nel caso di fine ora legale). Nel manuale invece si dice che: Indica se l’ora legale è correntemente attiva. 
            // Viene impostato durante l’ora legale (estate) e azzerato durante l’inverno. Speriamo non sia un problema di V.F.
            ushort Data = (ushort)structFields[1].value;
            Data = (ushort)(Data & 0x00FF);
            return (Data & 0x08) != 0;
        }


        // Dovrebbe non essere necessaria (deviazione già nell'oggetto clockValue)
        //protected sbyte ExtractDeviation(DateTime Data)
        //{
        //    short Deviation;  // 0xFF88 = -120  per zona 1 con DST attivo, 0xFFC4 = -60 per zona 1 con DST non attivo
        //    short DST;  // 0x80 = 60 con DST, 0 = senza DST
        //    string cosemString = nodeData.Attributes["Value"].Value;
        //    short.TryParse(cosemString.Substring(18, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out Deviation);
        //    short.TryParse(cosemString.Substring(22, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out DST);
        //    Deviation = (short)(((ushort)DST == 0x00) ? Deviation : (Deviation + 60));  //Deviation è negativa
        //    return (sbyte)(-(Deviation) / 60);  // cambio segno per compatibilità con gli altri dispositivi
        //}

        /* 
         * Important Note
         * Il parametro 'increment' e' utilizzato anche come flag per notificare se la data
         * e l'ora, per una certa lettura, e' dedotta dalla precedente o inviata esplicitamente
         * dal meter (e.g. durante i cambi di ora).
         */
        protected ClockValue NormalizeDateTime(ClockValue nodeData, int increment)
        {
            DateTime? dt = ExtractDateTime(nodeData, increment);

            if (dt == null)
                return null;

            ClockValue cv = new ClockValue();
            cv.When = dt.Value;
            cv.Gmt = nodeData.Gmt;
            cv.IsLegal = nodeData.IsLegal;
            return cv;
        }

        /// <summary>
        /// Dato un ClockValue, restituisce il solo DateTime
        /// </summary>
        /// <param name="nodeData">Timestamp di partenza.</param>
        /// <param name="incremento">Minuti da sommare al Timestamp passato.</param>
        /// <returns>Il DateTime del timestamp passato incrementato di <incremento> minuti.</incremento></returns>
        protected DateTime? ExtractDateTime(ClockValue nodeData, int incremento)
        {
            //Vedere primo controllo nella funzione originale??? qui non serve perchè non c'è parse
            if (CalendarHelper.IsAValidDate(nodeData.When.Year, nodeData.When.Month, nodeData.When.Day, nodeData.When.Hour, nodeData.When.Minute, nodeData.When.Second))
            {
                DateTime dt = new DateTime(nodeData.When.Year, nodeData.When.Month, nodeData.When.Day, nodeData.When.Hour, nodeData.When.Minute, nodeData.When.Second);
                return dt.AddMinutes(incremento);
            }
            return null;
        }

        /// <returns>L'array di byte che compone il ClockValue in ingresso.</returns>
        public static byte[] ClockValueToCosemOctetString(ClockValue cv)
        {
            if (cv == null)
                return null;
            byte[] CosemData = new byte[12];
            short TmpGmt = cv.Gmt;
            //Data e orario
            CosemData[0] = ((byte)(cv.When.Year >> 8)); //MSB
            CosemData[1] = (byte)(cv.When.Year & 0xFF);
            CosemData[2] = (byte)cv.When.Month;
            CosemData[3] = (byte)cv.When.Day;
            CosemData[5] = (byte)cv.When.Hour;
            CosemData[6] = (byte)cv.When.Minute;
            CosemData[7] = (byte)cv.When.Second;
            //DST
            if (cv.IsLegal)
                CosemData[11] = 0x80;   //non avendo byte originale si perde informazione ??
            //GMT
            if (cv.Gmt == NOT_SPECIFIED_GMT_DEVIATION) //Nella funzione inversa viene settato a questo valore sia nel caso in cui si ha 0x8000 sia 0xFFFF. Perdita informazioni??
            {
                CosemData[9] = 0x80;
                CosemData[10] = 0x00;
            }
            else
            {
                if (cv.IsLegal)
                    TmpGmt++;
                short Deviation = (short)(TmpGmt * 60);
                CosemData[9] = (byte)(Deviation >> 8);  //MSB
                CosemData[10] = (byte)(Deviation & 0xFF);
            }
            return CosemData;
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
            if (obisId == DlmsObjectId.LoadProfileRecordingPeriod1)
                return CheckValidita15_ISKRAMT880(status);
            return base.CheckRecordValidity(obisId, status);
        }

        protected ValidityCheck CheckValidita15_ISKRAMT880(byte[] status)
        {
            /*
                Nessuno 						Nessun evento
                Errore critico			0		Errore grave, ad esempio: fallimento hardware o errore di cheksum.
                Clock non valido		1		Il backup dell’RTC si è esaurito. L’ora viene dichiarata non valida.
                Dato non valido			2		Indica che il valore attuale non è utilizzabile a scopi di fatturazione senza ulteriore validazione poiché si è verificato un evento speciale. Il motivo è rilevabile dagli altri bit di stato.
                Ora legale				3		Indica se l’ora legale è correntemente attiva. Viene impostato durante l’ora legale (estate) e azzerato durante l’inverno.
                Reset di fatturazione	4		Indica che all’interno del periodo di registrazione è avvenuto un reset di fatturazione.
                Clock reimpostato		5		Indica che il clock è stato reimpostato per un valore superiore al limite di sincronizzazione.
                Accensione				6		Indica il ripristino della tensione su tutte le fasi
                Spegnimento				7		Indica la caduta di tensione su tutte le fasi
                Mancanza fase L1		8		Indica la caduta della fase L1 durante il periodo di registrazione.
                Mancanza fase L2		9		Indica la caduta della fase L2 durante il periodo di registrazione.
                Mancanza fase L3		10		Indica la caduta della fase L3 durante il periodo di registrazione.
                Ripristino fase L1		11		Indica il ripristino della fase L1 durante il periodo di registrazione.
                Ripristino fase L2		12		Indica il ripristino della fase L2 durante il periodo di registrazione.
                Ripristino fase L3		13		Indica il ripristino della fase L3 durante il periodo di registrazione.
                Modifica ai parametri	14		Indica che almeno un parametro è stato modificato durante il periodo di registrazione.
                Clock sincronizzato		15		Indica che il clock è stato sincronizzato durante il periodo di registrazione.

            */

            if (((status[0] & 0x01) != 0) ||   //  Errore critico clock invalido
                ((status[0] & 0x02) != 0) ||   //  Clock non valido
                ((status[0] & 0x04) != 0)      //  Dato non valido
                )
                return ValidityCheck.Invalid;
            // Se decidiamo di introdurre dei flag che indicano
            // il power down è qui che vanno messi.
            return ValidityCheck.Ok;
        }

        protected override void AcquireMeasures(IEnumerable<MeasureDescriptor> news)
        {
            //Non si può usare il metodo base perché rimuoverebbe le doppie misure della fine DST
            //Forse andrebbe modificato proprio il metodo base?
            MeasuresContainer.AddRange(news);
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

        public override bool ForceMerge(DateTime dt)
        {
            return (dt.Date == DTI.Date);
        }

        #endregion

        #region Eventi

        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            //Tipica struttura degli eventi per MT880:
            //<Structure Qty="0002">
            //          <OctetString Value="07E10A01070D112A00FF8880" />
            //          <LongUnsigned Value="8012" />
            //</Structure>

            EventLog currEventLog = new EventLog();
            byte[] DataByteArray = ((byte[])((DlmsValueAndType[])dlmsValueAndType.value)[0].value);
            if (DataByteArray[0] == 0x0F)
                return;
            currEventLog.DateTime = CosemOctetStringToClockValueDate(DataByteArray);
            currEventLog.DateTime = BaseTime.ConvertDeviceToRemoteTime(currEventLog.DateTime);
            currEventLog.IdEvent = (ushort)(((DlmsValueAndType[])dlmsValueAndType.value)[1].value);
            eventLogs.Add(currEventLog);
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            var item = DeviceEventsMapper.GetInfo(Costruttore.ISKRA_DLMS, eventLog.IdEvent, MdmDeviceEventQueue.NonMetrological);

            MeterEvent meterEvent = FillEventShared(item, eventLog, lme, logSrc);

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent?
                return false;
            lme.Add(meterEvent);
            return true;
        }


        protected EgId.EInfoBase GetEventDescription(ushort id, LogSource log_source)
        {
            EgId.EInfoBase Result;
            if (Iskra_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
        }

        protected readonly static Dictionary<int, EgId.EInfoBase> Iskra_EventDescription = new Dictionary<int, EgId.EInfoBase>()
        {
            { 0x0001, new EgId.EInfo("Errore fatale", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0002, new EgId.EInfo("Sostituire la batteria", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0004, new EgId.EInfo("Valore corrotto", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0008, new EgId.EInfo("Ora legale (DST) abilitata o disabilitata", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0010, new EgId.EInfo("Reset di fatturazione", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0020, new EgId.EInfo("Allineamento del Clock (vecchia data/ora)", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0040, new EgId.EInfo("Accensione (Power Up)", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x0080, new EgId.EInfo("Spegnimento (Power Down)", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x2000, new EgId.EInfo("Azzeramento del registro degli eventi", EventStartEnd.NonDefinito, EgId.ResetRegistroEventiMetrologici) },
            { 0x4000, new EgId.EInfo("Azzeramento della curva di carico", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8001, new EgId.EInfo("Mancanza di tensione della fase L1", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8002, new EgId.EInfo("Mancanza di tensione della fase L2", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8003, new EgId.EInfo("Mancanza di tensione della fase L3", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8004, new EgId.EInfo("Ripristino della tensione sulla fase L1", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8005, new EgId.EInfo("Ripristino della tensione sulla fase L2", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8006, new EgId.EInfo("Ripristino della tensione sulla fase L3", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8012, new EgId.EInfo("Timeout di mancata connessione", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8040, new EgId.EInfo("Allineamento del Clock(nuova data / ora)", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8041, new EgId.EInfo("Cambiamento di uno o più parametri", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8042, new EgId.EInfo("Reset complete (master)del contatore", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8043, new EgId.EInfo("Azzeramento del registro degli errori", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8044, new EgId.EInfo("Azzeramento del registro degli allarmi", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8045, new EgId.EInfo("Programmazione di struttura tariffaria passiva", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8046, new EgId.EInfo("Attivazione di struttura tariffaria", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8047, new EgId.EInfo("Modifica alla/e chiave/i globale/i", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8048, new EgId.EInfo("Contatore in stato sbloccato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8049, new EgId.EInfo("Contatore in stato bloccato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8050, new EgId.EInfo("Errore nella memoria del programma", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8051, new EgId.EInfo("Errore nella memoria RAM", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8052, new EgId.EInfo("Errore nella memoria NV", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8053, new EgId.EInfo("Errore di Watchdog", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8054, new EgId.EInfo("Errore del Sistema di misura", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8055, new EgId.EInfo("Clock non valido", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8060, new EgId.EInfo("Firmware pronto per l’attivazione", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8061, new EgId.EInfo("Firmware attivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8062, new EgId.EInfo("Verifica del FW fallita", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8070, new EgId.EInfo("Azzeramento dei valori di fatturazione precedenti", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8071, new EgId.EInfo("Errata sequenza delle fasi", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8074, new EgId.EInfo("Registro di certificazione saturo", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8075, new EgId.EInfo("Azzeramento di tutte le misure registrate", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8130, new EgId.EInfo("Ingresso di allarme 1 attivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8131, new EgId.EInfo("Ingresso di allarme 2 attivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8132, new EgId.EInfo("Uscita di allarme 1 attivata", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8133, new EgId.EInfo("Uscita di allarme 2 attivata", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8140, new EgId.EInfo("Controllo del carico 1 attivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8141, new EgId.EInfo("Controllo del carico 1 disattivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8142, new EgId.EInfo("Controllo del carico 2 attivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8143, new EgId.EInfo("Controllo del carico 2 disattivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8144, new EgId.EInfo("Controllo del carico 3 attivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
            { 0x8145, new EgId.EInfo("Controllo del carico 3 disattivato", EventStartEnd.NonDefinito, EgId.ErroreGenerico) },
        };

        //protected string GetEventDescription(int iEventId)
        //{
        //    switch (iEventId)
        //    {
        //        //Valori presi dal manuale
        //        case 0x0001:
        //            return "Errore fatale";
        //        case 0x0002:
        //            return "Sostituire la batteria";
        //        case 0x0004:
        //            return "Valore corrotto";
        //        case 0x0008:
        //            return "Ora legale (DST) abilitata o disabilitata";
        //        case 0x0010:
        //            return "Reset di fatturazione";
        //        case 0x0020:
        //            return "Allineamento del Clock (vecchia data/ora)";
        //        case 0x0040:
        //            return "Accensione (Power Up)";
        //        case 0x0080:
        //            return "Spegnimento (Power Down)";
        //        case 0x2000:
        //            return "Azzeramento del registro degli eventi";
        //        case 0x4000:
        //            return "Azzeramento della curva di carico";
        //        case 0x8001:
        //            return "Mancanza di tensione della fase L1";
        //        case 0x8002:
        //            return "Mancanza di tensione della fase L2";
        //        case 0x8003:
        //            return "Mancanza di tensione della fase L3";
        //        case 0x8004:
        //            return "Ripristino della tensione sulla fase L1";
        //        case 0x8005:
        //            return "Ripristino della tensione sulla fase L2";
        //        case 0x8006:
        //            return "Ripristino della tensione sulla fase L3";
        //        case 0x8012:
        //            return "Timeout di mancata connessione";
        //        case 0x8040:
        //            return "Allineamento del Clock(nuova data / ora)";
        //        case 0x8041:
        //            return "Cambiamento di uno o più parametri";
        //        case 0x8042:
        //            return "Reset complete (master)del contatore";
        //        case 0x8043:
        //            return "Azzeramento del registro degli errori";
        //        case 0x8044:
        //            return "Azzeramento del registro degli allarmi";
        //        case 0x8045:
        //            return "Programmazione di struttura tariffaria passiva";
        //        case 0x8046:
        //            return "Attivazione di struttura tariffaria";
        //        case 0x8047:
        //            return "Modifica alla / e chiave / i globale / i";
        //        case 0x8048:
        //            return "Contatore in stato sbloccato";
        //        case 0x8049:
        //            return "Contatore in stato bloccato";
        //        case 0x8050:
        //            return "Errore nella memoria del programma";
        //        case 0x8051:
        //            return "Errore nella memoria RAM";
        //        case 0x8052:
        //            return "Errore nella memoria NV";
        //        case 0x8053:
        //            return "Errore di Watchdog";
        //        case 0x8054:
        //            return "Errore del Sistema di misura";
        //        case 0x8055:
        //            return "Clock non valido";
        //        case 0x8060:
        //            return "Firmware pronto per l’attivazione";
        //        case 0x8061:
        //            return "Firmware attivato";
        //        case 0x8062:
        //            return "Verifica del FW fallita";
        //        case 0x8070:
        //            return "Azzeramento dei valori di fatturazione precedenti";
        //        case 0x8071:
        //            return "Errata sequenza delle fasi";
        //        case 0x8074:
        //            return "Registro di certificazione saturo";
        //        case 0x8075:
        //            return "Azzeramento di tutte le misure registrate";
        //        case 0x8130:
        //            return "Ingresso di allarme 1 attivato";
        //        case 0x8131:
        //            return "Ingresso di allarme 2 attivato";
        //        case 0x8132:
        //            return "Uscita di allarme 1 attivata";
        //        case 0x8133:
        //            return "Uscita di allarme 2 attivata";
        //        case 0x8140:
        //            return "Controllo del carico 1 attivato";
        //        case 0x8141:
        //            return "Controllo del carico 1 disattivato";
        //        case 0x8142:
        //            return "Controllo del carico 2 attivato";
        //        case 0x8143:
        //            return "Controllo del carico 2 disattivato";
        //        case 0x8144:
        //            return "Controllo del carico 3 attivato";
        //        case 0x8145:
        //            return "Controllo del carico 3 disattivato";
        //        default:
        //            return "[UNKNOWN EVENT]";
        //    }
        //}

        #endregion
    }
}
