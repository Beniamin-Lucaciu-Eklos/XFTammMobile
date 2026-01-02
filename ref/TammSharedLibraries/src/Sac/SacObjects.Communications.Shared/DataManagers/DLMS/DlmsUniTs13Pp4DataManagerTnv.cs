using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.DataManagers.DlmsUniTsDataManagerTnv.CompactFrames;

namespace SACObjects.Communications.DataManagers
{
    //Datamanager generico per gli UNITS 11291-13
    public class DlmsUniTs13Pp4DataManagerTnv : DlmsUniTsPxxDataManagerTnv
    {
        #region Diagnostiche e profili UNITS-13

        public static DlmsProfileElement UniTs13HourlyProfileElementCenti = null;
        public static DlmsProfileElement UniTs13HourlyProfileElementMilli = null;

        public static DlmsProfileElement UniTs13DailyProfileElementCenti = null;
        public static DlmsProfileElement UniTs13DailyProfileElementMilli = null;

        /// <summary>
        /// Represents a collection of DLMS profile elements indexed by a combination of scaler and OBIS code.
        /// </summary>
        /// <remarks>The dictionary keys are tuples containing a scaler value and an OBIS code, which
        /// uniquely identify each profile element. This collection can be used to retrieve or manage DLMS profile
        /// elements based on their associated scaler and OBIS code.</remarks>
        public static Dictionary<(sbyte Scaler, DlmsObjectId Obis), DlmsProfileElement> Profiles = new Dictionary<(sbyte Scaler, DlmsObjectId Obis), DlmsProfileElement>();

        /// <summary>
        /// Establish if the hourly profile must be added to the ActualDBases for hystoric data retrieval.
        /// </summary>
        public bool HourlyProfileEnabled = false;

        /// <summary>
        /// Scaler used in the extraction process
        /// </summary>
        protected int ScalerUniTs13 = -2;

        /// <summary>
        /// Default scaler for UNITS-13 is Centimate (10^-2)
        /// </summary>
        public const sbyte DEFAULT_UNITS_13_SCALER = -2;

        /// <summary>
        /// Corrispondenza tra i bit della diagnostica ed i MeterDiag come da normativa UNITS-11291-13-2
        /// </summary>
        private readonly MeterDiag?[] UniTs13DiagConverter = new MeterDiag?[] {
            ////MeterDiag.Errore_Sincronizzazione,      //Sarebbe usato solamente qui, lo evitiamo
            MeterDiag.Disallineamento_clock,            //B0
            MeterDiag.Registro_eventi_pieno,            //B1
            MeterDiag.Registro_eventi_90,               //B2
            MeterDiag.Algoritmo_in_errore,              //B3
            MeterDiag.Allarme_generico,                 //B4 Errore generale apparato || Guasto di un modulo di comunicazione remota || Grave errore software
            MeterDiag.Portata_contatore_fuori_limite,   //B5 Errore portata: rilevato overflow || Errore portata: flusso inverso
            MeterDiag.Allarme_hardware,                 //B6 Errore di memoria
            MeterDiag.Errore_bit_UNITS,                 //B7 copia bit meno significativo del registro (UNI/TS Device Status)
            MeterDiag.Low_battery,                      //B8 Livello batteria minore del 10%
            MeterDiag.Livello_batteria_Critico,         //B9 Livello batteria critico
            MeterDiag.Tampering,                        //B10 Rilevata manomissione || Applicazione esterna campo interferente
            MeterDiag.Ora_Legale_Attiva,                //B11 
            null,                                       //B12 Riservato
            MeterDiag.Sincronizzazione_In_Corso,        //B13
            null,                                       //B14 Riservato
            null,                                       //B15 Riservato
        };

        /// <summary>
        /// Configures the profiles for data scaling and storage based on the specified scaler value.
        /// </summary>
        /// <remarks>This method sets up profiles for hourly and daily data storage using the provided
        /// scaler value. If no scaler is specified, the default scaler value is applied.</remarks>
        /// <param name="scaler">An optional scaler value used to adjust the data scaling. If <paramref name="scaler"/> is null,  a default
        /// scaler value is used.</param>
        protected void SetupProfiles(sbyte? scaler)
        {
            sbyte Scaler = scaler ?? DEFAULT_UNITS_13_SCALER;

            ScalerUniTs13 = Scaler;
            SetUpProfiles(Scaler, DlmsObjectId.Dbase_Hour);
            SetUpProfiles(Scaler, DlmsObjectId.Dbase_Day);
        }

        /// <summary>
        /// Configures and initializes a DLMS profile based on the specified scaler and OBIS code.
        /// </summary>
        /// <remarks>This method creates a new DLMS profile if one does not already exist for the given
        /// combination of  <paramref name="scaler"/> and <paramref name="obis"/>. The profile is configured with
        /// captured entities  based on the period associated with the OBIS code (e.g., hourly or daily). Once created,
        /// the profile is added to the static dictionary</remarks>
        /// <param name="scaler">The scaling factor applied to certain captured entities within the profile.</param>
        /// <param name="obis">The OBIS code that identifies the DLMS object for which the profile is being set up.</param>
        private void SetUpProfiles(sbyte scaler, DlmsObjectId obis)
        {
            if (!Profiles.ContainsKey((scaler, obis)))
            {
                DlmsProfileElement Profile = null;
                DataHelper.Period Period = ChoosePeriodByObis(obis);
                if (Period == DataHelper.Period.Hour)
                {
                    Profile = new DlmsProfileElement(Period, obis, new CapturedEntityDescriptor[]
                    {
                        new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None,      DlmsDataType.LongUnsigned),
                        new CapturedEntityDescriptor(OutType.Qb_h,             OutType.Qb_h,      DlmsDataType.LongUnsigned, scaler),
                        new CapturedEntityDescriptor(OutType.None,             OutType.None,      DlmsDataType.LongUnsigned),
                        new CapturedEntityDescriptor(OutType.Clock,            OutType.None,      DlmsDataType.DoubleLongUnsigned)
                    });
                    Profiles.Add((scaler, obis), Profile);
                }
                else if (Period == DataHelper.Period.Day)
                {
                    Profile = new DlmsProfileElement(Period, obis, new CapturedEntityDescriptor[]
                    {
                        new CapturedEntityDescriptor(OutType.Clock, OutType.None, DlmsDataType.DoubleLongUnsigned),
                        new CapturedEntityDescriptor(OutType.StatoDispositivo, OutType.None, DlmsDataType.LongUnsigned),
                        new CapturedEntityDescriptor(OutType.Tot_Vb_g, OutType.Tot_Vb_g, DlmsDataType.DoubleLongUnsigned, scaler),
                        new CapturedEntityDescriptor(OutType.Tot_Vme_g, OutType.Tot_Vme_g, DlmsDataType.DoubleLongUnsigned, scaler),
                        new CapturedEntityDescriptor(OutType.Qbc_max_g, OutType.Qbc_max_g, DlmsDataType.DoubleLongUnsigned, scaler),
                        new CapturedEntityDescriptor(OutType.None,/*Qbc_Max_g status*/  OutType.None, DlmsDataType.LongUnsigned),
                    });
                    Profiles.Add((scaler, obis), Profile);
                }
            }

            ConditionedAddProfileToActualDbases(Profiles[(scaler, obis)]);

            //ConditionedAddHourlyProfile(Profiles[(scaler, obis)]);
            //ConditionedAddDailyProfile(Profiles[(scaler, obis)]);
        }

        /// <summary>
        /// Aggiunge i profili orari e giornalieri alla lista dei profili nell'ActualDBases (se non già presenti)
        /// </summary>
        /// <param name="dlmsProfileElement"></param>
        private void ConditionedAddProfileToActualDbases(DlmsProfileElement dlmsProfileElement)
        {
            if (ActualDBases.GetProfileInfo(dlmsProfileElement.Obis) != null)
                return;
            else
            {
                if (dlmsProfileElement.Periodo == DataHelper.Period.Day || (dlmsProfileElement.Periodo == DataHelper.Period.Hour && HourlyProfileEnabled))
                {
                    ActualDBases.Add(dlmsProfileElement);
                    LoggerManager.Debug($"Adding profile for OBIS {dlmsProfileElement.Obis} with scaler {dlmsProfileElement.CapturedEntity.FirstOrDefault()?.Scaler}");
                }
                else
                {
                    LoggerManager.Warn($"Profile for OBIS {dlmsProfileElement.Obis} is not added because it is not a daily or hourly profile.");
                }
            }
        }

        /// <summary>
        /// Sulla base dell'OBIS ritorna il periodo del profilo da creare
        /// </summary>
        /// <returns>La periodicità dell'OBIS</returns>
        private static DataHelper.Period ChoosePeriodByObis(DlmsObjectId obis)
        {
            switch (obis)
            {
                case DlmsObjectId.Dbase_Hour:
                    return DataHelper.Period.Hour;
                case DlmsObjectId.Dbase_Day:
                    return DataHelper.Period.Day;
                default:
                    throw new ArgumentException($"Unexpected OBIS {obis} for UNITS-13 profiles. Cannot create any profile !!");
            }
        }

        #endregion Diagnostiche e profili UNITS-13

        /// <summary>
        /// Enum per definire l'ordine dei campioni di un profilo orario
        /// </summary>
        public enum TraceSampleOrder
        {
            /// <summary>
            /// Unknown sample order
            /// </summary>
            Unknown = 0,
            /// <summary>
            /// Il campione più vecchio è posto a indice minore
            /// </summary>
            OlderFirst = 1,
            /// <summary>
            /// Il campione più recente è posto a indice minore
            /// </summary>
            NewerFirst = 2,
        }


        /// <summary>
        /// Prima del captured object della CF65 c'è un byte. In alcuni dispositivi non è presente. Questo flag ne indica la presenza o meno
        /// </summary>
        public bool IsByteBeforeCF65Present = true;

        /// <summary>
        /// Ordine dei campioni nei profili all'interno delle CF 6X
        /// </summary>
        public TraceSampleOrder SampleOrder { get; set; } = TraceSampleOrder.OlderFirst; //Default: campione più vecchio a indice minore


        //Chiama il costruttore base standard con OFG e Remote Zone configurabili ma Device Zone = UTC
        public DlmsUniTs13Pp4DataManagerTnv(TimeSpan OFG, TimeZoneHelper.Zone RemoteZone)
            : base(OFG, RemoteZone)
        {
            ActualDBases = new DlmsDBasess();

            //La norma UNITS 11291-13-2 assegna il significato dei bit di diagnostica
            SetDiagConverter(UniTs13DiagConverter);
        }

        #region Store CompactFrames della UNITS-13

        protected override bool StoreCompactFrame(IStrategyResult sr, DataPush compactFrame)
        {
            bool SomeDataCollected = false;

            switch (compactFrame.NumberOfCF)
            {
                case 61:
                case 62:
                case 63:
                case 64:
                    SomeDataCollected |= StoreCF6X(sr, compactFrame);
                    break;
                case 65:
                    SomeDataCollected |= StoreCF65(sr, compactFrame);
                    break;
                default:
                    SetupProfiles(DEFAULT_UNITS_13_SCALER);
                    SomeDataCollected |= base.StoreCompactFrame(sr, compactFrame);
                    break;
            }

            return SomeDataCollected;
        }

        /// <summary>
        /// Store della CF65
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="compactFrame"></param>
        /// <returns></returns>
        protected virtual bool StoreCF65(IStrategyResult sr, DataPush compactFrame)
        {
            if (compactFrame is DataPushCF65 CF65)
            {
                SetupProfiles(CF65.Scaler);

                return StoreSnapshot(sr, CF65);    //Generazione evento e memorizzazione misure di chiusura                         
            }
            return false; //se non è una CF65
        }

        /// <summary>
        /// Effettua lo store dei valori delle CF 61/62/63/64
        /// </summary>
        /// <param name="sr"></param>
        /// <param name="compactFrame"></param>
        protected bool StoreCF6X(IStrategyResult sr, DataPush compactFrame)
        {
            if (compactFrame is DataPushCF6X CF6X)
            {
                SetupProfiles(CF6X.Scaler);

                bool SomeDataCollected = false;
                if (sr.InternalInfo == null)
                    sr.InternalInfo = new ExtraInfo();

                //Orario per verifica sincronizzazione (timestamp di invio della CF)
                sr.InternalInfo.clockValue = new ClockValue() { Gmt = 0, IsLegal = false, When = CF6X.UtcClock };

                //PP4 NetworkStatus: non viene salvato

                if (CF6X.Lte.HasValue)  //LTE Monitoring
                {
                    //(SNR e Coverage vengono attualmente scartati)
                    sr.MeterInfo.RadioSignal1 = ConvertRSRP_dbm((byte)CF6X.Lte.Rsrp);   //Quality of signal
                    sr.MeterInfo.RadioSignal2 = CF6X.Lte.Coverage;                      //ECL
                    sr.InternalInfo.RSRQ = ConvertRSRQ_dbm((byte)CF6X.Lte.Rsrq);        //Level of signal

                    //Inserendo i valori in NetMonitoring verrà inviato a MDM il Json a ogni comunicazione e non solo con le periodiche
                    //Da controllare se interferisce con il modulo
                    sr.InternalInfo.NetMonitoring ??= new NetworkMonitoring();
                    sr.InternalInfo.NetMonitoring.RSRP = sr.MeterInfo.RadioSignal1;
                    sr.InternalInfo.NetMonitoring.Ecl = (ushort)sr.MeterInfo.RadioSignal2;
                    sr.InternalInfo.NetMonitoring.RSRQ = sr.InternalInfo.RSRQ;
                }
                else
                    LoggerManager.Info($"ID {sr.IDTLT} - Missing Lte Informations in CF{CF6X.Id}");

                //Eventi metrologici presenti (Metrological Event Counter)
                sr.InternalInfo.wNumberOfEventsInQueue = CF6X.MetrologicalEventCounter;

                //Event Counter
                sr.InternalInfo.wNumberOfStandardEventsInQueue = CF6X.EventCounter;

                if (CF6X.DailyReading != null)
                {
                    //Doppia opzione: non avendo una diagnostica instantanea scelgo l'opzione che aggrega tutte le disponibili rispetto alla sola più recente
                    //OPZIONE 1: OR di tutte le diagnostiche presenti
                    sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(CF6X.DailyReading.Where(t => t != null).Aggregate((UInt16)0, (a, b) => (UInt16)(a | b.DailyDiagnostic)), DiagConverter));

                    //In alternativa posso prendere la diagnostica giornaliera che arriva al momento della PUSH

                    //Letture Giornaliere
                    //Si effettua lo store dei giornalieri
                    foreach (DataPush.DailyProfileUniTs13 Day in CF6X.DailyReading.Cast<DataPush.DailyProfileUniTs13>())
                    {
                        if (Day is null || (!Day.TotVbg.HasValue && !Day.TotVag.HasValue && !Day.QbcMaxg.HasValue))
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} - Missing DailyProfile in CF{CF6X.Id}");
                            continue;
                        }

                        if (Day.TotVbg.HasValue)
                            SomeDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp, GetOutType(MeasureType.Daily), ConvertToM3(Day.TotVbg.Value), Day.DailyDiagnostic, sr.CommunicationStartTime);
                        if (Day.TotVag.HasValue)
                            SomeDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp, GetOutType(MeasureType.DailyError), ConvertToM3(Day.TotVag.Value), Day.DailyDiagnostic, sr.CommunicationStartTime);
                        if (Day.QbcMaxg.HasValue && Day.QbcMaxgStatus.HasValue)
                        {
                            //Devo controllare che sommando i minuti non si sfori il giorno (quindi devo sommare meno di 1440 minuti, che sono 24 ore)
                            if (Day.QbcMaxgStatus.Value == 0xFFFF)
                                LoggerManager.Warn($"Exluding measure of type {OutType.Qbc_max_g}. Timestamp for {Day.EndOfGasDayTimestamp.Date} is not available!");
                            else if (Day.QbcMaxgStatus.Value > 1440)
                                LoggerManager.Warn($"ID {sr.IDTLT} - Discarding reading of type {OutType.Qbc_max_g} because of future timestamp");
                            else
                                SomeDataCollected |= GotMeasure(Day.EndOfGasDayTimestamp.AddMinutes(Day.QbcMaxgStatus.Value), OutType.Qbc_max_g, ConvertToM3(Day.QbcMaxg.Value), Day.DailyDiagnostic, sr.CommunicationStartTime);
                        }
                    }

                    //Letture Orarie, presenti solo nelle CF 63/64
                    if (CF6X.ConsumiOrari != null)
                    {

                        EstraiCurva(0, CF6X.DailyReading[0], CF6X.ConsumiOrari, CF6X.DiagnosticaOraria, sr);

                        if (CF6X.Id == 64)
                        {
                            DateTime?[] Ts = CF6X.DailyReading.Select(DailyProfile => DailyProfile?.EndOfGasDayTimestamp).ToArray();
                            int IndexOfSecondDaySample = ObtainIndexOfSecondDaySample(Ts);
                            EstraiCurva(IndexOfSecondDaySample, CF6X.DailyReading[1], CF6X.ConsumiOrari, CF6X.DiagnosticaOraria, sr); //Estrai la curva del secondo giorno
                        }
                    }
                }

                //Contatore degli snapshot
                sr.InternalInfo.wSnapshot = CF6X.SnapshotCounter;

                //FrameCounterOnline
                if (CF6X.FrameCounter_OnLine.HasValue)
                {
                    (sr.CurrentDeviceConfiguration as GasMeterConfiguration).FCON = (int)(CF6X.FrameCounter_OnLine + 1);
                    SomeDataCollected |= true;
                }
                else
                    LoggerManager.Info($"ID {sr.IDTLT} - Missing FrameCounter in CF{CF6X.Id}");

                return SomeDataCollected;
            }
            else
                return false; //Se non è una CF6X
        }


        private void EstraiCurva(int index, DataPush.DailyProfile dailyProfile, ushort?[] consumiOrari, ushort?[] diagOraria, IStrategyResult sr)
        {
            if (dailyProfile == null)
                return;

            DateTime firstSampleTs = dailyProfile.EndOfGasDayTimestamp.AddDays(-1).AddHours(1);
            var (dtBegin, dtEnd) = BaseTime.Remote.GetCachedDaylightTransitionForYear(firstSampleTs.Year);
            int numberOfSamples;
            if (dtBegin?.Date == firstSampleTs.Date)
            {
                numberOfSamples = 23;
                firstSampleTs = BaseTime.ConvertRemoteToUTC(firstSampleTs);
            }
            else if (dtEnd?.Date == firstSampleTs.Date)
            {
                numberOfSamples = 25;
            }
            else
                numberOfSamples = 24;

            switch (SampleOrder)
            {
                case TraceSampleOrder.OlderFirst:
                    EstraiCurvaOlderFirst(index, consumiOrari, diagOraria, firstSampleTs, numberOfSamples, sr);
                    break;
                case TraceSampleOrder.NewerFirst:
                    EstraiCurvaNewerFirst(index, consumiOrari, diagOraria, firstSampleTs, numberOfSamples, sr);
                    break;
                default:
                    throw new NotImplementedException($"Sample order {SampleOrder} not implemented");
            }
        }

        private void EstraiCurvaOlderFirst(int index, ushort?[] consumiOrari, ushort?[] diagOraria, DateTime firstSampleTs, int numberOfSamples, IStrategyResult sr)
        {
            for (int i = index, HourIndex = 0; i < index + numberOfSamples && i < consumiOrari.Length; i++, HourIndex++)
            {
                DateTime slot = firstSampleTs + TimeSpan.FromHours(HourIndex);

                EstraiSample(slot, consumiOrari, diagOraria, i, sr);
            }
        }

        private void EstraiCurvaNewerFirst(int index, ushort?[] consumiOrari, ushort?[] diagOraria, DateTime firstSampleTs, int numberOfSamples, IStrategyResult sr)
        {
            int MaxIndex = index + numberOfSamples - 1;
            for (int i = MaxIndex, HourIndex = 0; i >= index; i--, HourIndex++)
            {
                if (i >= consumiOrari.Length)
                    continue;

                DateTime slot = firstSampleTs + TimeSpan.FromHours(HourIndex);

                EstraiSample(slot, consumiOrari, diagOraria, i, sr);
            }
        }

        private void EstraiSample(DateTime slot, ushort?[] consumiOrari, ushort?[] diagOraria, int i, IStrategyResult sr)
        {
            if (consumiOrari[i].HasValue)
            {
                if (slot.Kind == DateTimeKind.Utc)   //Converto solo se necessario
                    slot = BaseTime.ConvertUTCToRemoteTime(slot);
                GotMeasure(slot, GetOutType(MeasureType.HourlyFlowrate), ConvertToM3(consumiOrari[i].Value), diagOraria[i] ?? 0, sr.CommunicationStartTime);
            }
            else
                //Se non ho il valore di consumo orario inserisco una lettura nulla, con valore 0 e check nullo
                StoreMeasure(slot, GetOutType(MeasureType.HourlyFlowrate), 0, ValidityCheck.Null, 0, sr.CommunicationStartTime);
        }

        private int ObtainIndexOfSecondDaySample(DateTime?[] ts)
        {
            if (ts.All(t => !t.HasValue) || SampleOrder == TraceSampleOrder.Unknown)
                return -1;

            int DeltaDays = SampleOrder == TraceSampleOrder.OlderFirst ? 1 : -1;

            if (ts[0].HasValue && !ts[1].HasValue)
            {
                ts[1] = ts[0].Value.AddDays(DeltaDays);
            }

            if (!ts[0].HasValue && ts[1].HasValue)
            {
                ts[0] = ts[1].Value.AddDays(-DeltaDays);
            }
            var (dtBegin, dtEnd) = BaseTime.Remote.GetCachedDaylightTransitionForYear(ts[0].Value.Year);
            if (dtBegin?.Date == ts[0].Value.Date)
                return 23;
            else if (dtEnd?.Date == ts[0].Value.Date)
                return 25;
            return 24;
        }

        protected override DataPush ExtractCf(byte[] buffer)
        {
            DataPush compactFrame;
            switch (buffer[0])
            {
                case 61:
                    compactFrame = new DataPushCF61(BaseTime);
                    break;
                case 62:
                    compactFrame = new DataPushCF62(BaseTime);
                    break;
                case 63:
                    compactFrame = new DataPushCF63(BaseTime);
                    break;
                case 64:
                    compactFrame = new DataPushCF64(BaseTime);
                    break;
                case 65:
                    compactFrame = new DataPushCF65(BaseTime, IsByteBeforeCF65Present);
                    break;
                default:
                    return base.ExtractCf(buffer);
            }
            return compactFrame.Extract(buffer) ? compactFrame : null;
        }

        #endregion Store CompactFrames della UNITS-13


        #region Correzione del timestamp relativo al Qbc_max_g

        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, DlmsValueAndType[] fields, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            //Estrae normalmente
            List<MeasureDescriptor> ResultList = base.AutoEstrazioneValori(elemento, fields, dtTimeStamp_R, vStato);

            //Sommando i minuti si rischia di andare al giorno dopo !!! (A volte è successo)
            //Quindi controlliamo che i minuti da sommare non siano di più di 24 ore (1440 minuti)
            if (ResultList.Any(r => r.Grandezza == OutType.Qbc_max_g) && (ushort)fields.Last().value > 1440)
            {
                if ((ushort)fields.Last().value == 0xFFFF)
                    LoggerManager.Warn($"Exluding measure of type {OutType.Qbc_max_g}. Timestamp for {dtTimeStamp_R.Date} is not available!");
                else if ((ushort)fields.Last().value > 1440)
                    LoggerManager.Warn($"Exluding measure of type {OutType.Qbc_max_g} because of the sum of minutes for peak: will be over the day!!");
                IEnumerable<MeasureDescriptor> ToRemove = ResultList.Where(r => r.Grandezza != OutType.Qbc_max_g);
                ResultList.Except(ToRemove);
            }

            //Alle readings che riguardano Qbc_mag_g, cambio timestamp, sommando i minuti indicati nell'ultimo campo dei
            //captured_object, secondo specifica UNITS-13
            foreach (MeasureDescriptor Md in ResultList.Where(r => r.Grandezza == OutType.Qbc_max_g))
                Md.Timestamp_R = dtTimeStamp_R.AddMinutes((ushort)fields.Last().value);

            return ResultList;
        }

        #endregion Correzione del timestamp relativo al Qbc_max_g


        #region Conversioni 

        protected override double ConvertToM3(double value)
        {
            //Ritorna il valore scalato in base al fattore di scala della UNITS-13
            return value * Math.Pow(10, ScalerUniTs13);
        }


        #endregion Conversioni


        #region Inserimento valori per CF con 0xFF

        internal void InsertNotAvailableReading(string idtlt, DateTime timestamp, OutType entity)
        {
            DateTime tmp = timestamp.Date + BaseTime.OFG;
            if (!MeasuresContainer.Any(t => t.Grandezza == entity && t.Timestamp_R == tmp))
            {
                MeasuresContainer.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = entity, Valore = 0, Timestamp_R = tmp });
                LoggerManager.Debug($"ID {idtlt} - Introduced null measure for '{entity}' at {tmp:G}");
            }
        }

        internal void InsertNotAvailableTrace(string idtlt, DateTime timestamp, OutType entity)
        {
            DateTime tmp = (timestamp.Date + BaseTime.OFG);
            for (int i = 1; i <= 24; i++)
            {
                tmp = tmp.AddHours(1);
                if (!MeasuresContainer.Any(t => t.Grandezza == entity && t.Timestamp_R == tmp))
                {
                    MeasuresContainer.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = entity, Valore = 0, Timestamp_R = tmp });
                    LoggerManager.Debug($"ID {idtlt} - Introduced null measure for '{entity}' at {tmp:G}");
                }
            }
        }

        #endregion Inserimento valori per CF con 0xFF


        #region Store object =======================================================================

        #region Override per l'LTE Monitoring (classe 151, versione 1)

        //Necessario override: la norma UNITS-13 utilizza LTE Monitoring versione 01, diversa dalla base per alcuni tipi e 
        //per il numero di parametri
        protected override bool StoreLteSignalLevel(IStrategyResult sr, object oResult)
        {
            //LTE_network_parameters (Attr2 dell'LTE Monitoring) (Blue book 15) ::= structure
            //{
            //  T3402: long-unsigned,
            //  T3412: long-unsigned,
            //  T3412ext2: double-long - unsigned,
            //  T3324 long-unsigned,
            //  TeDRX double-long unsigned,
            //  TPTW long-unsigned,
            //  qRxlevMin: integer,
            //  qRxlevMinCE - r13: integer,
            //  qRxlevMinCE1 - r13 integer
            //}
            return StoreLteSignalLevelExtra(sr, oResult);
        }

        protected override bool StoreLteSignalLevelExtra(IStrategyResult sr, object oResult)
        {
            try
            {
                sr.InternalInfo.NetMonitoring ??= new NetworkMonitoring();

                DlmsValueAndType[] oVector = (DlmsValueAndType[])oResult;
                if (oVector.Length != 9)
                    return false;

                //Alcuni dati vengono scartati perchè non presenti attualmente nella struttura
                //NetworkMonitoring (che tra l'altro è a comune con MDM)
                sr.InternalInfo.NetMonitoring.T3402 = (ushort)oVector[0].value;
                sr.InternalInfo.NetMonitoring.T3412 = (ushort)oVector[1].value;
                sr.InternalInfo.NetMonitoring.QRxlevMin = (sbyte)oVector[6].value;

                //Questi valori non sono più presenti nell'Attr2 dell'LTE Monitoring (invece lo sono nella versione 0).
                //Tuttavia sono nell'Attr3 che viene mandato con le CF 61/62/63/64. Dunque se lo abbiamo lo prendiamo da lì
                sr.InternalInfo.NetMonitoring.RSRP = sr.MeterInfo.RadioSignal1;
                sr.InternalInfo.NetMonitoring.RSRQ = sr.InternalInfo.RSRQ;
                sr.InternalInfo.NetMonitoring.Ecl = (ushort?)sr.MeterInfo.RadioSignal2;

                LoggerManager.Debug($"ID {sr.IDTLT} - Got lte_quality_of_service: T3402 {sr.InternalInfo.NetMonitoring.T3402}; T3412 {sr.InternalInfo.NetMonitoring.T3412}; RSRQ {sr.InternalInfo.NetMonitoring.RSRQ} dBm; RSRP {sr.InternalInfo.NetMonitoring.RSRP} dBm; ECL {sr.InternalInfo.NetMonitoring.Ecl}; qRxlevMin {sr.InternalInfo.NetMonitoring.QRxlevMin}");

                return true;
            }
            catch (Exception Ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error storing LteSignalLevelExtra: {Ex.Message}");
                return false;
            }
        }

        #endregion Override per l'LTE Monitoring (classe 151, versione 1)

        #endregion Store object ====================================================================
    }
}
