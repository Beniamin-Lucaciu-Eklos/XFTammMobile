using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.GnModbusInfo;

namespace SACObjects.Communications.Strategies
{
    public class GasNaturalModbusStrategy : BaseStrategy
    {
        //private readonly TimeSpan GN_OFG = new TimeSpan(6, 0, 0);

        public GasNaturalModbusStrategy(GNModbusProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new GNModbusDataManager(TimeZoneHelper.OFG_STANDARD_GAS);
            ((GNModbusDataManager)BaseDataMan).getModuleDescriptorMethod = ((GNModbusProtocol)baseProtocol).getModuleDescriptor;
            ((GNModbusDataManager)BaseDataMan).getObjectDescriptorMethod = ((GNModbusProtocol)baseProtocol).getObjectDescriptor;
            int index = 0;
            try
            {
                //((GNModbusDataManager)BaseDataMan).LastAlarmDates[index++] = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE1) ?? DateTime.MinValue;
                //((GNModbusDataManager)BaseDataMan).LastAlarmDates[index++] = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE2) ?? DateTime.MinValue;
                //((GNModbusDataManager)BaseDataMan).LastAlarmDates[index++] = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE3) ?? DateTime.MinValue;
                //((GNModbusDataManager)BaseDataMan).LastAlarmDates[index++] = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE4) ?? DateTime.MinValue;
                //((GNModbusDataManager)BaseDataMan).LastAlarmDates[index++] = SACUtils.UnpackDateTimeSec(anagrafica.CODEVE5) ?? DateTime.MinValue;

                ((GNModbusDataManager)BaseDataMan).LastAlarmCodeves[index++] = string.IsNullOrEmpty(anagrafica.CODEVE1) ? 0 : UInt32.Parse(anagrafica.CODEVE1);
                ((GNModbusDataManager)BaseDataMan).LastAlarmCodeves[index++] = string.IsNullOrEmpty(anagrafica.CODEVE2) ? 0 : UInt32.Parse(anagrafica.CODEVE2);
                ((GNModbusDataManager)BaseDataMan).LastAlarmCodeves[index++] = string.IsNullOrEmpty(anagrafica.CODEVE3) ? 0 : UInt32.Parse(anagrafica.CODEVE3);
                ((GNModbusDataManager)BaseDataMan).LastAlarmCodeves[index++] = string.IsNullOrEmpty(anagrafica.CODEVE4) ? 0 : UInt32.Parse(anagrafica.CODEVE4);
                ((GNModbusDataManager)BaseDataMan).LastAlarmCodeves[index++] = string.IsNullOrEmpty(anagrafica.CODEVE5) ? 0 : UInt32.Parse(anagrafica.CODEVE5);
            }
            catch (Exception)
            {
                string errorString = string.Format("Invalid value for CODEVE{0} of pdr {1}", index, anagrafica.IDTLT);
                LoggerManager.Error(errorString);
                throw new Exception(errorString);
            }
        }
        protected GNModbusDataManager _DataManager { get { return (GNModbusDataManager)BaseDataMan; } }
        private int GN_MAX_DAYS_STORED = 35;

        GNModbusDataManager GNDataManager { get { return ((GNModbusDataManager)BaseDataMan); } }
        GNModbusProtocol GNProtocol { get { return ((GNModbusProtocol)baseProtocol); } }

        public long clockDisplacementTicks = 0;

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            try
            {
                sr.CommunicationResult = executeResult;

                //Prima di tutto chiedo i base address dei vari moduli.
                //Potrei spostare questa chiamata nel protocollo.
                //Nella identification quando la getPdrByIDTLT ha restituito un PDR non nullo.
                updateModuleAddressess();

                //Leggo tuti i dati interessanti della linea
                readAllData();
            }
            catch (Exception ex)
            {
                LoggerManager.Warn($"Errore: " + ex.Message, ex);
                executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            }
            sr.CommunicationResult = executeResult;
            return sr;
        }

        //Questo metodo chiede al meter gli indirizzi base dei moduli del meter. 
        //E con i risultati aggiorna la lista slaveDescriptors contenuta nel protocollo.
        //Potrei spostare questo metodo nel protocollo e chiamarlo nella identification 
        //quando la getPdrByIDTLT ha restituito un PDR non nullo.
        private void updateModuleAddressess()
        {
            //Provo a chiedere i 4 base address delle linee tutti in sieme in un solo pacchetto.
            byte[] receivedBytes;

            //Indirizzi delle 4 linee
            receivedBytes = ReadObject(Module.GlobalRegisters, GNObjName.M_BaseAdd_Lines);
            GNProtocol.updateLinesModuleDescriptors(receivedBytes);

            //Indirizzi dei 4 logger
            receivedBytes = ReadObject(Module.GlobalRegisters, GNObjName.M_BaseAdd_Loggers);
            GNProtocol.updateLoggersModuleDescriptors(receivedBytes);

            GNProtocol.dumpModules();
            GNDataManager.modulesNumber = GNProtocol.moduleDescriptors.Count;
        }

        //Posso cambiare questo metodo per cambiare l'ordine di lettira dei dati.
        private void readAllData()
        {
            foreach (ModuleDescriptor md in GNProtocol.moduleDescriptors)
            {
                //readModuleData(md.module);
                readModuleData(md);
            }
        }

        private bool adjustLineClock(ModuleDescriptor md, DateTime meterTime, out double lineClockDisplacement)
        {
            #region Aggiustamento clock ***************************************************************************************

            // Il Meter Time dovrebbe essere UTC ma allora non come si fa a mettere il TimeZone ed il DST per far sì che il display visualizzi l'ora locale giusta?
            // Per lasciare le cose come sono in questo momento il valore riportato dal device viene interpretato come UTC + 1
            // (Corrispodente al settaggio: DST = WEurope e TMZ = 0)
            LoggerManager.Warn("ID {0} - L'ora riportata dal dispositivo è {1} (UTC)", anagrafica.IDTLT, meterTime);
            meterTime -= TimeSpan.FromHours(1);
            LoggerManager.Warn("ID {0} - Ma per far funzionare le cose viene ridotta a {1} (UTC)", anagrafica.IDTLT, meterTime);

            #endregion

            //Il MeterTime è UTC, per fare la differenza non devo usare il localTime
            DateTime UTCnow = DateTime.UtcNow;

            TimeSpan tsDifference = UTCnow.Subtract(meterTime);
            lineClockDisplacement = tsDifference.TotalSeconds;
            clockDisplacementTicks = tsDifference.Ticks;//Ahia! se ho più linee non funziona niente. Usa un dizionario modulo displacement

            //In base alla differenza eseguo per l'azione adeguata secodo lo standard CTR
            //if (tsDifference.Duration().TotalMinutes < lowerLimitOfMinutesOfDistanceToSkipSetDateTime)
            if (tsDifference.Duration() < TimeLimitToSkipSetClock.Lower)
            {
                LoggerManager.Warn("ID {0} - Time difference ({1:0.0} minutes) too low, do nothing.", anagrafica.IDTLT, tsDifference.Duration().TotalMinutes);
                return true;
            }
            //else if (tsDifference.Duration().TotalMinutes > upperLimitOfMinutesOfDistanceToSkipSetDateTime)
            else if (tsDifference.Duration() > TimeLimitToSkipSetClock.Upper)
            {
                LoggerManager.Warn("ID {0} - Time difference ({1:0.0} minutes) too high, unable to be remotely set.", anagrafica.IDTLT, tsDifference.Duration().TotalMinutes);
                return false;
            }
            else
            {
                LoggerManager.Info("ID {0} - Time difference ({1:0.0} minutes) in range to be set.", anagrafica.IDTLT, tsDifference.Duration().TotalMinutes);
                LoggerManager.Info("ID {0} - Imposto la nuova ora: {1} (UTC).", anagrafica.IDTLT, UTCnow);

                #region Aggiustamento clock ***********************************************************************************

                //L'ora deve essere riportata in UTC+1 per far funzionare la strategia
                UTCnow += TimeSpan.FromHours(1);
                LoggerManager.Warn("ID {0} - Imposto l'ora aggiustata: {1} (UTC+1).", anagrafica.IDTLT, UTCnow);

                #endregion

                uint seconds = EpochLibrary.Unix.FromDateTime(UTCnow);
                LoggerManager.Info("ID {0} - UnixTime = {1}.", anagrafica.IDTLT, seconds);

                byte[] bytes = BitConverter.GetBytes(UintHelper.SwapUint(seconds));
                LoggerManager.Info("ID {0} - sto scrivendo: bytes = {1}.", anagrafica.IDTLT, StringByteHelper.ByteArrayToString(bytes));

                //Qui sono sicuro che il modulo sia una linea
                GNModbusObjectDescriptor objDesc = GNProtocol.getObjectDescriptor(md, GNObjName.Date);
                WriteObject(md, objDesc, bytes);
                return true;
            }
        }


        private void readModuleData(ModuleDescriptor md)
        {
            if (GnModbusInfo.IsGlobal(md.module))
            {
                readGlobalData(md);
            }
            else if (GnModbusInfo.IsLine(md.module))
            {
                readLineData(md);
            }
            else if (GnModbusInfo.IsLogger(md.module))
            {
                readLoggerData(md);
            }
        }

        private void readGlobalData(ModuleDescriptor md)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                if (GnModbusInfo.IsGlobal(md.module))
                {
                    try
                    {
                        //byte[] readBytes;
                        //GNModbusObjectDescriptor objDesc;
                        GNModbusPostPorcessGroup ppg = new GNModbusPostPorcessGroup(md);

                        //Leggo lo stato globale del converter
                        //objDesc = GNProtocol.getObjectDescriptor(md, GNObjName.Status);
                        //readBytes = ReadObject(md, objDesc);
                        //ppg.ppUnits.Add(new GNModbusPostPorcessUnit(objDesc, readBytes));

                        RetriveObject(md, GNObjName.Status, ppg);
                        GNDataManager.postPorcessGroups.Add(ppg);
                    }
                    catch (Exception)
                    {
                        //Qui dovrei trovare un modo per specificare il tipo di eccezione.
                        //Communque una eccezione dnella lettura o nella scrittura implica un timeout.
                        executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                    }
                }
                else
                {
                    LoggerManager.Warn("The module {0} is not the global module!", md.module.ToString());
                }
            }
            else
            {
                LoggerManager.Warn("ID {0}: Per un errore di tipo {1} non eseguo il metodo.", anagrafica.IDTLT, executeResult);
            }
        }


        private void readLineData(ModuleDescriptor md)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                if (GnModbusInfo.IsLine(md.module))
                {
                    try
                    {
                        PeriodicUpdate periods = GetAskDataPeriods();
                        LoggerManager.Debug("ID {0} - Periodic data to read: {1}", anagrafica.IDTLT, periods);

                        byte[] readBytes;
                        GNModbusObjectDescriptor dateObjDesc;
                        GNModbusPostPorcessGroup ppg = new GNModbusPostPorcessGroup(md);

                        //Leggo la data della linea
                        dateObjDesc = GNProtocol.getObjectDescriptor(md, GNObjName.Date);
                        readBytes = ReadObject(md, dateObjDesc);
                        uint uiSeconds = UintHelper.ByteArrToUInt(readBytes, 0, 4);
                        LoggerManager.Debug("{0} uiSeconds = {1}", md.module.ToString(), uiSeconds);
                        //Nella documentazione si dice che la data della linea è in UTC
                        //ATTENZIONE!! Non posso andare in UTC ed aumentare di uno perchè in UTC non esiste la DST
                        //ppg.timeStamp = uiSeconds == 0xFFFFFFFF ? CalendarHelper.unixTimeToDateTime(0) : CalendarHelper.unixTimeToDateTime((int)uiSeconds);
                        //if (ppg.timeStamp.IsDaylightSavingTime())
                        //{
                        //    LoggerManager.All(string.Format("Modulo {0}. Sono in DST. Mi porto un'ora avanti", md.module.ToString()), LoggerLevel.Information);
                        //    ppg.timeStamp = ppg.timeStamp.AddHours(1);
                        //}
                        //LoggerManager.All(string.Format("{0} date = {1}", md.module.ToString(), ppg.timeStamp.ToString()), LoggerLevel.Information);

                        //adjustLineClock(md, ppg.timeStamp, out ppg.clockDisplacement);

                        //Modifica per consentire l'uso di dispositivi in luoghi con diversa gestione del DST rispetto al SAC
                        if (uiSeconds != 0xFFFFFFFF)
                        {
                            ppg.timeStamp = EpochLibrary.Unix.ToDateTime(uiSeconds); //In UTC
                            LoggerManager.Info("ID {0} - {1} date = {2}(UTC)", anagrafica.IDTLT, md.module, ppg.timeStamp);

                            adjustLineClock(md, ppg.timeStamp, out ppg.clockDisplacement);
                        }


                        //Leggo i volumi correnti della linea
                        RetriveObject(md, GNObjName.M_Tot_V, ppg);

                        ////Leggo i dati di linea relativi all'ora precedente
                        //RetriveObject(md, GNObjName.M_prev_hour, ppg);

                        ////Leggo i dati di linea relativi al giorno precedente
                        //RetriveObject(md, GNObjName.M_prev_day, ppg);

                        //Leggo pressione e temperatura della linea
                        RetriveObject(md, GNObjName.M_PandT, ppg);

                        ////Leggo le pressioni non metrologiche della linea
                        //RetriveObject(md, GNObjName.M_P_nm, ppg);

                        //Leggo i parametri del gas della linea
                        if (periods.HasFlag(PeriodicUpdate.Parameters))
                        {
                            RetriveObject(md, GNObjName.M_Gas_params, ppg);
                        }

                        //Leggo lo stato della linea
                        RetriveObject(md, GNObjName.Status, ppg);

                        //NON LEGGO L'ULTIMO ALLARME. LO LEGGEVO MA NON NE GESTIVO IL RISULTATO
                        ////Leggo il last alarm
                        //RetriveObject(md, GNObjName.M_LastAlarm, ppg);

                        GNDataManager.postPorcessGroups.Add(ppg);
                    }
                    catch (Exception)
                    {
                        //Qui dovrei trovare un modo per specificare il tipo di eccezione.
                        //Communque una eccezione dnella lettura o nella scrittura implica un timeout.
                        executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                    }
                }
                else
                {
                    LoggerManager.Warn("The module {0} is not a line!", md.module.ToString());
                }
            }
            else
            {
                LoggerManager.Warn("ID {0}: Per un errore di tipo {1} non eseguo il metodo", anagrafica.IDTLT, executeResult);
            }
        }


        private void readLoggerData(ModuleDescriptor md)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                if (GnModbusInfo.IsLogger(md.module))
                {
                    try
                    {
                        //Recupero l'intervallo di tempo da esaminare (dai 72 giorni indietro ad oggi,  o meno se DTI è recente)
                        DateTime dtBeginCollection, dtEndCollection;
                        computeBlockRequestDates(out dtBeginCollection, out dtEndCollection); //, profileElement.periodo);

                        List<DateTime> retrivedDays = new List<DateTime>();
                        GNModbusPostPorcessGroup ppg = new GNModbusPostPorcessGroup(md);

                        //Recupero i giorni mancanti.
                        retriveMissingDays(dtBeginCollection, md, ref retrivedDays, ppg);

                        //In caso di disallineamento tra le grandezze orarie e quelle giornaliere recupero i soli campioni giornalieri
                        retriveMissingDailySamples(dtBeginCollection, md, retrivedDays, ppg);

                        GNDataManager.postPorcessGroups.Add(ppg);
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
                        //Qui dovrei trovare un modo per specificare il tipo di eccezione.
                        //Communque una eccezione nella lettura o nella scrittura implica un timeout.
                        executeResult = MeterCommunicationResult.NOK_HostNotResponding;
                    }
                }
                else
                {
                    LoggerManager.Warn("The module {0} is not a logger!", md.module.ToString());
                }
            }
            else
            {
                LoggerManager.Warn("ID {0}: Per un errore di tipo {1} non eseguo il metodo.", anagrafica.IDTLT, executeResult);
            }
        }


        #region metodi per la lettura degli intervalli e dei giorni

        //private void retriveMissingDays(DateTime dtBeginCollection, ModuleDescriptor md, ref List<DateTime> retrivedDays, GNModbusPostPorcessGroup ppg)
        //{
        //    //Versione 5 ... alla vecchia maniera, ma chiedo giorni differenti.
        //    //Verifico la presenza dei buchi fino a ieri l'altro. Poi chiedo sempre ieri ed oggi.
        //    //Questo perchè se chiedessi solo oggi, e se il meter avesse chiamato per l'ultima volta ieri alle 16:20
        //    //nella traceMeasure il giorno di ieri sarebbe presente e quindi non lo chiederei, ma mi mancherebbero
        //    //i campioni di ieri dalle 17:00 alle 06:00 di stamattina. Per risolvere questo problema chiedi sempre anche ieri.
        //    //Questo impedisce anche di creare falsi "buchi" ossia giorni passati in cui mancano alcuni campioni.
        //    //Una soluzione migliore sarebbe quella di fare in modo che, solo per GN le traceMeasure segnalassero il giorno mancante
        //    //quando manca anche un solo campione della trace. Ma al momento non è così.
        //    DateTime currDate = dtBeginCollection;
        //    DateTime dayBeforeCurrDate = dtBeginCollection.AddDays(-1);
        //    while ((currDate >= dtBeginCollection) && (currDate < DateTime.Today.AddDays(-1)))
        //    {
        //        if (!TraceMeasures.Instance.IsMeasurePresent(anagrafica.IDTLT, OutType.Tot_Vm_h, currDate))
        //        {
        //            //Se un giorno non è nella trace Measure verifico che il giorno precedente sia presente. 
        //            //Devo chiedere nuovamente l'ultimo giorno chiesto per essere sicuro che non ci siano buchi
        //            dayBeforeCurrDate = currDate.AddDays(-1);
        //            if (TraceMeasures.Instance.IsMeasurePresent(anagrafica.IDTLT, OutType.Tot_Vm_h, dayBeforeCurrDate))
        //            {
        //                if (!retriveSingleDay(dayBeforeCurrDate, md, ppg))
        //                {
        //                    break;
        //                }
        //                retrivedDays.Add(dayBeforeCurrDate);
        //            }

        //            if (!retriveSingleDay(currDate, md, ppg))
        //            {
        //                break;
        //            }
        //            retrivedDays.Add(currDate);
        //        }
        //        currDate = currDate.AddDays(1);
        //    }

        //    DateTime yesterday = DateTime.Today.AddDays(-1);
        //    if (anagrafica.DTI <= yesterday)
        //    {
        //        if (retriveSingleDay(yesterday, md, ppg))
        //        {
        //            retrivedDays.Add(yesterday);
        //        }
        //    }
        //    retriveSingleDay(DateTime.Today, md, ppg);
        //}

        private void retriveMissingDays(DateTime dtBeginCollection, ModuleDescriptor md, ref List<DateTime> retrivedDays, GNModbusPostPorcessGroup ppg)
        {
            //Versione 6
            //Scorro tutta la trace Measure fino ad oggi compreso.
            //Se un giorno manca lo chiedo, ma prima di chiederlo verifico il giorno precedente, se il giorno 
            //precedente è presente lo chiedo perchè è l'ultimo giorno richiesto prima del buco, o l'ultimo giorno
            //richiesto in assoluto. Lo devo chiedere perchè potrebbe non esserere completo. Lo devo chiedere solo 
            //se è presente nella traceMeasure, se non fosse presente lo chiederei normalmente nel ciclo while.
            //Una volta finito il ciclo verifico se il giorno corrente è presente nella TraceMesure. Se è presente lo chiedo.
            //Anche in questo caso lo chiedo solo se è presente nella traceMeasure perchè se non fosse presente lo chiederei
            //normalmente nel ciclo while.

            //Una soluzione migliore sarebbe quella di fare in modo che, solo per GN le traceMeasure segnalassero il giorno mancante
            //quando manca anche un solo campione della trace. Ma al momento non è così.
            DateTime currDate = dtBeginCollection;
            DateTime dayBeforeCurrDate = dtBeginCollection.AddDays(-1);
            while ((currDate >= dtBeginCollection) && (currDate <= DateTime.Today))
            {
                if (!anagrafica.Parameters.IsMeasurePresent(OutType.Tot_Vm_h, currDate))
                {
                    //Se un giorno non è nella trace Measure verifico che il giorno precedente sia presente. 
                    //Devo chiedere nuovamente l'ultimo giorno chiesto per essere sicuro che non ci siano buchi
                    dayBeforeCurrDate = currDate.AddDays(-1);
                    if (anagrafica.Parameters.IsMeasurePresent(OutType.Tot_Vm_h, dayBeforeCurrDate))
                    {
                        if (!retriveSingleDay(dayBeforeCurrDate, md, ppg))
                        {
                            break;
                        }
                        retrivedDays.Add(dayBeforeCurrDate);
                    }

                    if (!retriveSingleDay(currDate, md, ppg))
                    {
                        break;
                    }
                    retrivedDays.Add(currDate);
                }
                currDate = currDate.AddDays(1);
            }

            if (anagrafica.Parameters.IsMeasurePresent(OutType.Tot_Vm_h, DateTime.Today))
            {
                retriveSingleDay(DateTime.Today, md, ppg);
            }
        }

        //private void retriveMissingDailySamples(DateTime dtBeginCollection, ModuleDescriptor md, List<DateTime> retrivedDays, GNModbusPostPorcessGroup ppg)
        //{
        //    //Tento di recuperare eventuali campioni giornalieri che non ho raccolto. Non dovrebbe essercene mai nemmeno uno.
        //    DateTime currDate = dtBeginCollection;
        //    while ((currDate >= dtBeginCollection) && (currDate < DateTime.Today.AddDays(-1)))
        //    {
        //        if (!TraceMeasures.Instance.IsMeasurePresent(anagrafica.IDTLT, OutType.Tot_Vm_g, currDate))
        //        {
        //            //In questo caso non serve verificare il giorno precedente: il campione c'è o non c'è, non c'è il riscio che non sia completo.
        //            if (!retrivedDays.Contains(currDate.AddDays(-1)))
        //            {
        //                if (!retriveDailySample(currDate, md, ppg))
        //                {
        //                    break;
        //                }
        //            }
        //        }
        //        currDate = currDate.AddDays(1);
        //    }

        //    DateTime yesterday = DateTime.Today.AddDays(-1);
        //    if (anagrafica.DTI <= yesterday)
        //    {
        //        if (!retrivedDays.Contains(yesterday.AddDays(-1)))
        //        {
        //            retriveDailySample(yesterday, md, ppg);
        //        }
        //    }


        //    if (!retrivedDays.Contains(DateTime.Today.AddDays(-1)))
        //    {
        //        retriveDailySample(DateTime.Today, md, ppg);
        //    }
        //}

        private void retriveMissingDailySamples(DateTime dtBeginCollection, ModuleDescriptor md, List<DateTime> retrivedDays, GNModbusPostPorcessGroup ppg)
        {
            //Tento di recuperare eventuali campioni giornalieri che non ho raccolto. Non dovrebbe essercene mai nemmeno uno.
            DateTime currDate = dtBeginCollection;
            while ((currDate >= dtBeginCollection) && (currDate <= DateTime.Today))
            {
                if (!anagrafica.Parameters.IsMeasurePresent(OutType.Tot_Vm_g, currDate))
                {
                    //In questo caso non serve verificare il giorno precedente: il campione c'è o non c'è, non c'è il riscio che non sia completo.
                    if (!retrivedDays.Contains(currDate.AddDays(-1)))
                    {
                        if (!retriveDailySample(currDate, md, ppg))
                        {
                            break;
                        }
                    }
                }
                currDate = currDate.AddDays(1);
            }
        }

        //ATTENZIONE!! Questo è duplicato dalla DlmsBaseStrategy
        protected virtual void computeBlockRequestDates(out DateTime dtBeginCollection, out DateTime dtEndCollection)
        {
            DateTime dtConventionalLocalNow;
            dtConventionalLocalNow = GNDataManager.BaseTime.ConventionalNow.Date;
            //Begin Time
            dtBeginCollection = dtConventionalLocalNow.AddDays(-GN_MAX_DAYS_STORED);                           //Questo è legato alle TraceMeasures che vanno indietro nel DB per 72 giorni
            if (dtBeginCollection <= anagrafica.DTI.Date)
            {
                //In questo caso il primo giorno da chiedere è quello della DTI. TRASCURO L'ORA DI ATTIVAZIONE!
                dtBeginCollection = anagrafica.DTI.Date;
            }
            //End Time
            dtEndCollection = dtConventionalLocalNow;
            dtEndCollection -= TimeSpan.FromDays(1);
        }

        //private bool retriveDaysIntervalData(DaysInterval daysInterval, ModuleDescriptor md, GNModbusPostPorcessGroup ppg)
        //{
        //    DateTime dtStartTime, dtEndTime;
        //    GNDataManager.GetDeviceTimeInterval(DBasess.Period.Hour, daysInterval, out dtStartTime, out dtEndTime);
        //    //dtStartTime = daysInterval.Start;
        //    //dtEndTime = daysInterval.End;
        //    LoggerManager.Debug("ID {0} - Asking for records between {1} and {2}", anagrafica.IDTLT, dtStartTime, dtEndTime);

        //    DateTime currDate = dtEndTime;

        //    while (currDate >= dtStartTime)
        //    {
        //        if (!retriveSingleDay(currDate, md, ppg))
        //        {
        //            return false;
        //        }
        //        currDate = currDate.AddDays(-1);
        //    }
        //    return true;
        //}

        private bool retriveSingleDay(DateTime date, ModuleDescriptor md, GNModbusPostPorcessGroup ppg)
        {
            //Devo chiedere dall'OFG+1 del giorno alle OFG del giorno successivo.

            bool ok = true;
            int sampleIndex = 0;
            DateTime currDate = DateTime.MinValue;
            DateTime lastRetrivedSample = DateTime.MinValue;
            DateTime lastAskedDate = DateTime.MinValue;
            GNModbusDataManager.LoggerPeriod lastRetrivedLoggerPeriod = GNModbusDataManager.LoggerPeriod.None;

            if (date == DateTime.Today)
            {
                //Ricostruisco l'ora del device
                TimeSpan tsDifference = new TimeSpan(clockDisplacementTicks);
                DateTime deviceTime = DateTime.Now.Subtract(tsDifference);
                currDate = date.AddHours(deviceTime.Hour); // ultimo campione, l'ultimo cambio di ora
            }
            else
            {
                currDate = date.AddDays(1).Add(_DataManager.BaseTime.OFG); //Ultimo campione alle OFG del giorno successivo
            }
            LoggerManager.Debug("ID {0} - Asking for records of day {1}", anagrafica.IDTLT, date.Date.ToShortDateString());

            //int antiLoopcounter = 0;
            while ((currDate > date.Add(_DataManager.BaseTime.OFG)) && (ok)) //Chiedo indietro dall'OFG di oggi fino all'OFG di ieri + 1 ora
            {
                //if ((lastLoopDate != DateTime.MinValue) && (lastLoopDate <= currDate))
                //{
                //    LoggerManager.Warn("ID {0} - Asking for an already asked sample {1}. I try to jump it.", anagrafica.IDTLT, currDate);
                //    currDate = lastLoopDate.AddHours(-1);
                //    antiLoopcounter++;
                //    if (antiLoopcounter == 5)
                //    {
                //        return false;
                //    }
                //}
                //else
                //{
                //    antiLoopcounter = 0;
                //}
                sampleIndex = computeSampleIndex(currDate, clockDisplacementTicks);
                if (sampleIndex < 0)
                {
                    throw new Exception("Error on sample index computing");
                }
                if (currDate.Hour == _DataManager.BaseTime.OFG.TotalHours + 1)
                {
                    LoggerManager.Debug("ID {0} - Asking for sample of {1}", anagrafica.IDTLT, currDate);
                    ok = RetriveSamples(md, (uint)sampleIndex, 1, ppg, out lastRetrivedSample, out lastRetrivedLoggerPeriod);
                }
                else if (currDate.Hour == _DataManager.BaseTime.OFG.TotalHours + 2)
                {
                    LoggerManager.Debug("ID {0} - Asking for two samples of {1}", anagrafica.IDTLT, currDate);
                    ok = RetriveSamples(md, (uint)sampleIndex, 2, ppg, out lastRetrivedSample, out lastRetrivedLoggerPeriod);
                }
                else
                {
                    LoggerManager.Debug("ID {0} - Asking for three samples of {1}", anagrafica.IDTLT, currDate);
                    ok = RetriveSamples(md, (uint)sampleIndex, 3, ppg, out lastRetrivedSample, out lastRetrivedLoggerPeriod);
                }

                //PRIMA di aggiornare CurrDate mi salvo il vecchio valore
                lastAskedDate = currDate;

                //Aggiorno currdate per il prossimo ciclo
                if ((lastRetrivedSample.Hour == 6) && (lastRetrivedLoggerPeriod == GNModbusDataManager.LoggerPeriod.Hour))
                {
                    currDate = lastRetrivedSample;
                }
                else
                {
                    currDate = lastRetrivedSample.AddHours(-1);
                }

                //Dopo l'aggiornamento di currdate verifico se ci sono errori
                if (lastAskedDate <= currDate)
                {
                    //chiederei un campione già chiesto
                    currDate = lastAskedDate.AddHours(-1);
                    LoggerManager.Debug("ID {0} - Next sample date correction {1}", anagrafica.IDTLT, currDate);
                }
            }
            return ok;
        }

        private int computeSampleIndex(DateTime date, double clockDisplacement/*, out uint numbOfSamples*/)
        {
            int sampleIndex = 0;
            //Ricostruisco l'ora del device
            TimeSpan tsDifference = new TimeSpan(clockDisplacementTicks);
            DateTime deviceTime = DateTime.Now.Subtract(tsDifference);

            DateTime oldest = date.AddDays(1).Date;
            DateTime newest = deviceTime.Date;
            int oldestHours = 24 - date.Hour;
            int newestHour = deviceTime.Hour;


            TimeSpan dateDifference = newest.Subtract(oldest);
            int hours = (int)dateDifference.TotalHours;
            int samples = (int)(hours / 24) * 25;

            sampleIndex = samples + oldestHours + newestHour + (deviceTime.Hour >= 6 ? (int)1 : 0) + (date.Hour < 6 ? (int)1 : 0);

            return sampleIndex;
        }


        private bool retriveDailySample(DateTime date, ModuleDescriptor md, GNModbusPostPorcessGroup ppg)
        {
            bool ok = true;
            int sampleIndex = 0;
            DateTime currDate = DateTime.MinValue;
            DateTime lastRetrivedSample = DateTime.MinValue;
            GNModbusDataManager.LoggerPeriod lastRetrivedLoggerPeriod = GNModbusDataManager.LoggerPeriod.None;

            //currDate = date.AddDays(1).Add(GN_OFG); //Ultimo campione alle OFG del giorno successivo
            currDate = date.Add(TimeZoneHelper.OFG_STANDARD_GAS);
            LoggerManager.Debug("ID {0} - Asking for daily record of day {1}", anagrafica.IDTLT, currDate.Date.ToShortDateString());
            sampleIndex = computeSampleIndex(currDate, clockDisplacementTicks) + 1;

            ok = RetriveSamples(md, (uint)sampleIndex, 1, ppg, out lastRetrivedSample, out lastRetrivedLoggerPeriod);
            return ok;
        }
        #endregion


        # region metodi di lettura e scrittura

        private byte[] ReadObject(Module module, GNObjName objName)
        {
            byte[] receivedBytes;
            LoggerManager.Debug("Asking for object: {0} in module {1}", objName.ToString(), module.ToString());
            receivedBytes = GNProtocol.ReadObject(module, objName);
            LoggerManager.Debug("Received: {0}", receivedBytes == null ? "NULL" : StringByteHelper.ByteArrayToString(receivedBytes));
            return receivedBytes;
        }

        private byte[] ReadObject(ModuleDescriptor md, GNModbusObjectDescriptor objDesc)
        {
            byte[] receivedBytes;
            LoggerManager.Debug("Asking for object: {0} in module {1}", objDesc.objName.ToString(), md.module.ToString());
            receivedBytes = GNProtocol.ReadObject(md, objDesc);
            LoggerManager.Debug("Received: {0}", receivedBytes == null ? "NULL" : StringByteHelper.ByteArrayToString(receivedBytes));
            return receivedBytes;
        }

        //Buono per il Logger: c'è anche l'indice del campione
        private bool RetriveSamples(ModuleDescriptor md, uint sampleIndex, uint sampleNumber, GNModbusPostPorcessGroup ppg, out DateTime lastRetrivedSample, out GNModbusDataManager.LoggerPeriod lPeriod)
        {
            byte[] receivedBytes = null;
            byte[] tmpBuffer;
            GNModbusObjectDescriptor objDesc = null;
            lastRetrivedSample = DateTime.MinValue;
            lPeriod = GNModbusDataManager.LoggerPeriod.None;
            try
            {
                //LoggerManager.All(string.Format("{0} sampleIndex = {1}", md.module.ToString(), sampleIndex), LoggerLevel.Information);
                if (GnModbusInfo.IsLogger(md.module))
                {
                    objDesc = GNProtocol.getObjectDescriptor(md, GNObjName.M_Logger);
                    receivedBytes = GNProtocol.ReadSamples(md, objDesc, sampleIndex, sampleNumber);
                }
                if (receivedBytes != null)
                {
                    //DateTime timeStamp = DateTime.MinValue;
                    //GNModbusDataManager.LoggerPeriod loggerPeriod = GNModbusDataManager.LoggerPeriod.None;
                    for (int i = 0; i < sampleNumber; i++)
                    {
                        tmpBuffer = new byte[objDesc.size];
                        Array.Copy(receivedBytes, i * objDesc.size, tmpBuffer, 0, objDesc.size);

                        uint uiSeconds = UintHelper.ByteArrToUInt(tmpBuffer, 0, 4);
                        //LoggerManager.All(string.Format("{0} uiSeconds = {1}", md.module.ToString(), uiSeconds), LoggerLevel.Information);
                        lastRetrivedSample = uiSeconds == 0xFFFFFFFF ? EpochLibrary.Unix.ToDateTime(0) : EpochLibrary.Unix.ToDateTime(uiSeconds);

                        uint period = UintHelper.ByteArrToUInt(tmpBuffer, 64, 2);
                        lPeriod = (GNModbusDataManager.LoggerPeriod)Enum.Parse(typeof(GNModbusDataManager.LoggerPeriod), Enum.GetName(typeof(GNModbusDataManager.LoggerPeriod), period));
                        LoggerManager.Debug("{0} timeStamp = {1}, {2} sample", md.module.ToString(), lastRetrivedSample, lPeriod.ToString());
                        ppg.ppUnits.Add(new GNModbusPostPorcessUnit(objDesc, tmpBuffer));
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception: {0}", ex.ToString());
            }
            return false;
        }

        //Buono per la linea.
        private bool RetriveObject(ModuleDescriptor md, GNObjName objName, GNModbusPostPorcessGroup ppg)
        {
            LoggerManager.Debug("Asking object {0} from module {1}", objName.ToString(), md.module.ToString());
            byte[] receivedBytes = null;
            GNModbusObjectDescriptor objDesc = null;
            try
            {
                //if (GNModbusObjectInfo.isLogger(md.module))
                {
                    objDesc = GNProtocol.getObjectDescriptor(md, objName);
                    receivedBytes = GNProtocol.ReadObject(md, objDesc);
                }
                if (receivedBytes != null)
                {
                    ppg.ppUnits.Add(new GNModbusPostPorcessUnit(objDesc, receivedBytes));
                    return true;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Exception: {0}", ex.ToString());
            }
            return false;
        }

        private void WriteObject(ModuleDescriptor md, GNModbusObjectDescriptor objDesc, byte[] bytes)
        {
            LoggerManager.Info("writing data: {0} to object: {1} in module {2}", StringByteHelper.ByteArrayToString(bytes), objDesc.objName.ToString(), md.module.ToString());
            GNProtocol.WriteObject(md, objDesc, bytes);
        }

        #endregion


        public override void End()
        {
            this.baseProtocol.EndSession(false);
        }

        public override void Terminate()
        {
        }
    }
}
