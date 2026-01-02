using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsGsmIskraStrategyTnv : DlmsGmeStrategyTnv
    {
        public DlmsGsmIskraStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsIskraDataManagerTnv((TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DTI);
            if (dlmsProtocolTnv != null)
            {
                dlmsProtocolTnv.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
                // Timeout ereditati da altri dispositivi ma lasciati per sicurezza. 
                dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(40);
                dlmsProtocolTnv.InactivityTimeouts.WaitingBody = TimeSpan.FromSeconds(40);
                GestoreClock = new ClockHandlerISKRAOffsetLimitedTnv(this, TimeSpan.FromMinutes(10));
            }
            blockRequestHelper = new DlmsIskraBlockRequestHelperTnv(anagrafica, (DlmsDataManagerTnv)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
        }


        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                PrepareStartingInfo(communicationMode, sr);

                //Se è un test di chiamata e il set del clock è disabilitato o la password è vuota esco
                if (ImmediateExit(anagrafica.Registry.NCLK, anagrafica.PSW0))
                {
                    //Esco
                    SetCommunicationResultForCallWithParameters(sr);
                }
                else
                {
                    //Sono qui se è una NormalStrategy o se è un test chiamata e NCLK!="X"
                    //Rilascio l'associazione Pubblica e faccio quella Low Level 
                    executeResult = AssociationWithSecurityLevelLow();

                    if (executeResult != MeterCommunicationResult.OK_OK)
                    {
                        sr.CommunicationResult = executeResult;
                        return sr;
                    }

                    #region Adjust Clock and TMZ ==================================================================================

                    sr.Bookmark = BookMarks.Clock;
                    GestoreClock.AdjustClock(sr, Policy, false);

                    #endregion

                    bool someDataCollected = false;

                    if (ExecuteNormalStrategy) //Per evitare di leggere misure nel caso di direttiva anonima
                    {
                        if (AskScaler())
                        {
                            #region Meter information and configuration ===================================================================

                            AskForPeriodicData(sr, ref someDataCollected);

                            #endregion

                            #region DBases ================================================================================================

                            someDataCollected |= AskDbases(sr);

                            someDataCollected |= AskDbaseBilling(sr);

                            someDataCollected |= AskCurrentValues(sr);

                            #endregion

                            #region Events ================================================================================================

                            AskEventLogs(sr);

                            #endregion

                            #region Comandi

                            SendCommands(sr, new GmeDlmsCommandsFromMdmTnv(this));

                            #endregion
                        }
                        else
                        {
                            sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
                        }
                    }
                    else
                    {
                        SetCommunicationResultForCallWithParameters(sr);
                    }
                    if (!someDataCollected)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - No new data acquired");
                    }
                }
            }
            catch (System.IO.IOException ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - IO-Exception {ex.Message}");
                sr.CommunicationResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception {ex.Message}");
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Strategy terminated for {executeResult}");
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }


        private MeterCommunicationResult AssociationWithSecurityLevelLow()
        {
            dlmsProtocolTnv.RequestRelease();

            if (dlmsProtocolTnv is DlmsHdlcIskraProtocolTnv)
                return (dlmsProtocolTnv as DlmsHdlcIskraProtocolTnv).AssociationWithSecurityLevelLow();
            else
                return (dlmsProtocolTnv as DlmsIskraProtocolTnv).AssociationWithSecurityLevelLow();
        }


        private bool AskScaler()
        {
            return AskScaler(
                DlmsObjectId.ElectricalDemandEP_MT880, DlmsAttributeId.Attr3,
                DlmsObjectId.ElectricalTotEP_MT880, DlmsAttributeId.Attr3,
                DlmsObjectId.ElectricalMaxEP_MT880, DlmsAttributeId.Attr3
                );
        }

        #region Clock

        /// <summary>
        /// Questa versione impedisce il set del clock nel giorno di cambio ora solare/legale
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        protected override bool Syncronize(TimeSpan offset)
        {
            ClockValue TimeToSet = GetTimeForSync(offset);

            if ((TimeToSet.When.Date == CalendarHelper.GetEndOfDaylightSaving(TimeToSet.When.Year).Date) || (TimeToSet.When.Date == CalendarHelper.GetStartOfDaylightSaving(TimeToSet.When.Year).Date))
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Set clock is not permitted today because of the DST change");
                return false;
            }
            return (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, TimeToSet) == DlmsResult.Success);
        }

        public override ClockValue GetTimeForSync(TimeSpan offset)
        {
            //Qui si sta supponendo che la timezone del dispositivo sia la stessa in anagrafica (perchè si è fatto il set in precedenza). Potrebbe non essere vero
            ClockValue result = base.GetTimeForSync(offset);
            //Trasformiamo la  deviazione nello stesso formato in cui ce l'ha data (negativa)
            result.Gmt = (sbyte)-result.Gmt;
            //Gmt è solo la deviazione
            if (result.IsLegal)     //In caso di ora legale la routine DLMS standard aggiungerà un'ora alla deviazione del TMZ anziché sottrarla
                result.Gmt -= 2;    //quindi ora, per compensare, preparo un TMZ più basso
            return result;
        }

        public override short GetTimeZone(ClockValue cv)
        {
            //Nota: Siccome abbiamo visto che in regime di ora legale la deviazione è -120 mentre la daylight_savings_deviation
            // (attributo 7 del clock) è +60 dobbiamo impostare la timezone a -60 nel caso di zona 1 altrimenti con l'ora legale avremmo una 
            // deviazione di zero. 
            // Si suppone che l'attributo 3 (timezone) anche in scrittura sia interpretato come la deviazione da UTC comprendendo l'ora legale (quindi d'estate bisogna scrivere -120 per la timezone)
            //return (Int16)(cv.Gmt * -60 + (cv.IsLegal ? -60 : 0));
            //return (Int16)(-GetTimeZoneAsDeviation(cv));

            // Invece nell'attr. 3 bisogna fornire solo la deviazione 
            return (short)(-GetTimeZoneAsTmz(cv));
        }

        #endregion Clock

        #region Periodiche - Meter Information

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //Versione del firmware attivo 1-0:0.2.0*255
                LoadValue(sr, DlmsObjectId.ActiveFirmwareIdentifier1, DlmsAttributeId.Attr2);

                ////Controllo che gli oggetti registrati nella curva di carico siano quelli attesi
                //// Teoricamente sono programmabili quindi un cliente potrebbe averci messo degli oggetti diversi o nell'ordine diverso
                AskValue(DlmsObjectId.LoadProfileRecordingPeriod1, DlmsAttributeId.Attr3, out object obj);  // Capturer object
                if (!DlmsIskraDataManagerTnv.Check_LoadProfileRecordingPeriod1((DlmsValueAndType[])obj))
                {
                    //sr.ComunicInfo.instantDataRead = false;  è così di default
                    executeResult = MeterCommunicationResult.NOK_InternalError;
                    throw new FormatException("Objects captured in Load Profile are not standard");
                }
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - method not executed for '{executeResult}' error");
            }
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Method 'AskForMeterConfigurationParameters' not defined for this strategy ({LogHelper.GetStringAfterLastChar(this.GetType().ToString(), '.')})");
        }

        #endregion Periodiche - Meter Information

        #region Load Profile

        #endregion

        #region Billing

        public bool AskDbaseBilling(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Method not executed due to previous error {executeResult}");
                return false;
            }
            if (anagrafica.KPDR == null)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Load Profile skipped cause meter not present in TraceMeasureRange (directive)");
                return false;
            }

            DateTime dtStart = DateTime.Now;
            dtStart = new DateTime(dtStart.Year, dtStart.Month, 1);
            dtStart = dtStart.AddMonths(-MAX_MONTHS_STORED);
            if (dtStart < anagrafica.DTI)
                dtStart = anagrafica.DTI;

            List<DaysInterval> lMissing = anagrafica.Parameters.GetMissings(OutType.DFA, dtStart, DateTime.Now).Split(ushort.MaxValue);
            if (lMissing == null)
                return false;
            if (lMissing.Count == 0)
                return false;

            foreach (DaysInterval daysInterval in lMissing)
            {
                //Caso del mensile, voglio evitare di chiedere un intervallo per una parte di un mese di cui ho già ricevuto (dovrebbe servire nel caso le tracemeasures non fossero accurate)
                if (daysInterval.Start.Month == daysInterval.End.Month &&
                    daysInterval.Start.Day != 1)
                    continue;   //Non effettuo richieste per giorni dello stesso mese che non iniziano dal 1°

                dlmsBaseDataManagerTnv.GetDeviceTimeInterval(DataHelper.Period.Billing, daysInterval, out DateTime dtStartTime, out DateTime dtEndTime);

                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking Billing for records between {dtStartTime} and {dtEndTime}");
                DlmsReceivedData DlmsData = AskTimedSelectiveAccess(DlmsObjectId.Dbase_Billing_Period_Schema1, dtStartTime, dtEndTime);
                if (DlmsData == null)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - ERROR Billing info response is NULL");
                    return false;
                }
                else if (!DlmsData.Success)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Access error reading {DlmsObjectId.Dbase_Billing_Period_Schema1}: {DlmsData.DlmsResult}");
                    return false;
                }
                else if (DlmsData.ArrayElements < 0)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received answer for DBase request is NOT an array!");
                    return false;
                }

                // Extract Billing Values
                sr.Readings.AddRange(ExtractValues(DlmsData));
            }
            return true;
        }

        public bool IsStandardLoadProfile(DlmsReceivedData dlmsReceivedData)
        {
            DlmsValueAndType[] fields = dlmsReceivedData.dlmsValueAndType.value as DlmsValueAndType[];
            DlmsValueAndType[] structFields = fields[0].value as DlmsValueAndType[];

            return structFields[3].dlmsDataType == DlmsDataType.OctetString;
        }

        public List<MeterReading> ExtractValuesStandardProfile(DlmsReceivedData dlmsReceivedData)
        {
            //Le seguenti tre righe dovrebbero essere superflue ma meglio essere sicuri
            if (dlmsReceivedData == null || dlmsReceivedData.ArrayElements <= 0)
                return null;           //Meglio tornare null per indicare che qualcosa è andato storto e non è possibile sapere se i dati fossero comunque presenti

            List<MeterReading> lResult = new List<MeterReading>();
            DateTime PeriodoFatturazione;
            DlmsValueAndType[] fields = dlmsReceivedData.dlmsValueAndType.value as DlmsValueAndType[];

            foreach (DlmsValueAndType field in fields)
            {
                DlmsValueAndType[] structFields = field.value as DlmsValueAndType[];

                PeriodoFatturazione = DlmsDataManagerTnv.CosemOctetStringToDateTime((byte[])structFields[0].value);

                // Fatturazione Energia attiva importata 
                lResult.Add(ExtractMeterReading((ulong)structFields[4].value, OutType.Tot_EP_pf, PeriodoFatturazione));

                //Fatturazione Energia attiva esportata
                lResult.Add(ExtractMeterReading((ulong)structFields[8].value, OutType.Tot_EPexp_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QI),(+Ri)
                lResult.Add(ExtractMeterReading((ulong)structFields[12].value, OutType.Tot_EQInd_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QII),(+Rc)
                lResult.Add(ExtractMeterReading((ulong)structFields[16].value, OutType.Tot_EQCap_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QIII), (-Ri)
                lResult.Add(ExtractMeterReading((ulong)structFields[20].value, OutType.Tot_EQexpInd_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QIV),(-Rc)
                lResult.Add(ExtractMeterReading((ulong)structFields[24].value, OutType.Tot_EQexpCap_pf, PeriodoFatturazione));

                // Fatturazione Max Potenza Importata 
                //Nota! avremmo anche il timestamp di quando si è verificato il picco ma essendo una fatturazione si riporta il timestamp di fine fatturazione
                lResult.Add(ExtractMeterReading((uint)structFields[2].value, OutType.PiccoPotAtt_pf, PeriodoFatturazione));

                // Fatturazione Max Potenza Esportata  
                //Nota! avremmo anche il timestamp di quando si è verificato il picco ma essendo una fatturazione si riporta il timestamp di fine fatturazione
                lResult.Add(ExtractMeterReading((uint)structFields[6].value, OutType.PiccoPotAttExp_pf, PeriodoFatturazione));

                //Segnalo nelle TraceMeasure che il periodo è stato acquisito così viene riportato nella sr e nella DTM
                DaysInterval di = GetMensile(PeriodoFatturazione);
                anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);
            }
            ApplyScaler(lResult);
            return lResult;
        }

        public List<MeterReading> ExtractValuesNonStandardProfile(DlmsReceivedData dlmsReceivedData)
        {
            //Le seguenti tre righe dovrebbero essere superflue ma meglio essere sicuri
            if (dlmsReceivedData == null || dlmsReceivedData.ArrayElements <= 0)
                return null;           //Meglio tornare null per indicare che qualcosa è andato storto e non è possibile sapere se i dati fossero comunque presenti

            List<MeterReading> lResult = new List<MeterReading>();
            DateTime PeriodoFatturazione;
            DlmsValueAndType[] fields = dlmsReceivedData.dlmsValueAndType.value as DlmsValueAndType[];

            foreach (DlmsValueAndType field in fields)
            {
                DlmsValueAndType[] structFields = field.value as DlmsValueAndType[];

                PeriodoFatturazione = DlmsDataManagerTnv.CosemOctetStringToDateTime((byte[])structFields[0].value);

                // Fatturazione Energia attiva importata 
                lResult.Add(ExtractMeterReading((ulong)structFields[2].value, OutType.Tot_EP_pf, PeriodoFatturazione));

                //Fatturazione Energia attiva esportata
                lResult.Add(ExtractMeterReading((ulong)structFields[3].value, OutType.Tot_EPexp_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QI),(+Ri)
                lResult.Add(ExtractMeterReading((ulong)structFields[4].value, OutType.Tot_EQInd_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QII),(+Rc)
                lResult.Add(ExtractMeterReading((ulong)structFields[5].value, OutType.Tot_EQCap_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QIII), (-Ri)
                lResult.Add(ExtractMeterReading((ulong)structFields[6].value, OutType.Tot_EQexpInd_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QIV),(-Rc)
                lResult.Add(ExtractMeterReading((ulong)structFields[7].value, OutType.Tot_EQexpCap_pf, PeriodoFatturazione));

                // Fatturazione Max Potenza Importata per fascia, riporto il massimo
                uint[] MaxDemand = new uint[] { (uint)structFields[17].value, (uint)structFields[19].value, (uint)structFields[21].value };

                lResult.Add(ExtractMeterReading(MaxDemand.Max(), OutType.PiccoPotAtt_pf, PeriodoFatturazione));

                // Il Max Potenza Esportata non è presente, scelgo di crearlo con valore zero per evitare problemi per la fatturazione                         
                lResult.Add(ExtractMeterReading(0, OutType.PiccoPotAttExp_pf, PeriodoFatturazione));

                //Segnalo nelle TraceMeasure che il periodo è stato acquisito così viene riportato nella sr e nella DTM
                DaysInterval di = GetMensile(PeriodoFatturazione);
                anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);
            }
            ApplyScaler(lResult);
            return lResult;
        }

        public List<MeterReading> ExtractValues(DlmsReceivedData dlmsReceivedData)
        {
            //Le seguenti tre righe dovrebbero essere superflue ma meglio essere sicuri
            if (dlmsReceivedData == null || dlmsReceivedData.ArrayElements <= 0)
                return null;           //Meglio tornare null per indicare che qualcosa è andato storto e non è possibile sapere se i dati fossero comunque presenti

            if (IsStandardLoadProfile(dlmsReceivedData))
                return ExtractValuesStandardProfile(dlmsReceivedData);
            else
                return ExtractValuesNonStandardProfile(dlmsReceivedData);
        }

        public MeterReading ExtractMeterReading(ulong? valore, OutType OT, DateTime dt)
        {
            MeterReading mr = new MeterReading();
            mr.Timestamp = dt;
            mr.PhysicalQuantity = OT;
            if (valore != null)
            {
                mr.Value = valore;
                mr.Check = ValidityCheck.Ok;
            }
            else
            {
                mr.Value = 0;
                mr.Check = ValidityCheck.Null;
            }
            return mr;
        }

        #endregion

        #region Istantanei

        protected bool AskCurrentValues(IStrategyResult sr)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                return false;
            }
            object obj;
            MeterReading mr;
            List<MeterReading> list = new List<MeterReading>();
            DateTime Adesso = DateTime.Now;
            // Active Imported  ---------------------------
            if (AskValue(DlmsObjectId.ElectricalTotEP_MT880, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EP, Check = ValidityCheck.Ok, Value = (UInt64)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Active Exported  ---------------------------
            if (AskValue(DlmsObjectId.ElectricalTotEPExp_MT880, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EPexp, Check = ValidityCheck.Ok, Value = (UInt64)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Inductive Imported  ---------------
            if (AskValue(DlmsObjectId.ElectricalTotEQInd_MT880, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQInd, Check = ValidityCheck.Ok, Value = (UInt64)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Capacitive Imported  --------------
            if (AskValue(DlmsObjectId.ElectricalTotEQCap_MT880, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQCap, Check = ValidityCheck.Ok, Value = (UInt64)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Inductive Exported  ---------------
            if (AskValue(DlmsObjectId.ElectricalTotEQIndExp_MT880, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQexpInd, Check = ValidityCheck.Ok, Value = (UInt64)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // Reactive Capacitive Exported  --------------
            if (AskValue(DlmsObjectId.ElectricalTotEQCapExp_MT880, DlmsAttributeId.Attr2, out obj))
            {
                mr = new MeterReading() { PhysicalQuantity = OutType.Tot_EQexpCap, Check = ValidityCheck.Ok, Value = (UInt64)obj, Timestamp = Adesso };
                list.Add(mr);
            }

            // I massimi della potenza attiva sul manuale ci sono ma quando si chiedono al meter si ottiene un errore di ObjectUndefined, forse non è formattata bene la richiesta
            //// Max Active Imported  -----------------------
            //if (AskValue(DlmsObjectId.ElectricalMaxEP_MT880, DlmsAttributeId.Attr2, out obj))
            //{
            //    mr = new MeterReading() { PhysicalQuantity = OutType.PiccoPotAtt_Curr, Check = ValidityCheck.Ok, Value = (UInt64)obj };
            //    list.Add(mr);
            //}

            //// Max Active Exported  -----------------------
            //if (AskValue(DlmsObjectId.ElectricalMaxEPExp_MT880, DlmsAttributeId.Attr2, out obj))
            //{
            //    mr = new MeterReading() { PhysicalQuantity = OutType.PiccoPotAttExp_Curr, Check = ValidityCheck.Ok, Value = (UInt64)obj };
            //    list.Add(mr);
            //}

            //Scaling  ------------------------------------
            ApplyScaler(list);
            sr.Readings.AddRange(list);
            return true;
        }

        #endregion
    }

    #region block request helper
    public class DlmsIskraBlockRequestHelperTnv : DlmsBlockRequestHelperTnv
    {
        public DlmsIskraBlockRequestHelperTnv(StrategyRegistryEnhanced anagrafica, DlmsDataManagerTnv dataManager, bool loadUncomplete) : base(anagrafica, dataManager, loadUncomplete)
        {
        }

        protected override DaysIntervalsCollection ForceReadDTI(DaysIntervalsCollection diMissingDays, DateTime dtBeginCollection)
        {
            if (diMissingDays.CountDays != 0)
            {
                //Se tra i missing c'è la DTI allora non faccio niente
                if (diMissingDays.Contains(anagrafica.DTI.Date))  // Attenzione, l'ora della DTI é sempre 00:00
                { /*do nothing*/ }
                else
                {
                    // Se MissingDays non è vuoto e il più vecchio mancante è il giorno dopo la DTI chiedo anche la DTI    
                    if (diMissingDays.Oldest == anagrafica.DTI.AddDays(1))
                        diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
                }
            }
            else
            {
                //Se MissingDays è vuoto controllo la EndDate e se è il giorno della DTI chiedo comunque la DTI
                if (dtBeginCollection == anagrafica.DTI)
                    diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
            }
            return diMissingDays;
        }
    }
    #endregion block request helper
}
