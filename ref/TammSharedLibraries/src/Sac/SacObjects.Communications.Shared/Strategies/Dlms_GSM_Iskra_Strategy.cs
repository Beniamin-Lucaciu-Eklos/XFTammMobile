using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_GSM_Iskra_Strategy : Dlms_GME_Strategy
    {
        public Dlms_GSM_Iskra_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_Iskra_DataManager((TimeZoneHelper.Zone)anagrafica.TMZ, anagrafica.DTI);
            if (_Protocol != null)
            {
                _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock);
                // Timeout ereditati da altri dispositivi ma lasciati per sicurezza. 
                _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(40);
                _Protocol.InactivityTimeouts.WaitingBody = TimeSpan.FromSeconds(40);
                GestoreClock = new ClockHandlerISKRAOffsetLimited(this, TimeSpan.FromMinutes(10));
            }
            blockRequestHelper = new DlmsIskraBlockRequestHelper(anagrafica, (Dlms_DataManager)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
        }


        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.PowerMeter);
            try
            {
                if (!PrepareStartingInfo(communicationMode, sr))
                {
                    return sr;
                }

                //Se è un test di chiamata e il set del clock è disabilitato esco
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

                            SendCommands(sr, new GME_DLMSCommandsFromMDM(this));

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
                        LoggerManager.Info("ID {0} - No new data acquired", anagrafica.IDTLT);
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
            _Protocol.RequestRelease();

            if (_Protocol is DlmsHdlcIskraProtocol)
                return (_Protocol as DlmsHdlcIskraProtocol).AssociationWithSecurityLevelLow();
            else
                return (_Protocol as DlmsIskraProtocol).AssociationWithSecurityLevelLow();
        }


        private bool AskScaler()
        {
            return AskScaler(
                DlmsObjectId.ElectricalDemandEP_MT880, DlmsAttributeId.Attr3,
                DlmsObjectId.ElectricalTotEP_MT880, DlmsAttributeId.Attr3,
                DlmsObjectId.ElectricalMaxEP_MT880, DlmsAttributeId.Attr3
                );
        }

        #region clock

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

        public override Int16 GetTimeZone(ClockValue cv)
        {
            //Nota: Siccome abbiamo visto che in regime di ora legale la deviazione è -120 mentre la daylight_savings_deviation
            // (attributo 7 del clock) è +60 dobbiamo impostare la timezone a -60 nel caso di zona 1 altrimenti con l'ora legale avremmo una 
            // deviazione di zero. 
            // Si suppone che l'attributo 3 (timezone) anche in scrittura sia interpretato come la deviazione da UTC comprendendo l'ora legale (quindi d'estate bisogna scrivere -120 per la timezone)
            //return (Int16)(cv.Gmt * -60 + (cv.IsLegal ? -60 : 0));
            //return (Int16)(-GetTimeZoneAsDeviation(cv));

            // Invece nell'attr. 3 bisogna fornire solo la deviazione 
            return (Int16)(-GetTimeZoneAsTmz(cv));
        }

        #endregion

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
                if (!Dlms_Iskra_DataManager.Check_LoadProfileRecordingPeriod1(obj))
                {
                    //sr.ComunicInfo.instantDataRead = false;  è così di default
                    executeResult = MeterCommunicationResult.NOK_InternalError;
                    throw new Exception("Objects captured in Load Profile are not standard");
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

        #endregion

        #region Load Profile

        //protected override DaysIntervalsCollection ForceReadDTI(DaysIntervalsCollection diMissingDays, DateTime EndCollection)
        //{
        //    if (diMissingDays.CountDays != 0)
        //    {
        //        //Se tra i missing c'è la DTI allora non faccio niente
        //        if (diMissingDays.Contains(anagrafica.DTI.Date))  // Attenzione, l'ora della DTI é sempre 00:00
        //        { }
        //        else
        //        {
        //            // Se MissingDays non è vuoto e il più vecchio mancante è il giorno dopo la DTI chiedo anche la DTI    
        //            if (diMissingDays.Oldest == anagrafica.DTI.AddDays(1))
        //                diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
        //        }
        //    }
        //    else
        //    {
        //        //Se MissingDays è vuoto controllo la EndDate e se è il giorno della DTI chiedo comunque la DTI
        //        if (EndCollection == anagrafica.DTI)
        //            diMissingDays.InsertSingleDay(anagrafica.DTI.Date);
        //    }
        //    return diMissingDays;
        //}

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

                DateTime dtStartTime, dtEndTime;
                XmlDocument xmlDocResponse;
                ThisDataManager.GetDeviceTimeInterval(DataHelper.Period.Billing, daysInterval, out dtStartTime, out dtEndTime);
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking Billing for records between {dtStartTime} and {dtEndTime}");
                int iArrayElements = AskTimedSelectiveAccess(DlmsObjectId.Dbase_Billing_Period_Schema1, dtStartTime, dtEndTime, out xmlDocResponse);
                if (iArrayElements == -2)
                    return false;
                else if (iArrayElements == -1)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received answer for DBase request is NOT an array!");
                    return false;
                }

                //XmlDocument xmlDocResponse = AskXmlResponse(DlmsObjectId.Dbase_Billing_Period_Schema1, DlmsAttributeId.Attr2);
                if (xmlDocResponse == null)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - ERROR Billing info response is NULL");
                    return false;
                }

                // Extract Billing Values
                sr.Readings.AddRange(ExtractValues(xmlDocResponse));

            }

            return true;
        }

        //TMBL [SHARED_SAC] Public for Tamm Mobile
        public List<MeterReading> ExtractValues(XmlDocument xmlDocResponse)
        {
            XmlNodeList structures = xmlDocResponse.SelectNodes("//Data/Array/Structure");
            DateTime PeriodoFatturazione;
            List<MeterReading> list = new List<MeterReading>();

            foreach (XmlNode node in structures)
            {
                PeriodoFatturazione = Dlms_DataManager.CosemOctetStringToDateTime(node.ChildNodes[0].Attributes["Value"].Value);
                //PeriodoFatturazione = BaseTime.ConvertDeviceToRemoteTime(eventLog.DateTime);

                // Fatturazione Energia attiva importata 
                list.Add(ExtractMeterReading(node.ChildNodes[4].Attributes["Value"].Value, OutType.Tot_EP_pf, PeriodoFatturazione));

                //Fatturazione Energia attiva esportata
                list.Add(ExtractMeterReading(node.ChildNodes[8].Attributes["Value"].Value, OutType.Tot_EPexp_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QI),(+Ri)
                list.Add(ExtractMeterReading(node.ChildNodes[12].Attributes["Value"].Value, OutType.Tot_EQInd_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QII),(+Rc)
                list.Add(ExtractMeterReading(node.ChildNodes[16].Attributes["Value"].Value, OutType.Tot_EQCap_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QIII), (-Ri)
                list.Add(ExtractMeterReading(node.ChildNodes[20].Attributes["Value"].Value, OutType.Tot_EQexpInd_pf, PeriodoFatturazione));

                // Fatturazione Energia reattiva (QIV),(-Rc)
                list.Add(ExtractMeterReading(node.ChildNodes[24].Attributes["Value"].Value, OutType.Tot_EQexpCap_pf, PeriodoFatturazione));

                // Fatturazione Max Potenza Importata 
                //Nota! avremmo anche il timestamp di quando si è verificato il picco ma essendo una fatturazione si riporta il timestamp di fine fatturazione
                list.Add(ExtractMeterReading(node.ChildNodes[2].Attributes["Value"].Value, OutType.PiccoPotAtt_pf, PeriodoFatturazione));

                // Fatturazione Max Potenza Esportata  
                //Nota! avremmo anche il timestamp di quando si è verificato il picco ma essendo una fatturazione si riporta il timestamp di fine fatturazione
                list.Add(ExtractMeterReading(node.ChildNodes[6].Attributes["Value"].Value, OutType.PiccoPotAttExp_pf, PeriodoFatturazione));

                //Segnalo nelle TraceMeasure che il periodo è stato acquisito così viene riportato nella sr e nella DTM
                DaysInterval di = GetMensile(PeriodoFatturazione);
                anagrafica.Parameters.MeasureAcquired(OutType.DFA, di);
            }
            ApplyScaler(list);
            return list;
        }

        public MeterReading ExtractMeterReading(string valore, OutType OT, DateTime dt)
        {
            MeterReading mr = new MeterReading();
            mr.Timestamp = dt;
            mr.PhysicalQuantity = OT;
            if (valore != null)
            {
                mr.Value = Dlms_DataManager.CosemHexStringToUlong(valore);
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
    public class DlmsIskraBlockRequestHelper : DlmsBlockRequestHelper
    {
        public DlmsIskraBlockRequestHelper(StrategyRegistryEnhanced anagrafica, Dlms_DataManager dataManager, bool loadUncomplete) : base(anagrafica, dataManager, loadUncomplete)
        {
        }

        protected override DaysIntervalsCollection ForceReadDTI(DaysIntervalsCollection diMissingDays, DateTime dtBeginCollection)
        {
            if (diMissingDays.CountDays != 0)
            {
                //Se tra i missing c'è la DTI allora non faccio niente
                if (diMissingDays.Contains(anagrafica.DTI.Date))  // Attenzione, l'ora della DTI é sempre 00:00
                { }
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
