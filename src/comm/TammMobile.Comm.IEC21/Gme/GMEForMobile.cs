using SACObjects.Communications;
using SharedDataStore;
using SACObjects.Abstractions.SharedHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TammMobile.Comm.IEC21.Gme
{
    public class GMEMobile
    {
        public GMEMobile() { }

        public delegate ValidityCheck GetValidityFromStatusDelegate(uint status);

        public IEC62056PostProcessDbUnit ElementsForPostProcess;

        /// <summary>
        /// Punto d'ingresso, estrae la trama e restituisce le 6 curve quartorarie
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="Input"></param>
        /// <param name="Address"></param>
        /// <returns></returns>
        public virtual List<MeterTrace> Extract(DateTime dt, string Input, string Address)
        {
            return null;
        }

        protected virtual ValidityCheck GetValidityFromStatus(uint status)
        {
            return ValidityCheck.Ok;
        }

        /// <summary>
        /// Gestisce i Power down, la curva del giorno attuale e la prima lettura in caso di sostituzione del misuratore
        /// </summary>
        /// <param name="dtRequestedDay"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        public List<MeterTrace> GestionePUPD(DateTime dtRequestedDay, List<MeterTrace> Trace)
        {
            // Sono qua solo se per questo giorno ho una traccia valida (al limite tutta zero). Quindi gli eventuali null devono
            // essere trasformati in OK perchè relativi a un Power Down.
            // Fanno eccezione le misure tra le 2 e le 3 del giorno d'inizio dell'ora legale dove si ha un'ora in meno

            bool IsStartOfDaylightSaving = (dtRequestedDay.Date == CalendarHelper.GetStartOfDaylightSaving(dtRequestedDay.Year).Date) ? true : false;
            bool IsEndOfDaylightSaving = (dtRequestedDay.Date == CalendarHelper.GetEndOfDaylightSaving(dtRequestedDay.Year).Date) ? true : false;
            int StopIndex = 96;
            //if (dtRequestedDay.Date == sr.CommunicationEndTime.Date)
            //{
            //    //Siamo nel caso di lettura della curva del giorno attuale chiesta con il comando TODAY_LOAD_PROFILE
            //    StopIndex = (int)(sr.CommunicationEndTime.TimeOfDay.Ticks / TimeSpan.FromMinutes(15).Ticks);
            //}

            foreach (MeterTrace MT in Trace.Where(t => t.ReferenceDate == dtRequestedDay.Date))
            {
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
                //Nel mobile questa regola deve essere applicata solo quando i dati vengono inviati a MDM o esportati su file
                /*if (IsEndOfDaylightSaving)
                {
                    for (int i = 96; i < 100; i++)
                    {
                        if (MT.Check[i] == ValidityCheck.Null)
                            MT.Check[i] = ValidityCheck.Ok;
                    }
                }*/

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
                        return null;
                }
            }
            return Trace;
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
                _ = ex;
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

        /// <summary>
        /// Classi helper per l'inserimento delle letture nelle trace
        /// </summary>
        public abstract class DBDayFeeder
        {
            public bool Ready { get; protected set; }
            //protected UInt32 uiValidatore;
            protected ValidityCheck validity;
            public List<MeterTrace> Traces;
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
                mt.TraceReadingTime = DateTime.Now;
                mt.SummerTime = bIsDST;
                mt.Period = (byte)period;
                mt.ReferenceDate = day.Date;
                //Rimozione totalizzatori da MeterTrace
                //mt.TotalizerCheck = ValidityCheck.SkipSavingForBug;

                mt.PhysicalQuantity = ot;
                mt.Check = new ValidityCheck[measureCount];

                //ImpostaValiditaDiDefault(mt, measureCount);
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
                MeterTrace mt = Traces.FirstOrDefault(t => t.PhysicalQuantity == tipo && t.ReferenceDate == RefDate.Date);
                if (mt is null)
                {
                    mt = BuildMeterTraceForAFullDay(tipo, RefDate, IsLegal);
                    Traces.Add(mt);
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

            public DBDayFeeder_15(string[] sHeaderParts, ClockValue cvTimeStamp, GetValidityFromStatusDelegate GetValidity)
            {

                DateTime dtRefDate = ReferenceDayFor(cvTimeStamp.When);
                Traces = new List<MeterTrace>(6);       //La curva di scambio è sempre presente, eventualmente avrà Validità NULL per i misuratori che non la supportano
                Traces[0] = GetTrace(OutType.EP_15, dtRefDate, cvTimeStamp.IsLegal);
                Traces[1] = GetTrace(OutType.EQInd_15, dtRefDate, cvTimeStamp.IsLegal);
                Traces[2] = GetTrace(OutType.EQexpCap_15, dtRefDate, cvTimeStamp.IsLegal);
                Traces[3] = GetTrace(OutType.EPexp_15, dtRefDate, cvTimeStamp.IsLegal);
                Traces[4] = GetTrace(OutType.EQCap_15, dtRefDate, cvTimeStamp.IsLegal);
                Traces[5] = GetTrace(OutType.EQexpInd_15, dtRefDate, cvTimeStamp.IsLegal);

                if (sHeaderParts is null || GetValidity is null)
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
                        bool IsEndDTS = (cvTimeStamp.When.Date == CalendarHelper.GetEndOfDaylightSaving(cvTimeStamp.When.Year).Date) ? true : false;
                        if (IsEndDTS)
                        {
                            if (cvTimeStamp.When.TimeOfDay.Ticks >= TimeSpan.FromHours(3).Ticks)
                            {
                                iSlot += 4;
                            }
                            else
                            {  // Sesono tra le 0 e le 3 e trovo che uno slot dove vorrei inserire non è null significa che l'ho già messo e quindi è l'ora in più e va traslata
                                if (Traces[0].Check[iSlot] != ValidityCheck.Null)
                                    iSlot += 4;
                            }
                        }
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

                UInt32 uiValidatore = 0;
                if (sHeaderParts is not null
                    && sHeaderParts.Length > 1
                    && !UInt32.TryParse(sHeaderParts[1], System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out uiValidatore))
                    uiValidatore = 0;

                validity = GetValidity(uiValidatore);

                //TODO Simone: a questo punto ipotizzo la sequenza dei valori sia fissa e derivando la FEDDNewData sono in grado di recuperare i dati nell'ordine previsto
                //In alternativa potrebbe essere previsto un array in cui viene indicato ciascun valore dove si trova, l'array andrebbe costruito qui in base all'header e
                //non ci sarebbe più bisogno di specializzare le FeedNewData
            }

            public override int FeedNewData(string[] sParts)
            {
                if (Traces is null)
                {
                }
                else
                {
                    Traces[0].Values[iSlot] = Traces[0].Values[iSlot] + (float.Parse(sParts[0], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kW a W
                    Traces[0].Check[iSlot] = (Traces[0].Check[iSlot] == ValidityCheck.Invalid) ? Traces[0].Check[iSlot] : validity;
                    Traces[1].Values[iSlot] = Traces[1].Values[iSlot] + (float.Parse(sParts[1], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                    Traces[1].Check[iSlot] = (Traces[1].Check[iSlot] == ValidityCheck.Invalid) ? Traces[1].Check[iSlot] : validity;
                    if (sParts.Length > 2)
                    {   // Fix fatto così perchè non posso escludere che ci siano dispositivi che hanno 3 misure che altrimenti smetteremmo di leggere
                        Traces[2].Values[iSlot] = Traces[2].Values[iSlot] + (float.Parse(sParts[2], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                        Traces[2].Check[iSlot] = (Traces[2].Check[iSlot] == ValidityCheck.Invalid) ? Traces[2].Check[iSlot] : validity;
                        if (sParts.Length == 6)
                        {
                            Traces[3].Values[iSlot] = Traces[3].Values[iSlot] + (float.Parse(sParts[3], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kW a W
                            Traces[3].Check[iSlot] = (Traces[3].Check[iSlot] == ValidityCheck.Invalid) ? Traces[3].Check[iSlot] : validity;
                            Traces[4].Values[iSlot] = Traces[4].Values[iSlot] + (float.Parse(sParts[4], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                            Traces[4].Check[iSlot] = (Traces[4].Check[iSlot] == ValidityCheck.Invalid) ? Traces[4].Check[iSlot] : validity;
                            Traces[5].Values[iSlot] = Traces[5].Values[iSlot] + (float.Parse(sParts[5], System.Globalization.CultureInfo.InvariantCulture) * 1000); //Da kvar a var
                            Traces[5].Check[iSlot] = (Traces[5].Check[iSlot] == ValidityCheck.Invalid) ? Traces[5].Check[iSlot] : validity;
                        }
                    }

                }
                //L'incremento dello slot è corretto se il dispositivo inserisce una nuova intestazione al cambio del giorno:
                //nella mie verifiche questa ipotesi è stata *sempre* confermata (Simone)
                //Meglio comunque continuare a chiedere solo giorni singoli!!!
                iSlot++;
                return iSlot;
            }

            public void RemoveAllTraces(DateTime dtRequestedDay)
            {
                Traces.RemoveAll(t => t.ReferenceDate == dtRequestedDay.Date);
            }

            public bool IsTracePresent(DateTime dtRequestedDay)
            {
                return Traces.Exists(t => t.ReferenceDate == dtRequestedDay);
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

        public virtual ClockValue ExtractDbaseTimeStamp(string sOrario)       //[S]yyMMddHHmm[ss]
        {
            return DefaultTimeStamp(sOrario);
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

        public DateTime ExtractTimeStamp(string sOrario)              //yyMMddHHmm[ss]
        {
            if (sOrario is null)
                return DateTime.MinValue;
            //if (sOrario.Length % 2 != 0)
            //    return ExtractTimeStamp(sOrario.Substring(1));
            if (sOrario.Length == 10)   //Aggiungo i secondi se assenti
                sOrario += "00";
            else if (sOrario.Length < 12)
                return DateTime.MinValue;
            DateTime dtTmp = GetDate(sOrario.Substring(0, 6));
            if (dtTmp != DateTime.MinValue)
                dtTmp += GetTime(sOrario.Substring(6, 6));
            return dtTmp;
        }

        public static DateTime GetDate(string sOrario)                      //yyMMdd
        {
            if (sOrario is null || sOrario.Length != 6)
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

        public static TimeSpan GetTime(string sOrario)                      //HHmmss
        {
            if (sOrario is null || sOrario.Length != 6)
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
    }
}