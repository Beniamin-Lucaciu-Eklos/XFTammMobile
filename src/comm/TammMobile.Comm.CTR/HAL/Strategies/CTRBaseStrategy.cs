using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Xml;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public abstract class CTRBaseStrategy : BaseStrategy
    {
        protected const int MaxNumberOfIDsInAQuery = 3;
        protected const int IndicativeNumberOfTraceRequests = 60;   //16, 40
        protected const int MAX_NUMBER_OF_EVENTS_QUERIES = 1000;
        protected const ushort MaxNumberOfEventsInASession = 30;
        protected const int AnswerTimeout = 60000;                  //5000

        protected const string StringToDisplayInIndentificationResponse = "Configurazione OK";
        //private byte _sessionWriteDataBlock = 0;
        //private XmlSerializableDictionary<string, byte> _dictWdb = new XmlSerializableDictionary<string, byte>();
        //private static object _wdbSync = new object();

        protected MDMCommandsToCTRObjectsConverter commandConverter;
        protected ProcedureData procedureData = new ProcedureData();
        protected bool waitForEndSessionAnswer = true; //metto true, ma sono 5 true e 5 false
        protected bool identExtracted = false;
        protected MeterInfo meterInfo;

        private static Dictionary<Costruttore, ValueAndTypeCouple[]> QueryObjectsDictionary = null;

        private void buildDictionary()
        {
            QueryObjectsDictionary = new Dictionary<Costruttore, ValueAndTypeCouple[]>();

            foreach (Costruttore cost in Enum.GetValues(typeof(Costruttore)))
            {
                switch (cost)
                {
                    case Costruttore.AIMAG:
                    case Costruttore.CplEcor:
                    case Costruttore.DeDIMPFC:
                    case Costruttore.ElgasPicoelcor:
                    case Costruttore.ElsterMTU155:
                    case Costruttore.FAST:
                    case Costruttore.FimiGasUnigas300:
                    case Costruttore.FiorentiniExplorer:
                    case Costruttore.FiorentiniHM:
                    case Costruttore.FlonidanUniflo:
                    case Costruttore.IGS:
                    case Costruttore.MetrixMX3000:
                    case Costruttore.SACOFGAS:
                    case Costruttore.SENECA:
                    case Costruttore.TecnosystemEcocubo:
                    case Costruttore.TecnosystemPitagora:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CTRObj.PH), new ValueAndTypeCouple(CTRObj.TH), new ValueAndTypeCouple(CTRObj.QbH), new ValueAndTypeCouple(CTRObj.Qm1h) });
                        break;
                    case Costruttore.CplEg:
                        //Mi baso sul fatto che tutti i CPL_EG sono di classe AB1 qindi non hanno il Qm1h, perciò tolgo la richiesta.
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CTRObj.PH), new ValueAndTypeCouple(CTRObj.TH), new ValueAndTypeCouple(CTRObj.QbH) });
                        break;
                    case Costruttore.ALFACENTAURI:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CTRObj.VbG), new ValueAndTypeCouple(CTRObj.Diagnostica) });
                        break;
                    case Costruttore.DresserGsm:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CTRObj.TotVbPf), new ValueAndTypeCouple(CTRObj.TotVmePf) });
                        break;
                    case Costruttore.MeterItaliaF4:
                        QueryObjectsDictionary.Add(cost, new ValueAndTypeCouple[] { new ValueAndTypeCouple(CTRObj.TotVbG), new ValueAndTypeCouple(CTRObj.TotVbeG), new ValueAndTypeCouple(CTRStruct.TableDECF2) });
                        break;
                    default:
                        //questi non sono costruttori di apparati CTR
                        break;
                }

            }
        }

        protected byte GetNextSessionWriteDataBlock()
        {
            return WdbManager.Instance.GetNext();
        }

        public CTRBaseStrategy(BaseProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        public CTRBaseProtocol CTRProtocol
        {
            get
            {
                return baseProtocol as CTRBaseProtocol;
            }
        }

        private CTRObjectLists FetchIDsByCategoryAndSla()
        {
            CTRObjectLists objectListsToQuery = new CTRObjectLists();
            FetchPhase(objectListsToQuery);
            customIdsCorrection(objectListsToQuery);
            return objectListsToQuery;
        }


        protected void FetchPhase(CTRObjectLists objectListsToQuery)
        {
            string key = string.Empty;

            LoggerManager.Debug("PDR:{0} COST:{1}, CLA:{2}, CODSLA:{3}, DISCO:{4}", anagrafica.CODUTE, anagrafica.COST, anagrafica.CLA, anagrafica.CODSLA, anagrafica.DISCO);

            ////Qui devo riempire la key
            //key = key + anagrafica.CLA.ToString() + ";" + anagrafica.CODSLA.ToString() + ";" + anagrafica.DISCO.ToString();

            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} key = {1}", anagrafica.CODUTE, key), LoggerLevel.Debug, LoggerType.TextFile);
            ////richiedo la entry in base alla key
            //if ((anagrafica.CODSLA == 0) || !(slaBasedObjectSelection(key, ref objectListsToQuery)))
            //{
            //    constructorBasedObjectSelection(anagrafica.COST, ref objectListsToQuery);
            //}

            bool constBasedSearch = (anagrafica.CODSLA == 0);
            if (!constBasedSearch)
            {
                key = key + anagrafica.CLA.ToString() + ";" + anagrafica.CODSLA.ToString() + ";" + anagrafica.DISCO.ToString();
                constBasedSearch = !slaBasedObjectSelection(key, objectListsToQuery);
            }
            if (constBasedSearch)
            {
                constructorBasedObjectSelection(anagrafica.COST, objectListsToQuery);
                //defaultObjectSelection(ref objectListsToQuery); //metodo da rimuovere
            }
        }


        private bool slaBasedObjectSelection(string key, /*ref*/ CTRObjectLists objectListsToQuery)
        {
            SlaEntry slaEntry = null;

            slaEntry = SLACache.getSlaCacheArray(key);
            if (slaEntry == null)
                return false;

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} trovata una slaEntry con la chiave richiesta: {1}", anagrafica.CODUTE, key), LoggerLevel.Debug, LoggerTypes.TextFile);
            for (int index = 0; index < slaEntry.dati.Length; index++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} slaEntry.dati[{1}] = {2}", anagrafica.CODUTE, index, slaEntry.dati[index]), LoggerLevel.Debug, LoggerTypes.TextFile);
                string[] stringParts = slaEntry.dati[index].Split(';');
                FlagSLA queryPeriod;
                if (stringParts.Length == 2)
                {
                    try
                    {
                        queryPeriod = (FlagSLA)Enum.Parse(typeof(FlagSLA), stringParts[1]);
                    }
                    catch (ArgumentException)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} La stringa \"{1}\" relativa al periodo non è valida. Uso \"Giornaliero\"", anagrafica.CODUTE, stringParts[1]), LoggerLevel.Warning, LoggerTypes.TextFile);
                        queryPeriod = FlagSLA.Giornaliero;
                    }
                    switch (stringParts[0])
                    {
                        case "TOTVBPFC":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF);
                            }
                            break;

                        case "TOTVBPFP":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF);
                            }
                            break;

                        case "TOTVB":
                            if (isQueryToExecute(queryPeriod))
                            {
                                //objectListsToQuery.addCtrObjToRegisterList(CTRObj.TotVb);
                                objectListsToQuery.addCtrObjToTraceCDList(CTRObj.TotVbG);
                            }
                            break;

                        case "TOTVM":
                            if (isQueryToExecute(queryPeriod))
                            {
                                //objectListsToQuery.addCtrObjToRegisterList(CTRObj.TotVm);
                                objectListsToQuery.addCtrObjToTraceCDList(CTRObj.TotVmG);
                            }
                            break;

                        case "TOTVBPFC123":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF);
                            }
                            break;

                        case "TOTVMALL":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addCtrObjToRegisterListTmCheck(CTRObj.TotVme);
                            }
                            break;

                        case "TOTVMALL123":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF);
                            }
                            break;

                        case "TOTVBPFP123":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addStructDataToTableList(CTRStruct.TableDECF);
                            }
                            break;

                        case "QBCMAXG":
                            objectListsToQuery.addCtrObjToTraceCDList(CTRObj.QbcMaxG);
                            break;

                        case "DIAG":
                            if (isQueryToExecute(queryPeriod))
                            {
                                addDIAGObjects(objectListsToQuery);
                            }
                            break;

                        case "QBH":
                            objectListsToQuery.addCtrObjToTraceCHList(CTRObj.QbH);
                            break;

                        case "QMH":
                            objectListsToQuery.addCtrObjToTraceCHList(CTRObj.Qm1h);
                            break;

                        case "VBG":
                            //objectListsToQuery.addCtrObjToTraceDList(CTRObj.TotVbG);
                            objectListsToQuery.addCtrObjToTraceDList(CTRObj.VbG);
                            break;

                        case "PMH":
                            if ((anagrafica.COST == Costruttore.FiorentiniExplorer) || (anagrafica.COST == Costruttore.TecnosystemEcocubo))
                            {
                                objectListsToQuery.addCtrObjToTraceHList(CTRObj.PH);
                            }
                            else
                            {
                                objectListsToQuery.addCtrObjToTraceCHList(CTRObj.PH);
                            }
                            break;

                        case "TMH":
                            if ((anagrafica.COST == Costruttore.FiorentiniExplorer) || (anagrafica.COST == Costruttore.TecnosystemEcocubo))
                            {
                                objectListsToQuery.addCtrObjToTraceHList(CTRObj.TH);
                            }
                            else
                            {
                                objectListsToQuery.addCtrObjToTraceCHList(CTRObj.TH);
                            }
                            break;

                        case "QBQMPMTM15":
                            if (isQueryToExecute(queryPeriod))
                            {
                                objectListsToQuery.addCtrObjToTrace15List(CTRObj.Qb15);
                                objectListsToQuery.addCtrObjToTrace15List(CTRObj.Qm15);
                                objectListsToQuery.addCtrObjToTrace15List(CTRObj.P15);
                                objectListsToQuery.addCtrObjToTrace15List(CTRObj.T15);
                            }
                            break;

                            //case "PROVA":
                            //    //Utile per debug
                            //    break;
                    }
                }
            }
            return true;
        }

        internal abstract CtrPacket GetDisattivaSigilloPacket(IDeviceModel model, Sigilli sigillo);
        internal abstract CtrPacket GetAttivaSigilloPacket(IDeviceModel model, Sigilli sigillo);

        private void constructorBasedObjectSelection(Costruttore cost, CTRObjectLists objectListsToQuery)
        {
            if (QueryObjectsDictionary == null)
            {
                buildDictionary();
            }
            if (QueryObjectsDictionary.ContainsKey(cost))
            {
                ValueAndTypeCouple[] objectsToQuery = null;
                QueryObjectsDictionary.TryGetValue(cost, out objectsToQuery);
                objectListsToQuery.addObjects(cost, objectsToQuery);
            }
        }



        //Questo metodo è utile per apportare correzioni custom agli object ID da richiedere.
        //Ad esempio per IGS, se l'oggetto PH compare tra le query da eseguire si puo' aggiungere anche il TotVmeG 
        //per correggere il valore che arriva nelle trace di PH e che sappiamo essere sbagliato.
        //Anche negli HM25 (Fiorentini V8) possiamo aggiungere l'oggetto TotVbG perchè quello che arriva nelle traces di QbH è sbagliato.
        //In realtà lo uso solo in CPL per togliere le richieste di PH e TH quando il CIA è EG25 o 10G25
        protected virtual void customIdsCorrection(CTRObjectLists objectListsToQuery)
        {
        }

        protected virtual void addDIAGObjects(CTRObjectLists objectListsToQuery)
        {
            objectListsToQuery.addCtrObjToTraceCDList(CTRObj.Diagnostica);
            objectListsToQuery.addCtrObjToRegisterListNoTmCheck(CTRObj.AllPa);
            objectListsToQuery.addCtrObjToRegisterListNoTmCheck(CTRObj.GSM1);
            //Per i CPL devo usare un altro oggetto: il CTRObj.BatterieOreUtilizzo
            objectListsToQuery.addCtrObjToRegisterListNoTmCheck(CTRObj.BatterieAutonomiaResidua);
        }

        private void FetchIDsByCategoryAndSlaBackup(out CTRObj[] registerBIDs, out CTRObj[] traceBIDs, out CTRObj[] traceCBIDs)
        {
            registerBIDs = new CTRObj[] { };
            traceBIDs = new CTRObj[] { };
            traceCBIDs = new CTRObj[] { };

            switch (anagrafica.CLA)
            {
                case Classe.A:
                    {
                        switch (anagrafica.CODSLABK)
                        {
                            case 0:
                                break;

                            case 1:
                                registerBIDs = new CTRObj[]
                                {
                                };

                                traceBIDs = new CTRObj[]
                                {
                                };

                                traceCBIDs = new CTRObj[]
                                {
                                    CTRObj.QbH,
                                    CTRObj.Qm1h,
                                };

                                break;
                        }
                    }
                    break;

                case Classe.A1:
                case Classe.A2:
                    switch (anagrafica.CODSLABK)
                    {
                        default:
                            break;
                    }
                    break;
                case Classe.B:
                    switch (anagrafica.CODSLABK)
                    {
                        case 0:
                            registerBIDs = new CTRObj[]
                                {
                                };

                            traceBIDs = new CTRObj[]
                                {
                                };

                            traceCBIDs = new CTRObj[]
                                {
                                    CTRObj.QbH,
                                    CTRObj.Qm1h,
                                };
                            break;

                        default:
                            break;
                    }
                    break;
                case Classe.C:
                    switch (anagrafica.CODSLABK)
                    {
                        default:
                            break;
                    }
                    break;
            }
        }

        protected void AskForDataByCategoryAndSla(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRObjectLists objectListsToQuery = FetchIDsByCategoryAndSla();
                    try
                    {
                        if (objectListsToQuery.registerListTmCheck.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query per {1} oggetti register con controllo sulla presenza del dato", sr.CODUTE, objectListsToQuery.registerListTmCheck.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForCategoryRegisterAnyAux(objectListsToQuery.registerListTmCheck.ToArray(), byChannel, passw, sr, ref bResultFilled, true);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query register con controllo sulla presenza del dato schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        if (objectListsToQuery.registerListNoTmCheck.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query per {1} oggetti register senza controllo sulla presenza del dato", sr.CODUTE, objectListsToQuery.registerListNoTmCheck.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForCategoryRegisterAnyAux(objectListsToQuery.registerListNoTmCheck.ToArray(), byChannel, passw, sr, ref bResultFilled, false);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query register senza controllo sulla presenza del dato schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.GetInstance().Write(ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                        //throw;
                    }

                    try
                    {
                        if (objectListsToQuery.trace15List.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query trace per {1} oggetti quartorari", sr.CODUTE, objectListsToQuery.trace15List.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceAnyAux(objectListsToQuery.trace15List.ToArray(), byChannel, passw, (byte)TracePeriod.Period15min, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query trace di oggetti quartorari schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        if (objectListsToQuery.traceHList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query trace per {1} oggetti orari", sr.CODUTE, objectListsToQuery.traceHList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceAnyAux(objectListsToQuery.traceHList.ToArray(), byChannel, passw, (byte)TracePeriod.Period1h, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query trace di oggetti orari schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        //Per il momento non sono previste Query di oggetti giornalieri percio' commento la parte seguente
                        if (objectListsToQuery.traceDList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query trace per {1} oggetti giornalieri", sr.CODUTE, objectListsToQuery.traceDList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceAnyAux(objectListsToQuery.traceDList.ToArray(), byChannel, passw, (byte)TracePeriod.Period1g, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query trace di oggetti giornalieri schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        //Per il momento non sono previste Query di oggetti mensili percio' commento la parte seguente
                        if (objectListsToQuery.traceMList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query trace per {1} oggetti mensili", sr.CODUTE, objectListsToQuery.traceMList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceAnyAux(objectListsToQuery.traceMList.ToArray(), byChannel, passw, (byte)TracePeriod.Period1m, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query trace di oggetti mensili schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        //Per il momento non sono previste Query di oggetti annuali percio' commento la parte seguente
                        if (objectListsToQuery.traceYList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query trace per {1} oggetti annuali", sr.CODUTE, objectListsToQuery.traceYList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceAnyAux(objectListsToQuery.traceYList.ToArray(), byChannel, passw, (byte)TracePeriod.Period1y, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query trace di oggetti annuali schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.GetInstance().Write(ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                        //throw;
                    }

                    try
                    {
                        if (objectListsToQuery.traceCHList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query traceC per {1} oggetti orari", sr.CODUTE, objectListsToQuery.traceCHList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceCAnyAux(objectListsToQuery.traceCHList.ToArray(), byChannel, passw, (byte)TraceCPeriod.Period1h, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query traceC di oggetti orari schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        if (objectListsToQuery.traceCDList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query traceC per {1} oggetti giornalieri", sr.CODUTE, objectListsToQuery.traceCDList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceCAnyAux(objectListsToQuery.traceCDList.ToArray(), byChannel, passw, (byte)TraceCPeriod.Period1g, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query traceC di oggetti giornalieri schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }

                        //Per il momento non sono previste Query di oggetti mensili percio' commento la parte seguente
                        if (objectListsToQuery.traceCMList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query traceC per {1} oggetti mensili", sr.CODUTE, objectListsToQuery.traceCMList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            AskForTableTraceCAnyAux(objectListsToQuery.traceCMList.ToArray(), byChannel, passw, (byte)TraceCPeriod.Period1m, sr, ref bResultFilled);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query traceC di oggetti mensili schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.GetInstance().Write(ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                        //throw;
                    }

                    try
                    {
                        if (objectListsToQuery.tablesList.Count > 0)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Schedulate query per {1} strutture TABLE_DEC, TABLE_DE0 o TABLE_DECF", sr.CODUTE, objectListsToQuery.tablesList.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
                            foreach (CTRStruct tableToQuery in objectListsToQuery.tablesList)
                            {
                                AskForTableAnyAux(byChannel, passw, tableToQuery, sr, ref bResultFilled);
                            }
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessuna query di strutture TABLE_DEC, TABLE_DE0 o TABLE_DECF schedulata", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerManager.GetInstance().Write(LogHelper.CurrentMethodName() + ": " + ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                        //throw;
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected void AskForDigitalOutput(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRObj[] registerBIDs = new CTRObj[]
                                            {
                                                CTRObj.ConfDo1,
                                                CTRObj.ConfDo2,
                                                CTRObj.ConfDo3,
                                                CTRObj.ConfDo4,
                                                CTRObj.ConfDo5,
                                                CTRObj.ConfDo6,
                                                CTRObj.ConfDo7,
                                                CTRObj.ConfDo8
                                            };

                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected void AskForRifTelSac(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRObj[] registerBIDs = new CTRObj[]
                                            {
                                                CTRObj.RifTelSAC1,
                                                CTRObj.RifTelSAC2,
                                                CTRObj.RifTelSAC3,
                                                CTRObj.RifTelSAC4,
                                                CTRObj.RifTelSAC5,
                                                CTRObj.RifTelSAC6,
                                                CTRObj.RifTelSAC7,
                                                CTRObj.RifTelSAC8
                                            };

                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected void AskForRifTelServer(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRObj[] registerBIDs = new CTRObj[]
                                            {
                                                CTRObj.RifTelServer1,
                                                CTRObj.RifTelServer2,
                                                CTRObj.RifTelServer3,
                                                CTRObj.RifTelServer4
                                            };

                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("{0}: Fine metodo"), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected void AskForWakeUpWindow(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRObj[] registerBIDs = new CTRObj[] { CTRObj.WakeUp };
                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }


        public List<byte[]> BuildBackupUntimedQueriesForCategoryAndSla(byte byChannel, byte[] passw, StrategyRegistry srAnagrafica)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", srAnagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                List<byte[]> queryDumps = new List<byte[]>();
                CTRObj[] registerBIDs, traceBIDs, traceCBIDs;
                FetchIDsByCategoryAndSlaBackup(out registerBIDs, out traceBIDs, out traceCBIDs);
                try
                {
                    queryDumps.AddRange(BuildBackupQueriesForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, srAnagrafica));
                }
                catch (Exception ex)
                {
                    LoggerManager.GetInstance().Write(ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                    //throw;
                }

                return queryDumps;
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", srAnagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        public List<byte[]> BuildBackupTimedQueriesForCategoryAndSla(byte byChannel, byte[] passw, StrategyRegistry srAnagrafica, DateTime period)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", srAnagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                List<byte[]> queryDumps = new List<byte[]>();
                CTRObj[] registerBIDs, traceBIDs, traceCBIDs;
                FetchIDsByCategoryAndSlaBackup(out registerBIDs, out traceBIDs, out traceCBIDs);

                try
                {
                    queryDumps.AddRange(BuildBackupQueriesForTableTraceAnyAux(traceBIDs, byChannel, passw, 2, srAnagrafica, period));
                }
                catch (Exception ex)
                {
                    LoggerManager.GetInstance().Write(ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                    //throw;
                }

                try
                {
                    queryDumps.AddRange(BuildBackupQueriesForTableTraceCAnyAux(traceCBIDs, byChannel, passw, 1, srAnagrafica, period));
                }
                catch (Exception ex)
                {
                    LoggerManager.GetInstance().Write(ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                    //throw;
                }
                return queryDumps;
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", srAnagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        public virtual void AskForMeterConfigurationParameters(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    List<CTRObj> ctrObjectList = new List<CTRObj>();
                    if (identExtracted == false)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Non sono riuscito a recuperare i dati dalla authentication", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        ctrObjectList.Add(CTRObj.StatoDispositivo);
                    }

                    ctrObjectList.Add(CTRObj.StatoSigilli);
                    ctrObjectList.Add(CTRObj.WakeUp);
                    ctrObjectList.Add(CTRObj.RifTelSAC1);
                    ctrObjectList.Add(CTRObj.RifTelSAC2);
                    ctrObjectList.Add(CTRObj.CfgSpontanee0);
                    ctrObjectList.Add(CTRObj.CfgSpontanee1);
                    ctrObjectList.Add(CTRObj.CfgSpontanee2);

                    //Composizione del gas
                    ctrObjectList.Add(CTRObj.ZI);
                    ctrObjectList.Add(CTRObj.RELDENSITY);
                    ctrObjectList.Add(CTRObj.AIRDENSITY);
                    ctrObjectList.Add(CTRObj.GASDENSITY);
                    ctrObjectList.Add(CTRObj.H2C);
                    ctrObjectList.Add(CTRObj.COC);
                    ctrObjectList.Add(CTRObj.CH4C);
                    ctrObjectList.Add(CTRObj.N2C);
                    ctrObjectList.Add(CTRObj.CO2C);

                    //Attenzione! ZbI (A.C.7) non esiste nelle versioni di protocollo inferiori alla V8.
                    //Ma posso lo stesso metterlo qui. Le richieste di questo oggetto causano problemi solo ai 
                    //misuratori Fiorentini con verione firmware 2v50. In tal caso il misuratore risponde con
                    //un NACK con codice 0x41 (Accesso non autorizzato) mentre sarebbe più correto che rispondesse
                    //con un NACK con codice 0x43 (Oggetto non implementato). 
                    //Questo metodo AskForMeterConfigurationParameters è sovrascritto nella CTRV2_Socket_PF_Rx_Strategy
                    //quindi per risolvere il problema è bastato togliere ZbI dalla lista degli oggetti da richiedere 
                    //in CTRV2.
                    //Per quanto riguarda il CTRV3, fino ad ora non ci sono stati problemi, penso che i misuratori 
                    //rispondano alla richiesta di un oggetto inesistente con un NACK con codice 0x43 (Oggetto non 
                    //implementato), oppure, più probabilmente, con una answer con qualificatore ad FF come fa il 
                    //Fiorentini con versione firmware 2v51. Se si verificassero problemi anche per la CTRV3 dovrei 
                    //togliere da qui la richiesta dell'oggetto ZbI, ma sarebbe necessaria una sovrascrittura di questo 
                    //metodo in tutte le strategie CTR con versioni dalla 8 in su. 
                    //Potrebbe valer la pena creare una strategia base per ogni versione di protocollo. La strategia 
                    //stabilisce quali oggetti chiedere ed in linea di principio nn dovrebbe dipendere dalla versione di 
                    //protocollo, ma se gli oggetti da chiedere cambiano col protocollo anche la strategia deve andargli dietro.
                    ctrObjectList.Add(CTRObj.ZbI);

                    //ctrObjectList.Add(CTRObj.PCS_i);
                    //Qui metto la V8 e non la V2 perchè è più usata
                    ctrObjectList.Add(CTRObj.PCSIV8);
                    //Composizione del gas

                    //Riferimenti del server
                    ctrObjectList.Add(CTRObj.RifTelServer1);
                    ctrObjectList.Add(CTRObj.RifTelServer2);
                    ctrObjectList.Add(CTRObj.RifTelServer3);
                    ctrObjectList.Add(CTRObj.RifTelServer4);
                    //Riferimenti del server

                    //Parametri. Gli oggetti contenuti in ConfigParametersGroup. In ConfigParametersGroup ci sono anche molti oggetti commentati.
                    //Se fosse necessario fare delle richiesta anche per qualcuno di essi dovrei inserirli qui. 
                    ctrObjectList.Add(CTRObj.ImpVm);
                    ctrObjectList.Add(CTRObj.ImpVbs);
                    ctrObjectList.Add(CTRObj.Pb);
                    ctrObjectList.Add(CTRObj.Pris);
                    ctrObjectList.Add(CTRObj.Tb);
                    ctrObjectList.Add(CTRObj.Tris);

                    CTRObj[] registerBIDs = ctrObjectList.ToArray();
                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected virtual void AskForMeterInformation(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    List<CTRObj> ctrObjectList = new List<CTRObj>();
                    if (identExtracted == false)
                    {
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Non sono riuscito a recuperare AllPa dalla authentication", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
                        ctrObjectList.Add(CTRObj.AllPa);
                    }
                    ctrObjectList.Add(CTRObj.BatterieAutonomiaResidua);
                    CTRObj[] registerBIDs = ctrObjectList.ToArray();

                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected virtual void AdjustClock(byte byChannel, byte[] passw, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    ClockValue deviceClockValue;
                    GetClock(passw, out deviceClockValue);
                    if (deviceClockValue == null)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} No clock time got from device", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                        return;
                    }

                    if (!isNotConfigured)
                    {
                        TimeSpan tsDifference = DateTime.Now.Subtract(deviceClockValue.When);
                        sr.MeterInfo.ClockDisplacement = tsDifference.TotalSeconds;
                        if ((tsDifference.TotalMinutes >= lowerLimitOfMinutesOfDistanceToSkipSetDateTime && tsDifference.TotalMinutes <= upperLimitOfMinutesOfDistanceToSkipSetDateTime) ||
                            (tsDifference.TotalMinutes >= -upperLimitOfMinutesOfDistanceToSkipSetDateTime && tsDifference.TotalMinutes <= -lowerLimitOfMinutesOfDistanceToSkipSetDateTime))
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Dispositivo è configurato e la differenza di orario è tale da consentire un cambio di orario",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            //SetClock(passw, deviceClockValue);
                            //Rimedio veloce per evitare il problema introdotto da un errato valore di TMZ
                            //SetClock(passw, SyncNow(anagrafica.TMZ));
                            SetClock(passw, SyncNow(1), null, null);

                        }
                        else if ((tsDifference.TotalMinutes < -upperLimitOfMinutesOfDistanceToSkipSetDateTime) || (tsDifference.TotalMinutes > upperLimitOfMinutesOfDistanceToSkipSetDateTime))
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Dispositivo è configurato e la differenza di orario è troppo alta; impossibile cambiare orario",
                               anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            sr.Diagnostica.Add(MeterDiag.DisallineamentoClock);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Dispositivo è configurato e la differenza di orario è bassa, non effettuo il cambio di orario",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    else
                    {
                        //SetClock(passw, deviceClockValue);
                        //Rimedio veloce per evitare il problema introdotto da un errato valore di TMZ
                        //SetClock(passw, SyncNow(anagrafica.TMZ));
                        SetClock(passw, SyncNow(1), null, null);
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        anagrafica.CODUTE, executeResult), LoggerLevel.Debug, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            }
        }

        protected virtual void InitializeMeterIfNeeded(byte byChannel, byte[] passw, StrategyResult sr)
        {
            NameValueCollection configSACSettings = ConfigurationHelper.GetSection("SACSettings");
            string configuredIndirizzo = configSACSettings["Indirizzo"];
            if (this.isNotConfigured || this.sacIndirizzo != XmlConvert.ToInt32(configuredIndirizzo))
            {
                InitializeMeter(byChannel, passw, sr);
            }
        }

        protected virtual bool InitializeMeter(byte byChannel, byte[] passw, StrategyResult sr)
        {
            LoggerManager.GetInstance().Write("Inizializzazione dispositivo...", LoggerLevel.Debug, LoggerTypes.TextFile);

            List<Sigilli> listaIdSigilli = new List<Sigilli>();

            try
            {
                try
                {
                    LoggerManager.GetInstance().Write("Inizializzazione periodo ora legale", LoggerLevel.Debug, LoggerTypes.TextFile);
                    WriteRegistersForInitialization(byChannel, passw, sr, FetchDailySavingInterval());
                }
                catch (Exception ex)
                {
                    LoggerManager.GetInstance().Write(string.Format("Eccezione in inizializzazione periodo ora legale: {0}", ex.ToString()),
                        LoggerLevel.Error, LoggerTypes.TextFile);
                }

                bool result = false;
                ushort statoSigilli = GetStatoSigilliValue(byChannel, passw, sr, ref result);
                if (!result)
                {
                    LoggerManager.GetInstance().Write("Stato sigilli non ricevuto: inizializzazione dispositivo abortita",
                        LoggerLevel.Warning, LoggerTypes.TextFile);
                    return false;
                }

                if ((statoSigilli & (1 << (byte)Sigilli.VolumeConversionParamsChange)) == 0)   // bit 9
                {
                    LoggerManager.GetInstance().Write("Sblocco sigillo VolumeConversionParams", LoggerLevel.Debug, LoggerTypes.TextFile);
                    listaIdSigilli.Add(Sigilli.VolumeConversionParamsChange);
                }

                if ((statoSigilli & (1 << (byte)Sigilli.AnalysisParamsChange)) == 0)   // bit 10
                {
                    LoggerManager.GetInstance().Write("Sblocco sigillo AnalysisParamsChange", LoggerLevel.Debug, LoggerTypes.TextFile);
                    listaIdSigilli.Add(Sigilli.AnalysisParamsChange);
                }

                if ((statoSigilli & (1 << (byte)Sigilli.ResetPasswordToDefault)) == 0)
                {
                    LoggerManager.GetInstance().Write("Sblocco sigillo ResetPasswordToDefault", LoggerLevel.Debug, LoggerTypes.TextFile);
                    listaIdSigilli.Add(Sigilli.ResetPasswordToDefault);
                }

                if ((statoSigilli & (1 << (byte)Sigilli.StateChange)) == 0)
                {
                    LoggerManager.GetInstance().Write("Sblocco sigillo StateChange", LoggerLevel.Debug, LoggerTypes.TextFile);
                    listaIdSigilli.Add(Sigilli.StateChange);
                }

                PerformExecuteStatementsForInitialization(byChannel, passw, sr,
                        FetchExecuteDataListDisattivaSigilli(passw, listaIdSigilli));

                LoggerManager.GetInstance().Write("Inizializzazione numeri di telefono SAC", LoggerLevel.Debug, LoggerTypes.TextFile);
                WriteRegistersForInitialization(byChannel, passw, sr, FetchWriteRegisterDataListFromRifTelSACs());

                LoggerManager.GetInstance().Write("Inizializzazione Passwords", LoggerLevel.Debug, LoggerTypes.TextFile);
                PerformExecuteStatementsForInitialization(byChannel, passw, sr, FetchExecuteDataListFromProfiles(passw, anagrafica.Profiles));

                LoggerManager.GetInstance().Write("Inizializzazione registri Strategy Window", LoggerLevel.Debug, LoggerTypes.TextFile);
                WriteRegistersForInitialization(byChannel, passw, sr, FetchWriteRegisterDataFromStrategyWindow(anagrafica.WINDOW));

                LoggerManager.GetInstance().Write("Inizializzazione registri Voluntary", LoggerLevel.Debug, LoggerTypes.TextFile);
                CTRObj[] registerBIDs, traceBIDs, traceCBIDs;
                FetchIDsByCategoryAndSlaBackup(out registerBIDs, out traceBIDs, out traceCBIDs);
                WriteRegistersForInitialization(byChannel, passw, sr, FetchWriteRegisterVoluntaryIssues(traceBIDs, traceCBIDs));

                LoggerManager.GetInstance().Write("Inizializzazione registri SAC Configuration Settings", LoggerLevel.Debug, LoggerTypes.TextFile);

                //NameValueCollection configSACSettings = (NameValueCollection)ConfigurationManager.GetSection("SACSettings");
                NameValueCollection configSACSettings = ConfigurationHelper.GetSection("SACSettings");
                WriteRegistersForInitialization(byChannel, passw, sr, FetchWriteRegisterDataFromIndirizzo(configSACSettings));

                LoggerManager.GetInstance().Write("Impostazione stato a 'Configurato'", LoggerLevel.Debug, LoggerTypes.TextFile);

                SendConfigurationStatus(byChannel, passw, ConfigurationChange.ValidaPrimaConfigurazione, null, null);

                PerformExecuteStatementsForInitialization(byChannel, passw, sr,
                            FetchExecuteDataListAttivaSigilli(passw, listaIdSigilli));

                LoggerManager.GetInstance().Write("Invio messaggio 'Configurazione OK'", LoggerLevel.Debug, LoggerTypes.TextFile);

                SendDisplayString(byChannel, passw, StringToDisplayInIndentificationResponse);

                return true;
            }
            finally
            {
                LoggerManager.GetInstance().Write("Ripristino sigilli", LoggerLevel.Debug, LoggerTypes.TextFile);

                PerformExecuteStatementsForInitialization(byChannel, passw, sr,
                            FetchExecuteDataListAttivaSigilli(passw, listaIdSigilli));

                LoggerManager.GetInstance().Write("Fine metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected virtual void WriteRegistersForInitialization(byte byChannel, byte[] passw, StrategyResult sr, List<object> writeRegisterDataList)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual void PerformExecuteStatementsForInitialization(byte byChannel, byte[] passw, StrategyResult sr, List<object> executeDataList)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual List<object> FetchDailySavingInterval()
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return null;
        }

        protected virtual List<object> FetchWriteRegisterDataListFromRifTelSACs()
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return null;
        }

        protected virtual List<object> FetchWriteRegisterDataFromStrategyWindow(StrategyWindow strategyWindow)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return new List<object>();
        }

        protected virtual List<object> FetchWriteRegisterDataFromIndirizzo(NameValueCollection configSACSettings)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return new List<object>();
        }

        protected virtual List<object> FetchExecuteDataListFromProfiles(byte[] passw, XmlSerializableDictionary<int, ProfileEntry> profiles)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return null;
        }

        protected virtual List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return null;
        }

        protected virtual List<object> FetchExecuteDataListAttivaSigilli(byte[] passw, List<Sigilli> sigilli)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return null;
        }

        protected virtual List<object> FetchExecuteDataListDisattivaSigilli(byte[] passw, List<Sigilli> sigilli)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return null;
        }

        protected virtual void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual ushort GetStatoSigilliValue(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return 0;
        }

        protected virtual bool IsDeviceStateNotConfigured(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return true;
        }

        protected virtual ushort GetSacIndirizzo(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("{0}: Base method was called"), LoggerLevel.Warning, LoggerTypes.TextFile);
            return 0;
        }

        /*
                protected virtual ClockValue GetDeviceClockValue(byte[] passw)
                {
                    LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerType.TextFile);
                    return null;
                }
         */
        public virtual bool GetClock(byte[] passw, out ClockValue clockValue)
        {
            clockValue = null;
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.ClockLongFormat }, 0, passw, sr, ref bResultFilled, false);
            if (bResultFilled)
            {
                clockValue = sr.InternalInfo.clockValue;
                return true;
            }
            return false;
        }

        public virtual bool GetClock(byte[] passw, out ClockValue clockValue, byte byChannel)
        {
            clockValue = null;
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.ClockLongFormat }, byChannel, passw, sr, ref bResultFilled, false);
            if (bResultFilled)
            {
                clockValue = sr.InternalInfo.clockValue;
                return true;
            }
            return false;
        }

        protected virtual bool SetClock(byte[] passw, ClockValue currentDeviceClock, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return false;
        }

        protected virtual void SendConfigurationStatus(byte byChannel, byte[] passw, ConfigurationChange modo, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        public virtual void AskForCategoryRegisterAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, bool tmCheck)
        {
            AskForCategoryRegisterAnyAux(categoryIDs, byChannel, passw, sr, ref bResultFilled, tmCheck, null, null);
        }

        public virtual void AskForCategoryRegisterAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, bool tmCheck, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual bool IsMeasurePresent(string pdr, CTRObj ctrObject)
        {
            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)ctrObject);
            OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), objProps.destNameCode.ToString()));
            bool present = false;
            DateTime today = DateTime.Today;

            switch (ctrObject)
            {
                case CTRObj.TotVbPf:
                case CTRObj.TotVmePf:
                    present = TraceMeasures.Instance.IsMontlyMeasurePresent(pdr, otGrandezza, today.Year, today.Month);
                    break;

                default:
                    present = TraceMeasures.Instance.IsMeasurePresent(pdr, otGrandezza, today);
                    break;
            }

            return present;
        }

        protected virtual void registerMeasureAcquired(string pdr, CTRObj ctrObject, DateTime date)
        {
            CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)ctrObject);
            OutType otGrandezza = (OutType)(Enum.Parse(typeof(OutType), objProps.destNameCode.ToString()));
            TraceMeasures.Instance.MeasureAcquired(pdr, otGrandezza, date);
        }

        protected virtual void AskForTableTraceAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual void AskForTableTraceCAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual void AskForTableAnyAux(byte byChannel, byte[] passw, CTRStruct tableStructure, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("{0}: Base method was called", LogHelper.CurrentMethodName()), LoggerLevel.Warning, LoggerTypes.TextFile);
        }

        protected virtual List<byte[]> BuildBackupQueriesForCategoryRegisterAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, StrategyRegistry srAnagrafica)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return new List<byte[]>();
        }

        protected virtual List<byte[]> BuildBackupQueriesForTableTraceAnyAux(CTRObj[] traceBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistry srAnagrafica, DateTime when)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return new List<byte[]>();
        }

        protected virtual List<byte[]> BuildBackupQueriesForTableTraceCAnyAux(CTRObj[] traceCBIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyRegistry srAnagrafica, DateTime when)
        {
            LoggerManager.GetInstance().Write("Base method was called", LoggerLevel.Warning, LoggerTypes.TextFile);
            return new List<byte[]>();
        }

        //Questo metodo deve restituire true quando si verifica una condizione particolare per cui, a fronte di un NACK non temporaneo, non devo inserire una 
        //TraceMeasure con valore 0 e validità null. Un esempio di utilizzo di questo metodo è nei CPL Ecor4. Nel comportamento normale, a seguito di un NACK 
        //generico dovrei inserire una TraceMeasure con valore 0 e validità null, ma questo non va bene per gli Ecor4. Devo fare una eccezione. Per non riscrivere 
        //il metodo AskForTableTraceCAnyAux anche nella classe CTRV8_Socket_CPL_Rx_Strategy riscrivo solo il metodo che verifica una condizione custom. Questo
        //sistema può rivelarsi utile anche in altre occasioni. Il metodo base restituisce false. Di default non c'è nessuna eccezione alla regola e la TraceMeasure 
        //va inserita.
        //L'unico problema che potrebbe presentarsi se il metodo viene usato per gestire più eccezioni alla regola potrebbe essere il tipo e numero di argomenti 
        //da passare al metodo. Nel caso dell'Ecor4 la decisione è presa in base alla CIA del misuratore ed al codice del NACK, ma in altri casi potrebbe essere 
        //presa sulla base di altri parametri ed allora questo metodo non andrebbe più bene.
        protected virtual bool customExceptionCondition(CTRAckNackCode AckNackCode)
        {
            //LoggerManager.GetInstance().Write(string.Format("{0}: Base method was called", LogHelper.CurrentMethodName()), LoggerLevel.Warning, LoggerType.TextFile);
            return false;
        }



        public override void EndSession()
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo, waitForEndSessionAnswer = {1}", anagrafica.CODUTE, waitForEndSessionAnswer), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                this.baseProtocol.EndSession(waitForEndSessionAnswer);
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected virtual void computeNewTraceQueryData(byte byPeriod, ref DateTime when, ref bool executeQuery, ref string stringaLog, ref bool firstQuery, StrategyResult sr)
        {
            int dayInterval = 1;
            DateTime newDate = new DateTime();
            TimeSpan interval = new TimeSpan();
            executeQuery = true;

            switch (byPeriod)
            {
                case (byte)TracePeriod.Period15min:
                    //ogni 15 minuti
                    dayInterval = 1;
                    when = when.AddDays(dayInterval);
                    if (when >= DateTime.Today)
                    {
                        executeQuery = false;
                    }
                    stringaLog = "ciclo di richieste campioni quartorari (period = {1}) per il giorno {2:dd/MM/yyyy}";
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} quartorari: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case (byte)TracePeriod.Period1h:
                    //ogni ora
                    dayInterval = 1;
                    when = when.AddDays(dayInterval);
                    if (when >= DateTime.Today)
                    {
                        executeQuery = false;
                    }
                    stringaLog = "ciclo di richieste campioni orari (period = {1}) per il giorno {2:dd/MM/yyyy}";
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} orari: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case (byte)TracePeriod.Period1g:
                    //ogni giorno del mese
                    if (firstQuery && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un mese antecedente al mese corrente devo ripetere la richiesta 
                        //di quel mese per avere i restanti campioni. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                    }
                    else if (!firstQuery && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un mese
                        //antecedente al corrente devo incrementare del numero di giorni uguale a quello del mese della
                        //precedente richiesta
                        newDate = when;
                        newDate = newDate.AddMonths(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else if ((DateTime.Compare(when, DateTime.Now.AddMonths(-1)) > 0) &&
                             (DateTime.Compare(when, DateTime.Now) <= 0) &&
                             (when.Month == DateTime.Now.Month))
                    {
                        //Se la precedente richiesta, sia essa la prima del ciclo o no, è stata fatta nel mese corrente
                        //ripeto la richiesta dello stesso mese per ottenere i campioni mancanti
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 4: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    when = when.AddDays(dayInterval);
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste campioni giornalieri (period = {1}) per il mese {2:MM/yyyy}";
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornalieri: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                case (byte)TracePeriod.Period1m:
                    //ogni mese dell'anno
                    if (firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un anno antecedente all'anno corrente devo ripetere la richiesta 
                        //di quell'anno per avere i restanti campioni. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else if (!firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un anno
                        //antecedente al corrente devo incrementare del numero di giorni uguale a quello dell'anno della
                        //precedente richiesta
                        newDate = when;
                        newDate = newDate.AddYears(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else if ((when.Year == DateTime.Now.Year) && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se invece l'ultima richiesta era relativa all'anno in corso, ma non al mese in corso, 
                        //devo ripetere la richiesta dell'anno per avere i mesi mancanti. 
                        //Credo che questo caso possa capitare solo quando sono alla prima richiesta del ciclo,
                        //ma non lo metto nella condizione.
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 4: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    when = when.AddDays(dayInterval);
                    //Questo perchè voglio fare anche le richieste per l'anno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste campioni mensili (period = {1}) per l'anno {2:yyyy}";
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerTypes.TextFile);

                    break;

                case (byte)TracePeriod.Period1y:
                    //una volta all'anno
                    if (firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un anno antecedente all'anno corrente ripeto la richiesta 
                        //di quell'anno per sucurezza. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else if (!firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se la precedente richiesta, che non è la prima, è stata fatta in un anno precedente al corrente
                        //devo incrementare di un numero di giorni pari a quelli dell'anno dell'ultima richiesta.
                        //Questa singola richiesta dovrebbe bastare perchè contiene tutti i valori annuali fino al corrente, ma per 
                        //sicurezza preferisco fare anche le richieste riferite agli anni successivi fino al corrente
                        newDate = when;
                        newDate = newDate.AddYears(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi (Non capita mai)
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerTypes.TextFile);
                    }
                    when = when.AddDays(dayInterval);
                    //Se c'è voglio anche il valore annuale per l'anno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste campioni annuali (period = {1}) dall'anno {2:yyyy}";
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerTypes.TextFile);
                    break;

                default:
                    executeQuery = false;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore: period {1} non valido", sr.CODUTE, byPeriod), LoggerLevel.Warning, LoggerTypes.TextFile);
                    return;
            }
        }

        protected virtual CTRQ_TraceData fillCTRTraceDataPkt(CTRObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CTRQ_TraceData reqData = new CTRQ_TraceData();
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPASSW = passw;
            reqData.byPeriod = byPeriod;

            switch (byPeriod)
            {
                case (byte)TracePeriod.Period15min:
                    //ogni quarto d'ora del giorno a partire dal quarto d'ora specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = (byte)when.Day;
                    reqData.byDataStartHQ = 0xFF; //tutti
                    reqData.byCountQ = 0;  //Non viene considerato
                    break;

                case (byte)TracePeriod.Period1h:
                    //ogni ora del giorno a partire dall'ora specificata
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = (byte)when.Day;
                    reqData.byDataStartHQ = 0xFF; //Tutti 
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.Period1g:
                    //ogni giorno del mese a partire dal giorno specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = 0xFF; //Tutti
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.Period1m:
                    //ogni mese dell'anno a partire dal mese specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = 0xFF; //Tutti
                    reqData.byDataStartG = 0;
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.Period1y:
                    //una volta all'anno a partire dal mese specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = 0;
                    reqData.byDataStartG = 0;
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0; //tutti
                    break;
            }

            return reqData;
        }

        protected virtual void computeNewTraceCQueryData(byte byPeriod, ref DateTime when, ref bool executeQuery, ref string stringaLog, ref bool firstQuery)
        {
            int dayInterval = 1;
            DateTime newDate = new DateTime();
            TimeSpan interval = new TimeSpan();
            executeQuery = true;

            switch (byPeriod)
            {
                case (byte)TraceCPeriod.Period1h:
                    //ogni ora
                    dayInterval = 1;
                    when = when.AddDays(dayInterval);
                    stringaLog = "ciclo di richieste campioni orari (period = {1}) per il giorno {2:dd/MM/yyyy}";
                    //Questo perchè voglio fare anche le richieste per l'anno in corso
                    if (when >= DateTime.Today)
                    {
                        executeQuery = false;
                    }
                    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} orari: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerType.TextFile);
                    break;

                case (byte)TraceCPeriod.Period1g:
                    //ogni 15 giorni
                    dayInterval = 15;
                    when = when.AddDays(dayInterval);
                    stringaLog = "ciclo di richieste campioni giornalieri (period = {1}) per i 15 giorni antecedenti al {2:dd/MM/yyyy}";
                    //Questo perchè voglio fare anche le richieste per il giorno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornalieri: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerType.TextFile);
                    break;

                case (byte)TraceCPeriod.Period1m:
                    //ogni mese dell'anno
                    if (firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
                        //comunicato era in un anno antecedente all'anno corrente devo ripetere la richiesta 
                        //di quell'anno per avere i restanti campioni. 
                        //Riparto dal giorno della ultima comunicazione del misuratore
                        dayInterval = 1;
                        firstQuery = false;
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
                    }
                    else if (!firstQuery && (when.Year < DateTime.Now.Year))
                    {
                        //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un anno
                        //antecedente al corrente devo incrementare del numero di giorni uguale a quello dell'anno della
                        //precedente richiesta
                        newDate = when;
                        newDate = newDate.AddYears(1);
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
                    }
                    else if ((when.Year == DateTime.Now.Year) && (DateTime.Compare(when, DateTime.Now.AddMonths(-1)) <= 0))
                    {
                        //Se invece l'ultima richiesta era relativa all'anno in corso, ma non al mese in corso, 
                        //devo ripetere la richiesta dell'anno per avere i mesi mancanti. 
                        //Credo che questo caso possa capitare solo quando sono alla prima richiesta del ciclo,
                        //ma non lo metto nella condizione.
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
                    }
                    else
                    {
                        //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
                        newDate = DateTime.Now;
                        interval = newDate.Subtract(when);
                        dayInterval = (int)interval.TotalDays;
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 4: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
                    }
                    when = when.AddDays(dayInterval);
                    //Questo perchè voglio fare anche le richieste per l'anno in corso
                    if (when > DateTime.Today)
                    {
                        when = DateTime.Today;
                    }
                    stringaLog = "ciclo di richieste dei 12 campioni mensili (period = {1}) antecedenti al mese {2:MM/yyyy}";
                    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: when = {1}", sr.CODUTE, when), LoggerLevel.Debug, LoggerType.TextFile);
                    break;

                default:
                    executeQuery = false;
                    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore: period {1} non valido", sr.CODUTE, byPeriod), LoggerLevel.Warning, LoggerType.TextFile);
                    return;
            }
        }

        protected virtual CTRQ_TraceCData fillCTRTraceCDataPkt(CTRObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CTRQ_TraceCData reqData = new CTRQ_TraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPeriod = byPeriod;
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = byPeriod == 3 ? (byte)0 : (byte)when.Day;
            return reqData;
        }


        //protected virtual bool getFirmwareDownloadData(StrategyCommand command, FirmwareDownloadData firmwareDownloadData)
        //{
        //    firmwareDownloadData.dataReset();
        //    firmwareDownloadData.mcr.Ticket = command.Ticket;
        //    bool identifyPresent = false;
        //    int index = 0;
        //    string[] valueParts = command.Value.Split(';');

        //    firmwareDownloadData.firmwareFileName = valueParts[index++];
        //    if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
        //    {
        //        return false;
        //    }

        //    char[] ciaCharArray = valueParts[index++].ToCharArray();
        //    if (ciaCharArray.Length > 5)
        //    {
        //        return false;
        //    }
        //    for (int i = 0; i < 5; i++)
        //    {
        //        firmwareDownloadData.cia[i] = i < ciaCharArray.Length ? Convert.ToByte(ciaCharArray[i]) : Convert.ToByte(' ');
        //    }

        //    char[] vfCharArray = valueParts[index++].ToCharArray();
        //    if (vfCharArray.Length > 6)
        //    {
        //        return false;
        //    }
        //    for (int i = 0; i < 6; i++)
        //    {
        //        firmwareDownloadData.vf[i] = i < vfCharArray.Length ? Convert.ToByte(vfCharArray[i]) : Convert.ToByte(' ');
        //    }

        //    //Verifica che nel comando ci sia anche la identify
        //    if (valueParts.Length == 5)
        //    {
        //        //c'e' anche la identify
        //        string[] identifyParts = valueParts[index++].Split('.');
        //        if ((identifyParts != null) && (identifyParts.Length == 4))
        //        {
        //            bool parsed = true;
        //            byte[] identify = new byte[4];
        //            for (int i = 0; i < 4; i++)
        //            {
        //                parsed = parsed && ParseHelper.TryParse(identifyParts[i], out identify[i]);
        //            }

        //            if (!parsed)
        //            {
        //                return false;
        //            }
        //            Array.Copy(identify, firmwareDownloadData.identify, 4);
        //            identifyPresent = true;
        //        }
        //    }

        //    //anno della data di attivazione
        //    string[] actDateParts = valueParts[index++].Split('/');
        //    for (int i = 0; i < actDateParts.Length; i++)
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} actDateParts[{1}] = {2}", anagrafica.CODUTE, i, actDateParts[i]), LoggerLevel.Debug, LoggerType.TextFile);
        //    }
        //    int year = 0;
        //    if (!ParseHelper.TryParse(actDateParts[2], out year))
        //    {
        //        return false;
        //    }
        //    firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

        //    //mese della data di attivazione
        //    byte month = 0;
        //    if (!ParseHelper.TryParse(actDateParts[1], out month))
        //    {
        //        return false;
        //    }
        //    firmwareDownloadData.activationDate[1] = month;

        //    //giorno della data di attivazione
        //    byte day = 0;
        //    if (!ParseHelper.TryParse(actDateParts[0], out day))
        //    {
        //        return false;
        //    }
        //    firmwareDownloadData.activationDate[2] = day;

        //    if (!identifyPresent)
        //    {
        //        byte[] ticketByteArray = command.Ticket.ToByteArray();
        //        for (int i = 0; i < 4; i++)
        //        {
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Identify assente: uso il ticket: ticketByteArray[ticketByteArray.Length - 4 + {1}] = {2}", anagrafica.CODUTE, i, ticketByteArray[ticketByteArray.Length - 4 + i]), LoggerLevel.Debug, LoggerType.TextFile);
        //            firmwareDownloadData.identify[i] = ticketByteArray[ticketByteArray.Length - 4 + i];
        //        }
        //    }
        //    return true;
        //}

        protected virtual void fillCmdByteArray(byte[] byteArray, char[] charArray)
        {
            for (int i = 0; i < byteArray.Length; i++)
            {
                byteArray[i] = i < charArray.Length ? Convert.ToByte(charArray[i]) : Convert.ToByte(' ');
            }
        }

        protected virtual bool getFirmwareDownloadData(StrategyCommand command, StrategyResult sr, FirmwareDownloadData firmwareDownloadData)
        {
            firmwareDownloadData.dataReset();
            firmwareDownloadData.mcr.Ticket = command.Ticket;
            int index = 0;
            string[] valueParts = command.Value.Split(';');

            firmwareDownloadData.firmwareFileName = valueParts[index++];
            if (string.IsNullOrEmpty(firmwareDownloadData.firmwareFileName))
            {
                return false;
            }

            firmwareDownloadData.cia = sr.MeterInfo.ByteCIA;
            index++;

            char[] vfCharArray = valueParts[index++].ToCharArray();
            if (vfCharArray.Length > 6)
            {
                return false;
            }
            //for (int i = 0; i < 6; i++)
            //{
            //    firmwareDownloadData.vf[i] = i < vfCharArray.Length ? Convert.ToByte(vfCharArray[i]) : Convert.ToByte(' ');
            //}
            fillCmdByteArray(firmwareDownloadData.vf, vfCharArray);

            //Identify
            string[] identifyParts = valueParts[index++].Split('.');
            if ((identifyParts != null) && (identifyParts.Length == 4))
            {
                bool parsed = true;
                byte[] identify = new byte[4];
                for (int i = 0; i < 4; i++)
                {
                    parsed = parsed && ParseHelper.TryParse(identifyParts[i], out identify[i]);
                }

                if (!parsed)
                {
                    return false;
                }
                Array.Copy(identify, firmwareDownloadData.identify, 4);
            }


            //anno della data di attivazione
            string[] actDateParts = valueParts[index++].Split('/');
            for (int i = 0; i < actDateParts.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} actDateParts[{1}] = {2}", anagrafica.CODUTE, i, actDateParts[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            int year = 0;
            if (!ParseHelper.TryParse(actDateParts[2], out year))
            {
                return false;
            }
            firmwareDownloadData.activationDate[0] = (byte)(year - 2000);

            //mese della data di attivazione
            byte month = 0;
            if (!ParseHelper.TryParse(actDateParts[1], out month))
            {
                return false;
            }
            firmwareDownloadData.activationDate[1] = month;

            //giorno della data di attivazione
            byte day = 0;
            if (!ParseHelper.TryParse(actDateParts[0], out day))
            {
                return false;
            }
            firmwareDownloadData.activationDate[2] = day;

            if (valueParts.Length == 7)
            {
                if (!string.IsNullOrEmpty(valueParts[index]))
                {
                    if (valueParts[index].Length != 32)
                    {
                        return false;
                    }
                    firmwareDownloadData.Key = StringByteHelper.StringToByteArray(valueParts[index++]);
                }
                else
                {
                    firmwareDownloadData.Key = null;
                    index++;
                }

                if (!string.IsNullOrEmpty(valueParts[index]))
                {
                    if (valueParts[index].Length != 32)
                    {
                        return false;
                    }
                    firmwareDownloadData.MAC = StringByteHelper.StringToByteArray(valueParts[index++]);
                }
                else
                {
                    index++;
                }
            }

            return true;
        }


        protected class ProcedureData
        {
            public FirmwareDownloadData firmwareDownloadData;

            public ProcedureData()
            {
                firmwareDownloadData = new FirmwareDownloadData();
            }
        }

        protected class FirmwareDownloadData
        {
            public String firmwareFileName = string.Empty;
            public byte[] cia;  //Codice identificativo apparato
            public byte[] vf;   //Versione firmware
            public byte[] identify;  //Identificativo del firmware
            public byte[] activationDate;  //Data di attivazione
            public byte[] Key;  //Chiave che deve essere passata al Meter con il comando F_PDL
            public byte[] MAC;  //MAC che deve essere passato al Meter con il comando F_PDL
            public byte[] CRC;  //Il CRC da inviare per la validazione del firmware (Solo per CPL)
            public int totalSegments = 0;
            public int downloadedSegments = 0;

            public MeterCommandResult mcr;

            public FirmwareDownloadData()
            {
                firmwareFileName = string.Empty;
                cia = new byte[5];
                vf = new byte[6];
                identify = new byte[4];
                activationDate = new byte[3];
                Key = new byte[16];
                MAC = new byte[16];
                CRC = new byte[2];
                mcr = new MeterCommandResult();
            }

            public void dataReset()
            {
                firmwareFileName = string.Empty;
                totalSegments = 0;
                downloadedSegments = 0;

                for (int i = 0; i < 5; i++)
                {
                    cia[i] = 0;
                }

                for (int i = 0; i < 6; i++)
                {
                    vf[i] = 0;
                }

                for (int i = 0; i < 4; i++)
                {
                    identify[i] = 0;
                }

                for (int i = 0; i < 3; i++)
                {
                    activationDate[i] = 0;
                }

                mcr = new MeterCommandResult();
                mcr.Esito = StatoComando.Ko;
            }

            public void dump()
            {
                //LoggerManager.GetInstance().Write(string.Format("firmwareFileName = {0}", firmwareFileName), LoggerLevel.Debug, LoggerType.TextFile);
                //for (int i = 0; i < cia.Length; i++)
                //{
                //    LoggerManager.GetInstance().Write(string.Format("cia[{0}] = {1}", i, cia[i]), LoggerLevel.Debug, LoggerType.TextFile);
                //}

                //for (int i = 0; i < vf.Length; i++)
                //{
                //    LoggerManager.GetInstance().Write(string.Format("vf[{0}] = {1}", i, vf[i]), LoggerLevel.Debug, LoggerType.TextFile);
                //}

                //for (int i = 0; i < identify.Length; i++)
                //{
                //    LoggerManager.GetInstance().Write(string.Format("identify[{0}] = {1}", i, identify[i]), LoggerLevel.Debug, LoggerType.TextFile);
                //}

                //for (int i = 0; i < activationDate.Length; i++)
                //{
                //    LoggerManager.GetInstance().Write(string.Format("activationDate[{0}] = {1}", i, activationDate[i]), LoggerLevel.Debug, LoggerType.TextFile);
                //}

                LoggerManager.GetInstance().Write(string.Format("firmwareFileName: {0}", firmwareFileName), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("cia: {0}", LogHelper.HexFormat(cia)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("vf: {0}", LogHelper.HexFormat(vf)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("identify: {0}", LogHelper.HexFormat(identify)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("activationDate: {0}", LogHelper.HexFormat(activationDate)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("Key: {0}", LogHelper.HexFormat(Key)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("MAC: {0}", LogHelper.HexFormat(MAC)), LoggerLevel.Debug, LoggerTypes.TextFile);
                LoggerManager.GetInstance().Write(string.Format("CRC: {0}", LogHelper.HexFormat(CRC)), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected virtual void SendCommands(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            LoggerManager.Debug("PDR:{0} Gestione Write ed Execute", anagrafica.CODUTE);
            GroupAndSendCommandsAndExecute(byChannel, passw, sr, ref bResultFilled, availableCommands.News, CommandQueue.Inbox, sendPacket, receivePacket);
            GroupAndSendCommandsAndExecute(byChannel, passw, sr, ref bResultFilled, availableCommands.Runnings, CommandQueue.Running, sendPacket, receivePacket);

            LoggerManager.Debug("PDR:{0} Gestione Procedure commands", anagrafica.CODUTE);
            GroupAndSendProcedureCommands(byChannel, passw, sr, availableCommands.News, CommandQueue.Inbox, sendPacket, null, receivePacket);
            GroupAndSendProcedureCommands(byChannel, passw, sr, availableCommands.Runnings, CommandQueue.Running, sendPacket, null, receivePacket);

            availableCommands.SetResult(anagrafica.CODUTE, sr.EsitoComandi);
        }

        protected virtual void GroupAndSendCommandsAndExecute(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled,
            List<StrategyCommand> commands, CommandQueue queue, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.Warn("Base method was called");
        }

        public virtual void GroupAndSendProcedureCommands(byte byChannel, byte[] passw, StrategyResult sr, List<StrategyCommand> commands, CommandQueue queue,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            LoggerManager.Warn("Base method was called");
        }

        public virtual void AskForEvents(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.Warn("Base method was called");
        }

        public virtual void AskForPeriodicData(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            //byte periods = getAskDataPeriods();
            //LoggerManager.GetInstance().Write(string.Format("periods = {0}", periods), LoggerLevel.Debug, LoggerType.TextFile);
            //LoggerManager.GetInstance().Write(string.Format("ask for period 0 data = {0}", ((periods & (byte)0x01) == (byte)0x01)), LoggerLevel.Debug, LoggerType.TextFile);
            //LoggerManager.GetInstance().Write(string.Format("ask for period 1 data = {0}", ((periods & (byte)0x02) == (byte)0x02)), LoggerLevel.Debug, LoggerType.TextFile);
            //if ((periods & (byte)0x01) == (byte)0x01)
            //{
            //    AskForPeriodicDataPeriod0(byChannel, passw, sr, ref bResultFilled);
            //}
            //if ((periods & (byte)0x02) == (byte)0x02)
            //{
            //    AskForPeriodicDataPeriod1(byChannel, passw, sr, ref bResultFilled);
            //}
            PeriodicUpdates periods = getAskDataPeriods();
            LoggerManager.GetInstance().Write(string.Format("periods = {0}", periods), LoggerLevel.Debug, LoggerTypes.TextFile);
            if (periods.HasFlag(PeriodicUpdates.Informations))
            {
                AskForPeriodicDataPeriod0(byChannel, passw, sr, ref bResultFilled);
                sr.ComunicInfo.instantDataRead = true;
            }
            if (periods.HasFlag(PeriodicUpdates.Parameters))
            {
                AskForPeriodicDataPeriod1(byChannel, passw, sr, ref bResultFilled);
                sr.ComunicInfo.parametersRead = true;
            }
        }

        public virtual void AskForPeriodicDataPeriod0(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            this.sacIndirizzo = GetSacIndirizzo(byChannel, passw, sr, ref bResultFilled);
            AskForMeterInformation(byChannel, passw, sr, ref bResultFilled);
        }

        public virtual void AskForPeriodicDataPeriod1(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write("Inizio metodo", LoggerLevel.Debug, LoggerTypes.TextFile);
            AskForMeterConfigurationParameters(byChannel, passw, sr, ref bResultFilled);
        }

        #region Funzioni per il palmare ----------------------------------------------------------------------

        public override bool ExecuteRequest(Request rt, StrategyResult sr, byte[] passw,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket,
            Func<byte[]> receivePacket)
        {
            bool result;
            switch (rt)
            {
                case Request.SetClock:
                    result = SetClock(passw, sr.InternalInfo.clockValue, sendPacket, receivePacket);
                    break;
                case Request.GetIndirizzo:
                    result = GetIndirizzo(passw, sr);
                    break;
                case Request.SetIndirizzo:
                    result = SetIndirizzo(passw, sr);
                    break;
                case Request.GetMeterInfo:
                    result = GetMeterInfo(passw, sr);
                    break;
                case Request.GetStato:
                    result = GetStato(passw, sr);
                    break;
                case Request.SetStato:
                    result = SetStato(passw, sr, sendPacket, receivePacket);
                    break;
                case Request.SetNuovoIdentificativo:
                    result = SetNuovoIdentificativo(passw, sr);
                    break;
                case Request.GetInternalSoftwareInfo:
                    result = GetInternalSoftwareInfo(passw, sr);
                    break;
                case Request.GetGestioneAutomaticaOraLegale:
                    result = GetGestioneAutomaticaOraLegale(passw, sr);
                    break;
                case Request.SetGestioneAutomaticaOraLegale:
                    result = SetGestioneAutomaticaOraLegale(passw, sr);
                    break;
                case Request.GetChangeBatteriesInfo:
                    result = GetChangeBatteriesInfo(passw, sr);
                    break;
                case Request.SetChangeBatteriesInfo:
                    result = SetChangeBatteriesInfo(passw, sr, sendPacket, receivePacket);
                    break;
                case Request.ResetCodaEventi:
                    result = ResetCodaEventi(passw, sr, sendPacket, receivePacket);
                    break;
                case Request.GetEvents:
                    result = GetEvents(passw, sr);
                    break;
                // Curve e Totali potranno essere usate per la richiesta di oggetti a scelta dell'operatore
                //case Request.GetCurves:
                //    result = GetCurves(passw, sr);
                //    break;
                //case Request.GetTotals:
                //    result = GetTotals(passw, sr);
                //    break;
                //Per ora non usata
                case Request.SetWuW:
                    result = SetWakeUpWindow(passw, sr);
                    break;
                case Request.GetDataByCategoryAndSla:
                    result = false;
                    AskForDataByCategoryAndSla(1, passw, sr, ref result);
                    break;


                default:
                    result = base.ExecuteRequest(rt, sr, passw, sendPacket, receivePacket);
                    break;
            }
            return result;
        }

        public override bool ExecuteRequest(Request rt, StrategyResult sr, byte[] passw, byte byChannel,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket,
            Func<byte[]> receivePacket)
        {
            bool result;
            switch (rt)
            {
                case Request.GetAllPA:
                    result = GetAllPa(passw, sr, byChannel);
                    break;
                case Request.GetAnCORR:
                    result = GetAr_CORR(passw, sr, byChannel);
                    break;
                case Request.GetCCID:
                    result = GetCCID(passw, sr, byChannel);
                    break;
                case Request.GetClock:
                    result = GetClock(passw, out sr.InternalInfo.clockValue, byChannel);
                    break;
                case Request.GetDisco:
                    result = GetDisco(passw, sr, byChannel);
                    break;
                case Request.GetGiornoGas:
                    result = GetGiornoGas(passw, sr, byChannel);
                    break;
                case Request.GetGprsDce:
                    result = GetGprsDce(passw, sr, byChannel);
                    break;
                case Request.GetBatterieAutonomiaResidua:
                    result = GetBatterieAutonomiaResidua(passw, sr, byChannel);
                    break;
                case Request.GetDiagnostica:
                    result = GetDiagnostica(passw, sr, byChannel);
                    break;
                case Request.GetDiagnosticaPrivata:
                    result = GetDiagnosticaPrivata(passw, sr, byChannel);
                    break;
                case Request.GetInboundDataCP:
                    result = GetInboundDataCP(passw, sr, byChannel);
                    break;
                case Request.GetNEM:
                    result = GetNEM(passw, sr, byChannel);
                    break;
                case Request.GetPIN:
                    result = GetPIN(passw, sr, byChannel);
                    break;
                case Request.GetRifTelServer:
                    result = GetRifTelServer(passw, sr, byChannel);
                    break;
                case Request.GetSacReference:
                    result = GetSacReference(passw, sr, byChannel);
                    break;
                case Request.GetSerialNumber:
                    result = GetSerialNumber(passw, sr, byChannel);
                    break;
                case Request.GetStatoValvola:
                    result = GetStatoValvola(passw, sr, byChannel);
                    break;
                case Request.GetShiftClock:
                    result = GetShiftClock(passw, sr, byChannel);
                    break;
                case Request.GetTotVB:
                    result = GetTOT_VB(passw, sr, byChannel);
                    break;
                case Request.GetTotVBE:
                    result = GetTOT_VBE(passw, sr, byChannel);
                    break;
                case Request.GetTotVM:
                    result = GetTOT_VM(passw, sr, byChannel);
                    break;
                case Request.GetTotVME:
                    result = GetTOT_VME(passw, sr, byChannel);
                    break;
                case Request.GetVFA:
                    result = GetVFA(passw, sr, byChannel);
                    break;
                case Request.GetVFM:
                    result = GetVFM(passw, sr, byChannel);
                    break;
                case Request.GetWakeUP:
                    result = GetWakeUP(passw, sr, byChannel);
                    break;

                case Request.GetTraceCQbH:
                    result = GetTraceC_QbH(passw, sr, byChannel);
                    break;
                case Request.GetTraceCQmH:
                    result = GetTraceC_Qm_h(passw, sr, byChannel);
                    break;
                case Request.GetTraceCPH:
                    result = GetTraceC_PH(passw, sr, byChannel);
                    break;
                case Request.GetTraceCTH:
                    result = GetTraceC_TH(passw, sr, byChannel);
                    break;
                default:
                    result = base.ExecuteRequest(rt, sr, passw, byChannel, sendPacket, receivePacket);
                    break;
            }
            return result;
        }

        //Queste funzioni sono molto semplici e potrebbero essere inserite all'interno dei case della ExecuteRequest (questioni di stile?)
        protected bool GetIndirizzo(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            if (sr.ConfigurazioneCorrente == null)
                sr.ConfigurazioneCorrente = new MeterConfiguration();
            sr.ConfigurazioneCorrente.Indirizzo = GetSacIndirizzo(0, passw, sr, ref bResultFilled);
            return bResultFilled;
        }
        protected bool SetIndirizzo(byte[] passw, StrategyResult sr)
        {
            return SendCTRcommand(passw, CTRObj.Indirizzo, sr.ConfigurazioneCorrente.Indirizzo.ToString(), null, null);
        }
        public bool GetMeterInfo(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            if (sr.MeterInfo == null)
                sr.MeterInfo = new MeterInfo();
            AskForMeterInformation(0, passw, sr, ref bResultFilled);
            return bResultFilled;
        }
        public bool GetStato(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            if (sr.ConfigurazioneCorrente == null)
                sr.ConfigurazioneCorrente = new MeterConfiguration();
            IsDeviceStateNotConfigured(0, passw, sr, ref bResultFilled);
            return bResultFilled;
        }
        protected bool SetStato(byte[] passw, StrategyResult sr, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            StatoFisicoDispositivo nuovoStato = (StatoFisicoDispositivo)sr.ConfigurazioneCorrente.StatoDispositivo;
            ConfigurationChange cc;
            switch (nuovoStato)
            {
                case StatoFisicoDispositivo.PrimoAvvio:
                    cc = ConfigurationChange.ValidaPrimaConfigurazione;
                    break;
                case StatoFisicoDispositivo.Normale:
                    cc = ConfigurationChange.DaManutenzioneANormale;
                    break;
                case StatoFisicoDispositivo.Manutenzione:
                    cc = ConfigurationChange.DaNormaleAManutenzione;
                    break;
                default:
                    return false;
            }
            SendConfigurationStatus(0, passw, cc, sendPacket, receivePacket);
            return true;
        }
        protected bool SetNuovoIdentificativo(byte[] passw, StrategyResult sr)
        {
            string sNewPDR = sr.CODUTE;
            return SendCTRcommand(passw, CTRObj.Pdr, sNewPDR, null, null);
        }
        protected bool GetInternalSoftwareInfo(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.IdentifSW }, 0, passw, sr, ref bResultFilled, false);
            //Risposta in    sr.InternalInfo.internalSoftware
            return bResultFilled;
        }
        protected bool GetGestioneAutomaticaOraLegale(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.DayLightSaving }, 0, passw, sr, ref bResultFilled, false);
            //Risposta in    sr.InternalInfo.gestioneAutomaticaOraLegale 
            return bResultFilled;
        }
        protected bool SetGestioneAutomaticaOraLegale(byte[] passw, StrategyResult sr)
        {
            bool automatica = sr.InternalInfo.gestioneAutomaticaOraLegale;
            return SendCTRcommand(passw, CTRObj.DayLightSaving, ((automatica) ? "1" : "0") + ";0000;0000", null, null);
        }
        public virtual bool GetChangeBatteriesInfo(byte[] passw, StrategyResult sr)
        {
            //Questa funzione è implementata dalla v8 in poi qui assumo la presenza delle due batterie: principale e secondaria
            //if (sr.InternalInfo == null)          <-- Già inizializzata nel costruttore della StrategyResult
            //    sr.InternalInfo = new ExtraInfo();
            if (sr.InternalInfo.InfoSostituzioneBatteria == null)
                sr.InternalInfo.InfoSostituzioneBatteria = new InfoSostituzioneBatterie[4];
            //Mi aspetto solo batteria principale ed, eventualmente, secondaria. La Principale è in MeterInfo.BatteryCharge3
            sr.InternalInfo.InfoSostituzioneBatteria[0] = new InfoSostituzioneBatterie(0, 0);
            sr.InternalInfo.InfoSostituzioneBatteria[1] = new InfoSostituzioneBatterie(0, 0);
            sr.InternalInfo.InfoSostituzioneBatteria[2] = new InfoSostituzioneBatterie(15, 15);
            sr.InternalInfo.InfoSostituzioneBatteria[3] = new InfoSostituzioneBatterie(15, 15);
            return true;
        }
        protected virtual bool SetChangeBatteriesInfo(byte[] passw, StrategyResult sr, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            InfoSostituzioneBatterie[] gruppoBatterie = sr.InternalInfo.InfoSostituzioneBatteria;
            string sParametri;
            sParametri = (4369 * gruppoBatterie[2].uNumero).ToString() + ";" + (4369 * gruppoBatterie[3].uNumero).ToString();
            return SendCTRcommand(passw, CTRObj.BatterieAutonomiaResidua, sParametri, sendPacket, receivePacket);
        }

        protected bool ResetCodaEventi(byte[] passw, StrategyResult sr, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            ushort wEventiDaCancellare = sr.InternalInfo.wEventiDaCancellare;
            return SendCTRcommand(passw, CTRObj.ResetCodaEventi, wEventiDaCancellare.ToString(), sendPacket, receivePacket); //Il sigillo è gestito automaticamente
        }

        protected bool GetEvents(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            //Pulizia sr.Eventi per evitare di avere tanti doppi: al momento viene effettuata la lettura di TUTTI gli eventi
            //sr.Eventi = new List<MeterEvent>();
            AskForEvents(1, passw, sr, ref bResultFilled, null, null);
            while (sr.Eventi.Count() < sr.InternalInfo.wNumberOfEventsInQueue)
                AskForEvents(1, passw, sr, ref bResultFilled, null, null);
            bResultFilled = true;
            if (bResultFilled)
            {
                //Rimozione doppioni: leggendo a blocchi di dimensione fissa (6 per CTRv8) e volendo leggere tutto, è inevitabile avere dei doppioni
                sr.Eventi = sr.Eventi.Distinct(new MeterEventEqualityComparer()).OrderBy(x => x.ProgressivoEvento).ToList();
                foreach (MeterEvent meterEv in sr.Eventi)
                    ((CTR_DataManager)BaseDataMan).CTR_ProcessaDatiEvento(meterEv);
            }
            return bResultFilled;
        }
        protected virtual bool SetWakeUpWindow(byte[] passw, StrategyResult sr)
        {   //Simone: per ora non viene usato e siccome non l'ho capito ritorno semplicemente FALSE :-)
            return false;
        }

        /*
        protected bool GetCurves(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;

            CTRObj[] elencoGrandezze;
            //Non sarebbe meglio che la lista fosse popolata da una Fetch basata sulla SLA?
            elencoGrandezze = new CTRObj[] { CTRObj.PH, CTRObj.TH, CTRObj.QbH, CTRObj.Qm1h };

            AskForTableTraceCAnyAux(elencoGrandezze, 1, passw, 1, sr, ref bResultFilled);
            return bResultFilled;
        }
        protected bool GetTotals(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;

            CTRObj[] elencoGrandezze;
            //Non sarebbe meglio che la lista fosse popolata da una Fetch basata sulla SLA?
            elencoGrandezze = new CTRObj[] { CTRObj.TotVmG, CTRObj.TotVbG, CTRObj.TotVmeG, CTRObj.QbcMaxG };

            AskForTableTraceCAnyAux(elencoGrandezze, 1, passw, 2, sr, ref bResultFilled);
            return bResultFilled;
        }
        */
        //Funzioni interne protette
        protected bool SendCTRcommand(byte[] passw, CTRObj id, string parameters, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            //Preparazione nuovo comando da inviare
            StrategyCommand comandoPalmare = new StrategyCommand();
            comandoPalmare.Ticket = Guid.NewGuid(); //Guid("00000000000000000000000000000000");
            comandoPalmare.DataRichiesta = DateTime.Now;
            comandoPalmare.Command = GetCommandNameFor(id);
            comandoPalmare.Key = CTRObjVal.ConvertObjectIdToString(id);
            comandoPalmare.Value = parameters;
            availableCommands.News = new List<StrategyCommand>();
            availableCommands.News.Add(comandoPalmare);
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            bool bResultFilled = false;
            //Esecuzione comandi
            SendCommands(0, passw, sr, ref bResultFilled, sendPacket, receivePacket);
            return bResultFilled;
        }

        protected CommandName GetCommandNameFor(CTRObj id)
        {
            if (id == CTRObj.ResetCodaEventi ||
                id == CTRObj.SetClock ||
                id == CTRObj.StatoDispositivo ||
                id == CTRObj.SostituzioneBatterie ||
                id == CTRObj.AttivaSigilli ||
                id == CTRObj.DisattivaSigilli ||
                id == CTRObj.Password00)
                return CommandName.ExecuteFunction;
            else
                return CommandName.SetValue;
        }

        public virtual bool GetVFA(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;

            if (sr.InternalInfo == null) sr.InternalInfo = new ExtraInfo();
            if (sr.InternalInfo.internalSoftware == null) sr.InternalInfo.internalSoftware = new InternalSoftware();

            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.VFA }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetVFM(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            if (sr.InternalInfo == null) sr.InternalInfo = new ExtraInfo();
            if (sr.InternalInfo.internalSoftware == null) sr.InternalInfo.internalSoftware = new InternalSoftware();
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.VFM }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetTOT_VB(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.TotVb }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetTOT_VBE(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.TotVm }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetTOT_VM(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.TotVm }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetTOT_VME(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.TotVme }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetAllPa(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            if (sr.MeterInfo == null) sr.MeterInfo = new MeterInfo();
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.AllPa }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetAr_CORR(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.AnCorr }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetStatoValvola(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            if (sr.ConfigurazioneCorrente == null) sr.ConfigurazioneCorrente = new MeterConfiguration();
            if (sr.ConfigurazioneCorrente.ValveStatus == null) sr.ConfigurazioneCorrente.ValveStatus = new ValveStatusGroup();
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.StatoValvola }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetSacReference(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            if (sr.ConfigurazioneCorrente.SacReferences == null) sr.ConfigurazioneCorrente.SacReferences = new SACReferenceGroup();
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.RifTelSAC1, CTRObj.RifTelSAC2, CTRObj.RifTelSAC3, CTRObj.RifTelSAC4 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetGiornoGas(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            if (sr.ConfigurazioneCorrente == null) sr.ConfigurazioneCorrente = new MeterConfiguration();
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.OFG }, byChannel, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetBatterieAutonomiaResidua(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            if (sr.MeterInfo == null) sr.MeterInfo = new MeterInfo();
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.BatterieAutonomiaResidua }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetWakeUP(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.WakeUp }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetDisco(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.Custom9700Object }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetShiftClock(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.ShiftClock }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetInboundDataCP(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.InboundDataCommunicationParameters }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetDiagnostica(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.DiagCorrente }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetDiagnosticaPrivata(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.CustomA001Object }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetGprsDce(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.GRPSDCE1 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetSerialNumber(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.NSA }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetRifTelServer(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.RifTelServer1 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetPIN(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.PinDCE1 }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetNEM(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.NEM }, 0, passw, sr, ref bResultFilled, false);
            return bResultFilled;
        }

        public virtual bool GetCCID(byte[] passw, StrategyResult sr, byte byChannel)
        {
            throw new NotImplementedException("Metodo 'GetCCID' non implementato per questo dispositivo");
        }

        public virtual bool GetTraceC_QbH(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForTableTraceCAnyAux(new CTRObj[] { CTRObj.QbH }, 1, passw, (byte)TraceCPeriod.Period1h, sr, ref bResultFilled);
            return bResultFilled;
        }

        public virtual bool GetTraceC_Qm_h(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForTableTraceCAnyAux(new CTRObj[] { CTRObj.Qm1h }, 1, passw, (byte)TraceCPeriod.Period1h, sr, ref bResultFilled);
            return bResultFilled;
        }

        public virtual bool GetTraceC_TH(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForTableTraceCAnyAux(new CTRObj[] { CTRObj.TH }, 1, passw, (byte)TraceCPeriod.Period1h, sr, ref bResultFilled);
            return bResultFilled;
        }

        public virtual bool GetTraceC_PH(byte[] passw, StrategyResult sr, byte byChannel)
        {
            bool bResultFilled = false;
            AskForTableTraceCAnyAux(new CTRObj[] { CTRObj.PH }, 1, passw, (byte)TraceCPeriod.Period1h, sr, ref bResultFilled);
            return bResultFilled;
        }


        #endregion

        #region SLA

        protected virtual bool isQueryToExecute(FlagSLA queryPeriod)
        {
            bool retVal = false;

            if ((queryPeriod == FlagSLA.Giornaliero) ||
                 ((queryPeriod == FlagSLA.Settimanale) && (DateTime.Now.DayOfWeek == DayOfWeek.Monday)) ||
                 ((queryPeriod == FlagSLA.Mensile) && (DateTime.Now.Day == 1)))
            {
                retVal = true;
            }

            return retVal;
        }

        protected class ValueAndTypeCouple
        {
            public ushort value;
            public Type type;

            public ValueAndTypeCouple(CTRObj ctrObj)
            {
                value = (ushort)ctrObj;
                type = ctrObj.GetType();
            }

            public ValueAndTypeCouple(CTRStruct ctrStruct)
            {
                value = (ushort)ctrStruct;
                type = ctrStruct.GetType();
            }

        }

        protected class CTRObjectLists
        {
            public List<CTRObj> registerListTmCheck;
            public List<CTRObj> registerListNoTmCheck;

            public List<CTRObj> trace15List;
            public List<CTRObj> traceHList;
            public List<CTRObj> traceDList;
            public List<CTRObj> traceMList;
            public List<CTRObj> traceYList;

            public List<CTRObj> traceCHList;
            public List<CTRObj> traceCDList;
            public List<CTRObj> traceCMList;

            public List<CTRStruct> tablesList;

            public CTRObjectLists()
            {
                registerListTmCheck = new List<CTRObj>();
                registerListNoTmCheck = new List<CTRObj>();

                trace15List = new List<CTRObj>();
                traceHList = new List<CTRObj>();
                traceDList = new List<CTRObj>();
                traceMList = new List<CTRObj>();
                traceYList = new List<CTRObj>();

                traceCHList = new List<CTRObj>();
                traceCDList = new List<CTRObj>();
                traceCMList = new List<CTRObj>();
                tablesList = new List<CTRStruct>();
            }

            public void addCtrObjToRegisterListTmCheck(CTRObj ctrObj)
            {
                if (!registerListTmCheck.Contains(ctrObj))
                {
                    registerListTmCheck.Add(ctrObj);
                }
            }

            public void addCtrObjToRegisterListNoTmCheck(CTRObj ctrObj)
            {
                if (!registerListNoTmCheck.Contains(ctrObj))
                {
                    registerListNoTmCheck.Add(ctrObj);
                }
            }

            public void addCtrObjToTrace15List(CTRObj ctrObj)
            {
                if (!trace15List.Contains(ctrObj))
                {
                    trace15List.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceHList(CTRObj ctrObj)
            {
                if (!traceHList.Contains(ctrObj))
                {
                    traceHList.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceDList(CTRObj ctrObj)
            {
                if (!traceDList.Contains(ctrObj))
                {
                    traceDList.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceMList(CTRObj ctrObj)
            {
                if (!traceMList.Contains(ctrObj))
                {
                    traceMList.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceYList(CTRObj ctrObj)
            {
                if (!traceYList.Contains(ctrObj))
                {
                    traceYList.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceCHList(CTRObj ctrObj)
            {
                if (!traceCHList.Contains(ctrObj))
                {
                    traceCHList.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceCDList(CTRObj ctrObj)
            {
                if (!traceCDList.Contains(ctrObj))
                {
                    traceCDList.Add(ctrObj);
                }
            }

            public void addCtrObjToTraceCMList(CTRObj ctrObj)
            {
                if (!traceCMList.Contains(ctrObj))
                {
                    traceCMList.Add(ctrObj);
                }
            }

            public void addStructDataToTableList(CTRStruct structData)
            {
                if (!tablesList.Contains(structData))
                {
                    tablesList.Add(structData);
                }
            }

            public void Remove(CTRObj ctrobj)
            {
                if (registerListTmCheck.Contains(ctrobj))
                {
                    registerListTmCheck.Remove(ctrobj);
                }

                if (registerListNoTmCheck.Contains(ctrobj))
                {
                    registerListNoTmCheck.Remove(ctrobj);
                }

                if (trace15List.Contains(ctrobj))
                {
                    trace15List.Remove(ctrobj);
                }

                if (traceHList.Contains(ctrobj))
                {
                    traceHList.Remove(ctrobj);
                }

                if (traceDList.Contains(ctrobj))
                {
                    traceDList.Remove(ctrobj);
                }

                if (traceMList.Contains(ctrobj))
                {
                    traceMList.Remove(ctrobj);
                }

                if (traceYList.Contains(ctrobj))
                {
                    traceYList.Remove(ctrobj);
                }

                if (traceCHList.Contains(ctrobj))
                {
                    traceCHList.Remove(ctrobj);
                }

                if (traceCDList.Contains(ctrobj))
                {
                    traceCDList.Remove(ctrobj);
                }

                if (traceCMList.Contains(ctrobj))
                {
                    traceCMList.Remove(ctrobj);
                }
            }

            public void Remove(CTRStruct tableStruct)
            {
                if (tablesList.Contains(tableStruct))
                {
                    tablesList.Remove(tableStruct);
                }
            }

            public void addObjects(Costruttore cost, ValueAndTypeCouple[] couples)
            {
                foreach (ValueAndTypeCouple couple in couples)
                {
                    if (couple.type == typeof(CTRStruct))
                    {
                        addStructDataToTableList((CTRStruct)couple.value);
                    }
                    else
                    {
                        addCtrObject(cost, (CTRObj)couple.value);
                    }
                }
            }

            private void addCtrObject(Costruttore cost, CTRObj ctrObj)
            {
                //Per adesso gestisco solo gli oggetti che compaiono nel dizionario
                switch (ctrObj)
                {
                    case CTRObj.PH:
                    case CTRObj.TH:
                        if ((cost == Costruttore.FiorentiniExplorer) || (cost == Costruttore.TecnosystemEcocubo))
                        {
                            addCtrObjToTraceHList(ctrObj);
                        }
                        else
                        {
                            addCtrObjToTraceCHList(ctrObj);
                        }
                        break;

                    case CTRObj.QbH:
                    case CTRObj.Qm1h:
                        addCtrObjToTraceCHList(ctrObj);
                        break;

                    case CTRObj.VbG:
                    case CTRObj.Diagnostica:
                    case CTRObj.TotVbG:
                    case CTRObj.TotVbeG:
                    case CTRObj.TotVmeG:
                        addCtrObjToTraceCDList(ctrObj);
                        break;

                    case CTRObj.TotVbPf:
                    case CTRObj.TotVmePf:
                        addCtrObjToRegisterListTmCheck(ctrObj);
                        break;

                    default:
                        LoggerManager.Warn("Oggetto {0} non gestito.", ctrObj.ToString());
                        break;
                }
            }
        }
        #endregion

        #region Conversione comandi: da MDMCommand ad oggetti CTR

        protected class MDMCommandsToCTRObjectsConverter
        {
            protected static Dictionary<MdmCommand, CTRCommandObjectDuo> cmdDictionary;

            protected virtual void createCmdDictionary()
            {
                cmdDictionary = new Dictionary<MdmCommand, CTRCommandObjectDuo>();

                cmdDictionary.Add(MdmCommand.AIRDENSITY, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.AIRDENSITY));
                cmdDictionary.Add(MdmCommand.AUTOCONNECT, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.WakeUp));  //Rivedere
                cmdDictionary.Add(MdmCommand.CH4C, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.CH4C));
                cmdDictionary.Add(MdmCommand.CO2C, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.CO2C));
                cmdDictionary.Add(MdmCommand.COC, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.COC));
                cmdDictionary.Add(MdmCommand.DISCONNECT_CONTROL, new CTRCommandObjectDuo(CommandName.ExecuteFunction, CTRObj.ValveCommand));  //Rivedere
                cmdDictionary.Add(MdmCommand.Download, new CTRCommandObjectDuo(CommandName.Download, "Firmware"));
                cmdDictionary.Add(MdmCommand.Firmware, new CTRCommandObjectDuo(CommandName.Download, "Firmware"));
                cmdDictionary.Add(MdmCommand.FRMW, new CTRCommandObjectDuo(CommandName.Download, "Firmware"));
                cmdDictionary.Add(MdmCommand.GASDENSITY, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.GASDENSITY));
                cmdDictionary.Add(MdmCommand.H2C, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.H2C));
                cmdDictionary.Add(MdmCommand.INPUTPULSEWEIGHT, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.ImpVm));  //Oppure CTRObj.Imp_Vbs
                cmdDictionary.Add(MdmCommand.N2C, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.N2C));
                cmdDictionary.Add(MdmCommand.PCS, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.PCSIV8));
                cmdDictionary.Add(MdmCommand.PDR, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.Pdr));
                cmdDictionary.Add(MdmCommand.RELDENSITY, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.RELDENSITY));
                cmdDictionary.Add(MdmCommand.RIFTEL10, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.RifTelSAC1));
                cmdDictionary.Add(MdmCommand.RIFTEL20, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.RifTelSAC2));
                cmdDictionary.Add(MdmCommand.WAKEUP1, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.WakeUp));
                cmdDictionary.Add(MdmCommand.GPRSAPN, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.GRPSDCE1));
                //cmdDictionary.Add(MdmCommand.DownloadReset, new CTRCommandObjectDuo(CommandName.Download, "Reset"));
                //cmdDictionary.Add(MdmCommand.OFG, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.Ofg));

            }

            protected CTRCommandObjectDuo cmdDecode(MdmCommand mdmCmd)
            {
                if (cmdDictionary == null)
                {
                    createCmdDictionary();
                }
                if (cmdDictionary.ContainsKey(mdmCmd))
                {
                    return cmdDictionary[mdmCmd];
                }
                else
                {
                    throw new Exception("Invalid CTR command");
                }
            }

            protected void translateToCTRCommand(StrategyCommand sc)
            {
                //Se è già un comando accettabile dal CTR non lo traduco
                CTRObj ctrObject;
                if (CTRObjVal.TryParseObjectId(sc.Key, out ctrObject))
                    return;

                MdmCommand mdmCmd = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key);
                CTRCommandObjectDuo cmdObjDuo = cmdDecode(mdmCmd);
                sc.Command = cmdObjDuo.commandName;
                sc.Key = cmdObjDuo.objName;
            }

            public void translateToCTRCommandList(List<StrategyCommand> commands)
            {
                foreach (StrategyCommand command in commands)
                {
                    translateToCTRCommand(command);
                }
            }
        }

        public class CTRCommandObjectDuo
        {
            public CommandName commandName;
            public string objName;

            public CTRCommandObjectDuo(CommandName cmdName, CTRObj obj)
            {
                commandName = cmdName;
                objName = CTRObjVal.ConvertObjectIdToString(obj);
            }

            public CTRCommandObjectDuo(CommandName cmdName, string obj)
            {
                commandName = cmdName;
                objName = obj;
            }
        }

        #endregion

        public abstract CtrPacket BuildIdentificationPacket(byte[] puk);

        public abstract CtrPacket BuildAuthenticationPacket(byte[] puk,
                                                            byte[] KeyGarante,
                                                            CTRV2IdentifAnsw identifAnsw);

        public virtual CtrPacket BuildGetRegisterPacket(CTRObj objId, byte profile, byte channel, byte[] passw)
        {
            return null;
        }

        public virtual List<CtrPacket> GetTableTraceCAnyAuxPackets(CTRObj objId, byte profile, byte channel, byte[] passw, byte byPeriod)
        {
            return null;
        }

        public virtual StrategyResult CreateStrategyResult()
        {
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            sr.InternalInfo = new TerminaleExtraInfo();
            return sr;
        }

        public virtual void ParseAnswer(CtrPacket answPack, StrategyResult sr)
        {
        }

        public virtual void ParseTable(CtrPacket answPack, StrategyResult sr)
        {
            BaseDataMan.EstraiDatiTable(answPack, sr);
        }

        public virtual void ParseTableTraceCAnyAux(CtrPacket answPack, StrategyResult sr)
        {
        }


        protected virtual CtrPacket GetSetClockPacket(byte[] passw, ClockValue currentDeviceClock)
        {
            return null;
        }

        public virtual CtrPacket GetAdjustClockPacket(int stato, int channel, int timezone, byte[] passw)
        {
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    return GetSetClockPacket(passw, SyncNow(timezone));
                }
            }
            catch (Exception)
            {
                return null;
            }
            return null;
        }

        public virtual CtrPacket GetSendConfigurationStatusPacket(byte channel, byte[] passw, ConfigurationChange modo)
        {
            return null;
        }

        public virtual void PerformFirmwareUpdate(string firmwareFullName, byte[] passw, StrategyResult sr,
        Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {

        }
    }
}
