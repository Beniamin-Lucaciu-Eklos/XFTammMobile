//#define IEC_DEBUG
using SACObjects.Communications;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.DataManagers
{
    public abstract class IEC62056_DataManager : BaseDataManager
    {
        #region COMANDI =========================================================================================================

        public IEC62056Command COMMAND_TIME;
        public IEC62056Command COMMAND_DATE;
        public IEC62056Command COMMAND_DATETIME;
        public IEC62056Command[] COMMAND_EVENTLOG;
        public IEC62056Command COMMAND_DBASE15;
        public IEC62056Command COMMAND_VF;
        //public IEC62056Command COMMAND_BILLINGCOUNTER;
        //public IEC62056Command COMMAND_BILLINGDATE;

        public tReadoutElement READOUT_BILLINGCOUNTER,
                               READOUT_BILLINGDATE,
                               READOUT_BILLINGTIME;


        public tReadoutElement READOUT_EEA_Tot,
                      READOUT_EEA_F1,
                      READOUT_EEA_F2,
                      READOUT_EEA_F3,

                      READOUT_EEAexp_Tot,
                      READOUT_EEAexp_F1,
                      READOUT_EEAexp_F2,
                      READOUT_EEAexp_F3,

                      READOUT_EERInd_Tot,
                      READOUT_EERInd_F1,
                      READOUT_EERInd_F2,
                      READOUT_EERInd_F3,

                      READOUT_EERexpCap_Tot,
                      READOUT_EERexpCap_F1,
                      READOUT_EERexpCap_F2,
                      READOUT_EERexpCap_F3,

                      READOUT_EERexpInd_Tot,
                      READOUT_EERexpInd_F1,
                      READOUT_EERexpInd_F2,
                      READOUT_EERexpInd_F3,

                      READOUT_EERCap_Tot,
                      READOUT_EERCap_F1,
                      READOUT_EERCap_F2,
                      READOUT_EERCap_F3,

                      READOUT_EPAMax_Tot,
                      READOUT_EPAMax_F1,
                      READOUT_EPAMax_F2,
                      READOUT_EPAMax_F3,
                      READOUT_EPAMax_F4,
                      READOUT_ETimeStampMaxP_Tot,
                      READOUT_ETimeStampMaxP_F1,
                      READOUT_ETimeStampMaxP_F2,
                      READOUT_ETimeStampMaxP_F3,

                      READOUT_EPAexpMax_Tot,
                      READOUT_EPAexpMax_F1,
                      READOUT_EPAexpMax_F2,
                      READOUT_EPAexpMax_F3,
                      READOUT_EPAexpMax_F4,
                      READOUT_ETimeStampMaxPexp_Tot,
                      READOUT_ETimeStampMaxPexp_F1,
                      READOUT_ETimeStampMaxPexp_F2,
                      READOUT_ETimeStampMaxPexp_F3;
        #endregion

        public TimeZoneHelper BaseTime;

        public TimeSpan OFG;
        public DateTime DTI;
        /// <summary>
        /// Viene messa a true quando si trova un campione con il flag di set clock in modo tale che se segue una misura disturbata non invalidiamo
        /// </summary>
        public bool SetClockFlag = false; 
        public List<IEC62056PostProcessDbUnit> ElementsForPostProcess;
        //protected tReadOut Readout;

        public IEC62056_DataManager(DeviceParameters Parameters, Costruttore cost, DateTime dti)
        {
            OFG = TimeZoneHelper.OFG_STANDARD_ELE;
            ElementsForPostProcess = new List<IEC62056PostProcessDbUnit>();
            BaseTime = new TimeZoneHelper(TimeZoneHelper.OFG_STANDARD_ELE, TimeZoneHelper.Zone.West_Europe_Standard_Time, true);
            DTI = dti;
            Param = Parameters;
            Cost = cost;
        }

        readonly DeviceParameters Param;
        protected Costruttore Cost; //Introdotto per la gestione eventi con la shared library

        public virtual tReadOut GetReadout(string sTxt)
        {
            return new tReadOut(sTxt);
        }

        //public void SetReadout(string sTxt)
        //{
        //    Readout = new tReadOut(sTxt);
        //}

        #region Build Command Requests



        #endregion

        #region Time Extraction Helpers =========================================================================================

        public virtual TimeSpan ExtractTime(string sOrario)
        {
            return GetTime(sOrario);
        }

        public virtual DateTime ExtractDate(string sOrario)
        {
            return GetDate(sOrario);
        }

        public virtual DateTime ExtractTimeStamp(string sOrario)              //yyMMddHHmm[ss]
        {
            if (sOrario == null)
                return DateTime.MinValue;
            //if (sOrario.Length % 2 != 0)
            //    return ExtractTimeStamp(sOrario.Substring(1));
            if (sOrario.Length == 10)   //Aggiungo i secondi se assenti
                sOrario += "00";
            else if (sOrario.Length < 12)
                return DateTime.MinValue;
            DateTime dtTmp = GetDate(sOrario.Substring(0, 6));
            if (dtTmp != DateTime.MinValue)
                dtTmp += GetTime(sOrario.Substring(6,6));
            return dtTmp;
        }

        protected ClockValue DefaultTimeStamp(string sOrario)                 //[S]yyMMddHHmm[ss]
        {
            ClockValue cv = new ClockValue();
            if (string.IsNullOrEmpty(sOrario))
            {
                cv.When = DateTime.MinValue;
            }
            else
            {
                if (sOrario.Length % 2 == 1)
                {
                    cv.When = ExtractTimeStamp(sOrario.Substring(1));
                    cv.IsLegal = (sOrario[0] == '1');
                }
                else
                {
                    cv.When = ExtractTimeStamp(sOrario);
                    cv.IsLegal = CalendarHelper.TimeStampInDstRange(cv.When);   //Ipotizzo l'ora legale sia gestita correttamente come nel SAC IPOTESI
                }
            }
            return cv;
        }

        public virtual ClockValue ExtractEventTimeStamp(string sOrario)       //[S]yyMMddHHmm[ss]
        {
            return DefaultTimeStamp(sOrario);
        }

        public virtual ClockValue ExtractDbaseTimeStamp(string sOrario)       //[S]yyMMddHHmm[ss]
        {
            return DefaultTimeStamp(sOrario);
        }

        public virtual ClockValue ExtractBillingMaxTimeStamp(string sOrario)  //[S]yyMMddHHmm[ss]
        {
            return DefaultTimeStamp(sOrario);
        }

        public  DateTime ExtractBillingTimeStamp(string sOrario)  //[S]yyMMddHHmm[ss]
        {
            return DefaultTimeStamp(sOrario).When;
        }

        public static TimeSpan GetTime(string sOrario)                      //HHmmss
        {
            if (sOrario == null || sOrario.Length != 6)
                return TimeSpan.MinValue;
            int iHour, iMinute, iSecond;
            if (int.TryParse(sOrario.Substring(0, 2), out iHour) &&
                int.TryParse(sOrario.Substring(2, 2), out iMinute) &&
                int.TryParse(sOrario.Substring(4, 2), out iSecond))
            {
                return new TimeSpan(iHour, iMinute, iSecond);   //Attenzione sono accettati anche valori apparentemente anomali (tipo 120 secondi)
            }
            return TimeSpan.MinValue;
        }

        public static DateTime GetDate(string sOrario)                      //yyMMdd
        {
            if (sOrario == null || sOrario.Length != 6)
                return DateTime.MinValue;
            int iYear, iMonth, iDay;
            if (int.TryParse(sOrario.Substring(0, 2), out iYear) &&
                int.TryParse(sOrario.Substring(2, 2), out iMonth) &&
                int.TryParse(sOrario.Substring(4, 2), out iDay))
            {
                if (CalendarHelper.IsAValidDate(iYear, iMonth, iDay, 0, 0, 0))
                {
                    return new DateTime(iYear + 2000, iMonth, iDay);
                }
            }
            return DateTime.MinValue;
        }

        //ToDo (Simone) - Questo metodo potrebbe essere inserito nella Clock Value
        public static TimeSpan DstForDevice(char TipoGestioneDST, DateTime timestamp) //[DST]
        {
            switch (TipoGestioneDST)
            {
                case 'E': //DST della Comunità Europea NOTA: vero se il SAC si trova in regime di DST della EU!!
                    return CalendarHelper.GetOffsetDST(timestamp);
                default:
                    return TimeSpan.Zero;
            }
        }

        #endregion

        #region Estrazione dati DB15 ============================================================================================

        public virtual string GetTimestampStringFromDbHeader(string[] sHeaderParts)
        {
            return sHeaderParts[0];
        }

        public delegate ValidityCheck GetValidityFromStatusDelegate(uint status);
        /// <summary>
        /// Classi helper per l'inserimento delle letture nelle trace
        /// </summary>
        public abstract class DBDayFeeder
        {
            public bool Ready { get; protected set; }
            protected IStrategyResult sr;
            //protected UInt32 uiValidatore;
            protected ValidityCheck validity;
            protected MeterTrace[] mtTraces;
            protected int iSlot;
            //Same as Dlms_DataManager ... possibile unificare?
            private MeterTrace BuildMeterTraceForAFullDay(OutType ot, DateTime day, bool bIsDST)
            {
                //Il period è recuperabile dall'ultimo carattere dell parametro OutType
                DataHelper.Period period;
                int measureCount;
                string nomeParametro = ot.ToString();

                switch (nomeParametro[nomeParametro.Length - 1])
                {
                    case '5':
                        period = DataHelper.Period.QuarterHour;
                        measureCount = 100;
                        break;
                    case 'h':
                        period = DataHelper.Period.Hour;
                        measureCount = 25;
                        break;
                    //case 'g':
                    //    period = DBasess.Period.Day;
                    //    measureCount = 25;
                    //    break;
                    default:
                        throw new Exception("OutType '" + nomeParametro + "' non previsto per una trace");
                }
                //TODO: verificare tutti i valori
                MeterTrace mt = new MeterTrace();
                mt.TraceReadingTime = sr.CommunicationEndTime;
                mt.SummerTime = bIsDST;
                mt.Period = (byte)period;
                mt.ReferenceDate = day.Date;

                mt.PhysicalQuantity = ot;
                mt.Check = new ValidityCheck[measureCount];

                for (int i = 0; i < measureCount; i++)
                    mt.Check[i] = ValidityCheck.Null;

                mt.TariffId = new byte[measureCount];
                mt.Values = new double[measureCount];
                return mt;
            }

            public abstract int FeedNewData(string[] sParts);

            //Se già esiste la trace corrispondente la ripesco altrimenti ne creo una nuova
            protected MeterTrace GetTrace(OutType tipo, DateTime RefDate, bool IsLegal)
            {
                MeterTrace mt = sr.Trace.FirstOrDefault(t => t.PhysicalQuantity == tipo && t.ReferenceDate == RefDate.Date);
                if (mt == null)
                {
                    mt = BuildMeterTraceForAFullDay(tipo, RefDate, IsLegal);
                    sr.Trace.Add(mt);
                }
                return mt;
            }
        }
        public class DBDayFeeder_15 : DBDayFeeder
        {
            protected static DateTime ReferenceDayFor(DateTime timestamp)
            {
                return (timestamp - TimeSpan.FromMinutes(15)).Date;
            }

            public static bool AreCongruentDates(DateTime dtTimeStamp, DateTime dtRequestedDay)
            {
                return (ReferenceDayFor(dtTimeStamp) == dtRequestedDay.Date);
            }

            public DBDayFeeder_15(string[] sHeaderParts, ClockValue cvTimeStamp, IStrategyResult sr, GetValidityFromStatusDelegate GetValidity)
            {
                this.sr = sr;
                DateTime dtRefDate = ReferenceDayFor(cvTimeStamp.When);
                mtTraces = new MeterTrace[6];       //La curva di scambio è sempre presente, eventualmente avrà Validità NULL per i misuratori che non la supportano
                mtTraces[0] = GetTrace(OutType.EP_15, dtRefDate, cvTimeStamp.IsLegal);
                mtTraces[1] = GetTrace(OutType.EQInd_15, dtRefDate, cvTimeStamp.IsLegal);
                mtTraces[2] = GetTrace(OutType.EQexpCap_15, dtRefDate, cvTimeStamp.IsLegal);
                mtTraces[3] = GetTrace(OutType.EPexp_15, dtRefDate, cvTimeStamp.IsLegal);
                mtTraces[4] = GetTrace(OutType.EQCap_15, dtRefDate, cvTimeStamp.IsLegal);
                mtTraces[5] = GetTrace(OutType.EQexpInd_15, dtRefDate, cvTimeStamp.IsLegal);
#if IEC_DEBUG
                LoggerManager.Debug("ID {0} - Sarting slot n. {1} for {2}", sr.IDTLT, iSlot, dtTimeStamp);
#endif
                if (sHeaderParts == null || GetValidity == null)
                    return;

                //DateTime dtSampleTimeStamp;
                if (cvTimeStamp.When != DateTime.MinValue)
                {
                    if (cvTimeStamp.When.TimeOfDay == TimeSpan.Zero)
                    {
                        //La misura della mezzanotte è l'ultimo valore del giorno precedente (Attenzione al DST!!!) 
                        iSlot = 95;         //95 va bene se il giorno precedente non era di passaggio da legale a solare
                        if (cvTimeStamp.When.AddDays(-1) == CalendarHelper.GetEndOfDaylightSaving(cvTimeStamp.When.Date.Year).Date)
                            iSlot = 99;     //nel giorno di fine DST l'array è di 100 cmapioni (un'ora in più)
                    }
                    else
                    {
                        iSlot = (int)(cvTimeStamp.When.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks) - 1; //L'ora di partenza del log mi determina lo slot di partenza per memorizzare i valori
                         //Caso particolare del giorno di fine DST
                        bool IsEndDTS = (cvTimeStamp.When.Date == CalendarHelper.GetEndOfDaylightSaving(cvTimeStamp.When.Year).Date) ? true: false;
                        if (IsEndDTS)
                        {
                            if (cvTimeStamp.When.TimeOfDay.Ticks >= TimeSpan.FromHours(3).Ticks)
                            {
                                iSlot += 4;
                            }
                            else 
                            {  // Sesono tra le 0 e le 3 e trovo che uno slot dove vorrei inserire non è null significa che l'ho già messo e quindi è l'ora in più e va traslata
                                if (mtTraces[0].Check[iSlot] != ValidityCheck.Null)
                                    iSlot += 4;
                            }
                        }
                        //if ( (cvTimeStamp.When.TimeOfDay.Ticks>=TimeSpan.FromHours(3).Ticks) && (IsEndDTS))
                        //{                        
                        //   iSlot += 4;
                        //}
                        //else if (mtTraces[0].OraEstiva == true && mtTraces[0].Check[iSlot] != ValidityCheck.Null)  //Salto di SLOT per fine DST
                        //    iSlot += 4;
                        else if (cvTimeStamp.When.TimeOfDay.Ticks == TimeSpan.FromHours(3).Ticks)
                        {   // Il giorno di inizio DST, quando c'è un'ora in meno, i consumi tra le 01:45 e le 02:00 vengono marcati come quelli
                            // delle 3 e quindi sarebbero inseriti allo slot 11 anzichè 7 (vero per ISKRA, verificare per gli altri IEC)
                            if (cvTimeStamp.When.Date == CalendarHelper.GetStartOfDaylightSaving(cvTimeStamp.When.Year).Date)
                                iSlot = 7;
                        }
                    }
                }
                else
                {
                    //dtSampleTimeStamp = dtRequestedDay.Date;
                    iSlot = 0;
                }
#if IEC_DEBUG
                LoggerManager.Debug("ID {0} - Sarting slot n. {1} for sample {2} in Trace {3:d} ", sr.IDTLT, iSlot, cvTimeStamp.When, dtRefDate);
#endif
                UInt32 uiValidatore = 0;
                if (sHeaderParts != null
                    && sHeaderParts.Length > 1
                    && !UInt32.TryParse(sHeaderParts[1], System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out uiValidatore))
                    uiValidatore = 0;

                validity = GetValidity(uiValidatore);
                LoggerManager.Debug("ID {0} - Validator for {1} is {2}: {3}", sr.IDTLT, cvTimeStamp, StringBitHelper.PrintSpaced((UInt16)uiValidatore), validity);

                //TODO Simone: a questo punto ipotizzo la sequenza dei valori sia fissa e derivando la FEDDNewData sono in grado di recuperare i dati nell'ordine previsto
                //In alternativa potrebbe essere previsto un array in cui viene indicato ciascun valore dove si trova, l'array andrebbe costruito qui in base all'header e
                //non ci sarebbe più bisogno di specializzare le FeedNewData
            }

            public override int FeedNewData(string[] sParts)
            {
                if (mtTraces == null)
                {
                    LoggerManager.Debug("ID {0} - Skipping ... slot #{1} ", sr.IDTLT, iSlot);
                }
                else
                {
                    mtTraces[0].Values[iSlot] = mtTraces[0].Values[iSlot]+( double.Parse(sParts[0], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kW a W
                    mtTraces[0].Check[iSlot] = (mtTraces[0].Check[iSlot]==ValidityCheck.Invalid) ? mtTraces[0].Check[iSlot]: validity;
                    mtTraces[1].Values[iSlot] = mtTraces[1].Values[iSlot] + (double.Parse(sParts[1], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                    mtTraces[1].Check[iSlot] = (mtTraces[1].Check[iSlot] == ValidityCheck.Invalid) ? mtTraces[1].Check[iSlot] : validity;
                    if (sParts.Length > 2)
                    {   // Fix fatto così perchè non posso escludere che ci siano dispositivi che hanno 3 misure che altrimenti smetteremmo di leggere
                        mtTraces[2].Values[iSlot] = mtTraces[2].Values[iSlot] + (double.Parse(sParts[2], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                        mtTraces[2].Check[iSlot] = (mtTraces[2].Check[iSlot] == ValidityCheck.Invalid) ? mtTraces[2].Check[iSlot] : validity;
                        if (sParts.Length == 6)
                        {
                            mtTraces[3].Values[iSlot] = mtTraces[3].Values[iSlot] + (double.Parse(sParts[3], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kW a W
                            mtTraces[3].Check[iSlot] = (mtTraces[3].Check[iSlot] == ValidityCheck.Invalid) ? mtTraces[3].Check[iSlot] : validity;
                            mtTraces[4].Values[iSlot] = mtTraces[4].Values[iSlot] + (double.Parse(sParts[4], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                            mtTraces[4].Check[iSlot] = (mtTraces[4].Check[iSlot] == ValidityCheck.Invalid) ? mtTraces[4].Check[iSlot] : validity;
                            mtTraces[5].Values[iSlot] = mtTraces[5].Values[iSlot] + (double.Parse(sParts[5], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                            mtTraces[5].Check[iSlot] = (mtTraces[5].Check[iSlot] == ValidityCheck.Invalid) ? mtTraces[5].Check[iSlot] : validity;
                        }
                    }
#if IEC_DEBUG
                    //Log molto prolisso
                    LoggerManager.Debug("ID {0} - Dati inseriti nello Slot #{1}", sr.IDTLT, iSlot);
#endif
                }
                //L'incremento dello slot è corretto se il dispositivo inserisce una nuova intestazione al cambio del giorno:
                //nella mie verifiche questa ipotesi è stata *sempre* confermata (Simone)
                //Meglio comunque continuare a chiedere solo giorni singoli!!!
                iSlot++;
                return iSlot;
            }

            public static void RemoveAllTraces(DateTime dtRequestedDay, IStrategyResult sr)
            {
                sr.Trace.RemoveAll(t => t.ReferenceDate == dtRequestedDay.Date);
            }

            public static bool IsTracePresent(DateTime dtRequestedDay, IStrategyResult sr)
            {
               return sr.Trace.Exists(t => t.ReferenceDate == dtRequestedDay);
            }
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            //Recupero dati dalla risposta del log
            IEC62056PostProcessDbUnit pack = (IEC62056PostProcessDbUnit)dataPack;
            string sAnswer = pack.Answer;
            sAnswer = sAnswer.Replace("\x2", string.Empty);//STX
            sAnswer = sAnswer.Replace("\x3", string.Empty);//ETX
            sAnswer = sAnswer.Replace("\x4", string.Empty);//EOT
            sAnswer = sAnswer.Replace("\r\n", string.Empty);//CR LF
            //Recupero il giorno richiesto dal campo Data del pacchetto inviato (al momento vengono letti solo giorni interi quindi trascuro la possibilità di avere intervalli diversi
            DateTime dtRequestedDay = ExtractDbaseTimeStamp(pack.Data.Split(';')[0]).When;

            //Suddivisione della risposta sulle righe di intestazione
            string[] sBlocks = sAnswer.Split(new string[] { COMMAND_DBASE15.Address }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string item in sBlocks)
            {
                if (EstraiDatiBlock(item, dtRequestedDay, sr) == false)
                {
                    // Posso essere nel caso in cui ho un'errata estrazione dei valori arrivati oppure se per il giorno chiesto (dtRequestDay)
                    //non c'erano valori memorizzati nel dispositivo ed ha risposto con ER(08). In questo caso la traccia va salvata comunque
                    // altrimenti tutti i giorni la chiede
                    if (!GestioneTracciaVuota(item, dtRequestedDay, sr))
                    {
                        // se un blocco fallisce si deve rimuovere tutte la traces, in modo che non risulti acquisito niente
                        // e alla successiva comunicazione sia riletta 
                        DBDayFeeder_15.RemoveAllTraces(dtRequestedDay, sr);
                        //Siccome ho già fatto la MeasureAcquired devo togliere il giorno dai Parameters
                        //altrimenti viene generata la TraceMeasure e il giorno non viene più chiesto
                        Param.RemoveMeasure(OutType.EP_15, dtRequestedDay);  
                        // termina il ciclo, eventuali altri blocchi non devono essere gestiti perche' l'intero giorno deve andare perso
                        return false;
                    }                   
                }
            }
            return GestionePUPD(dtRequestedDay, sr);
        }

        public virtual bool GestioneTracciaVuota(string item, DateTime dtRequestedDay, IStrategyResult sr)
        {
            // Questo vale per l'ISKRA, e gli altri? Se si scopre che fanno diversamente spostare questa nel DataManager dell'ISKRA  
            if (item == "ER(08)" || item == "(ERROR)" || item == "(ER38)")
            {
                ClockValue CV = new ClockValue();
                CV.When = dtRequestedDay.AddMinutes(15);
                CV.IsLegal = dtRequestedDay.IsDaylightSavingTime();
                DBDayFeeder Feeder = new DBDayFeeder_15(new string[] { "0", "0" }, CV, sr, GetValidityFromStatus);
                return true;
            }
            else //Allora è un fallimento per via della comunicazione
                return false;
        }

        /// <summary>
        /// Gestisce i Power down, la curva del giorno attuale e la prima lettura in caso di sostituzione del misuratore
        /// </summary>
        /// <param name="dtRequestedDay"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        public bool GestionePUPD(DateTime dtRequestedDay, IStrategyResult sr)
        {
            // Sono qua solo se per questo giorno ho una traccia valida (al limite tutta zero). Quindi gli eventuali null devono
            // essere trasformati in OK perchè relativi a un Power Down.
            // Fanno eccezione le misure tra le 2 e le 3 del giorno d'inizio dell'ora legale dove si ha un'ora in meno

            bool IsStartOfDaylightSaving = (dtRequestedDay.Date == CalendarHelper.GetStartOfDaylightSaving(dtRequestedDay.Year).Date) ? true : false;
            bool IsEndOfDaylightSaving = (dtRequestedDay.Date == CalendarHelper.GetEndOfDaylightSaving(dtRequestedDay.Year).Date) ? true : false;
            int StopIndex = 96;
            if (dtRequestedDay.Date==sr.CommunicationEndTime.Date)
            {
                //Siamo nel caso di lettura della curva del giorno attuale chiesta con il comando TODAY_LOAD_PROFILE
                StopIndex=(int)(sr.CommunicationEndTime.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks);
            }

            foreach (MeterTrace MT in sr.Trace.Where(t => t.ReferenceDate == dtRequestedDay.Date))
            {
                // La curva del giono relativo al DTI (prima lettura) deve essere mergiata con quella eventualmente già presente
                // E' il caso di sostituzione del misuratore. I vecchi valori rimangono e vengono aggiunti solo quelli 
                // per cui la curva già presente ha dei nulli
                if (MT.ReferenceDate.Date == DTI.Date)
                    MT.ForceWriting = true;
                                             
                for (int i = 0; i < StopIndex; i++)
                {
                    if (MT.Check[i] == ValidityCheck.Null)
                    {
                        MT.Check[i] = ValidityCheck.Ok;
                    }                      
                }

                //Diamo per certo che tutti i meter hanno il DST attivo, sappiamo che non è così
                //Il codice seguente si suppone sempre vero perchè è poco probabile che un operatore decida di sostituire un misuratore
                //la domenica mattina tra le 2 e le 3 di notte del giorno cambio ora. 
                if (IsEndOfDaylightSaving)
                {                
                    for (int i = 96; i < 100; i++)
                    {
                        if (MT.Check[i] == ValidityCheck.Null)
                            MT.Check[i] = ValidityCheck.Ok;
                    }                   
                }

                if (IsStartOfDaylightSaving)            
                {                 
                    for (int i = 8; i < 12; i++)
                    {
                        MT.Check[i] = ValidityCheck.Null;  // Forse ValidityCheck.Invalid
                    }                  
                }    
                                
                //Le misure dell'ora in più nel giorno di fine ora legale vanno messe in fondo perchè Reti se le aspetta lì
                if (IsEndOfDaylightSaving)
                {
                    if (!SwapTraceValue(MT))
                        return false;
                }                                        
           }          
           return true;
        }

        /// <summary>
        /// Porta i valori registrati tra le 2 e le 3 in fondo e trasla tutti gli altri valori di 4 posizioni indietro
        /// </summary>
        /// <param name="MT"></param>
        /// <param name="index1"></param>
        /// <param name="index2"></param>
        protected bool SwapTraceValue(MeterTrace MT)
        {
            try
            {
                Sposta<double>(MT.Values);
                Sposta<ValidityCheck>(MT.Check);
                Sposta<byte>(MT.TariffId);
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug(ex.Message);
                return false;
            }
        }

        protected void Sposta<T>(T[] Array)
        {
            if (Array.Length == 100)
            {
                T Appoggio12 = Array[12];
                T Appoggio13 = Array[13];
                T Appoggio14 = Array[14];
                T Appoggio15 = Array[15];

                for (int i = 16; i < 100; i++)
                    Array[i - 4] = Array[i];

                Array[96] = Appoggio12;
                Array[97] = Appoggio13;
                Array[98] = Appoggio14;
                Array[99] = Appoggio15;
            }
            else
                throw new Exception();
        }


        /* TODO (Simone)
         * Il seguente metodo ed i suoi override dovrebbe essere oggetto di refactory
         * Gli override di CEWE e Elster sono identici tra di loro e praticamente uguali a questo.
         * Verificare se non sia meglio fare metodi virtuali ed override per il solo calcolo dei
         * parametri d'uso (iBeginOfData, nSamplesPerLine, etc) anziché del metodo stesso.
         * Andrebbe anche inserito un controllo (se possibile) per verificare che le singole
         * righe ricevute contengano il corretto numero di valori (caso del Siemens che perde pezzi
         * e parzialmente recuperato dal controllo inserito da Francesco C. sul totale dei campioni ricevuti)
         */

        protected virtual bool EstraiDatiBlock(string body, DateTime dtRequestedDay, IStrategyResult sr)
        {
            int iBeginOfData, nSamplesPerLine;
            DBDayFeeder Feeder = null;
            string[] items = null;
            try
            {
                //In caso di assenza dei valori qui si solleverà una eccezione che cmq dovrebbe essere piuttosto rara
                //Anziché eseguire ogni volta i test necessari preferisco quindi gestire l'eventuale eccezione
                items = body.Split(new char[] { '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
                nSamplesPerLine = int.Parse(items[3]); //<<<--- Estrazione numero di parametri loggati    POSSIBILE ECCEZIONE
                iBeginOfData = 4 + nSamplesPerLine * 2;
                ClockValue cvTimestampFirstSample = ExtractDbaseTimeStamp(items[0]);                      //POSSIBILE ECCEZIONE

                //Costruisce DBDayFeeder_15 che cotrolla se la data è valida
                if (!DBDayFeeder_15.AreCongruentDates(cvTimestampFirstSample.When, dtRequestedDay))
                {
                    LoggerManager.Info("ID {0} - Retrieved data not for {1:G} for {2:d}", sr.IDTLT, cvTimestampFirstSample.When, dtRequestedDay);
                    return true;
                }
                Feeder = new DBDayFeeder_15(items, cvTimestampFirstSample, sr, GetValidityFromStatus);

                // si puo' verificare, trovato su alcuni Siemens, che i dati dati delle curve siano incompleti,
                // cioe' ci siano parti mancanti come se andassero perduti alcuni byte
                // la struttura dovrebbe essere 
                // header: (dataora)(status)(periodo campinamento 15)(numero grandezze 6)  [num grand. * 2 coppie valore unit. mis.]
                // dati ogni quarto d'ora ()()()()()()     num. grand. valori dei campioni al quarto d'ora
                // non si puo' sapare quanti quarti d'ora vengono inviati in ogni blocco (proprio per la suddivisione in blocchi)
                // ma si puo' controllare che il numero di dati relativi ai quarti d'ora sia corrispondente a quarti d'ora completi
                // questo controllo di errore fallisce se i dati persi sono proprio multipli di quelli di un quarto d'ora
                if ((items.Length - iBeginOfData) % nSamplesPerLine != 0)
                {
                    LoggerManager.Info("ID {0} - Error on traces data, invalid number of samples in building traces for day {1:d}", sr.IDTLT, dtRequestedDay);
                    return false;
                }
            }
            catch (Exception ex)
            {
                if (body == "ER(08)" || body == "(ERROR)")
                {
                    LoggerManager.Info("ID {0} - Empty trace for day {1:d}", sr.IDTLT, dtRequestedDay);
                }
                else
                {
                    LoggerManager.Info("ID {0} - Exception building traces for day {1:d}: {2}", sr.IDTLT, dtRequestedDay, ex.Message);
                }
                return false;
            }

            for (int n = iBeginOfData; n <= items.Length - nSamplesPerLine; n += nSamplesPerLine)
            {
                Feeder.FeedNewData(items.Skip(n).Take(nSamplesPerLine).ToArray());
            }
            return true;
        }

        ValidityCheck vCorrente = ValidityCheck.Ok;
        /// <summary>
        /// Determina la validità in funzione della parola di stato. Il metodo base applica il VDEW, alcuni costruttori potrebbero fare diversamente
        /// </summary>
        /// <param name="status">Statuswort in Datenprofil</param>
        /// <returns>Nullo se manca tensione, invalido in caso di errore, valido altrimenti</returns>
        /// <remarks> Siemens pare OK, Pafal usa 4 byte, ISKRA usa 1 byte anziché 2 cmq uso per tutti questo metodo base x mancanza info extra</remarks>
        protected virtual ValidityCheck GetValidityFromStatus(uint status)
        {
            /* Nota del 29/10/13
             * Il bit 7 (detected voltage failure) è un'evento e non una condizione per cui deve essere memorizzato da qualche parte
             * Questi esempo di un Siemens sono significativi
             * Validator for 10/10/2013 00:15:00, GMT +1, DST on is 0000 0000 0000 0000: Ok
             * Validator for 10/10/2013 02:15:00, GMT +1, DST on is 0000 0000 1000 0000: Null
             * Validator for 10/10/2013 02:30:00, GMT +1, DST on is 0000 0000 0000 0000: Ok    //Deve restare null!
             * Validator for 10/10/2013 03:30:00, GMT +1, DST on is 0000 0000 0100 0000: Ok    //Da qui in poi torna OK
             * Validator for 10/10/2013 03:45:00, GMT +1, DST on is 0000 0000 0000 0000: Ok
             */

            //Anticipo l'aggiornamento del SetClockFlag perchè così poi posso mantenere la stessa filosofia di precedenza degli errori
            bool OldSetClockFlag = SetClockFlag;
            SetClockFlag = ((status & 0x20) != 0 ) ? true :  false;

            if ((status & 0x01) != 0)
                return  ValidityCheck.Invalid;   //A fatal device error exists (legally relevant error)
            if ((status & 0x80) != 0)
                vCorrente = ValidityCheck.Null;  //Perchè null? Sarebbe più corretto OK? Comunque viene messo a OK dopo
            if ((status & 0x40) != 0)
                vCorrente = ValidityCheck.Ok;   //Manca il caso 0xC0 in cui ho power up e down all'interno dello stesso quarto d'ora
            if (((status & 0x04) !=0) && OldSetClockFlag)
                vCorrente = ValidityCheck.Ok;   //La misura disturbata in seguito ad un set del clock non deve invalidare la misura
         
            return vCorrente;
        }

        //protected DBDayFeeder BuildFeeder(string sHeader, string sAddress, string[] sPart, DateTime dtRequestedDay, IStrategyResult sr)
        //{
        //    //Quando non vi sono dati disponibili per il giorno richiesto il dispositivo ritorna "P.01(ERROR)"
        //    //In questo caso occorre passare al feeder il giorno richiesto con cui ricostruirà una trace con i valori invalidi
        //    //if (sHeader == COMMAND_DBASE15.Address)
        //    if (sHeader == sAddress)
        //    {
        //        string sTimestamp = GetTimestampStringFromDbHeader(sPart);
        //        DateTime dtTimestamp = ExtractDbaseTimeStamp(sTimestamp);
        //        bool bScambioPresente = (int.Parse(sPart[3]) == 6);
        //        return new DBDayFeeder_15(sPart, dtTimestamp, dtRequestedDay, bScambioPresente, sr, GetValidityFromStatus); //Viene passato il metodo per decidere la validità perchè potrebbe variare col costruttore
        //    }
        //    //if (sHeader == COMMAND_xxx)
        //    //{
        //    //    Feeder = new DBFeeder_xxx(sPart, sr);
        //    //}
        //    //Ad es.
        //    //if (sHeader == "L.01")
        //    //{
        //    //    Feeder = new DBFeeder_Billing(sPart, sr);
        //    //}
        //    return null;
        //}

        #endregion

        #region Estrazione dati DB Billing ======================================================================================
       
        private static double Max(List<double> list)
        {
            double max = 0;
            foreach (double item in list)
                max = Math.Max(max, item);
            return max;
        }

        // Helper method to avoid code duplication
        private void ExtractSingleValue(List<MeterReading> list, tReadOut readout,tReadoutElement desc, int index, OutType type)
        {
            MeterReading mr = new MeterReading();
            string str = readout.GetBillingPar(desc, index);
            if (str != null)
            {
                mr.Value = GetWatt(str);
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Value = 0;
                mr.Check = ValidityCheck.Null;
            }
            mr.PhysicalQuantity = type;
            list.Add(mr);
        }

        private void ExtractMultiValueMax(List<MeterReading> list, tReadOut readout, 
            tReadoutElement []descs, int index, OutType type)
        {
            MeterReading mr = new MeterReading();
            mr.Value = -1;
            foreach (tReadoutElement desc in descs)
            {
                string str = readout.GetBillingPar(desc, index);
                if (str != null)
                    mr.Value = System.Math.Max(GetWatt(str), mr.Value.Value);
            }

            if (mr.Value != -1)
            {
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Value = 0;
                mr.Check = ValidityCheck.Null;
            }
            mr.PhysicalQuantity = type;
            list.Add(mr);
        }

        public virtual List<MeterReading> ExtractMeterReadings(int index, DateTime dt, tReadOut readout)
        {
            List<MeterReading> list = new List<MeterReading>();
            //MeterReading mr;
            //string str;
            tReadoutElement []descs;

            // Potenza Attiva Prelevata
            ExtractSingleValue(list, readout, READOUT_EEA_Tot, index, (index == -1) ? OutType.Tot_EP : OutType.Tot_EP_pf);

            // Picco di potenza Attiva Prelevata e relativa ora nelle quattro fasce
            descs = new tReadoutElement[] { READOUT_EPAMax_F1, READOUT_EPAMax_F2, READOUT_EPAMax_F3, READOUT_EPAMax_F4, READOUT_EPAMax_Tot };
            ExtractMultiValueMax(list, readout, descs, index, (index == -1) ? OutType.PiccoPotAtt : OutType.PiccoPotAtt_pf);

            // Potenza Reattiva (induttiva) Prelevata
            ExtractSingleValue(list, readout, READOUT_EERInd_Tot, index, (index == -1) ? OutType.Tot_EQInd : OutType.Tot_EQInd_pf);

            // Potenza Reattiva (capacitiva) Prelevata
            ExtractSingleValue(list, readout, READOUT_EERCap_Tot, index, (index == -1) ? OutType.Tot_EQCap : OutType.Tot_EQCap_pf);

            // Potenza Attiva Scambiata
            ExtractSingleValue(list, readout, READOUT_EEAexp_Tot, index, (index == -1) ? OutType.Tot_EPexp : OutType.Tot_EPexp_pf);

            // Picco di potenza Attiva Scambiata e relativa ora nelle tre fasce
            descs = new tReadoutElement[] { READOUT_EPAexpMax_F1, READOUT_EPAexpMax_F2, READOUT_EPAexpMax_F3, READOUT_EPAexpMax_F4, READOUT_EPAexpMax_Tot };
            ExtractMultiValueMax(list, readout, descs, index, (index == -1) ? OutType.PiccoPotAttExp : OutType.PiccoPotAttExp_pf);

            // Potenza Reattiva (induttiva) Scambiata
            ExtractSingleValue(list, readout, READOUT_EERexpInd_Tot, index, (index == -1) ? OutType.Tot_EQexpInd : OutType.Tot_EQexpInd_pf);

            // Potenza Reattiva (capacitiva) Scambiata
            ExtractSingleValue(list, readout, READOUT_EERexpCap_Tot, index, (index == -1) ? OutType.Tot_EQexpCap : OutType.Tot_EQexpCap_pf);

            foreach (MeterReading m in list)
                m.Timestamp = dt;

            return list;
        }

        private static byte GetTariffId(int i, double?[] valori)
        {
            if (i < 6)
            {
                return 0;
            }
            else if (i < 9)
            {
                if( ((!valori[7].HasValue) || valori[7].Value == 0) && ((!valori[8].HasValue) || valori[8].Value == 0))
                //if (mt.EMaxP_F2 == 0 && mt.EMaxP_F3 == 0)
                    return 0;
                else
                    return (byte)(i - 5);
            }
            else
            {
                if (((!valori[11].HasValue) || valori[11].Value == 0) && ((!valori[12].HasValue) || valori[12].Value == 0))
                    return 0;
                else
                    return (byte)(i - 8);
            }
        }

        /// <summary>
        /// Estrazione dati di fatturazione dal Readout
        /// </summary>
        /// <param name="iIndex">Indice con cui sono memorizzati i valori nel Readout</param>
        /// <param name="iID">Numero incrmentale del periodo di fatturazione</param>
        /// <param name="ReadOut">Readout ricevuto dal meter</param>
        /// <returns>Tabella di fatturazione</returns>
        public virtual MeterReading[] ExtractBillingReadings(int iIndex, int iID, DateTime dtRif, tReadOut ReadOut)
        {
            OutType[] grandezze = new OutType[]
            {
                OutType.Tot_EP_pf,
                OutType.Tot_EPexp_pf,
                OutType.Tot_EQCap_pf,
                OutType.Tot_EQexpCap_pf,
                OutType.Tot_EQInd_pf,
                OutType.Tot_EQexpInd_pf,
                OutType.PiccoPotAtt_pf,
                OutType.PiccoPotAtt_pf,
                OutType.PiccoPotAtt_pf,
                OutType.PiccoPotAttExp_pf,
                OutType.PiccoPotAttExp_pf,
                OutType.PiccoPotAttExp_pf
            };

            double?[] valori = new double?[]
            {
                GetWatt(ReadOut.GetBillingPar(READOUT_EEA_Tot, iIndex)),
                GetWatt(ReadOut.GetBillingPar(READOUT_EEAexp_Tot, iIndex)),
                GetWatt(ReadOut.GetBillingPar(READOUT_EERCap_Tot, iIndex)),
                null, //GetWatt(ReadOut.GetBillingPar(READOUT_EERexpCap_Tot, iIndex)),
                GetWatt(ReadOut.GetBillingPar(READOUT_EERInd_Tot, iIndex)),
                null, //GetWatt(ReadOut.GetBillingPar(READOUT_EERexpInd_Tot, iIndex)),
                GetWatt(ReadOut.GetBillingPar(READOUT_EPAMax_F1, iIndex)),
                GetWatt(ReadOut.GetBillingPar(READOUT_EPAMax_F2, iIndex)),
                GetWatt(ReadOut.GetBillingPar(READOUT_EPAMax_F3, iIndex)),
                null,//GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F1, iIndex)),
                null,//GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F2, iIndex)),
                null,//GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F3, iIndex)),
            };

            if(valori[1] > 0)   //se EEAexp_Tot > 0 raccolgo altri valori
            {
                valori[3] =  GetWatt(ReadOut.GetBillingPar(READOUT_EERexpCap_Tot, iIndex));
                valori[5] =  GetWatt(ReadOut.GetBillingPar(READOUT_EERexpInd_Tot, iIndex));
                valori[9] =  GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F1, iIndex));
                valori[10] = GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F2, iIndex));
                valori[11] = GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F3, iIndex));
            }

            List<MeterReading> mr = new List<MeterReading>();

            for(int i = 0; i < 12; i++)
            {
                if(valori[i].HasValue)
                {
                    mr.Add(new MeterReading() { Check = ValidityCheck.Ok, PhysicalQuantity = grandezze[i], Timestamp = dtRif, Value = valori[i].Value, TariffId = GetTariffId(i, valori) });
                }
            }

            return mr.ToArray();
            
        }

        //ABSTRACT      (Davide TODO: remove this OBSOLETE interface)
        /// <summary>
        /// Estrazione dati di fatturazione dal Readout
        /// </summary>
        /// <param name="iIndex">Indice con cui sono memorizzati i valori nel Readout</param>
        /// <param name="iID">Numero incrmentale del periodo di fatturazione</param>
        /// <param name="ReadOut">Readout ricevuto dal meter</param>
        /// <returns>Tabella di fatturazione</returns>
        //public virtual MeterTable ExtractBillingTable(int iIndex, int iID, DateTime dtRif, tReadOut ReadOut)
        //{
        //    ElectricalBillingTable billing = new ElectricalBillingTable();
        //    billing.Tipo = TipoTable.TableDatiFattElettrico;

        //    billing.LettureAConsumo = true;   //I valori di energia di fascia sono i consumi del mese
        //    billing.Counter = (uint)iID;

        //    billing.DataS = dtRif;

        //    //Potenza Attiva Prelevata (Fatto)
        //    billing.EEA_Tot = GetWatt(ReadOut.GetBillingPar(READOUT_EEA_Tot, iIndex));
        //    billing.EEA_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EEA_F1, iIndex));
        //    billing.EEA_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EEA_F2, iIndex));
        //    billing.EEA_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EEA_F3, iIndex));

        //    //Picco di potenza Attiva Prelevata e relativa ora nelle tre fasce (Fatto)
        //    billing.EMaxP_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EPAMax_F1, iIndex)); 
        //    billing.ETimeStampMaxP_F1 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar(READOUT_ETimeStampMaxP_F1, iIndex));
        //    billing.EMaxP_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EPAMax_F2, iIndex));
        //    billing.ETimeStampMaxP_F2 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar(READOUT_ETimeStampMaxP_F2, iIndex));
        //    billing.EMaxP_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EPAMax_F3, iIndex));
        //    billing.ETimeStampMaxP_F3 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar(READOUT_ETimeStampMaxP_F3, iIndex));

        //    //Potenza Reattiva (induttiva) Prelevata (Fatto)
        //    billing.EERInd_Tot = GetWatt(ReadOut.GetBillingPar(READOUT_EERInd_Tot, iIndex));
        //    billing.EERInd_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EERInd_F1, iIndex));
        //    billing.EERInd_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EERInd_F2, iIndex));
        //    billing.EERInd_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EERInd_F3, iIndex));

        //    //Potenza Reattiva (capacitiva) Prelevata (Fatto)
        //    billing.EERCap_Tot = GetWatt(ReadOut.GetBillingPar(READOUT_EERCap_Tot, iIndex));
        //    billing.EERCap_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EERCap_F1, iIndex));
        //    billing.EERCap_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EERCap_F2, iIndex));
        //    billing.EERCap_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EERCap_F3, iIndex));

        //    //Potenza Attiva Scambiata (Fatto)
        //    billing.EEAexp_Tot = GetWatt(ReadOut.GetBillingPar(READOUT_EEAexp_Tot, iIndex));
        //    if (billing.EEAexp_Tot > 0)
        //    {
        //        billing.EEAexp_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EEAexp_F1, iIndex));
        //        billing.EEAexp_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EEAexp_F2, iIndex));
        //        billing.EEAexp_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EEAexp_F3, iIndex));

        //        //Picco di potenza Attiva Scambiata e relativa ora nelle tre fasce (Fatto)
        //        billing.EMaxQ_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F1, iIndex));
        //        billing.ETimeStampMaxQ_F1 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar(READOUT_ETimeStampMaxPexp_F1, iIndex));
        //        billing.EMaxQ_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F2, iIndex));
        //        billing.ETimeStampMaxQ_F2 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar(READOUT_ETimeStampMaxPexp_F2, iIndex));
        //        billing.EMaxQ_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EPAexpMax_F3, iIndex));
        //        billing.ETimeStampMaxQ_F3 = ExtractBillingMaxTimeStamp(ReadOut.GetBillingPar(READOUT_ETimeStampMaxPexp_F3, iIndex));

        //        //Potenza Reattiva (capacitiva) Scambiata (Fatto)
        //        billing.EERexpCap_Tot = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpCap_Tot, iIndex));
        //        billing.EERexpCap_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpCap_F1, iIndex));
        //        billing.EERexpCap_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpCap_F2, iIndex));
        //        billing.EERexpCap_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpCap_F3, iIndex));

        //        //Potenza Reattiva (induttiva) Scambiata (Fatto)
        //        billing.EERexpInd_Tot = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpInd_Tot, iIndex));
        //        billing.EERexpInd_F1 = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpInd_F1, iIndex));
        //        billing.EERexpInd_F2 = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpInd_F2, iIndex));
        //        billing.EERexpInd_F3 = GetWatt(ReadOut.GetBillingPar(READOUT_EERexpInd_F3, iIndex));
        //    }

        //    billing.Check = ValidityCheck.Ok;
        //    return billing;
        //}

        //public abstract bool EstraiBillingValues(string sReadout, DateTime dtBilling, IStrategyResult sr);

        protected double GetWatt(string sKiloValue)
        {
            if (string.IsNullOrEmpty(sKiloValue))
            {
                return 0;
            }
            double dResult;
            string[] sParts = sKiloValue.Split('*', ' ');
            //int i = sKiloValue.IndexOf('*');
            //if (i > 0)
            //    sKiloValue = sKiloValue.Substring(0, i - 1);    //In base all'unità di misura si potrebbe determinare con maggiore attenzione il coefficiente da usare
            //if (double.TryParse(sKiloValue, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out dResult))
            if (double.TryParse(sParts[0], System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out dResult))
            {
                return dResult * 1000; // coefficiente fisso perché suppongo sempre i dati loggati in Kilo mentre su xml scriverò in unità
            }
            return 0;
        }

#endregion

        #region PostProcessing ==================================================================================================

        //TODO (Simone) È comune a DLMS .. potrebbe essere generalizzata verso il BaseDataManager???
        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            ProcessElements(sr);
            ProcessDiag(sr);
            ProcessEventi(sr);

            //// TEMPORARY CODE PER TEST FASCE
            //foreach (ElectricalBillingTable bt in sr.StTable)
            //{
            //    LoggerManager.Warn(">>>>>>>>> IMP [{0}] ID {1} : {2} : {3} + {4} + {5} = {6} (err = {7})",
            //      PDRCache.GetCostByPDR(sr.IDTLT), sr.IDTLT, bt.DataS,
            //      bt.EEA_F1, bt.EEA_F2, bt.EEA_F3, bt.EEA_Tot,
            //      Math.Abs((bt.EEA_F1 + bt.EEA_F2 + bt.EEA_F3) - bt.EEA_Tot));

            //    LoggerManager.Warn(">>>>>>>>> EXP [{0}] ID {1} : {2} : {3} + {4} + {5} = {6} (err = {7})",
            //        PDRCache.GetCostByPDR(sr.IDTLT), sr.IDTLT, bt.DataS,
            //        bt.EEAexp_F1, bt.EEAexp_F2, bt.EEAexp_F3, bt.EEAexp_Tot,
            //        Math.Abs((bt.EEAexp_F1 + bt.EEAexp_F2 + bt.EEAexp_F3) - bt.EEAexp_Tot));
            //}
        }
        public void ProcessElements(IStrategyResult sr)
        {
            LoggerManager.Debug("ID {0} - Starting postprocessing phase for {1} elements", sr.IDTLT, ElementsForPostProcess.Count);
            foreach (IEC62056PostProcessDbUnit item in ElementsForPostProcess)
            {
                EstraiDati(item, sr);
            }
        }

        public virtual void ProcessDiag(IStrategyResult sr)
        {
            //LoggerManager.Debug("ID {0}: sr.MeterInfo.DiagnosticaRidotta = 0x{1}", sr.IDTLT, sr.MeterInfo.DiagnosticaRidotta.ToString("X2", CultureInfo.InvariantCulture));
        }

        public virtual void ProcessEventi(IStrategyResult sr)
        {
            List<MeterEvent> CompleteEve = new List<MeterEvent>();
            foreach (MeterEvent mEv in sr.Events)
                CompleteEve.AddRange(UpdateEventDescriptionShared(mEv));

            sr.Events = CompleteEve;           
        }

        /// <summary>
        /// Esplicita il valore numerico dell'evento fornendo la descrizione corrispondente e altre informazioni di contorno
        /// Separa i codici che contengono vari eventi in MeterEvent separati ognuno con il proprio EGID
        /// </summary>
        /// <param name="mEv">Evento da esplicitare</param>
        /// <returns>Lista di eventi completi di descrizioni ed EGID</returns>
        public virtual List<MeterEvent> UpdateEventDescriptionShared(MeterEvent mEv)
        {
            //In mEv.Descrizione in effetti c'è stato appoggiato il codice hex ricevuto dal meter

            //Il codice letto potrebbe contenere più "eventi" che ora devono essere importati separatamente per
            //poter usare la libreria condivisa e gli EGID (prima le descrizioni venivano accorpate in un'unica stringa
            List<MeterEvent> Result = new List<MeterEvent>();

            uint uiDescrizione = uint.Parse(mEv.Descrizione, System.Globalization.NumberStyles.HexNumber);

            //Nel caso fosse una 'condizione' (0, 1, 2, 9 e 11 ) la descrizione veniva lasciata vuota e il 
            //writing service ci metteva l'HexEvento

            uint uiDescrizioneEventi = GetMaskEventi(uiDescrizione);

            //Cerco tutti i codici evento contenuti nel singolo codice letto dal meter
            List<uint> EventiSeparati = new List<uint>();
            uint m = 1;
            for (int i = 0; i < 32; i++, m <<= 1)
            {
                if ((uiDescrizioneEventi & m) != 0)
                    EventiSeparati.Add(uiDescrizioneEventi & m);
            }

            if (EventiSeparati.Count == 0)
            {
                //È arrivato zero? Lo tratto come un normale evento
                EventiSeparati.Add(0);
            }

            foreach (uint Code in EventiSeparati)
            {
                Result.Add(CreateNewEvent(Code, uiDescrizione, mEv));
            }

            return Result;
        }

        protected virtual uint GetMaskEventi(uint uiDescrizione)
        {
            return (uiDescrizione & usMaskeraEventi);
        }

        protected virtual DeviceEventInfoV1 GetInfo(Costruttore Cost, int Code)
        {
            return DeviceEventsMapper.GetInfo(Cost, Code, MdmDeviceEventQueue.NonMetrological);
        }

        public virtual MeterEvent CreateNewEvent(uint Code, uint uiDescrizione, MeterEvent eve)
        {
            MeterEvent NewEvent = new MeterEvent();

            uint Condizioni = uiDescrizione & usMaskeraCondizioni;
            
            var item = GetInfo(Cost, (int)Code);
            if (!string.IsNullOrEmpty(item.RawDescription))
                NewEvent.Descrizione = item.RawDescription;
            else
                NewEvent.Descrizione = Code.ToString("X");
            NewEvent.GlobalID = (int)item.Value;
            NewEvent.InizioFine = SharedMappedHelper.TimingToStartEnd(item.Timing);          
            NewEvent.HexEvento = item.RawCode;
            NewEvent.ProgressivoEvento = eve.ProgressivoEvento;
            NewEvent.DataEvento = eve.DataEvento;
            NewEvent.SourceQueue = eve.SourceQueue;

            // Nel caso arrivi ad esempio 0043 viene preso 0100 0000 come evento e 0001 e 0010 come condizioni e messe nelle InfoAggiuntive
            //Invece di appoggiarmi alla libreria anche per questo, per ora mantengo le vecchie descrizioni VDEW (to do)
            NewEvent.InfoAggiuntive1 = StringBitHelper.DecodeBitMask(Condizioni, DescrizioniVDEW, ',');
            NewEvent.InfoAggiuntive2 = AddInfoAggiuntive2(uiDescrizione);
            return NewEvent;

        }

        protected virtual string AddInfoAggiuntive2(uint uiDescrizione)
        {
            return null;
        }


        //Tratto da VDEW
        protected const ushort usMaskeraEventi = 0x75F8;
        protected const ushort usMaskeraCondizioni = 0x8A07;    //~usMaskeraEventi
        public static readonly string[] DescrizioniVDEW = new string[] {
            "[0] A fatal device error exists (legally relevant error)",
            "[1] Power reserve of the device clock is exhausted",
            "[2] Disturbed reading",
            "[3] Season change has occurred (summer time to winter time and vice versa)",

            "[4] Reset contatori consumi (Fine periodo di fatturazione)",
            "[5] Device clock was set",
            "[6] Power UP",
            "[7] Power DOWN",

            "[8] A variable was altered by setting",
            "[9] There is (at least) an unacceptable operating conditions",
            "[10] Recognized end of impermissible operating conditions",
            "[11] At least one invalid external control exists",

            "[12] Recognized end of impermissible external controls",
            "[13] Logbook has been completely erased",
            "[14] Load profile memory has been completely erased",
            "[15] Save before clock adjust"
        };



        //public static readonly string[] EventiVDEW = new string[] {
        //    null,
        //    null,
        //    null,
        //    "[3] Season change has occurred (summer time to winter time and vice versa)",

        //    "[4] Reset contatori consumi (Fine periodo di fatturazione)",
        //    "[5] Device clock was set",
        //    "[6] Power UP",
        //    "[7] Power DOWN",

        //    "[8] A variable was altered by setting",
        //    null,
        //    "[10] Recognized end of impermissible operating conditions",
        //    null,

        //    "[12] Recognized end of impermissible external controls",
        //    "[13] Logbook has been completely erased",
        //    "[14] Load profile memory has been completely erased",
        //    null,

        //    null,
        //    null,
        //    null,
        //    null,
        //};
        //public static readonly string[] CondizioniVDEW = new string[] {
        //    "[0] A fatal device error exists (legally relevant error)",
        //    "[1] Power reserve of the device clock is exhausted",
        //    "[2] Disturbed reading",
        //    null,

        //    null,
        //    null,
        //    null,
        //    null,

        //    null,
        //    "[9] There is (at least) an unacceptable operating conditions",
        //    null,
        //    "[11] At least one invalid external control exists",

        //    null,
        //    null,
        //    null,
        //    "[15] Save before clock adjust",

        //    null,
        //    null,
        //    null,
        //    null,
        //};
        #endregion
            
        #region Log Eventi ======================================================================================================

        //I dati memorizzati sono il timestamp ed il valore della word di stato.
        public List<MeterEvent> ExtractEventLogs(string sData, int nLogQueue, DateTime dtSelectiveAccessStart)
        {
            string[] sEntry = sData.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            List<MeterEvent> lEventi = new List<MeterEvent>();
            foreach (string item in sEntry)
            {
                lEventi.AddRange(ExtractEventsFromRecord(item, dtSelectiveAccessStart));
            }
            foreach (MeterEvent mev in lEventi)
            {
                mev.SourceQueue = nLogQueue;
            }
            return lEventi;
        }

        //protected List<MeterEvent> ExtractEventsFromRecord(string sEvent, string sAddress, ref DateTime dtLastEvent)
        protected virtual List<MeterEvent> ExtractEventsFromRecord(string sEvent, DateTime dtSelectiveAccessStart)
        {
            //SIEME: P.98(0050120085945)(00002000)()(0)   / P.98(ERROR)
            //ISKRA: P.98(130601220325)(810a)
            if (string.IsNullOrEmpty(sEvent))   //Riga vuota senza significato
                return new List<MeterEvent>();
            string[] sPart;
            string sHeader;
            if (!DecodeRow(sEvent, out sHeader, out sPart)) //Errore
                return new List<MeterEvent>();
            //Non dovrebbero esistere condizioni di errore che riportano 2+ elementi tra parentesi
            //Ipotizzo quindi che per anddare avanti sia sufficiente avere almeno 2 elementi tra parentesi
            if (sPart.Length < 2)
                return new List<MeterEvent>();
            //I seguenti erano casi specifici che spero di avere inglobato nel test precedente
            //if (sHeader.StartsWith("ER"))
            //    return new List<MeterEvent>();
            //if (sPart[0] == "ERROR")        //Siemens in caso di richiesta priva di risposta
            //    return new List<MeterEvent>();
            ClockValue cvTemp = ExtractEventTimeStamp(sPart[0]);
            if (cvTemp.When <= dtSelectiveAccessStart)
                return new List<MeterEvent>();

            MeterEvent mev = new MeterEvent();            
            mev.DataEvento = cvTemp.When;
            mev.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(mev.DataEvento);
            mev.Descrizione = sPart[1];
            mev.InfoAggiuntive1 = (sPart.Length > 2) ? sPart[2] : string.Empty; //significato?
            mev.InfoAggiuntive2 = (sPart.Length > 3) ? sPart[3] : string.Empty; //significato?
            List<MeterEvent> lEventiEstratti = new List<MeterEvent>();
            lEventiEstratti.Add(mev);       //Per ora è una lista di un solo elemento ma in alcuni casi potrebbero essere di più (qualora si avessero due o + bit alzati)
            return lEventiEstratti;
        }
        
        #endregion

        /// <summary>
        /// Estrazione da una riga di testo dei valori contenuti tra parentesi tonde. L'eventuale testo precedente la prima
        /// aperta parentesi viene riportato come Header
        /// </summary>
        /// <param name="sText">Testo da decodificare</param>
        /// <param name="sHeader">Eventuale intestazione</param>
        /// <param name="sParts">Lista di stringhe estratte dalle parentesi</param>
        /// <returns>true se riesce ad estrarre senza errori</returns>
        public static bool DecodeRow(string sText, out string sHeader, out string[] sParts)
        {
            try
            {
                int i = sText.IndexOf('(');
                if (i == -1)
                {
                    sHeader = sText;
                    sParts = new string[0];
                    return true; //Era false ma il nuovo ISKRA ci litiga. Verificare che non dia fastidio agli altri
                }
                sHeader = sText.Substring(0, i);
                sText = sText.Substring(i + 1).Replace(")", string.Empty);
                sParts = sText.Split('(');
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Exception decoding row '{0}': {1}", sText, ex.Message);
                sHeader = null;
                sParts = null;
                return false;
            }
        }

        /// <summary>
        /// Classe per convertire il readout da stringa di testo a dizionario per rendere più efficenti le successive ricerche dei songoli elementi.
        /// </summary>
        public class tReadOut
        {
            private Dictionary<string, string[]> Fields = new Dictionary<string, string[]>();
            public tReadOut(string sTxt)
            {
                string[] rows = sTxt.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string item in rows)
                {               
                    int i = item.IndexOf('(');
                    if (i > 0)
                    {
                        string sChiave = item.Substring(0, i);
                        string sValue = item.Substring(i + 1);
                        sValue = sValue.Replace("(", string.Empty);
                        try
                        {
                            Fields.Add(sChiave, sValue.Split(')'));
                        }
                        catch 
                        {   // In alcuni readout possono esserci obis ripetuti, in questo caso continuiamo perchè non è un errore
                            // (al limite un'errata programmazione del meter). 
                            LoggerManager.Debug("Item {0} is present twice in Readout", item);
                        }
                    }                                    
                }
            }
            /// <summary>
            /// Recupera un valore di un determinato indirizzo
            /// </summary>
            /// <param name="key">Indirizzo richiesto</param>
            /// <param name="iOffset">Indice, 0 based, del valore da recuperare</param>
            /// <returns>La stringa desiderata, null se non è stata trovata la chiave o non ci sono abbastana valori</returns>
            public string GetPar(string key, int iOffset)
            {
                if (!Fields.ContainsKey(key))
                {
                    LoggerManager.Debug("Address {0} not found in Readout", key);
                    return null;
                }
                string[] sTmp = Fields[key];
                if (sTmp.Length <= iOffset)
                {
                    LoggerManager.Debug("Offset {0} not found in Readout for Address {1}", iOffset, key);
                    return null;
                }
                return sTmp[iOffset];
            }
            public string GetPar(tReadoutElement roE)
            {
                return GetPar(roE.Address, roE.Index);
            }

            public string GetBillingPar(string key, int iOffset, int iPostfixIndex)
            {
                string sCompleteKey = (iPostfixIndex != -1) ? 
                    FormatBillingKey(key, iPostfixIndex) : key;
                return GetPar(sCompleteKey, iOffset);
            }
            public string GetBillingPar(tReadoutElement roE, int iPostfixIndex)
            {
                if (roE == null)
                    return null;
                string sCompleteKey = (iPostfixIndex != -1) ? 
                    FormatBillingKey(roE.Address, iPostfixIndex) : roE.Address;
                return GetPar(sCompleteKey, roE.Index);
            }


            public virtual string FormatBillingKey(string key, int iPostfixIndex)
            {
                return key + "*" + iPostfixIndex.ToString();
            }

            private double ConvertToDouble(string s)
            {
                double result;
                if (!double.TryParse(s, out result))
                {
                    return 0;
                }
                return result; 
            }

            /// <summary>
            /// Controlla che nel readout non siano presenti errori (caratteri non ammessi)
            /// </summary>
            /// <returns></returns>
            public bool ReadoutValidate(string CaratteriAmmessi)
            { 
                foreach (string Key in Fields.Select(t=>t.Key))
                {
                    if (!Key.All(c => CaratteriAmmessi.Contains(c)))
                    {
                        LoggerManager.Debug("OBIS {0} is not valid", Key);
                        return false;
                    }                   
                }
                return true;
            }

            /// <summary>
            /// Trova tutti gli indici dei periodi di fatturazione presenti nel readout
            /// </summary>
            /// <returns></returns>
            public int[] FindAllBilling()
            {
                // Field["0.1.2*52"]={"rtc","1805010000",""}
                // Field["0.1.2*52"]={"1805010000",""}   senza warning
                // Field["0.1.2*52"]={"",""}   Se quel billing non c'è (magari il meter è stato resettato da poco)
                try
                {               
                    List<string> indici = Fields.Where(pair => (pair.Key.StartsWith("0.1.2*")) && (pair.Value[0] !="")).Select(t=>t.Key).ToList();
                    if ((indici == null) || (indici.Count == 0))
                    {
                        return null;
                    }                      
                    else
                    {
                        List<int> index = new List<int>();
                        foreach (string s in indici)
                        {
                            index.Add(int.Parse(s.Substring(6, 2)));
                        }
                        return index.ToArray();
                    }                                    
                }
                catch
                {
                    return null;
                }
            }              
        }

        /// <summary>
        /// Classe per descrivere come raggiungere un valore nel Readout
        /// </summary>
        public class tReadoutElement
        {
            public string Address { get; protected set; }
            public int Index { get; protected set; }
            public tReadoutElement(string indirizzo, int indice)
            {
                Index = indice;
                Address = indirizzo;
            }
            public tReadoutElement(string indirizzo)
            {
                Index = 0;
                Address = indirizzo;
            }
        }

    }

    /// <summary>
    /// Classe per contenere in un unico oggetto domanda e risposta di una comunicazione
    /// </summary>
    public class IEC62056PostProcessDbUnit
    {
        public string Address { get; protected set; }
        public string Data { get; protected set; }
        public string Answer { get; protected set; }
        public IEC62056PostProcessDbUnit(string sAddress, string sData, string sAnswer)
        {
            this.Address = sAddress;
            this.Data = sData;
            this.Answer = sAnswer;
        }
    }
}
