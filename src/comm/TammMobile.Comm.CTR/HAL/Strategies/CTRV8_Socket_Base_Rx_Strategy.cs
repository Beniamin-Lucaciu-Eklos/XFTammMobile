using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Collections.Specialized;
using System.IO;
using System.Threading;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.Types;
using ClientResources = TammMobile.Resources.ResourcesHelper;
using BLResources = TammMobile.Resources.BL.Resources;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public class CTRV8_Socket_Base_Rx_Strategy : CTRBaseStrategy
    {
        protected const ushort MAX_NUMBER_OF_EVENTS_IN_A_PDU = 6;
        protected byte SET_CLOCK_MODE;

        public CTRV8_Socket_Base_Rx_Strategy(CTRV8SocketProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CTRV8_DataManager();
            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;
        }

        protected CTRV8SocketProtocol protocol { get { return (CTRV8SocketProtocol)baseProtocol; } }

        public override void AskForCategoryRegisterAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, bool tmCheck, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            if (executeResult == CommunicationResult.OK)
            {
                byte numberOfIDsInAQuery = 0;
                CTRQ_RegisterData reqData = new CTRQ_RegisterData();
                reqData.byPASSW = passw;
                reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                //Attenzione. Il ciclo "for" più in basso deve essere fatto su tutti e soli gli oggetti di cui si inviano le query
                //altrimenti si rischia di sbagliare la composizione delle trame, o addirittura di non inviare il pacchetto.
                //Per questo motivo faccio subito il controllo della presenza in trace measure ed elimino gli oggetti di cui non 
                //devo fare le query.
                CTRObj[] objectsToQuery;
                if (tmCheck)
                {
                    objectsToQuery = (from tmpObject in categoryIDs where (!IsMeasurePresent(anagrafica.CODUTE, tmpObject)) select tmpObject).ToArray();
                }
                else
                {
                    objectsToQuery = categoryIDs;
                }
                for (int index = 0; index < objectsToQuery.Length; index++)
                {
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)objectsToQuery[index]), numberOfIDsInAQuery++);
                    reqData.byNObjs = numberOfIDsInAQuery;

                    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} numberOfIDsInAQuery={1} MaxNumberOfIDsInAQuery={2} index={3} objectsToQuery.Length = {4}", sr.CODUTE, numberOfIDsInAQuery, MaxNumberOfIDsInAQuery, index, objectsToQuery.Length), LoggerLevel.Debug, LoggerType.TextFile);
                    if ((numberOfIDsInAQuery == MaxNumberOfIDsInAQuery) || (index == objectsToQuery.Length - 1))
                    {
                        //CTRV8Q_RegisterPacket pckQR = new CTRV8Q_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                        CtrPacket pckQR = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_RegisterPacket per classe={1} sla={2}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA), LoggerLevel.Debug, LoggerTypes.TextFile);
                        sendPacket(pckQR, true, protocol);

                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                        // attende il pacchetto di Answer Register e lo interpreta
                        CtrPacket answPack = new CtrPacket();
                        byte[] receivedArray = receivePacket();

                        int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);


                        if (nRx > 0)
                        {
                            bool toBreak = false;
                            ParseAnswer(answPack, sr, tmCheck, objectsToQuery, index, ref bResultFilled, ref toBreak);
                            if (toBreak)
                                break;
                        }
                        else
                        {
                            executeResult = protocol.mapReceiveError(nRx);
                            break;
                        }
                    }
                    else
                    {
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ancora la PDU non è piena", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
                    }

                    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} numberOfIDsInAQuery = {1}, MaxNumberOfIDsInAQuery = {2}, index = {3} objectsToQuery.Length - 1 = {4}", 
                    //    sr.CODUTE, numberOfIDsInAQuery, MaxNumberOfIDsInAQuery, index, objectsToQuery.Length - 1), LoggerLevel.Information, LoggerType.TextFile);
                    if ((numberOfIDsInAQuery == MaxNumberOfIDsInAQuery) && (index < objectsToQuery.Length - 1))
                    {
                        //Ho riempito la PDU, ma ancora non ho finito gli oggetti: devo creare una nuova PDU.
                        //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ho riempito la PDU, ma ancora non ho finito gli oggetti. Creo una nuova PDU.", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
                        reqData = new CTRQ_RegisterData();
                        numberOfIDsInAQuery = 0;
                        reqData.byPASSW = passw;
                        reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    }
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                    sr.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
            }
        }

        internal CtrPacket GetAttivaSigilloPacket(int v, byte[] user0Password, Sigilli sigillo)
        {
            CTRV8Q_ExecuteData reqData = prepareFASIGPacket(user0Password, sigillo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, (byte)0, reqData);
        }

        internal CtrPacket GetDisattivaSigilloPacket(int v, byte[] user0Password, Sigilli sigillo)
        {
            CTRV8Q_ExecuteData reqData = prepareFDSIGPacket(user0Password, sigillo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, (byte)0, reqData);
        }

        internal CtrPacket getValveCommandPacket(int v, ParametriComandoValvola par, byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = prepareFCOMVPacket(par, passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, (byte)0, reqData);
        }

        private CTRV8Q_ExecuteData prepareFCOMVPacket(ParametriComandoValvola par, byte[] passw)
        {
            int i = 0;
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.ValveCommand);
            reqData.setByFDataElementAtIndex((byte)par.com, i++);
            reqData.setByFDataElementAtIndex((byte)par.motivo, i++);

            reqData.setByFDataElementAtIndex((byte)par.AA_s, i++);
            reqData.setByFDataElementAtIndex((byte)par.MM_s, i++);
            reqData.setByFDataElementAtIndex((byte)par.GG_s, i++);
            reqData.setByFDataElementAtIndex((byte)par.hh_s, i++);
            reqData.setByFDataElementAtIndex((byte)par.mm_s, i++);
            i += 5;

            reqData.setByFDataElementAtIndex((byte)(par.trySwitch ? 1 : 0), i++);

            reqData.setByFDataElementAtIndex(par.pssw[0], i++);
            reqData.setByFDataElementAtIndex(par.pssw[1], i++);
            reqData.setByFDataElementAtIndex(par.pssw[2], i++);


            return reqData;
        }

        //protected override void AskForTableTraceAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyResult sr, ref bool bResultFilled)
        //{
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);

        //    ushort numbOfConsecutiveNacks = 0;
        //    int numberOfTraceRequested = 0;
        //    DateTime when = DateTime.Today.AddDays(-TraceMeasures.MaxDaysStored - 1);

        //    if (executeResult == CommunicationResult.OK)
        //    {               
        //        if (categoryIDs.Length > 0)
        //        {
        //            if (when < anagrafica.DTI.Date)
        //                when = anagrafica.DTI.Date.AddDays(-1);

        //            //Il valore 1 va bene per traces quartorarie ed orarie. Per le traces giornaliere, 
        //            //mensili, ed annuali il dayInterval deve essere calcolato di volta in volta perchè 
        //            //non tutti i mesi e gli anno sono composti dallo stesso numero di giorni.
        //            int dayInterval = 1;
        //            DateTime newDate = new DateTime();
        //            DateTime dateNow = DateTime.Now;
        //            TimeSpan interval = new TimeSpan();
        //            bool firstQuery = true;
        //            string stringaLog = string.Empty; //Serve solo per il log
        //            //Qui si chiedono le trace: period puo' essere 1,2,3,4,5

        //            for (numberOfTraceRequested = 0; numberOfTraceRequested <= IndicativeNumberOfTraceRequests; )
        //            {
        //                if (executeResult == CommunicationResult.OK)
        //                {
        //                    switch (byPeriod)
        //                    {
        //                        case (byte)TracePeriod.period15min:
        //                            //ogni 15 minuti
        //                            dayInterval = 1;
        //                            when = when.AddDays(dayInterval);
        //                            stringaLog = "ciclo di richieste campioni quartorari (period = {1}) per il giorno {2:dd/MM/yyyy}";
        //                            break;

        //                        case (byte)TracePeriod.period1h:
        //                            //ogni ora
        //                            dayInterval = 1;
        //                            when = when.AddDays(dayInterval);
        //                            stringaLog = "ciclo di richieste campioni orari (period = {1}) per il giorno {2:dd/MM/yyyy}";
        //                            break;

        //                        case (byte)TracePeriod.period1g:
        //                            //ogni giorno del mese
        //                            if (firstQuery && (DateTime.Compare(when, dateNow.AddMonths(-1)) <= 0))
        //                            {
        //                                //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
        //                                //comunicato era in un mese antecedente al mese corrente devo ripetere la richiesta 
        //                                //di quel mese per avere i restanti campioni. 
        //                                //Riparto dal giorno della ultima comunicazione del misuratore
        //                                dayInterval = 1;
        //                                firstQuery = false;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);

        //                            }
        //                            else if (!firstQuery && (DateTime.Compare(when, dateNow.AddMonths(-1)) <= 0))
        //                            {
        //                                //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un mese
        //                                //antecedente al corrente devo incrementare del numero di giorni uguale a quello del mese della
        //                                //precedente richiesta
        //                                newDate = when;
        //                                newDate = newDate.AddMonths(1);
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else if ((DateTime.Compare(when, dateNow.AddMonths(-1)) > 0) &&
        //                                     (DateTime.Compare(when, dateNow) <= 0) &&
        //                                     (when.Month == dateNow.Month))
        //                            {
        //                                //Se la precedente richiesta, sia essa la prima del ciclo o no, è stata fatta nel mese corrente
        //                                //ripeto la richiesta dello stesso mese per ottenere i campioni mancanti
        //                                newDate = dateNow;
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else
        //                            {
        //                                //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
        //                                newDate = dateNow;
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} giornaliere: caso 4: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            when = when.AddDays(dayInterval);
        //                            stringaLog = "ciclo di richieste campioni giornalieri (period = {1}) per il mese {2:MM/yyyy}";
        //                            break;

        //                        case (byte)TracePeriod.period1m:
        //                            //ogni mese dell'anno
        //                            if (firstQuery && (when.Year < dateNow.Year))
        //                            {
        //                                //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
        //                                //comunicato era in un anno antecedente all'anno corrente devo ripetere la richiesta 
        //                                //di quell'anno per avere i restanti campioni. 
        //                                //Riparto dal giorno della ultima comunicazione del misuratore
        //                                dayInterval = 1;
        //                                firstQuery = false;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else if (!firstQuery && (when.Year < dateNow.Year))
        //                            {
        //                                //Se non sono alla prima richiesta del ciclo, ma la precedente richiesta era relativa ad un anno
        //                                //antecedente al corrente devo incrementare del numero di giorni uguale a quello dell'anno della
        //                                //precedente richiesta
        //                                newDate = when;
        //                                newDate = newDate.AddYears(1);
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else if ((when.Year == dateNow.Year)&&(DateTime.Compare(when, dateNow.AddMonths(-1)) <= 0))
        //                            {
        //                                //Se invece l'ultima richiesta era relativa all'anno in corso, ma non al mese in corso, 
        //                                //devo ripetere la richiesta dell'anno per avere i mesi mancanti. 
        //                                //Credo che questo caso possa capitare solo quando sono alla prima richiesta del ciclo,
        //                                //ma non lo metto nella condizione.
        //                                newDate = dateNow;
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else
        //                            {
        //                                //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi
        //                                newDate = dateNow;
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: caso 4: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            } 
        //                            when = when.AddDays(dayInterval);
        //                            //Questo perchè voglio fare anche le richieste per l'anno in corso
        //                            if (when > DateTime.Today)
        //                            {
        //                                when = DateTime.Today;
        //                            }
        //                            stringaLog = "ciclo di richieste campioni mensili (period = {1}) per l'anno {2:yyyy}";                                    
        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} mensili: newDate = {1}, interval = {2} dayInterval = {3}", sr.CODUTE, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            break;

        //                        case (byte)TracePeriod.period1y:
        //                            //una volta all'anno
        //                            if (firstQuery && (when.Year < dateNow.Year))
        //                            {
        //                                //Se sono alla prima richiesta del ciclo e l'ultima volta che il misuratore ha 
        //                                //comunicato era in un anno antecedente all'anno corrente ripeto la richiesta 
        //                                //di quell'anno per sucurezza. 
        //                                //Riparto dal giorno della ultima comunicazione del misuratore
        //                                dayInterval = 1;
        //                                firstQuery = false;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: caso 1", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else if (!firstQuery && (when.Year < dateNow.Year))
        //                            {
        //                                //Se la precedente richiesta, che non è la prima, è stata fatta in un anno precedente al corrente
        //                                //devo incrementare di un numero di giorni pari a quelli dell'anno dell'ultima richiesta.
        //                                //Questa singola richiesta dovrebbe bastare perchè contiene tutti i valori annuali fino al corrente, ma per 
        //                                //sicurezza preferisco fare anche le richieste riferite agli anni successivi fino al corrente
        //                                newDate = when;
        //                                newDate = newDate.AddYears(1);
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: caso 2: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            else
        //                            {
        //                                //Per tutti gli altri casi calcolo un dayInterval tale da riportarmi ad oggi (Non capita mai)
        //                                newDate = dateNow;
        //                                interval = newDate.Subtract(when);
        //                                dayInterval = (int)interval.TotalDays;
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: caso 3: vecchio when = {1} newDate = {2}, interval = {3} dayInterval = {4}", sr.CODUTE, when, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            }
        //                            when = when.AddDays(dayInterval);
        //                            //Se c'è voglio anche il valore annuale per l'anno in corso
        //                            if (when > DateTime.Today)
        //                            {
        //                                when = DateTime.Today;
        //                            }
        //                            stringaLog = "ciclo di richieste campioni annuali (period = {1}) dall'anno {2:yyyy}";                                    

        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} annuali: newDate = {1}, interval = {2} dayInterval = {3}", sr.CODUTE, newDate, interval, dayInterval), LoggerLevel.Debug, LoggerType.TextFile);
        //                            break;

        //                        default:
        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore: period {1} non valido", sr.CODUTE, byPeriod), LoggerLevel.Warning, LoggerType.TextFile);
        //                            return;
        //                    }

        //                    if (when > DateTime.Today)
        //                    {
        //                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ho superato la data odierna. Mi fermo.", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                        break;
        //                    }

        //                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio " + stringaLog, sr.CODUTE, byPeriod, when), LoggerLevel.Debug, LoggerType.TextFile);



        //                    for (int index = 0; index < categoryIDs.Length; index++)
        //                    {
        //                        CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)categoryIDs[index]);

        //                        if (objProps == null)
        //                        {
        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Proprietà non definite per l'oggetto 0x{1:x2}", sr.CODUTE, (ushort)categoryIDs[index]), LoggerLevel.Warning, LoggerType.TextFile);
        //                            continue;
        //                        }

        //                        if (TraceMeasures.Instance.IsMeasuredPresent(anagrafica.CODUTE, objProps.destNameCode.ToString(), when))
        //                        {
        //                            continue;
        //                        }

        //                        //Incremento il contatore solo se ricevo ACK o ANSWER
        //                        //numberOfTraceRequested++;

        //                        CTRQ_TraceData reqData = new CTRQ_TraceData();
        //                        reqData.wIdObj = UintHelper.SwapUshort((ushort)categoryIDs[index]);
        //                        reqData.byPASSW = passw;
        //                        reqData.byPeriod = byPeriod;

        //                        switch (byPeriod)
        //                        {
        //                            case (byte)TracePeriod.period15min:
        //                                //ogni quarto d'ora del giorno a partire dal quarto d'ora specificato
        //                                reqData.byDataStartA = (byte)(when.Year - 2000);
        //                                reqData.byDataStartM = (byte)when.Month;
        //                                reqData.byDataStartG = (byte)when.Day;
        //                                reqData.byDataStartHQ = 0xFF; //tutti
        //                                reqData.byCountQ = 0;  //Non viene considerato
        //                                break;

        //                            case (byte)TracePeriod.period1h:
        //                                //ogni ora del giorno a partire dall'ora specificata
        //                                reqData.byDataStartA = (byte)(when.Year - 2000);
        //                                reqData.byDataStartM = (byte)when.Month;
        //                                reqData.byDataStartG = (byte)when.Day;
        //                                reqData.byDataStartHQ = 0xFF; //Tutti 
        //                                reqData.byCountQ = 0;
        //                                break;

        //                            case (byte)TracePeriod.period1g:
        //                                //ogni giorno del mese a partire dal giorno specificato
        //                                reqData.byDataStartA = (byte)(when.Year - 2000);
        //                                reqData.byDataStartM = (byte)when.Month;
        //                                reqData.byDataStartG = 0xFF; //Tutti
        //                                reqData.byDataStartHQ = 0;
        //                                reqData.byCountQ = 0;
        //                                break;

        //                            case (byte)TracePeriod.period1m:
        //                                //ogni mese dell'anno a partire dal mese specificato
        //                                reqData.byDataStartA = (byte)(when.Year - 2000);
        //                                reqData.byDataStartM = 0xFF; //Tutti
        //                                reqData.byDataStartG = 0;
        //                                reqData.byDataStartHQ = 0;
        //                                reqData.byCountQ = 0;
        //                                break;

        //                            case (byte)TracePeriod.period1y:
        //                                //una volta all'anno a partire dal mese specificato
        //                                reqData.byDataStartA = (byte)(when.Year - 2000);
        //                                reqData.byDataStartM = 0;
        //                                reqData.byDataStartG = 0;
        //                                reqData.byDataStartHQ = 0;
        //                                reqData.byCountQ = 0; //tutti
        //                                break;
        //                        }

        //                        CTRV8Q_TracePacket pckT = new CTRV8Q_TracePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

        //                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_TracePacket per classe={1} sla={2} ID={3:x2}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA, UintHelper.SwapUshort((ushort)reqData.wIdObj)), LoggerLevel.Debug, LoggerType.TextFile);
        //                        protocol.PackSend(pckT, true);
        //                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_TracePacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);

        //                        // attende il pacchetto di Answer Trace e lo interpreta
        //                        CtrPacket answPack = new CtrPacket();
        //                        int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
        //                        if (nRx > 0)
        //                        {
        //                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunctions.ANSWER_V8, CTRStructs.TRACE);
        //                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
        //                            {
        //                                if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
        //                                {
        //                                    //E' la prima risposta dopo un certo numero di NACK iniziali.
        //                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} E' la prima risposta dopo {1} NACK iniziali", sr.CODUTE, numbOfConsecutiveNacks), LoggerLevel.Debug, LoggerType.TextFile);
        //                                }

        //                                //Incremento il contatore solo se ricevo ANSWER
        //                                numberOfTraceRequested++;

        //                                //Azzero il numero dei NACK consecutivi
        //                                numbOfConsecutiveNacks = 0;

        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                                if (!BaseDataMan.EstraiDati(answPack, sr))
        //                                {
        //                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati fallita", sr.CODUTE), LoggerLevel.Warning, LoggerType.TextFile);
        //                                }
        //                                else
        //                                {
        //                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati riuscita", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                                }

        //                                // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
        //                                bResultFilled = true;
        //                                if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
        //                                    TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
        //                            }
        //                            else
        //                            {
        //                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                                //Incremento il numero dei NACK consecutivi
        //                                numbOfConsecutiveNacks++;
        //                                sr.risposteNackAlleTrace++;
        //                            }
        //                        }
        //                        else
        //                        {
        //                            executeResult = protocol.mapReceiveError(nRx);
        //                            break;
        //                        }
        //                    }

        //                    if (/*(dayInterval != 1)&&*/(when == DateTime.Today))
        //                    {
        //                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ho fatto la richiesta per la data odierna. Mi fermo.", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //                        break;
        //                    }
        //                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine " + stringaLog, sr.CODUTE, byPeriod, when), LoggerLevel.Debug, LoggerType.TextFile);
        //                }
        //                else
        //                {
        //                    break;
        //                }
        //            }
        //        }
        //        else
        //        {
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lista degli oggetti da richiedere vuota", sr.CODUTE), LoggerLevel.Warning, LoggerType.TextFile);
        //        }
        //    }
        //    else
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
        //            sr.CODUTE, executeResult), LoggerLevel.Information, LoggerType.TextFile);
        //    }

        //    if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
        //    {
        //        //Sono arrivato in fondo senza risposte valide.
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo, nessuna risposta, {1} NACK consecutivi, esito {2} data rif = {3}", sr.CODUTE, numbOfConsecutiveNacks, executeResult, when.ToString()), LoggerLevel.Debug, LoggerType.TextFile);
        //    }
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);
        //}

        protected override void AskForTableTraceAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            ushort numbOfConsecutiveNacks = 0;
            int numberOfTraceRequested = 0;
            bool executeQuery = false;
            DateTime when = DateTime.Today.AddDays(-TraceMeasures.MaxDaysStored - 1);

            if (executeResult == CommunicationResult.OK)
            {
                if (categoryIDs.Length > 0)
                {
                    if (when < anagrafica.DTI.Date)
                        when = anagrafica.DTI.Date.AddDays(-1);

                    bool firstQuery = true;
                    //Qui si chiedono le trace: period puo' essere 1,2,3,4,5

                    for (numberOfTraceRequested = 0; numberOfTraceRequested <= IndicativeNumberOfTraceRequests;)
                    {
                        if (executeResult == CommunicationResult.OK)
                        {
                            string stringaLog = string.Empty; //Serve solo per il log
                            computeNewTraceQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery, sr);

                            if (!executeQuery)
                            {
                                LoggerManager.Debug("PDR:{0} Termino le richieste.", sr.CODUTE);
                                break;
                            }

                            LoggerManager.Debug("PDR:{0} Inizio " + stringaLog, sr.CODUTE, byPeriod, when);

                            for (int index = 0; index < categoryIDs.Length; index++)
                            {
                                CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)categoryIDs[index]);

                                if (objProps == null)
                                {
                                    LoggerManager.Warn("PDR:{0} Proprietà non definite per l'oggetto 0x{1:x2}, CtrObj:{2}", sr.CODUTE, (ushort)categoryIDs[index], categoryIDs[index]);
                                    continue;
                                }

                                if (TraceMeasures.Instance.IsMeasurePresent(anagrafica.CODUTE, objProps.destNameCode.ToString(), when))
                                {
                                    continue;
                                }

                                //Incremento il contatore solo se ricevo ACK o ANSWER
                                //numberOfTraceRequested++;

                                CTRQ_TraceData reqData = fillCTRTraceDataPkt(categoryIDs[index], passw, byPeriod, when);
                                CtrPacket pckT = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TracePacket per classe={1} sla={1} ID={3:x2}, CtrObj:{4}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA, UintHelper.SwapUshort((ushort)reqData.wIdObj), categoryIDs[index]);
                                protocol.PackSend(pckT, true);
                                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TracePacket; in attesa della risposta", sr.CODUTE);

                                // attende il pacchetto di Answer Trace e lo interpreta
                                CtrPacket answPack = new CtrPacket();
                                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                                if (nRx > 0)
                                {
                                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.Trace);
                                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                                    {
                                        if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
                                        {
                                            //E' la prima risposta dopo un certo numero di NACK iniziali.
                                            LoggerManager.Debug("PDR:{0} E' la prima risposta dopo {1} NACK iniziali", sr.CODUTE, numbOfConsecutiveNacks);
                                        }

                                        //Incremento il contatore solo se ricevo ANSWER
                                        numberOfTraceRequested++;

                                        //Azzero il numero dei NACK consecutivi
                                        numbOfConsecutiveNacks = 0;

                                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                                        if (!BaseDataMan.EstraiDati(answPack, sr))
                                        {
                                            LoggerManager.Warn("PDR:{0} Estrazione dati fallita", sr.CODUTE);
                                        }
                                        else
                                        {
                                            LoggerManager.Debug("PDR:{0} Estrazione dati riuscita", sr.CODUTE);
                                        }

                                        // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                                        bResultFilled = true;
                                        if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
                                            TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
                                    }
                                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                                    {
                                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo NACK", sr.CODUTE);
                                        //Incremento il numero dei NACK consecutivi
                                        numbOfConsecutiveNacks++;
                                        sr.risposteNackAlleTrace++;

                                        AckNackPacket nackPkt = new AckNackPacket(answPack);
                                        if (nackPkt.AckNackCode == CTRAckNackCode.AccDen)
                                        {
                                            //Password errata
                                            executeResult = CommunicationResult.WrongPassword;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                                    }
                                }
                                else
                                {
                                    executeResult = protocol.mapReceiveError(nRx);
                                    break;
                                }
                            }

                            if (when == DateTime.Today)
                            {
                                LoggerManager.Debug("PDR:{0} Ho fatto la richiesta per la data odierna. Mi fermo.", sr.CODUTE);
                                break;
                            }
                            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine " + stringaLog, sr.CODUTE, byPeriod, when), LoggerLevel.Debug, LoggerType.TextFile);
                            LoggerManager.Debug("PDR:{0} Fine " + stringaLog, sr.CODUTE, byPeriod, when);
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Lista degli oggetti da richiedere vuota", sr.CODUTE);
                }
            }
            else
            {
                LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
            }

            if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
            {
                //Sono arrivato in fondo senza risposte valide.
                LoggerManager.Debug("PDR:{0} Fine metodo, nessuna risposta, {1} NACK consecutivi, esito {2} data rif = {3}", sr.CODUTE, numbOfConsecutiveNacks, executeResult, when.ToString());
            }
            LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
        }


        protected override void AskForTableTraceCAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);

            ushort numbOfConsecutiveNacks = 0;
            int numberOfTraceRequested = 0;
            bool executeQuery = false;
            DateTime when = DateTime.Today.AddDays(-TraceMeasures.MaxDaysStored - 1);

            if (executeResult == CommunicationResult.OK)
            {
                if (categoryIDs.Length > 0)
                {
                    if (when < anagrafica.DTI.Date)
                        when = anagrafica.DTI.Date.AddDays(-1);

                    bool firstQuery = true;
                    //Qui si chiedono le traceC: period puo' essere 1,2,3
                    for (numberOfTraceRequested = 0; numberOfTraceRequested <= IndicativeNumberOfTraceRequests;)
                    {
                        if (executeResult == CommunicationResult.OK)
                        {
                            string stringaLog = string.Empty; //Serve solo per il log
                            computeNewTraceCQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery);

                            if (!executeQuery)
                            {
                                LoggerManager.Debug("PDR:{0} Termino le richieste.", sr.CODUTE);
                                break;
                            }

                            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio " + stringaLog, sr.CODUTE, byPeriod, when), LoggerLevel.Debug, LoggerType.TextFile);
                            LoggerManager.Debug("PDR:{0} Inizio " + stringaLog, sr.CODUTE, byPeriod, when);

                            for (int index = 0; index < categoryIDs.Length; index++)
                            {
                                CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)categoryIDs[index]);

                                if (objProps == null)
                                {
                                    LoggerManager.Warn("PDR:{0} Proprietà non definite per l'oggetto 0x{1:x2}, CtrObj:{2}", sr.CODUTE, (ushort)categoryIDs[index], categoryIDs[index]);
                                    continue;
                                }

                                if (TraceMeasures.Instance.IsMeasurePresent(anagrafica.CODUTE, objProps.destNameCode.ToString(), when))
                                    continue;

                                //Incremento il contatore solo se ricevo ACK o ANSWER
                                //numberOfTraceRequested++;

                                CTRQ_TraceCData reqData = fillCTRTraceCDataPkt(categoryIDs[index], passw, byPeriod, when);
                                CtrPacket pckTC = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TraceCPacket per classe={1} sla={1} ID={3:x2}, CtrObj:{4}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA, UintHelper.SwapUshort((ushort)reqData.wIdObj), categoryIDs[index]);
                                protocol.PackSend(pckTC, true);
                                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TraceCPacket; in attesa della risposta", sr.CODUTE);

                                // attende il pacchetto di Answer Trace e lo interpreta
                                CtrPacket answPack = new CtrPacket();
                                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                                if (nRx > 0)
                                {
                                    bool toBreak = false;
                                    ParseTableTraceCAnyAux(answPack, sr, ref numbOfConsecutiveNacks, ref numberOfTraceRequested, ref bResultFilled,
                                        () =>
                                        {
                                            if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
                                                TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
                                        },
                                        () => ((CTR_DataManager)BaseDataMan).addNullValidityTrace(sr, when, objProps.destNameCode),
                                        ref toBreak);
                                    if (toBreak)
                                        break;
                                }
                                else
                                {
                                    executeResult = protocol.mapReceiveError(nRx);
                                    break;
                                }
                            }

                            if (when == DateTime.Today)
                            {
                                LoggerManager.Debug("PDR:{0} Ho fatto la richiesta per la data odierna. Mi fermo.", sr.CODUTE);
                                break;
                            }
                            LoggerManager.Debug("PDR:{0} Fine " + stringaLog, sr.CODUTE, byPeriod, when);
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Lista degli oggetti da richiedere vuota", sr.CODUTE);
                }
            }
            else
            {
                LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
            }

            if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
            {
                //Sono arrivato in fondo senza risposte valide.
                LoggerManager.Debug("PDR:{0} Fine metodo, nessuna risposta, {1} NACK consecutivi, esito {2} data rif = {3}", sr.CODUTE, numbOfConsecutiveNacks, executeResult, when.ToString());
            }
            ((CTR_DataManager)BaseDataMan).clearNullValidityTraceList();
            LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
        }

        //Questo metodo qui non serve. Serve soltanto in IGS per richiedere il TotVmeG per sostituire il valore sbagliato che arriva con le traces PH
        protected virtual void AskForMissingTotalizers(CTRObj grandezza, byte byChannel, byte[] passw, DateTime when, StrategyResult sr)
        {
            return;
        }


        //Questo va lasciato nelle classi specializzate perche' i vari produttori  assumono comportamenti diversi
        protected override bool SetClock(byte[] passw, ClockValue currentDeviceClock, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool result = false;
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV8Q_ExecuteData reqData = prepareFSYNCPacket(passw, currentDeviceClock);
                    executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, 0, anagrafica.CODUTE, sendPacket, receivePacket);
                }
                else
                {
                    LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return result;
        }

        protected override void SendConfigurationStatus(byte byChannel, byte[] passw, ConfigurationChange modo, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV8Q_ExecuteData reqData = prepareFSMODPacket(passw, modo);
                    executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, 0, anagrafica.CODUTE, sendPacket, receivePacket);
                }
                else
                {
                    LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
        }

        protected void AskForTables(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRStruct[] tableStructures = new CTRStruct[] { CTRStruct.TableDEC };//{ CTRStructs.TABLE_DE0, CTRStructs.TABLE_DEC };
                    foreach (CTRStruct tableStructure in tableStructures)
                    {
                        if (executeResult == CommunicationResult.OK)
                        {
                            AskForTableAnyAux(byChannel, passw, tableStructure, sr, ref bResultFilled);
                        }
                        else
                        {
                            break;
                        }
                    }
                }
                else
                {
                    LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        protected override void AskForTableAnyAux(byte byChannel, byte[] passw, CTRStruct tableStructure, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    //qui uso CTRQ_TableData di 128 bytes perchè dentro il CTRV8SocketProtocol.packSend uso CTRDataPacket che ha un packetData di 128 bytes.
                    CTRQ_TableData reqTableData = new CTRQ_TableData();
                    reqTableData.byPASSW = passw;

                    CtrPacket pckQTable = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqTableData);
                    pckQTable.byStruct = (byte)tableStructure;

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TablePacket", sr.CODUTE);
                    protocol.PackSend(pckQTable, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TablePacket; in attesa della risposta", sr.CODUTE);

                    // attende il pacchetto di Answer Table e lo interpreta
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.SIgnore);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                            if (!BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.Warn("PDR:{0} Estrazione dati fallita", sr.CODUTE);
                            }
                            else
                            {
                                LoggerManager.Debug("PDR:{0} Estrazione dati riuscita", sr.CODUTE);
                            }
                            // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                            bResultFilled = true;
                        }
                        else
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        protected void AskForABlockOFEvents(ushort indexQ, byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, out ushort firstSeenID, out ushort lastSeenID, out ushort indexA, out ushort sizeCoda,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)

        {
            firstSeenID = lastSeenID = 0;
            indexA = sizeCoda = 0;

            int initialEventCount = sr.Eventi.Count();
            LoggerManager.Debug("PDR:{0} inizio metodo; indexQ={1}", sr.CODUTE, indexQ);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRQ_ArrayEventData reqData = new CTRQ_ArrayEventData();
                    reqData.byPASSW = passw;
                    reqData.wIndexQ = UintHelper.SwapUshort(indexQ);
                    LoggerManager.Debug("PDR:{0} Richiesta array di eventi: IndexQ={1}", sr.CODUTE, indexQ);

                    CtrPacket pckAE = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ArrayPacket", sr.CODUTE);
                    sendPacket(pckAE, true, protocol);
                    //                    protocol.PackSend(pckAE, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ArrayPacket; in attesa della risposta", sr.CODUTE);

                    byte[] receivedPacket = receivePacket();

                    CtrPacket answPack = new CtrPacket();
                    protocol.Unpack(ref answPack, receivedPacket, receivedPacket.Length); //TODO: manage the returned value

                    //int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    //if (nRx > 0)
                    //{
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.ArrayEV);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                        if (BaseDataMan.EstraiDati(answPack, sr))
                        {
                            LoggerManager.Debug("PDR:{0} Estrazione dati riuscita", sr.CODUTE);
                            // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                            bResultFilled = true;
                            if (sr.Eventi.Count() > initialEventCount)
                            {
                                firstSeenID = (ushort)sr.Eventi[initialEventCount].ProgressivoEvento;
                                lastSeenID = (ushort)sr.Eventi.Last().ProgressivoEvento;
                            }
                            //Non posso usare la using perchè CTRQ_ArrayEventAnsw non implementa IDisposable
                            CTRQ_ArrayEventAnsw tmp = new CTRQ_ArrayEventAnsw(answPack.packetData);
                            {
                                indexA = (ushort)System.Net.IPAddress.NetworkToHostOrder((short)tmp.wIndexA);
                                sizeCoda = (ushort)System.Net.IPAddress.NetworkToHostOrder((short)tmp.wNEM);
                            }
                            return;
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Estrazione dati fallita", sr.CODUTE);
                            return;
                        }
                    }
                    else
                    {
                        bResultFilled = false;
                        lastSeenID = 0;
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        return;
                    }
                    //}
                    //else
                    //{
                    //    executeResult = protocol.mapReceiveError(nRx);
                    //}
                }
                else
                {
                    LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} fine metodo; lastSeenID={1}", sr.CODUTE, lastSeenID);
            }
        }

        public override void AskForEvents(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled,
                        Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    string codEve1 = string.Empty;
                    ushort lastKnownEventID = !string.IsNullOrEmpty(codEve1) ? ushort.Parse(codEve1, NumberStyles.Integer) : (ushort)0;
                    //Utilizzo di sr.InternalInfo per il recupero di Eventi appena letti con il palmare. Nel SAC questa funzionalità non viene mai usata
                    //perchè non riusa la stessa StrategyResult per letture successive quindi ci troverà sempre il valore 0
                    lastKnownEventID = Math.Max(sr.InternalInfo.wLastConsecutiveEventId, lastKnownEventID);

                    ushort sizeCodaEventi, indexA;
                    uint lastAvailableEventID;
                    ushort wDummyID;
                    {
                        ushort wNewestID;
                        //Prima interrogazione per conoscere l'Index dell'evento più recente. Alcuni dispositivi memorizzano gli eventi in ordine inverso!!
                        AskForABlockOFEvents(0, byChannel, passw, sr, ref bResultFilled, out wNewestID, out wDummyID, out indexA, out sizeCodaEventi, sendPacket, receivePacket);

                        if (bResultFilled == false)
                            return;
                        lastAvailableEventID = wNewestID;
                        sr.InternalInfo.wNumberOfEventsInQueue = sizeCodaEventi;
                    }
                    LoggerManager.Info("PDR:{0} UltimoIDEventoConosciuto={1}, UltimoIDEventoDisponibile={2}, Eventi in coda={3}", sr.CODUTE, lastKnownEventID, lastAvailableEventID, sizeCodaEventi);
                    if (lastAvailableEventID == lastKnownEventID) //Non ci sono nuovi eventi da leggere
                        return;
                    if (lastAvailableEventID < lastKnownEventID)
                    {
                        //Questo è un caso complicato: stando alla specifica si dovrebbe presentare solo in caso di overflow del campo ID dell'evento o in caso di reset apparato.
                        //e già così sarebbe difficile capire quando è overflow e quando è reset per gestire le due cose in maniera diversa.
                        //In realtà questa condizione si presenta anche in caso di reset della coda di eventi (in tal caso l'id non dovrebbe venire azzerato, ma abbiamo visto
                        //che almeno IGS e Tecnosystem lo azzerano), oppure in caso di sostituzione del misuratore.
                        //Considerando che l'overflow è, tutto sommato l'evento meno probabile lo tralasciamo, almeno per il momento.
                        //lastAvailableEventID += 0x10000;

                        //Considerando questo caso come conseguenza di un reset sui suppone che dopo il reset io non abbia acquisito nessun evento, azzero il 
                        //lastKnownEventID per richiederli tutti.
                        lastKnownEventID = 0;
                    }

                    if (lastAvailableEventID - lastKnownEventID > MAX_NUMBER_OF_EVENTS_IN_A_PDU)  //verifica per accertarsi se occorra fare altre richieste
                    {
                        //Verifica introdotta per accertare che qualcun altro non abbia effettuato un RESET EVENTI quando alcuni eventi non erano ancora stati acquisiti
                        if (lastAvailableEventID - lastKnownEventID > sizeCodaEventi)
                        {
                            LoggerManager.Debug("PDR:{0} ATTENZIONE {1} eventi non sono più disponibili!", sr.CODUTE, lastAvailableEventID - lastKnownEventID - sizeCodaEventi);
                            //In questo caso deve essere recuperato almeno il possibile
                            lastKnownEventID = (ushort)(lastAvailableEventID - sizeCodaEventi);
                        }
                        //Calcolo IndexQ per andare a richiedere gli eventi più vecchi non ancora letti, per poi procedere fino al più recente
                        //I valore di Index iniziale, finale e lo step variano a seconda dell'ordine di memorizzazione degli eventi
                        ushort wFirstIndexToRequest, wLastIndexToRequest;
                        int step;
                        //l'ordine di memorizzazione degli eventi viene riconosciuto dal valore di IndexA restituito dalla richiesta con IndexQ = 0
                        if (indexA <= MAX_NUMBER_OF_EVENTS_IN_A_PDU)    //Ordine inverso (Elster e altri)
                        {
                            wFirstIndexToRequest = (ushort)(lastAvailableEventID - lastKnownEventID - MAX_NUMBER_OF_EVENTS_IN_A_PDU);   //START
                            wLastIndexToRequest = 1; //Valore minimo che potrebbe essere richiesto per arrivare a leggere l'evento di Indice 7 
                            step = -MAX_NUMBER_OF_EVENTS_IN_A_PDU;               //L'ID più vecchio ha indice maggiore e noi vogliamo dal più vecchio al meno vecchio
                        }
                        else                                      //Ordine diretto (Tecnosystem Group)
                        {
                            wFirstIndexToRequest = (ushort)(lastKnownEventID + MAX_NUMBER_OF_EVENTS_IN_A_PDU - (lastAvailableEventID - indexA));   //START // (lastAvailableEventID - indexA) serve nel caso il reset introduca un offset tra indice e ID
                            wLastIndexToRequest = indexA; //Gli eventuali rimanenti sono già stati letti con la prima AskForABlockOFEvents
                            step = MAX_NUMBER_OF_EVENTS_IN_A_PDU;                //L'ID più vecchio ha indice minore e noi vogliamo dal più vecchio al meno vecchio
                        }
                        LoggerManager.Debug("PDR:{0} Ciclo letture da indice {1} a indice {2} con passo {3}", sr.CODUTE, wFirstIndexToRequest, wLastIndexToRequest, step);
                        ushort wDummy2ID;
                        int iIndexQ = wFirstIndexToRequest;
                        for (int i = 0; i < MAX_NUMBER_OF_EVENTS_QUERIES; ++i)//Limitazione generica per evitare troppe letture 
                        {
                            AskForABlockOFEvents((ushort)iIndexQ, byChannel, passw, sr, ref bResultFilled, out wDummyID, out wDummy2ID, out indexA, out sizeCodaEventi, sendPacket, receivePacket);
                            LoggerManager.Debug("PDR:{0} Letti gli eventi da ID {1} a ID {2} (index = {3})", sr.CODUTE, wDummyID, wDummy2ID, indexA);
                            iIndexQ = iIndexQ + step;
                            if (executeResult != CommunicationResult.OK)    //Verifica errori di comunicazione
                                break;
                            //Il parametro sr.InternalInfo.wLastConsecutiveEventId è utile per passarlo poi al Writing Service
                            if (iIndexQ * Math.Sign(step) > wLastIndexToRequest * Math.Sign(step))
                            {   //Letto tutto quello che mancava
                                sr.InternalInfo.wLastConsecutiveEventId = (ushort)lastAvailableEventID;
                                break;
                            }
                            else
                                sr.InternalInfo.wLastConsecutiveEventId += MAX_NUMBER_OF_EVENTS_IN_A_PDU;
                        }
                    }
                }
                else
                {
                    LoggerManager.Info("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);
                }
                if (sr.Eventi != null)
                    sr.Eventi = sr.Eventi.Distinct(new MeterEventEqualityComparer()).ToList();
            }
            catch (Exception)
            {
                LoggerManager.Error("PDR:{0}", sr.CODUTE);
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }


        #region metodi SendWriteExecutePacket

        protected virtual CommunicationResult SendWriteExecutePacket(CTRFunction function, GeneralPacket reqData, byte byChannel, string pdr)
        {
            CtrPacket pkt = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);
            StatoPacchetto pktStatus = StatoPacchetto.Pacchetto_atteso;
            CommunicationResult comRes = protocol.SendReceivePacket(pkt, byChannel, pdr, out pktStatus);
            return comRes;
        }

        protected virtual CommunicationResult SendWriteExecutePacket(CTRFunction function, GeneralPacket reqData, byte byChannel, string pdr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            CtrPacket pkt = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);
            StatoPacchetto pktStatus = StatoPacchetto.Pacchetto_atteso;
            CommunicationResult comRes = protocol.SendReceivePacket(pkt, byChannel, pdr, sendPacket, receivePacket, out pktStatus);
            return comRes;
        }

        protected virtual CommunicationResult SendWriteExecutePacket(CTRFunction function, GeneralPacket reqData, byte byChannel, string pdr, out StatoComando esito)
        {
            esito = StatoComando.Ok;
            CtrPacket pkt = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);
            StatoPacchetto pktStatus = StatoPacchetto.Pacchetto_atteso;
            CommunicationResult comRes = protocol.SendReceivePacket(pkt, byChannel, pdr, out pktStatus);
            if (comRes == CommunicationResult.OK)
            {
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    esito = StatoComando.Ko;
                }
            }
            else
            {
                esito = StatoComando.Ko;
            }
            return comRes;
        }

        protected virtual CommunicationResult SendWriteExecutePacket(CTRFunction function, GeneralPacket reqData, byte byChannel, string pdr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket, out StatoComando esito)
        {
            esito = StatoComando.Ok;
            CtrPacket pkt = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);
            StatoPacchetto pktStatus = StatoPacchetto.Pacchetto_atteso;
            CommunicationResult comRes = protocol.SendReceivePacket(pkt, byChannel, pdr, sendPacket, receivePacket, out pktStatus);
            if (comRes == CommunicationResult.OK)
            {
                if (pktStatus != StatoPacchetto.Pacchetto_atteso)
                {
                    esito = StatoComando.Ko;
                }
            }
            else
            {
                esito = StatoComando.Ko;
            }
            return comRes;
        }

        #endregion


        #region Preparazione pacchetti execute e write

        protected CTRV8Q_ExecuteData prepareExecutePacket(byte[] passw, CTRObj ctrObject)
        {
            CTRV8Q_ExecuteData reqData = new CTRV8Q_ExecuteData();
            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

            reqData.byPASSW = passw;
            reqData.byDV = bytesValidityDate;
            reqData.byWDB = GetNextSessionWriteDataBlock();
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObject);
            return reqData;
        }

        //protected virtual CTRV8Q_ExecuteData prepareFSYNCPacket(byte[] passw, ClockValue currentDeviceClock)
        //{
        //    CTRV8Q_ExecuteData reqData = new CTRV8Q_ExecuteData();
        //    reqData.byPASSW = passw;
        //    DateTime validityDate = currentDeviceClock.When;
        //    reqData.byDV = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
        //    reqData.byWDB = GetNextSessionWriteDataBlock();
        //    reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.SetClock);
        //    //Allocato nel costruttore e secondo me dovrebbero essere 114
        //    //reqData.byFData = new byte[115];

        //    //Test nuovo orario
        //    reqData.setByFDataElementAtIndex(SET_CLOCK_MODE, 0); //MODE
        //    reqData.setByFDataElementAtIndex((byte)(currentDeviceClock.When.Year - 2000), 1);
        //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Month, 2);
        //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Day, 3);
        //    reqData.setByFDataElementAtIndex(currentDeviceClock.When.DayOfWeek != DayOfWeek.Sunday ? (byte)currentDeviceClock.When.DayOfWeek : (byte)7, 4);
        //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Hour, 5);
        //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Minute, 6);
        //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Second, 7);
        //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.Gmt, 8);
        //    reqData.setByFDataElementAtIndex((byte)((currentDeviceClock.IsLegal) ? 1 : 0), 9);//Period: (0 solare, 1 legale)

        //    return reqData;
        //}


        //Leggermente diverso dalla vecchia versione. DV è NOW!
        protected virtual CTRV8Q_ExecuteData prepareFSYNCPacket(byte[] passw, ClockValue currentDeviceClock)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SetClock);

            //Test nuovo orario
            reqData.setByFDataElementAtIndex(SET_CLOCK_MODE, 0); //MODE
            reqData.setByFDataElementAtIndex((byte)(currentDeviceClock.When.Year - 2000), 1);
            reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Month, 2);
            reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Day, 3);
            reqData.setByFDataElementAtIndex(currentDeviceClock.When.DayOfWeek != DayOfWeek.Sunday ? (byte)currentDeviceClock.When.DayOfWeek : (byte)7, 4);
            reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Hour, 5);
            reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Minute, 6);
            reqData.setByFDataElementAtIndex((byte)currentDeviceClock.When.Second, 7);
            reqData.setByFDataElementAtIndex((byte)currentDeviceClock.Gmt, 8);
            reqData.setByFDataElementAtIndex((byte)((currentDeviceClock.IsLegal) ? 1 : 0), 9);//Period: (0 solare, 1 legale)

            return reqData;
        }

        protected virtual CTRV8Q_ExecuteData prepareFDSIGPacket(byte[] passw, Sigilli sigillo)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.DisattivaSigilli);
            reqData.setByFDataElementAtIndex((byte)sigillo, 0);
            //Era 1, portato a 6 perchè alcuni vecchi IGS lo interpretano come numero di minuti e non numero di ore.
            reqData.setByFDataElementAtIndex(6, 1);
            return reqData;
        }


        protected virtual CTRV8Q_ExecuteData prepareFASIGPacket(byte[] passw, Sigilli sigillo)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.AttivaSigilli);
            reqData.setByFDataElementAtIndex((byte)sigillo, 0);
            return reqData;
        }


        protected virtual CTRV8Q_ExecuteData prepareFPDLPacket(byte[] passw, byte[] identify, byte[] Key, byte[] MAC)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.FPDL);

            //Inserisco l'identify
            int i = 0;
            for (i = 0; i < 4; i++)
            {
                reqData.setByFDataElementAtIndex(identify[i], i);
            }

            //Inserisco 0xFFFF durata illimitata
            reqData.setByFDataElementAtIndex(0xFF, i++);
            reqData.setByFDataElementAtIndex(0xFF, i++);

            //Inserisco il seed
            int j = 0;
            if (Key != null)
            {
                //Se la chiave è presente la inserisco
                for (j = 0; j < 16; j++)
                {
                    reqData.setByFDataElementAtIndex(Key[j], i++);
                }
            }
            else
            {
                //Se la chiave non è presente metto 16 bytes pari a 0xFF per indicare di usare la chiave KeyC0
                for (j = 0; j < 16; j++)
                {
                    reqData.setByFDataElementAtIndex(0xFF, i++);
                }
            }

            //Inserisco il MAC
            for (j = 0; j < 16; j++)
            {
                reqData.setByFDataElementAtIndex(MAC[j], i++);
            }
            return reqData;
        }

        protected virtual CTRV8Q_ExecuteData prepareFSMODPacket(byte[] passw, ConfigurationChange modo)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SetConfigurationStatus);
            reqData.setByFDataElementAtIndex((byte)modo, 0);
            return reqData;
        }

        protected virtual CTRV8Q_ExecuteData prepareFPRINTPacket(byte[] passw, string message)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.VisualizzaStampaMessaggio);

            ushort id = (ushort)CTRObj.VisualizzaStampaMessaggio;
            string valueToSend = "0;255;10110100;10123123;" + message;
            byte[] value = BaseDataMan.FormatValue(CTRObj.VisualizzaStampaMessaggio, valueToSend);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            //int index = 0;
            CTRObjProps objProps = CTRObjsInfo.GetObjProps(id);
            for (int i = 0; i < value.Length; i++)
            {
                reqData.setByFDataElementAtIndex(value[i], /*index +*/ i);
            }
            return reqData;
        }

        public virtual CTRQ_WriteRegisterData PrepareWriteRegisterData(byte messageNumber)
        {
            CTRQ_WriteRegisterData reqData = new CTRQ_WriteRegisterData();
            reqData.byPSES = messageNumber;
            //reqData.byWDB = GetNextSessionWriteDataBlock();
            reqData.byNrObj = 0;
            reqData.byTypeAttw = 3;
            reqData.setWObjectsElementAtIndex(0, 3);
            return reqData;
        }

        #endregion


        //1) Tutti i comandi della lista sono di tipo execute o write.
        //2) Devo accorpare il piu' possibile tutti i comandi write register in un solo comando
        protected virtual List<CTRV8Q_Command> GetCommandsDataListFromCommands(List<StrategyCommand> commands, ref StatoComando esito, byte[] password)
        {
            List<CTRV8Q_Command> commandsDataList = new List<CTRV8Q_Command>();
            byte messageNumber = 0;
            int index = 0;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE),
                LoggerLevel.Debug, LoggerTypes.TextFile);

            Guid listTicket = commands.First().Ticket;
            CommandName listCommandName = commands.First().Command;

            foreach (var command in commands)
            {
                //In realta' questa lista viene dal metodo GroupByTicket quindi non ci saranno comandi con ticket diversi 
                if (!((command.Ticket == listTicket) && (command.Command == listCommandName)))
                {
                    //errore nella composizione della lista. La lista contiene comandi con ticket diverso o di tipo diverso
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Errore nella composizione della lista", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                    esito = StatoComando.Ko;
                    return null;
                }
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lista ben formattata", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            if (listCommandName == CommandName.SetValue)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lista di comandi write", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                CTRV8Q_Command commandData = new CTRV8Q_Command();
                CTRQ_WriteRegisterData reqData = new CTRQ_WriteRegisterData();
                bool firstWrite = true;
                foreach (var command in commands)
                {
                    LoggerManager.GetInstance().Write(
                            string.Format("PDR:{0} Comando da processare Ticket={1} Key={2} Value={3}, CommandName={4},",
                            anagrafica.CODUTE,
                            command.Ticket,
                            command.Key,
                            command.Value,
                            command.Command.ToString()),
                            LoggerLevel.Information, LoggerTypes.TextFile);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Caso di write", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                    if (firstWrite == true)
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Caso di write: nuova write register", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        commandData = new CTRV8Q_Command();
                        reqData = PrepareWriteRegisterData(0);
                        reqData.byPASSW = password;
                        DateTime validityCommandDate = DateTime.Now;
                        byte[] dv = new byte[] { (byte)(validityCommandDate.Year - 2000), (byte)validityCommandDate.Month, (byte)validityCommandDate.Day };
                        reqData.byDV = dv;

                        commandData.packetData = reqData;
                        commandData.dataType = CTRFunction.WriteV8;
                        commandsDataList.Add(commandData);
                        firstWrite = false;
                    }
                    CTRObj obj = CTRObjVal.ParseObjectId(command.Key);
                    ushort id = (ushort)obj;
                    byte[] value = BaseDataMan.FormatValue(obj, command.Value);
                    if (value == null)
                    {
                        esito = StatoComando.Ko;
                        return null;
                    }

                    int length = value.Length + 2 + 1; //2=length of id; 1=legth of qlf
                    if (index + length > reqData.getWObjectsLength())
                    {
                        LoggerManager.GetInstance().Write(
                                string.Format("PDR:{0} Creazione nuovo RegisterData: Message number={1}",
                                anagrafica.CODUTE,
                                messageNumber),
                                LoggerLevel.Information, LoggerTypes.TextFile);

                        commandData = new CTRV8Q_Command();
                        reqData.byPSES |= 0x80;
                        reqData = PrepareWriteRegisterData(messageNumber++);
                        reqData.byPSES |= 0x80;

                        reqData.byPASSW = password;
                        DateTime validityCommandDate = DateTime.Now;
                        byte[] dv = new byte[] { (byte)(validityCommandDate.Year - 2000), (byte)validityCommandDate.Month, (byte)validityCommandDate.Day };
                        reqData.byDV = dv;

                        commandData.packetData = reqData;
                        commandData.dataType = CTRFunction.WriteV8;
                        commandsDataList.Add(commandData);

                        index = 0;
                    }

                    reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                    reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                    for (int i = 0; i < value.Length; i++)
                    {
                        reqData.setWObjectsElementAtIndex(value[i], index + i);
                    }

                    index += value.Length;
                    reqData.byNrObj++;
                }
            }
            else if (listCommandName == CommandName.ExecuteFunction)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lista di comandi execute", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                foreach (var command in commands)
                {
                    LoggerManager.GetInstance().Write(
                            string.Format("PDR:{0} Comando da processare Ticket={1} Key={2} Value={3}, CommandName={4},",
                            anagrafica.CODUTE,
                            command.Ticket,
                            command.Key,
                            command.Value,
                            command.Command.ToString()),
                            LoggerLevel.Debug, LoggerTypes.TextFile);

                    //Devo fare una Execute
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Caso di execute", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    CTRV8Q_Command commandData = new CTRV8Q_Command();
                    CTRV8Q_ExecuteData reqData = new CTRV8Q_ExecuteData();

                    //N.B: Nel caso di abilitazione e disabilitazione dei sigilli la execute
                    //deve essere fatta da un utente del profilo amministratore: ma non e' sempre cosi'
                    //si dovra' mettere anche qui uno switch sull'oggetto da modficare
                    reqData.byPASSW = password;

                    //Potrei prendere la data di validita' dal comando, ma almeno per il momento, gli do' la data
                    //odierna in modo da passare un parametro in meno.
                    //DateTime validityDate = command.DataRichiesta;
                    DateTime validityCommandDate = DateTime.Now;
                    byte[] dv = new byte[] { (byte)(validityCommandDate.Year - 2000), (byte)validityCommandDate.Month, (byte)validityCommandDate.Day };
                    reqData.byDV = dv;

                    //WDB
                    reqData.byWDB = GetNextSessionWriteDataBlock();

                    //Object id dell'oggetto su cui deve agire la function 
                    CTRObj obj = CTRObjVal.ParseObjectId(command.Key);
                    ushort id = (ushort)obj;
                    reqData.wIdObj = UintHelper.SwapUshort(id);

                    //mancano solo i dati
                    byte[] value = BaseDataMan.FormatValue(obj, command.Value);
                    if (value == null)
                    {
                        esito = StatoComando.Ko;
                        return null;
                    }

                    //Allocato nel costruttore e secondo me dovrebbero essere 114
                    //reqData.byFData = new byte[115];
                    //Array.Copy(value, 0, reqData.byFData, 0, value.Length);
                    for (int i = 0; i < value.Length; i++)
                    {
                        reqData.setByFDataElementAtIndex(value[i], i);
                    }


                    //Padding
                    reqData.byPad1 = 0;
                    reqData.byPad2 = 0;

                    commandData.packetData = reqData;
                    commandData.dataType = CTRFunction.ExecuteV8;
                    commandsDataList.Add(commandData);
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lista di comandi di tipo non gestito qui", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                return null;
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            return commandsDataList;
        }


        ////Questo lo lascio implementato anche nelle sottoclassi. Nella Elster ed IGS ho corretto il campo 
        ////della data relativo all'anno mettendo validityCommandDate.Year - 2000 dove c'era solo 
        ////validityCommandDate.Year. Secondo me cosi' non puo' funzionare, ma vale la pena lasciare separate
        ////le implementazioni
        //protected virtual void SendCommands(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        //{
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
        //    try
        //    {
        //        if (executeResult == CommunicationResult.OK)
        //        {
        //            List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
        //            foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
        //            {
        //                MeterCommandResult mcr = new MeterCommandResult();
        //                mcr.Ticket = commandsGroup.Ticket;
        //                mcr.Esito = commandsGroup.Commands.Count > 0 ? StatoComando.Ok : StatoComando.Ko;
        //                List<CTRQ_WriteRegisterData> writeRegisterDataList = GetWriteRegisterDataListFromCommands(commandsGroup.Commands);
        //                DateTime validityCommandDate = DateTime.Now;
        //                byte[] dv = new byte[] { (byte)(validityCommandDate.Year - 2000), (byte)validityCommandDate.Month, (byte)validityCommandDate.Day };
        //                foreach (CTRQ_WriteRegisterData reqData in writeRegisterDataList)
        //                {
        //                    reqData.byPASSW = passw;
        //                    reqData.byDV = dv;

        //                    CTRV8Q_WriteRegisterPacket pckWR = new CTRV8Q_WriteRegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

        //                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_WriteRegisterPacket",, sr.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
        //                    protocol.PackSend(pckWR, true);
        //                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_WriteRegisterPacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Information, LoggerType.TextFile);

        //                    CtrPacket answPack = new CtrPacket();
        //                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
        //                    if (nRx > 0)
        //                    {
        //                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunctions.APP_ACK_V8, CTRStructs.NONE);                        
        //                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
        //                        {
        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
        //                        }
        //                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
        //                        {
        //                            mcr.Esito = StatoComando.Ko;
        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE), LoggerLevel.Error, LoggerType.TextFile);
        //                        }
        //                        else
        //                        {
        //                            mcr.Esito = StatoComando.Ko;
        //                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE), LoggerLevel.Error, LoggerType.TextFile);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        executeResult = protocol.mapReceiveError(nRx);
        //                        break;
        //                    }
        //                }
        //                bResultFilled = true;
        //                sr.EsitoComandi.Add(mcr);
        //                if (mcr.Esito == StatoComando.Ok)
        //                    commandsGroup.CommitAllCommands(anagrafica.CODUTE);
        //                else
        //                    commandsGroup.RejectAllCommands(anagrafica.CODUTE);
        //            }
        //        }
        //        else
        //        {
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
        //                    sr.CODUTE, executeResult), LoggerLevel.Information, LoggerType.TextFile);
        //        }
        //    }
        //    finally
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
        //    }

        //}


        protected override void GroupAndSendCommandsAndExecute(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled,
            List<StrategyCommand> commands, CommandQueue queue, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            if (executeResult != CommunicationResult.OK)
            {
                LoggerManager.Debug("PDR:{0} Per un errore di tipo {1} non eseguo il metodo", anagrafica.CODUTE, executeResult);
                return;
            }
            LoggerManager.Debug("PDR:{0} La coda {1} contiene {2} comandi", sr.CODUTE, queue, commands.Count);
            cmdQueue = queue;
            try
            {
                if (commandConverter == null)
                {
                    commandConverter = new MDMCommandsToCTRObjectsConverter();
                }
                commandConverter.translateToCTRCommandList(commands);
                List<StrategyCommand> commandsAndSeals = addSealCommands(commands);
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commandsAndSeals);
                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    LoggerManager.Debug("PDR:{0} gruppo di comandi con ticket {1}", sr.CODUTE, commandsGroup.Ticket);
                    MeterCommandResult mcr = new MeterCommandResult();
                    mcr.Ticket = commandsGroup.Ticket;
                    mcr.Esito = commandsGroup.Commands.Count > 0 ? StatoComando.InEsecuzione : StatoComando.Ko;
                    StatoComando tmpEsito = mcr.Esito;
                    List<CTRV8Q_Command> commandsDataList = GetCommandsDataListFromCommands(commandsGroup.Commands, ref tmpEsito, passw);
                    mcr.Esito = tmpEsito;
                    if (commandsDataList != null)
                    {
                        //mcr.Esito = commandsDataList.Count > 0 ? StatoComando.Ok : StatoComando.Ko;
                        foreach (CTRV8Q_Command commandData in commandsDataList)
                        {
                            if (executeResult == CommunicationResult.OK)
                            {
                                //StatoComando tmpEsito = StatoComando.Ok;
                                tmpEsito = mcr.Esito;
                                executeResult = SendWriteExecutePacket(commandData.dataType, commandData.packetData, byChannel, sr.CODUTE, sendPacket, receivePacket, out tmpEsito);
                                mcr.Esito = tmpEsito;
                                if (executeResult != CommunicationResult.OK)
                                {
                                    break;
                                }
                            }
                            else
                            {
                                break;
                            }
                        }
                        if (executeResult == CommunicationResult.OK)
                        {
                            bResultFilled = true;
                            sr.EsitoComandi.Add(mcr);
                            //Se fallisce anche un solo comando fallisce tutta la sessione
                            //if (mcr.Esito == StatoComando.Ok)
                            //{
                            //    LoggerManager.Debug("PDR:{0} chiamo la commit all...", sr.CODUTE);
                            //    commandsGroup.CommitAllCommands(anagrafica.CODUTE);
                            //}
                            //else
                            //{
                            //   LoggerManager.Debug("PDR:{0} chiamo la reject all...", sr.CODUTE);
                            //    commandsGroup.RejectAllCommands(anagrafica.CODUTE);
                            //}
                        }
                    }
                    else
                    {
                        //La lista era null. 
                        //Se esito è ko allora vuol dire che dentro la GetCommand... qualcosa è andato storto.
                        //Se invece esito è ok allora si tenta di gestire un file con comandi che non siano SetValue o ExecuteFunction
                        //if (mcr.Esito == StatoComando.Ko)
                        //{
                        //    commandsGroup.RejectAllCommands(anagrafica.CODUTE);
                        //}
                        executeResult = CommunicationResult.OK;
                    }
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        public override void GroupAndSendProcedureCommands(byte byChannel, byte[] passw, StrategyResult sr, List<StrategyCommand> commands, CommandQueue queue,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            if (executeResult != CommunicationResult.OK)
            {
                LoggerManager.Debug("PDR:{0} Per un errore di tipo {1} non eseguo il metodo", anagrafica.CODUTE, executeResult);
                return;
            }
            LoggerManager.Debug("PDR:{0} La coda {1} contiene {2} comandi", sr.CODUTE, queue, commands.Count);
            cmdQueue = queue;
            try
            {
                //Questa e' una lista di liste di comandi: ogni lista di comandi e' associata ad un ticket
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    LoggerManager.Debug("PDR:{0} gruppo di comandi con ticket {1}", anagrafica.CODUTE, commandsGroup.Ticket);
                    //Per ogni ticket potrei verificare che siano tutti comandi di procedura

                    foreach (StrategyCommand command in commandsGroup.Commands)
                    {
                        //LoggerManager.Debug("PDR:{0}  command.Command = {1}", anagrafica.CODUTE, command.Command.ToString());
                        //LoggerManager.Debug("PDR:{0}  command.key = {1}", anagrafica.CODUTE, command.Key);
                        //LoggerManager.Debug("PDR:{0}  command.value = {1}", anagrafica.CODUTE, command.Value);

                        LoggerManager.Debug("PDR:{0} Comando da processare Ticket={1} Key={2} Value={3}, CommandName={4}",
                            anagrafica.CODUTE,
                            command.Ticket,
                            command.Key,
                            command.Value,
                            command.Command.ToString());

                        switch (command.Command)
                        {
                            case CommandName.Download:
                                if (command.Key == "DownloadReset")
                                {
                                    sendFirmwareDownloadReset(sendPacketShortFrame);
                                    //commandsGroup.CommitSingleCommand(anagrafica.CODUTE, command.Command);
                                    break;
                                }

                                LoggerManager.Debug("PDR:{0} Download del firmware", anagrafica.CODUTE);
                                //Esecuzione del download
                                if (getFirmwareDownloadData(command, sr, procedureData.firmwareDownloadData))
                                {
                                    LoggerManager.Debug("PDR:{0} firmwareFileName = {1} devo fare il download", anagrafica.CODUTE, procedureData.firmwareDownloadData.firmwareFileName);
                                    SendFirmware(byChannel, passw, sr, sendPacketShortFrame, sendPacketLongFrame, receivePacket);
                                    LoggerManager.Debug("PDR:{0} risultato del download: procedureData.firmwareDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.firmwareDownloadData.mcr.Esito);
                                    if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ok)
                                    {
                                        LoggerManager.Debug("PDR:{0} Sequenza di download riuscita: procedureData.firmwareDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.firmwareDownloadData.mcr.Esito);
                                        //commandsGroup.CommitSingleCommand(anagrafica.CODUTE, command.Command);
                                    }
                                    else if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ko)
                                    {
                                        LoggerManager.Debug("PDR:{0} Sequenza di download fallita: procedureData.firmwareDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.firmwareDownloadData.mcr.Esito);
                                        throw new CtrUpgradeFirmwareException(ClientResources.GetResourceString("CtrFirmwareUpgradeFailed"));
                                    }
                                    else if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.InEsecuzione)
                                    {
                                        LoggerManager.Debug("PDR:{0} Sequenza di download non ancora terminata: procedureData.firmwareDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.firmwareDownloadData.mcr.Esito);
                                    }
                                    else
                                    {
                                        LoggerManager.Debug("PDR:{0} Errore: esito non previsto: procedureData.firmwareDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.firmwareDownloadData.mcr.Esito);
                                        throw new CtrUpgradeFirmwareException(ClientResources.GetResourceString("CtrFirmwareUpgradeFailed"));
                                    }
                                }
                                else
                                {
                                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                    throw new CtrUpgradeFirmwareException(BLResources.NotCompliantFWVersion);
                                }
                                sr.EsitoComandi.Add(procedureData.firmwareDownloadData.mcr);
                                break;

                            default:
                                LoggerManager.Debug("PDR:{0} Tipo di comando non gestito qui", anagrafica.CODUTE);
                                break;
                        }
                    }
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
        }

        private bool disattivaSigilloDownload(byte byChannel, byte[] passw, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool retVal = false;
            CTRV8Q_ExecuteData reqData = prepareFDSIGPacket(passw, Sigilli.SoftwareDownload);
            StatoComando esito = StatoComando.Ok;
            executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, byChannel, anagrafica.CODUTE, sendPacket, receivePacket, out esito);
            if (esito == StatoComando.Ok)
            {
                retVal = true;
            }
            return retVal;
        }

        private void attivaSigilloDownload(byte byChannel, byte[] passw, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            CTRV8Q_ExecuteData reqData = prepareFASIGPacket(passw, Sigilli.SoftwareDownload);
            //StatoComando esito = StatoComando.Ok;
            executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, byChannel, anagrafica.CODUTE, sendPacket, receivePacket/*, out esito*/);
            //procedureData.firmwareDownloadData.mcr.Esito = esito;
        }

        //protected virtual void SendFirmware(byte channel, byte[] passw, StrategyResult sr)
        //{
        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} richiesta del PADL", sr.CODUTE),
        //            LoggerLevel.Debug, LoggerType.TextFile);

        //    //La procedura è iniziata (Faccio iniziare la procedura col primo pacchetto inviato al misuratore)
        //    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;

        //    PADL padl = new PADL();

        //    //Questo metodo puo' stare fuori dal controllo del timeout expired perche' lo stesso controllo c'e'
        //    //anche al suo interno. Anzi e' opportuno che sia fuori perche' al suo interno il timeout puo' scadere. 
        //    bool PADLReceived = getPADLInfo(ref padl, channel, passw, sr);

        //    //Se PADLReceived e' false non avvio lo scaricamento.
        //    if (PADLReceived == false)
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} richiesta del PADL non e' andata a buon fine, non avvio il download",
        //            sr.CODUTE), LoggerLevel.Debug, LoggerType.TextFile);

        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
        //        return;
        //    }

        //    if (executeResult == CommunicationResult.OK)
        //    {
        //        if ((padl.status == (byte)padlStatus.CheckOk) && (padl.isSameSoftware(procedureData.firmwareDownloadData.identify)))
        //        {
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware gia' scaricato correttamente.", sr.CODUTE),
        //            LoggerLevel.Debug, LoggerType.TextFile);
        //            procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
        //            return;
        //        }
        //        if (padl.status == (byte)padlStatus.Checking)
        //        {
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Check in corso, non faccio partire il download.", sr.CODUTE),
        //            LoggerLevel.Debug, LoggerType.TextFile);
        //            procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
        //            return;
        //        }

        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sblocco sigillo SoftwareDownload", sr.CODUTE),
        //            LoggerLevel.Debug, LoggerType.TextFile);
        //        List<Sigilli> listaIdSigilli = new List<Sigilli>();
        //        listaIdSigilli.Add(Sigilli.SoftwareDownload);

        //        //Qui è necesserio conoscere l'esito del comando di sblocco del sigillo perciò non posso usare la 
        //        //PerformExecuteStatementsForInitialization ma è necessario un metodo dedicato.
        //        disattivaSigilloDownload(channel, passw, sr);
        //        if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ko)
        //        {
        //            //La disattivazione del sigillo è fallita
        //            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lo sblocco sigillo SoftwareDownload è fallito", sr.CODUTE),
        //                LoggerLevel.Warning, LoggerType.TextFile);
        //            return;
        //        }

        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lo sblocco sigillo SoftwareDownload è riuscito", sr.CODUTE),
        //            LoggerLevel.Debug, LoggerType.TextFile);

        //        string firmwarePathName = ConfigurationHelper.GetFirmwareCompletePathName(procedureData.firmwareDownloadData.firmwareFileName);

        //        DownloadFirmware(firmwarePathName, 0, this.anagrafica, padl, sr);
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} procedureData.firmwareDownloadData.mcr.Esito = {1} executeResult = {2}", sr.CODUTE, procedureData.firmwareDownloadData.mcr.Esito, executeResult),
        //            LoggerLevel.Debug, LoggerType.TextFile);
        //        //Quando arrivo a questo punto posso avere 3 casi: 
        //        //a) Esito == StatoComando.Ok (quando il download è terminato)
        //        //b) Esito == StatoComando.Ko (quando c'è stato qualche errore)
        //        //b) Esito == StatoComando.InEsecuzione (quando è scaduto il timeout)
        //        //Perciò il blocco sotto non è necessario
        //        //if ((procedureData.firmwareDownloadData.mcr.Esito == StatoComando.InEsecuzione)&&(executeResult == CommunicationResult.OK))
        //        //{
        //        //    //Il download è andato a buon fine
        //        //    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
        //        //}
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Riattivazione sigillo SoftwareDownload", sr.CODUTE),
        //            LoggerLevel.Debug, LoggerType.TextFile);

        //        //Qui non è necesserio conoscere l'esito del comando di blocco perchè Il download è già terminato ed il 
        //        //comando di blocco del sigillo non influisce sul risultato della procedura
        //        PerformExecuteStatementsForInitialization(channel, passw, sr, FetchExecuteDataListAttivaSigilli(passw, listaIdSigilli));

        //        if (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko)
        //        {
        //            getPADLInfo(ref padl, channel, passw, sr);
        //            if (padl.status == (byte)padlStatus.CheckNoOk)
        //            {
        //                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attenzione. Errore nel check del firmware.", sr.CODUTE),
        //                    LoggerLevel.Warning, LoggerType.TextFile);

        //                DateTime activationDate = new DateTime(procedureData.firmwareDownloadData.activationDate[0] + 2000, 
        //                    procedureData.firmwareDownloadData.activationDate[1], 
        //                    procedureData.firmwareDownloadData.activationDate[2]);

        //                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Activation Date = {1}", sr.CODUTE, activationDate.ToString()), LoggerLevel.Warning, LoggerType.TextFile);
        //                if (activationDate <= DateTime.Now)
        //                {
        //                    //Attenzione. La data di attivazione è passata ed il check del firmware è fallito. Il firmware non è stato attivato.
        //                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attenzione. La data di attivazione e' passata ed il check del firmware e' fallito. Il firmware non e' stato attivato.", sr.CODUTE),
        //                        LoggerLevel.Warning, LoggerType.TextFile);
        //                }
        //                else
        //                {
        //                    //Attenzione. La data di attivazione è futura  ed il check del firmware è fallito. Il firmware non sarà attivato.
        //                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attenzione. La data di attivazione e' futura  ed il check del firmware e' fallito. Il firmware non sara' attivato.", sr.CODUTE),
        //                        LoggerLevel.Warning, LoggerType.TextFile);
        //                }
        //            }
        //        }
        //    }
        //    else
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
        //            sr.CODUTE, executeResult), LoggerLevel.Information, LoggerType.TextFile);

        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
        //    }
        //}


        protected virtual void getPADL(ref PADL padl, byte channel, byte[] passw, StrategyResult sr, Action<CtrPacket, bool,
            CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} richiesta del PADL", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            //Questo metodo puo' stare fuori dal controllo del timeout expired perche' lo stesso controllo c'e'
            //anche al suo interno. Anzi e' opportuno che sia fuori perche' al suo interno il timeout puo' scadere. 
            bool PADLReceived = getPADLInfo(ref padl, channel, passw, sr, sendPacket, receivePacket);

            //Se PADLReceived e' false non avvio lo scaricamento.
            if (PADLReceived == false)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} richiesta del PADL non e' andata a buon fine, non avvio il download",
                    sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                return;
            }
        }

        //protected virtual void checkDwldStatusBeforeDwld(PADL padl, StrategyResult sr)
        //{
        //    //Se c'è un check in corso non faccio partire il download
        //    if (padl.status == (byte)padlStatus.Checking)
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Check in corso, non faccio partire il download.", sr.CODUTE),
        //        LoggerLevel.Debug, LoggerType.TextFile);
        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
        //        return;
        //    }

        //    //Se il software che sto cercando di installare non è quello presente sull'apparato allora posso andare avanti
        //    if (!padl.isSameSoftware(procedureData.firmwareDownloadData.identify))
        //    {
        //        return;
        //    }

        //    //Se il software che sto cercando di installare è quello presente sull'apparato allora c'è stato un precedente download e devo verificarne il risultato.
        //    if (padl.status == (byte)padlStatus.CheckOk)
        //    {
        //        //In questo caso lo scaricamento è andato a buon fine. Ma il firmware non è ancora stato attivato.
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato e validato ma non ancora attivato.", sr.CODUTE),
        //        LoggerLevel.Debug, LoggerType.TextFile);
        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
        //        return;
        //    }

        //    //L'apparato va nello stato di "Not downloading" quando il firmware viene attivato 
        //    if (padl.status == (byte)padlStatus.NotDownloading)
        //    {
        //        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato validato ed attivato.", sr.CODUTE),
        //        LoggerLevel.Debug, LoggerType.TextFile);
        //        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
        //        return;
        //    }
        //}

        protected virtual void checkDwldStatusBeforeDwld(PADL padl, StrategyResult sr)
        {
            //Se c'è un check in corso non faccio partire il download
            if (padl.status == (byte)PadlStatus.Checking)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Check in corso, non faccio partire il download.", sr.CODUTE),
                LoggerLevel.Debug, LoggerTypes.TextFile);
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                return;
            }

            ////L'apparato va nello stato di "Not downloading" quando il firmware viene attivato 
            //if ((padl.status == (byte)padlStatus.NotDownloading) && (isSameFirmware(padl.ident, procedureData.firmwareDownloadData.identify)))
            //{
            //    //Ho trovato l'apparato nello stato di "Not Downloading" se il firmware che sto scaricando è quello presente 
            //    //sull'apparato allora il download è terminato con successo. Altrimenti devo iniziare il download. 
            //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato validato ed attivato.", sr.CODUTE),
            //    LoggerLevel.Debug, LoggerType.TextFile);
            //    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
            //    return;
            //}


            //L'apparato va nello stato di "Not downloading" quando il firmware viene attivato 
            if (padl.status == (byte)PadlStatus.NotDownloading)
            {
                //Questa condizione va bene sia che il comando provenga dalla coda Inbox che dalla coda Running.
                //Quando viene dalla Inbox vuol dire che sto tentando di scaricare nuovamente lo stesso firmware.
                //In tal caso non avvio lo scaricamento e dico che il comando è stato eseguito.
                //Se invece il comando viene dalla coda Running allora vuol dire che nella chiamata precedente è terminato
                //lo scaricamento ma l'apparato si era femato sulla verifica. Anche in questo caso devo indicare che il 
                //comando è stato eseguito, ma non devo avviare lo scaricamento.
                if (isSameFirmware(padl.ident, procedureData.firmwareDownloadData.identify))
                {
                    //Ho trovato l'apparato nello stato di "Not Downloading" se il firmware che sto scaricando è quello presente 
                    //sull'apparato allora il download è terminato con successo. Altrimenti devo iniziare il download. 
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato validato ed attivato.", sr.CODUTE),
                    LoggerLevel.Debug, LoggerTypes.TextFile);
                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                    return;
                }
                else
                {
                    //Qui devo discriminare i due casi: 
                    //Se il comando viene dalla Inbox vuol dire che sto iniziando lo scaricamento di un nuovo firmware: uno diverso
                    //da quello che è attivo sul misuratore, quindi devo iniziare un nuovo download.
                    //Se viene dalla Running lo stato è NotDownloading ed il firmware che sto scaricando è diverso da quello attico sul misuratore
                    //significa che è c'era un download in corso ma che è stato interrotto con un comando della Inbox, quindi devo 
                    //interrompere e dare il comando come fallito.
                    if (cmdQueue == CommandQueue.Running)
                    {
                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Annullato; //Annullato o Ko?
                        return;
                    }
                }
            }


            //Ho trovato l'apparato nello stato di "Check Ok" se il firmware che sto scaricando è quello in attesa di attivazione 
            //allora il download è terminato con successo. Altrimenti devo iniziare il download. 
            if ((padl.status == (byte)PadlStatus.CheckOk) && (isSameFirmware(procedureData.firmwareDownloadData.identify, sr.InternalInfo.internalSoftware.ReadyID)))
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato e validato ma non ancora attivato.", sr.CODUTE),
                LoggerLevel.Debug, LoggerTypes.TextFile);
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                return;
            }
        }

        protected bool isSameFirmware(byte[] identA, byte[] identB)
        {
            uint uiIdentA = UintHelper.ByteArrToUInt(identA, 0, 4);
            uint uiIdentB = UintHelper.ByteArrToUInt(identB, 0, 4);
            return uiIdentA == uiIdentB;
        }

        protected bool isSameFirmware(byte[] identA, uint uiIdentB)
        {
            uint uiIdentA = UintHelper.ByteArrToUInt(identA, 0, 4);
            return uiIdentA == uiIdentB;
        }

        protected virtual void sbloccaSigilloDownload(byte channel, byte[] passw, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sblocco sigillo SoftwareDownload", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            //Qui è necesserio conoscere l'esito del comando di sblocco del sigillo perciò non posso usare la 
            //PerformExecuteStatementsForInitialization ma è necessario un metodo dedicato.
            bool sigilloSbloccato = disattivaSigilloDownload(channel, passw, sr, sendPacket, receivePacket);
            if (sigilloSbloccato)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lo sblocco sigillo SoftwareDownload è riuscito", sr.CODUTE),
                    LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            else
            {
                //La disattivazione del sigillo è fallita
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Lo sblocco sigillo SoftwareDownload è fallito", sr.CODUTE),
                    LoggerLevel.Warning, LoggerTypes.TextFile);
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
            return;
        }


        protected virtual void riattivaSigilloDownload(byte channel, byte[] passw, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Riattivazione sigillo SoftwareDownload", sr.CODUTE),
                LoggerLevel.Debug, LoggerTypes.TextFile);

            //Qui non è necesserio conoscere l'esito del comando di blocco perchè Il download è già terminato ed il 
            //comando di blocco del sigillo non influisce sul risultato della procedura
            //PerformExecuteStatementsForInitialization(channel, passw, sr, FetchExecuteDataListAttivaSigilli(passw, listaIdSigilli));
            attivaSigilloDownload(channel, passw, sr, sendPacket, receivePacket);
        }

        protected virtual void checkDwldStatusAfterDwld(PADL padl, byte channel, byte[] passw, StrategyResult sr, Action<CtrPacket, bool,
            CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            if (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko)
            {
                bool gotPadl = getPADLInfo(ref padl, channel, passw, sr, sendPacket, receivePacket);
                if (!gotPadl)
                {
                    //Qualcosa è andato storto nalla richiesta del padl dopo lo scaricamento. Probabilmente il meter non ha risposto 
                    //perchè è impegnato nel check o nella attivazione. Lascio il comando in esecuzione e verifico la prossima volta.
                    return;
                }

                DateTime activationDate = new DateTime(procedureData.firmwareDownloadData.activationDate[0] + 2000,
                procedureData.firmwareDownloadData.activationDate[1],
                procedureData.firmwareDownloadData.activationDate[2]);
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Data di attivazione impostata: {1}", sr.CODUTE, activationDate), LoggerLevel.Debug, LoggerTypes.TextFile);
                switch ((PadlStatus)padl.status)
                {
                    case PadlStatus.CheckNoOk:
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attenzione. Errore nel check del firmware.", sr.CODUTE),
                                LoggerLevel.Warning, LoggerTypes.TextFile);

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Activation Date = {1}", sr.CODUTE, activationDate.ToString()), LoggerLevel.Warning, LoggerTypes.TextFile);
                            if (activationDate <= DateTime.Today)
                            {
                                //Attenzione. La data di attivazione è passata ed il check del firmware è fallito. Il firmware non è stato attivato.
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attenzione. La data di attivazione e' passata ed il check del firmware e' fallito. Il firmware non e' stato attivato.", sr.CODUTE),
                                    LoggerLevel.Warning, LoggerTypes.TextFile);
                            }
                            else
                            {
                                //Attenzione. La data di attivazione è futura  ed il check del firmware è fallito. Il firmware non sarà attivato.
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attenzione. La data di attivazione e' futura  ed il check del firmware e' fallito. Il firmware non sara' attivato.", sr.CODUTE),
                                    LoggerLevel.Warning, LoggerTypes.TextFile);
                            }

                            //Se la attivazione fallisce metto il comando Ko
                            procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        }
                        break;


                    case PadlStatus.CheckOk:
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato e validato ma non ancora attivato.", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                        }
                        break;

                    case PadlStatus.NotDownloading:
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware scaricato validato ed attivato.", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                        }
                        break;

                    default:
                        //Lascio il comando in esecuzione
                        break;
                }
            }
        }



        protected virtual void SendFirmware(byte channel, byte[] passw, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            PADL padl = new PADL();
            if (executeResult == CommunicationResult.OK)
            {
                //La procedura è iniziata (Faccio iniziare la procedura col primo pacchetto inviato al misuratore)
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;

                getPADL(ref padl, channel, passw, sr, sendPacketShortFrame, receivePacket);

                if ((executeResult == CommunicationResult.OK) && (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    checkDwldStatusBeforeDwld(padl, sr);
                }

                if (procedureData.firmwareDownloadData.mcr.Esito == StatoComando.Ok)
                {
                    return;
                }

                if ((executeResult == CommunicationResult.OK) && (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    sbloccaSigilloDownload(channel, passw, sr, sendPacketShortFrame, receivePacket);
                }

                if ((executeResult == CommunicationResult.OK) && (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    string firmwarePathName = procedureData.firmwareDownloadData.firmwareFileName;
                    DownloadFirmware(firmwarePathName, 0, this.anagrafica, padl, sr, sendPacketShortFrame, sendPacketLongFrame, receivePacket);
                }

                if ((executeResult == CommunicationResult.OK) && (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    riattivaSigilloDownload(channel, passw, sr, sendPacketShortFrame, receivePacket);
                }

                if ((executeResult == CommunicationResult.OK) && (procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    checkDwldStatusAfterDwld(padl, channel, passw, sr, sendPacketShortFrame, receivePacket);
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                    sr.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);

                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
        }



        //Deve restituire la lista dei comandi con intesta i comandi di apertura sigillo, ed in coda i comandi di chiusura.
        //Comandi di apertura, comandi originale e comandi di chiusura hanno GUID diverse
        private List<StrategyCommand> addSealCommands(List<StrategyCommand> commands)
        {
            List<StrategyCommand> commandsAndSeals = new List<StrategyCommand>();
            List<StrategyCommand> openSeals = new List<StrategyCommand>();
            List<StrategyCommand> closeSeals = new List<StrategyCommand>();
            string sealToOpen = string.Empty;
            string openSeal = string.Empty;
            Guid guidAperturaSigillo = Guid.NewGuid();
            Guid guidChiusuraSigillo = Guid.NewGuid();


            bool alreadyOpen = false;
            foreach (StrategyCommand command in commands)
            {
                sealToOpen = ChooseSeal(command.Key);
                foreach (StrategyCommand openedSeal in openSeals)
                {
                    alreadyOpen = false;
                    string value = (openedSeal.Value.Split(';')[0]);
                    //LoggerManager.GetInstance().Write("Ricerca nella lista dei sigilli aperti: value = " + value,  LoggerLevel.Information, LoggerType.TextFile);
                    //LoggerManager.GetInstance().Write("Ricerca nella lista dei sigilli aperti: sealToOpen = " + sealToOpen, LoggerLevel.Information, LoggerType.TextFile);
                    if (sealToOpen == value)
                    {
                        //sigillo gia' aperto
                        alreadyOpen = true;
                        break;
                    }
                }

                if ((sealToOpen != string.Empty) && (!alreadyOpen))
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Aggiungo comando di sblocco del sigillo {1}", anagrafica.CODUTE, sealToOpen), LoggerLevel.Debug, LoggerTypes.TextFile);
                    //Aggiungo il comando di sblocco del sigillo
                    StrategyCommand comandoAperturaSigillo = new StrategyCommand();
                    comandoAperturaSigillo.Ticket = guidAperturaSigillo;
                    comandoAperturaSigillo.DataRichiesta = command.DataRichiesta;
                    comandoAperturaSigillo.Command = CommandName.ExecuteFunction;
                    comandoAperturaSigillo.Key = "11.0.6";
                    comandoAperturaSigillo.Value = sealToOpen + ";1";//il tempo in ore
                    openSeal = sealToOpen;
                    openSeals.Add(comandoAperturaSigillo);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Aggiungo comando di blocco del sigillo {1}", anagrafica.CODUTE, sealToOpen), LoggerLevel.Debug, LoggerTypes.TextFile);
                    //Aggiungo il comando di blocco del sigillo
                    StrategyCommand comandoChiusuraSigillo = new StrategyCommand();
                    comandoChiusuraSigillo.Ticket = guidChiusuraSigillo;
                    comandoChiusuraSigillo.DataRichiesta = command.DataRichiesta;
                    comandoChiusuraSigillo.Command = CommandName.ExecuteFunction;
                    comandoChiusuraSigillo.Key = "11.0.7";
                    comandoChiusuraSigillo.Value = sealToOpen;
                    closeSeals.Add(comandoChiusuraSigillo);

                }
                else
                {
                    //LoggerManager.GetInstance().Write("Comando di sblocco sigillo gia' presente", LoggerLevel.Information, LoggerType.TextFile);
                }
            }

            LoggerManager.GetInstance().Write(string.Format("PDR:{0} openSeals.Count {1}", anagrafica.CODUTE, openSeals.Count), LoggerLevel.Debug, LoggerTypes.TextFile);
            foreach (StrategyCommand openedSeal in openSeals)
            {
                commandsAndSeals.Add(openedSeal);
            }
            foreach (StrategyCommand command in commands)
            {
                commandsAndSeals.Add(command);
            }
            foreach (StrategyCommand closedSeal in closeSeals)
            {
                commandsAndSeals.Add(closedSeal);
            }

            return commandsAndSeals;
        }


        protected virtual string ChooseSeal(string Key)
        {
            string retString = string.Empty;
            string lowerKey = Key.ToLower();
            //LoggerManager.GetInstance().Write(string.Format("PDR:{0} lowerKey = {1}", anagrafica.CODUTE, lowerKey), LoggerLevel.Information, LoggerType.TextFile);

            switch (lowerKey)
            {
                case "11.0.0":
                    //Reset coda eventi
                    retString = "01";
                    break;

                case "11.0.2":
                    //Cambiamento di stato
                    retString = "04";
                    break;

                case "11.0.3":
                    //Ripristino condizioni di default
                    retString = "03";
                    break;

                case "11.0.4":
                    //Ripristino condizioni di fabbrica
                    retString = "02";
                    break;

                //In realta' non tutte le password necessitano dello
                //sblocco di questo sigillo
                case "11.0.5":
                    //Ripristino della password di default
                    retString = "0C";
                    break;

                case "13.7.1":
                case "13.7.2":
                    //Ma questi vanno veramente qui?
                    //case "a.3.6":
                    //case "a.4.6":
                    //case "a.5.6":
                    //Parametri di correzione
                    //Variazione del peso impulsi
                    retString = "09";
                    break;


                case "a.c.0":
                case "a.c.1":
                case "a.c.2":
                case "a.c.3":
                case "a.c.4":
                case "a.c.8":
                case "b.2.6":
                //Ma questi vanno veramente qui?
                case "a.3.6":
                case "a.4.6":
                case "a.5.6":
                    //parametri di analisi dei gas
                    retString = "0A";
                    break;

                    //Il sigillo di download del firmware varia al variare della funzione
                    //e non dell'oggetto a cui e' applicata.
                    //case "":
                    //    //Download del nuovo firmware
                    //    retString = "0B";
                    //    break;

            }
            return retString;
        }

        public override StrategyResult CreateStrategyResult()
        {
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            sr.InternalInfo = new TerminaleExtraInfo();
            return sr;
        }

        public override StrategyResult Execute(CTRCommunicationMode communicationMode)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            //StrategyResult sr = new StrategyResult(MeterConfiguration.tExtension.CTR);
            StrategyResult sr = CreateStrategyResult();
            bool bResultFilled = false;
            try
            {
                sr.CODUTE = anagrafica.CODUTE;
                sr.ModoComunicazione = communicationMode;

                if (!BaseDataMan.EstraiDati(protocol.identificationAnswer, sr))
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati identificationAnswer fallita", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                }
                else
                {
                    identExtracted = true;
                    meterInfo = sr.MeterInfo;
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati identificationAnswer riuscita", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                }

                int ixProf = 0;     // profilo @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                //int ixUte = 0;      // utente  @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                byte byChannel = 1; // canale  @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                //byte[] passw = PDRCache.GetPSW0(anagrafica, ixProf);
                byte[] passw = StringByteHelper.StringToByteArray(anagrafica.Profiles[ixProf].PSW0);
                executeResult = CommunicationResult.OK;

#if KYKLOS_TEST
                this.isNotConfigured = IsDeviceStateNotConfigured(byChannel, passw, sr, ref bResultFilled);
                AdjustClock(byChannel, passw);
                this.sacIndirizzo = GetSacIndirizzo(byChannel, passw, sr, ref bResultFilled);
                //InitializeMeterIfNeeded(byChannel, passw, sr);

                AskForMeterInformation(byChannel, passw, sr, ref bResultFilled);
                //TEMPORARY SendConfigurationStatus(byChannel, passw);
                AskForDataByCategoryAndSla(byChannel, passw, sr, ref bResultFilled);
                AskForTables(byChannel, passw, sr, ref bResultFilled);
                AskForEvents(byChannel, passw, sr, ref bResultFilled);
                SendCommands(byChannel, passw, sr, ref bResultFilled);
#else
                if (sr.ConfigurazioneCorrente.StatoDispositivo != null)
                {
                    //Se status == 0 non è configurato
                    this.isNotConfigured = (sr.ConfigurazioneCorrente.StatoDispositivo == 0);
                }
                else
                {
                    //Questo nel caso in cui la estrazione dei dati della authentication answer sia fallita
                    this.isNotConfigured = IsDeviceStateNotConfigured(byChannel, passw, sr, ref bResultFilled);
                }

                AdjustClock(byChannel, passw, sr);
                //InitializeMeterIfNeeded(byChannel, passw, sr);

                AskForPeriodicData(byChannel, passw, sr, ref bResultFilled);
                AskForDataByCategoryAndSla(byChannel, passw, sr, ref bResultFilled);
                AskForEvents(byChannel, passw, sr, ref bResultFilled, null, null);
                SendCommands(byChannel, passw, sr, ref bResultFilled, null, null);
#endif
            }
            catch (Exception ex)
            {
                LoggerManager.GetInstance().Write("Exception: " + ex.GetType().FullName + ": " + ex.Message, LoggerLevel.Error, LoggerTypes.TextFile, ex);
                executeResult = CommunicationResult.TimeoutExpired;
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            sr.EsitoComunicazione = executeResult;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} sr.EsitoComunicazione = {1}", anagrafica.CODUTE, sr.EsitoComunicazione), LoggerLevel.Debug, LoggerTypes.TextFile);
            // se non e' stato certamente acquisito nessun dato, lo segnalo
            if ((!bResultFilled) && (sr.EsitoComunicazione == CommunicationResult.OK))
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessun risultato acquisito", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                sr.EsitoComunicazione = CommunicationResult.OkNoData;
            }
            return sr;
        }

        public override void Terminate()
        {
            return;     // per default non fa nulla (usare in caso di cicli, attese, etc.)
        }

        public override CtrPacket GetAdjustClockPacket(int channel, int stato, int timezone, byte[] passw)
        {
            DateTime validityDate = DateTime.Now;
            byte[] dv = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

            ClockValue currentTime = SyncNow(timezone);
            currentTime.When = DateTime.UtcNow.AddHours(currentTime.Gmt + (currentTime.IsLegal ? 1 : 0));
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SetClock);
            reqData.setByFDataElementAtIndex(0, 0);
            reqData.setByFDataElementAtIndex((byte)(currentTime.When.Year - 2000), 1);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Month, 2);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Day, 3);
            reqData.setByFDataElementAtIndex(currentTime.When.DayOfWeek != DayOfWeek.Sunday ? (byte)currentTime.When.DayOfWeek : (byte)7, 4);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Hour, 5);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Minute, 6);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Second, 7);
            reqData.setByFDataElementAtIndex((byte)currentTime.Gmt, 8);
            reqData.setByFDataElementAtIndex((byte)((currentTime.IsLegal) ? 1 : 0), 9);//Period: (0 solare, 1 legale)


            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, (byte)channel, reqData);
        }

        protected override void WriteRegistersForInitialization(byte byChannel, byte[] passw, StrategyResult sr, List<object> writeRegisterDataList)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    if (writeRegisterDataList != null)
                    {
                        DateTime validityDate = DateTime.Now;
                        byte[] dv = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
                        foreach (CTRQ_WriteRegisterData reqData in writeRegisterDataList)
                        {
                            reqData.byPASSW = passw;
                            reqData.byDV = dv;

                            executeResult = SendWriteExecutePacket(CTRFunction.WriteV8, reqData, byChannel, sr.CODUTE);
                            if (executeResult != CommunicationResult.OK)
                            {
                                break;
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {2} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected override void PerformExecuteStatementsForInitialization(byte byChannel, byte[] passw, StrategyResult sr, List<object> executeDataList)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    if (executeDataList != null)
                    {
                        DateTime validityDate = DateTime.Now;
                        byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };
                        foreach (CTRV8Q_ExecuteData reqData in executeDataList)
                        {
                            reqData.byPASSW = passw;
                            reqData.byDV = bytesValidityDate;
                            executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, 0, anagrafica.CODUTE);

                            if (executeResult != CommunicationResult.OK)
                            {
                                break;
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected override List<object> FetchWriteRegisterDataListFromRifTelSACs()
        {
            List<object> writeRegisterDataList = new List<object>();
            byte messageNumber = 0;

            XmlSerializableDictionary<string, SACReferenceGroup> dictRifTel = null; // TODO Store.SACRefReader.GetSACReferences();

            if (string.IsNullOrEmpty(anagrafica.RIFSAC))
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} RiferimentiSAC non esiste in anagrafica per il PDR {1}", anagrafica.CODUTE, anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
            }
            else if (!dictRifTel.ContainsKey(anagrafica.RIFSAC))
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} anagrafica.RiferimentiSAC non presente nel dizionario RifTel per il PDR {1}", anagrafica.CODUTE, anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
            }
            else
            {
                SACReferenceGroup rifTel = dictRifTel[anagrafica.RIFSAC];

                CTRQ_WriteRegisterData reqData = PrepareWriteRegisterData(messageNumber++);
                writeRegisterDataList.Add(reqData);
                int index = 0;
                foreach (SACReferenceGroupEntry entry in rifTel.Entries)
                {
                    CTRObj obj;
                    string strValue;
                    switch (entry.Tipo)
                    {
                        case Tipo.Gprs:
                            obj = CTRObj.RifTelSAC1;
                            strValue = string.Format(CultureInfo.InvariantCulture, "{0};{1};{2}", RifTelSACKind.GPRS.ToString(), entry.IP, entry.Porta);
                            break;
                        case Tipo.Sms:
                            obj = CTRObj.RifTelSAC2;
                            strValue = string.Format(CultureInfo.InvariantCulture, "{0};{1}", RifTelSACKind.SMS.ToString(), entry.NumTel);
                            break;
                        default:
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Tipo comunicazione sconosciuto", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                            continue;
                    }
                    ushort id = (ushort)obj;
                    byte[] value = BaseDataMan.FormatValue(obj, strValue);
                    if (value == null)
                    {
                        throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                    }

                    reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                    reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                    for (int i = 0; i < value.Length; i++)
                    {
                        reqData.setWObjectsElementAtIndex(value[i], index++);
                    }

                    reqData.byNrObj++;
                }
            }

            return writeRegisterDataList;
        }

        //protected override List<object> FetchWriteRegisterDataFromStrategyWindow(StrategyWindow strategyWindow)
        //{
        //    CTRQ_WriteRegisterData reqData = null;
        //    reqData = PrepareWriteRegisterData(0);

        //    CTRObj obj = CTRObj.WakeUp;
        //    ushort id = (ushort)obj;
        //    StringBuilder sb = new StringBuilder();
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.TimeON);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.TimeOFF);
        //    for (int i = 0; i < 4; i++)
        //    {
        //        byte b = Convert.ToByte(strategyWindow.ODAY.Substring(i * 8, 8), 2);
        //        sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", b);
        //    }
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DON);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DOFF);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DON);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DOFF);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0}", 0);
        //    byte[] value = BaseDataMan.FormatValue(obj, sb.ToString());
        //    if (value == null)
        //    {
        //        throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
        //    }

        //    int index = 0;
        //    //reqData.wObjects[index++] = (byte)((id >> 8) & 0xFF);
        //    //reqData.wObjects[index++] = (byte)(id & 0xFF);
        //    reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
        //    reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

        //    //Array.Copy(value, 0, reqData.wObjects, index, value.Length);
        //    for (int i = 0; i < value.Length; i++)
        //    {
        //        reqData.setWObjectsElementAtIndex(value[i], index + i);
        //    }

        //    reqData.byNrObj++;

        //    List<object> queries = new List<object>();
        //    queries.Add(reqData);
        //    return queries;
        //}

        //protected override List<object> FetchWriteRegisterDataFromStrategyWindowFromStrategyWindow(StrategyWindow strategyWindow)
        //{
        //    CTRQ_WriteRegisterData reqData = null;
        //    reqData = PrepareWriteRegisterData(0);

        //    CTRObj obj = CTRObj.WakeUp;
        //    ushort id = (ushort)obj;
        //    StringBuilder sb = new StringBuilder();
        //    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} sb.ToString() = {1}", anagrafica.CODUTE, sb.ToString()), LoggerLevel.Warning, LoggerType.TextFile);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DON);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DOFF);
        //    //LoggerManager.GetInstance().Write(string.Format("PDR:{0} sb.ToString() = {1}", anagrafica.CODUTE, sb.ToString()), LoggerLevel.Warning, LoggerType.TextFile);
        //    //for (int i = 0; i < 4; i++)
        //    //{
        //    //    byte b = Convert.ToByte(strategyWindow.ODAY.Substring(i * 8, 8), 2);
        //    //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", b);
        //    //}

        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.ODAY);

        //    //Byte MODE: cosi' formato indica modalità GPRS e DEC1
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "00010100;");

        //    //Indico di considerare il sabato come festivo
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "SH;");

        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0:d2};", strategyWindow.TimeON);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "00;"); //Nella nuova versione ci sono anche i minuti

        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0:d2};", strategyWindow.TimeOFF);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "00;"); //Nella nuova versione ci sono anche i minuti

        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0:d2};", strategyWindow.HTimeON);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "00;"); //Nella nuova versione ci sono anche i minuti

        //    sb.AppendFormat(CultureInfo.InvariantCulture, "{0:d2};", strategyWindow.HTimeOFF);
        //    sb.AppendFormat(CultureInfo.InvariantCulture, "00;"); //Nella nuova versione ci sono anche i minuti

        //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} sb.ToString() = {1}", anagrafica.CODUTE, sb.ToString()), LoggerLevel.Warning, LoggerType.TextFile);


        //    byte[] value = BaseDataMan.FormatValue(obj, sb.ToString());
        //    if (value == null)
        //    {
        //        throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
        //    }

        //    int index = 0;
        //    reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
        //    reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

        //    for (int i = 0; i < value.Length; i++)
        //    {
        //        reqData.setWObjectsElementAtIndex(value[i], index + i);
        //    }

        //    reqData.byNrObj++;

        //    List<object> queries = new List<object>();
        //    queries.Add(reqData);
        //    return queries;
        //}


        protected override List<object> FetchWriteRegisterDataFromIndirizzo(NameValueCollection configSACSettings)
        {
            List<object> queries = new List<object>();

            CTRQ_WriteRegisterData reqData = null;

            if (configSACSettings.AllKeys.Contains("Indirizzo"))
            {
                reqData = PrepareWriteRegisterData(0);

                CTRObj obj = CTRObj.Indirizzo;
                ushort id = (ushort)obj;
                byte[] value = BaseDataMan.FormatValue(obj, configSACSettings["Indirizzo"]);
                if (value == null)
                {
                    throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                }

                int index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                for (int i = 0; i < value.Length; i++)
                {
                    reqData.setWObjectsElementAtIndex(value[i], index + i);
                }

                reqData.byNrObj++;
            }

            queries.Add(reqData);
            return queries;
        }

        protected override List<object> FetchExecuteDataListFromProfiles(byte[] passw, XmlSerializableDictionary<int, ProfileEntry> profiles)
        {
            List<object> executeDataList = new List<object>();

            if (profiles != null)
            {
                DateTime validityDate = DateTime.Now;
                byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

                foreach (int keyOfProfile in profiles.Keys)
                {
                    ProfileEntry profileEntry = profiles[keyOfProfile];
                    if (profileEntry != null && profileEntry.PSW0 != null)
                    {
                        byte[] password0 = StringByteHelper.StringToByteArray(profileEntry.PSW0);
                        int keyOfPassword0 = profileEntry.USN0;
                        if (password0 != null)
                        {
                            CTRQ_ExecuteData reqData = new CTRQ_ExecuteData();
                            reqData.byPSES = 0;
                            string objName = string.Format(CultureInfo.InvariantCulture, "Password{0}{1}", keyOfProfile, keyOfPassword0);
                            CTRObj obj = (CTRObj)Enum.Parse(typeof(CTRObj), objName, true);
                            reqData.wIdObj = UintHelper.SwapUshort((ushort)obj);
                            //Allocato nel costruttore e secondo me dovrebbero essere di 118
                            //reqData.byFData = new byte[115];
                            for (int i = 0; i < 6; i++)
                            {
                                //reqData.byFData[i] = Convert.ToByte(password.Substring(i * 2, 2), 16);
                                reqData.setByFDataElementAtIndex(password0[i], i);
                            }
                            executeDataList.Add(reqData);
                        }
                    }

                    if (profileEntry != null && profileEntry.PSW1 != null)
                    {
                        byte[] password1 = StringByteHelper.StringToByteArray(profileEntry.PSW1);
                        int keyOfPassword1 = profileEntry.USN1;
                        if (password1 != null)
                        {
                            CTRQ_ExecuteData reqData = new CTRQ_ExecuteData();
                            reqData.byPSES = 0;
                            string objName = string.Format(CultureInfo.InvariantCulture, "Password{0}{1}", keyOfProfile, keyOfPassword1);
                            CTRObj obj = (CTRObj)Enum.Parse(typeof(CTRObj), objName, true);
                            reqData.wIdObj = UintHelper.SwapUshort((ushort)obj);
                            //Allocato nel costruttore e secondo me dovrebbero essere di 118
                            //reqData.byFData = new byte[115];
                            for (int i = 0; i < 6; i++)
                            {
                                //reqData.byFData[i] = Convert.ToByte(password.Substring(i * 2, 2), 16);
                                reqData.setByFDataElementAtIndex(password1[i], i);
                            }
                            executeDataList.Add(reqData);
                        }
                    }
                }
            }

            return executeDataList;
        }

        //Lo lascio perche' le varie implementazioni sono leggermente diverse
        //protected override List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        //{
        //    if (traceCBIDs.Length == 0)
        //        return null;

        //    List<object> writeRegisterDataList = new List<object>();
        //    const int maxNumberOfIDs = 6;
        //    //TODO: Spont#1 e Spont#2 sono definite solo fino a CTR ver.2
        //    //Nella 8 ci sono 5 Spont_x differenti, una per profilo, da usare in base al profilo con cui è stata effettuata la connessione
        //    CTRObj[] objIDsVoluntaries = new CTRObj[] { CTRObj.CfgSpontanee0, CTRObj.CfgSpontanee1 };
        //    string[] valuesOfVoluntaries = new string[objIDsVoluntaries.Length];

        //    int voluntaryIndex = 0;
        //    int paramIndex = 0;
        //    foreach (CTRObj objParam in traceCBIDs)
        //    {
        //        if (paramIndex == maxNumberOfIDs)
        //        {
        //            paramIndex = 0;
        //            voluntaryIndex++;
        //            if (voluntaryIndex == objIDsVoluntaries.Length)
        //            {
        //                //TODO: log
        //                break;
        //            }
        //        }

        //        string strObjParamId = CTRObjVal.ConvertObjectIdToString(objParam);
        //        if (paramIndex == 0)
        //            valuesOfVoluntaries[paramIndex] = strObjParamId;
        //        else
        //            valuesOfVoluntaries[paramIndex] += ";" + strObjParamId;
        //    }

        //    for (voluntaryIndex = 0; voluntaryIndex < objIDsVoluntaries.Length; ++voluntaryIndex)
        //    {
        //        if (valuesOfVoluntaries[voluntaryIndex] == null)
        //            break;
        //        CTRQ_WriteRegisterData reqData = PrepareWriteRegisterData(0);
        //        byte[] valueParam = BaseDataMan.FormatValue(objIDsVoluntaries[voluntaryIndex], valuesOfVoluntaries[voluntaryIndex]);
        //        if (valueParam == null)
        //        {
        //            throw new ArgumentException("Unsupported value type for object 0x" + ((ushort)objIDsVoluntaries[voluntaryIndex]).ToString("X4"));
        //        }
        //        ushort idVoluntary = (ushort)objIDsVoluntaries[voluntaryIndex];
        //        reqData.setWObjectsElementAtIndex((byte)((idVoluntary >> 8) & 0xFF), 0);
        //        reqData.setWObjectsElementAtIndex((byte)(idVoluntary & 0xFF), 1);

        //        for (int i = 0; i < valueParam.Length; i++)
        //        {
        //            reqData.setWObjectsElementAtIndex(valueParam[i], 2 + i);
        //        }

        //        reqData.byNrObj++;
        //        writeRegisterDataList.Add(reqData);
        //    }

        //    return writeRegisterDataList;
        //}


        protected override List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        {
            if (traceCBIDs.Length == 0)
                return null;

            List<object> writeRegisterDataList = new List<object>();

            int maxNumberOfIDs = 6;
            int messageCountForCfgSpontanee = traceCBIDs.Length > maxNumberOfIDs ? 2 : 1;
            int messageCount = messageCountForCfgSpontanee + 2;

            byte messageNumber = 0;

            CTRQ_WriteRegisterData reqData;
            CTRObj obj;
            ushort id;
            byte[] value;
            int index;

            for (int i = 0; i < messageCountForCfgSpontanee; i++)
            {
                reqData = PrepareWriteRegisterData(messageNumber);
                writeRegisterDataList.Add(reqData);
                messageNumber++;

                obj = (CTRObj)Enum.Parse(typeof(CTRObj), string.Format(CultureInfo.InvariantCulture, "CfgSpontanee{0}", i), true);
                id = (ushort)obj;
                StringBuilder sb = new StringBuilder();
                int from = i * maxNumberOfIDs;
                int to = Math.Min((i + 1) * maxNumberOfIDs, traceCBIDs.Length);
                for (int j = from; j < to; j++)
                {
                    if (sb.Length > 0)
                        sb.Append(";");
                    sb.Append(((ushort)traceCBIDs[j]).ToString("X4", CultureInfo.InvariantCulture));
                }
                value = BaseDataMan.FormatValue(obj, sb.ToString());
                if (value == null)
                {
                    throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                }

                index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                for (int ii = 0; ii < value.Length; ii++)
                {
                    reqData.setWObjectsElementAtIndex(value[ii], index + ii);
                }

                reqData.byNrObj++;
            }

            reqData = PrepareWriteRegisterData(messageNumber);
            writeRegisterDataList.Add(reqData);
            messageNumber++;

            obj = CTRObj.InboundDataCommunicationParameters;
            id = (ushort)obj;
            //string val = "0;1;0";
            string val = "disabilita";
            value = BaseDataMan.FormatValue(obj, val);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            index = 0;
            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            for (int ii = 0; ii < value.Length; ii++)
            {
                reqData.setWObjectsElementAtIndex(value[ii], index + ii);
            }

            reqData.byNrObj++;

            reqData = PrepareWriteRegisterData(messageNumber);
            writeRegisterDataList.Add(reqData);
            messageNumber++;

            obj = CTRObj.InboundSMSCommunicationParameters;
            id = (ushort)obj;
            val = "0;1;0";
            value = BaseDataMan.FormatValue(obj, val);
            if (value == null)
            {
                throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
            }

            index = 0;
            reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            for (int ii = 0; ii < value.Length; ii++)
            {
                reqData.setWObjectsElementAtIndex(value[ii], index + ii);
            }

            reqData.byNrObj++;

            return writeRegisterDataList;
        }


        protected override List<object> FetchDailySavingInterval()
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                CTRQ_WriteRegisterData reqData = null;
                reqData = PrepareWriteRegisterData(0);

                CTRObj obj = CTRObj.DayLightSaving;
                ushort id = (ushort)obj;
                string strValue = "1;0000;0000";
                byte[] value = BaseDataMan.FormatValue(obj, strValue);
                if (value == null)
                {
                    throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                }

                int index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                for (int i = 0; i < value.Length; i++)
                {
                    reqData.setWObjectsElementAtIndex(value[i], index + i);
                }

                reqData.byNrObj++;

                List<object> queries = new List<object>();
                queries.Add(reqData);
                return queries;
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected override List<object> FetchExecuteDataListAttivaSigilli(byte[] passw, List<Sigilli> sigilli)
        {
            List<object> executeDataList = new List<object>();

            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

            foreach (Sigilli idSigillo in sigilli)
            {
                CTRV8Q_ExecuteData reqData = new CTRV8Q_ExecuteData();
                reqData.byPASSW = passw;
                reqData.byDV = bytesValidityDate;
                reqData.byWDB = GetNextSessionWriteDataBlock();
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.AttivaSigilli);
                //Allocato nel costruttore e secondo me dovrebbero essere 114
                //reqData.byFData = new byte[115];
                //reqData.byFData[0] = (byte)((byte)idSigillo & 0xFF);
                reqData.setByFDataElementAtIndex((byte)((byte)idSigillo & 0xFF), 0);
                executeDataList.Add(reqData);
            }

            return executeDataList;
        }

        protected override List<object> FetchExecuteDataListDisattivaSigilli(byte[] passw, List<Sigilli> sigilli)
        {
            List<object> executeDataList = new List<object>();

            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

            foreach (Sigilli idSigillo in sigilli)
            {
                CTRV8Q_ExecuteData reqData = new CTRV8Q_ExecuteData();
                reqData.byPASSW = passw;
                reqData.byDV = bytesValidityDate;
                reqData.byWDB = GetNextSessionWriteDataBlock();
                reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.DisattivaSigilli);
                //Allocato nel costruttore e secondo me dovrebbero essere 114
                //reqData.byFData = new byte[115];
                //reqData.byFData[0] = (byte)idSigillo;   // specifica il sigillo (uno alla volta)
                //reqData.byFData[1] = (byte)1;           // numero di ore per le quali il sigillo resta disabilitato
                reqData.setByFDataElementAtIndex((byte)idSigillo, 0);
                reqData.setByFDataElementAtIndex((byte)1, 1);

                executeDataList.Add(reqData);
            }

            return executeDataList;
        }

        protected override void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV8Q_ExecuteData reqData = prepareFPRINTPacket(passw, message);
                    executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, 0, anagrafica.CODUTE);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        anagrafica.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        protected override ushort GetStatoSigilliValue(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRQ_RegisterData reqData = new CTRQ_RegisterData();
                    reqData.byPASSW = passw;
                    reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.StatoSigilli), 0);
                    reqData.byNObjs = 1;

                    //CTRV8Q_RegisterPacket pckQR = new CTRV8Q_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                    CtrPacket pckQR = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    protocol.PackSend(pckQR, true);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estratto stato sigilli: {1}", sr.CODUTE, ((CTRConf)sr.ConfigurazioneCorrente).StatoSigilli ?? 0), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione stato sigilli fallita", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                            }
                            bResultFilled = true;
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        anagrafica.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return ((CTRConf)sr.ConfigurazioneCorrente).StatoSigilli ?? 0;
        }

        protected override bool IsDeviceStateNotConfigured(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRQ_RegisterData reqData = new CTRQ_RegisterData();
                    reqData.byPASSW = passw;
                    reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.StatoDispositivo), 0);
                    reqData.byNObjs = 1;

                    //CTRV8Q_RegisterPacket pckQR = new CTRV8Q_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                    CtrPacket pckQR = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    protocol.PackSend(pckQR, true);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estratto stato dispositivo: {1}", sr.CODUTE, sr.ConfigurazioneCorrente.StatoDispositivo ?? 0), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione stato dispositivo fallita", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                            }
                            bResultFilled = true;
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            const byte deviceIsConfigured = 1;
            return (sr.ConfigurazioneCorrente.StatoDispositivo ?? deviceIsConfigured) == 0;
        }

        protected override ushort GetSacIndirizzo(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRQ_RegisterData reqData = new CTRQ_RegisterData();
                    reqData.byPASSW = passw;
                    reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.Indirizzo), 0);
                    reqData.byNObjs = 1;

                    //CTRV8Q_RegisterPacket pckQR = new CTRV8Q_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                    CtrPacket pckQR = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    protocol.PackSend(pckQR, true);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estratto indirizzo: {1}", sr.CODUTE, sr.ConfigurazioneCorrente.Indirizzo ?? 0), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione indirizzo fallita", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                            }
                            bResultFilled = true;
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            AckNackPacket nackPkt = new AckNackPacket(answPack);
                            if (nackPkt.AckNackCode == CTRAckNackCode.AccDen)
                            {
                                //Password errata
                                executeResult = CommunicationResult.WrongPassword;

                            }
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        sr.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return sr.ConfigurazioneCorrente.Indirizzo ?? 0;
        }

        #region Metodi per il download del firmware

        //Questo è virtual perchè ne devo fate l'override nella CTRV8_Socket_Elster_Rx_Strategy
        protected virtual bool getPADLInfo(ref PADL padl, byte byChannel, byte[] passw, StrategyResult sr, Action<CtrPacket, bool,
            CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

            bool retVal = true;

            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRQ_RegisterData regData = new CTRQ_RegisterData();
                    regData.byPASSW = passw;
                    regData.byNObjs = 1;
                    regData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    regData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.PADL), 0);

                    //CTRV8Q_RegisterPacket pckQR = new CTRV8Q_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, regData.structToByteArray());
                    CtrPacket pckQR = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, regData);

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRV8Q_RegisterPacket di richiesta PADL", sr.CODUTE);

                    sendPacket(pckQR, true, protocol);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRV8Q_RegisterPacket di  di richiesta PADL; in attesa della risposta", sr.CODUTE);

                    byte[] receivedArray = receivePacket();
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                            if (((CTRV8_DataManager)BaseDataMan).ExtractPADLValue(answPack.packetData, padl, sr))
                            {
                                LoggerManager.Debug("PDR:{0} Estratto PADL dal dispositivo", sr.CODUTE);
                            }
                            else
                            {
                                LoggerManager.Debug("PDR:{0} Estrazione PADL dal dispositivo fallita", sr.CODUTE);
                                retVal = false;
                            }
                        }
                        else
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                            retVal = false;
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                        retVal = false;
                    }
                }
                else
                {
                    LoggerManager.Debug("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", sr.CODUTE, executeResult);

                    retVal = false;
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
            return retVal;
        }


        protected virtual void fillDataForDownloadInitialization(ref CTR_DownloadData_TC data, int fileSize, int numberOfSegments, FirmwareDownloadData firmwareDownloadData)
        {
            DateTime now = DateTime.Now;

            data.setByDVElementAtIndex((byte)(now.Year - 2000), 0);
            data.setByDVElementAtIndex((byte)now.Month, 1);
            data.setByDVElementAtIndex((byte)now.Day, 2);
            data.byWDB = GetNextSessionWriteDataBlock();

            data.setByIdentifyElementAtIndex(firmwareDownloadData.identify[0], 0);
            data.setByIdentifyElementAtIndex(firmwareDownloadData.identify[1], 1);
            data.setByIdentifyElementAtIndex(firmwareDownloadData.identify[2], 2);
            data.setByIdentifyElementAtIndex(firmwareDownloadData.identify[3], 3);

            data.byGruppoS = 0;
            data.byGruppoC = 0;
            data.wSegmento = 0;

            data.setByCodiceElementAtIndex(firmwareDownloadData.activationDate[0], 0);
            data.setByCodiceElementAtIndex(firmwareDownloadData.activationDate[1], 1);
            data.setByCodiceElementAtIndex(firmwareDownloadData.activationDate[2], 2);

            // CIA.val (comunicato dal costruttore) (5 bytes)
            data.setByCodiceElementAtIndex(firmwareDownloadData.cia[0], 3);
            data.setByCodiceElementAtIndex(firmwareDownloadData.cia[1], 4);
            data.setByCodiceElementAtIndex(firmwareDownloadData.cia[2], 5);
            data.setByCodiceElementAtIndex(firmwareDownloadData.cia[3], 6);
            data.setByCodiceElementAtIndex(firmwareDownloadData.cia[4], 7);

            // FV.val (comunicato dal costruttore) (6 bytes)
            data.setByCodiceElementAtIndex(firmwareDownloadData.vf[0], 8);
            data.setByCodiceElementAtIndex(firmwareDownloadData.vf[1], 9);
            data.setByCodiceElementAtIndex(firmwareDownloadData.vf[2], 10);
            data.setByCodiceElementAtIndex(firmwareDownloadData.vf[3], 11);
            data.setByCodiceElementAtIndex(firmwareDownloadData.vf[4], 12);
            data.setByCodiceElementAtIndex(firmwareDownloadData.vf[5], 13);

            // LS lunghezza in bytes del file (4 bytes)
            data.setByCodiceElementAtIndex((byte)((fileSize >> 24) & 0xFF), 14);
            data.setByCodiceElementAtIndex((byte)((fileSize >> 16) & 0xFF), 15);
            data.setByCodiceElementAtIndex((byte)((fileSize >> 8) & 0xFF), 16);
            data.setByCodiceElementAtIndex((byte)(fileSize & 0xFF), 17);

            // NS numero di segmenti (2 bytes)
            data.setByCodiceElementAtIndex((byte)((numberOfSegments >> 8) & 0xFF), 18);
            data.setByCodiceElementAtIndex((byte)(numberOfSegments & 0xFF), 19);
        }

        protected virtual void copyToTL(CTR_DownloadData_TL destTL, CTR_DownloadData_TC sourceTC)
        {
            destTL.setByDVElementAtIndex(sourceTC.getByDVElementAtIndex(0), 0);
            destTL.setByDVElementAtIndex(sourceTC.getByDVElementAtIndex(1), 1);
            destTL.setByDVElementAtIndex(sourceTC.getByDVElementAtIndex(2), 2);
            destTL.byWDB = sourceTC.byWDB;

            destTL.setByIdentifyElementAtIndex(sourceTC.getByIdentifyElementAtIndex(0), 0);
            destTL.setByIdentifyElementAtIndex(sourceTC.getByIdentifyElementAtIndex(1), 1);
            destTL.setByIdentifyElementAtIndex(sourceTC.getByIdentifyElementAtIndex(2), 2);
            destTL.setByIdentifyElementAtIndex(sourceTC.getByIdentifyElementAtIndex(3), 3);

            destTL.byGruppoS = sourceTC.byGruppoS;
            destTL.byGruppoC = sourceTC.byGruppoC;
            destTL.wSegmento = sourceTC.wSegmento;

            for (int i = 0; i < 20; i++)
            {
                destTL.setByDVElementAtIndex(sourceTC.getByDVElementAtIndex(i), i);
            }
        }


        //Questo potrei lasciarlo nella CTRBaseStrategy
        protected virtual void DownloadFirmware(string firmwareFilePathName, byte channel, StrategyRegistry anagrafica, PADL padl, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo; FirmwareFilePathName='{1}'",
                anagrafica.CODUTE, firmwareFilePathName), LoggerLevel.Debug, LoggerTypes.TextFile);

            for (int i = 0; i < procedureData.firmwareDownloadData.identify.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* softwareId[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.identify[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            for (int i = 0; i < procedureData.firmwareDownloadData.cia.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* cia[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.cia[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            for (int i = 0; i < procedureData.firmwareDownloadData.vf.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* vf[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.vf[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            for (int i = 0; i < procedureData.firmwareDownloadData.activationDate.Length; i++)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* activationDate[{1}] = {2}", anagrafica.CODUTE, i, procedureData.firmwareDownloadData.activationDate[i]), LoggerLevel.Debug, LoggerTypes.TextFile);
            }

            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    if (!File.Exists(firmwareFilePathName))
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Firmware file {1} non trovato, procedura di download abortita.",
                            anagrafica.CODUTE, firmwareFilePathName), LoggerLevel.Warning, LoggerTypes.TextFile);
                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        return;
                    }

                    byte ldt = 0;
                    int segmLength = 0;
                    if (padl.trama == 0)
                    {
                        //supporta anche la trama lunga
                        ldt = 1;
                        segmLength = 1000;
                    }
                    else
                    {
                        //supporta solo trama corta
                        ldt = 0;
                        segmLength = 116;
                    }

                    using (FileStream firmwareFile = new FileStream(firmwareFilePathName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;

                        int fileSize = (int)firmwareFile.Length;
                        int numberOfSegments = fileSize / segmLength;
                        if (fileSize % segmLength > 0)
                            numberOfSegments++;

                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} fileSize = {1}, segmLength = {2}",
                            anagrafica.CODUTE, fileSize, segmLength), LoggerLevel.Debug, LoggerTypes.TextFile);

                        int lastGroupNumOfSegs = numberOfSegments % padl.gruppo;
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} numberOfSegments = {1}, lastGroupNumOfSegs = {2}",
                            anagrafica.CODUTE, numberOfSegments, lastGroupNumOfSegs), LoggerLevel.Debug, LoggerTypes.TextFile);

                        //Il pacchetto di init e' sempre a trama corta
                        CTR_DownloadData_TC initializationData = new CTR_DownloadData_TC();
                        fillDataForDownloadInitialization(ref initializationData, fileSize, numberOfSegments, procedureData.firmwareDownloadData);
                        //CTR_DownloadPacket pckD = new CTR_DownloadPacket(CTRBaseProtocol.broadcastAddress, 0, channel, initializationData.structToByteArray());
                        CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, initializationData);

                        if ((padl.status == (byte)PadlStatus.Downloading) && (isSameFirmware(padl.ident, procedureData.firmwareDownloadData.identify)) && (padl.segm <= numberOfSegments))
                        {
                            //Ho aggiunto la condizione padl.segm <= numberOfSegments per sicurezza. In realtà padl.segm può essere maggiore del numero di segmenti 
                            //totali solo per un errore nel padl.segm o perchè un download che era stato iniziato con trama corta è stato interrotto ed è stato ripreso 
                            //usando la trama lunga. In ambedue i casi conviene ricominciare da capo il download.

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Sto continuando un download gia' avviato. Non mando la inizializzazione.",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                            procedureData.firmwareDownloadData.downloadedSegments = (int)padl.segm;
                            procedureData.firmwareDownloadData.totalSegments = numberOfSegments;
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Percentuale di avanzamento di partenza = {1:0.0}%. Segmento {2} di {3}.",
                                anagrafica.CODUTE,
                                ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                (float)procedureData.firmwareDownloadData.totalSegments) * (float)100,
                                procedureData.firmwareDownloadData.downloadedSegments,
                                procedureData.firmwareDownloadData.totalSegments),
                                LoggerLevel.Debug, LoggerTypes.TextFile);
                        }
                        else
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Devo iniziare un nuovo download. Preparato messaggio CTR_DownloadPacket di inizializzazione.",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            procedureData.firmwareDownloadData.downloadedSegments = 0;
                            procedureData.firmwareDownloadData.totalSegments = numberOfSegments;

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} padl.status = {1}, padl.segm = {2}",
                                anagrafica.CODUTE, padl.status, padl.segm), LoggerLevel.Debug, LoggerTypes.TextFile);
                            if ((padl.status != (byte)PadlStatus.Downloading) && (padl.segm > 0))
                            {
                                //Questa è una situazione strana: padl.status non è un downloading quindi devo iniziare un nuovo download, ma padl.segm non è zero.
                                //Si verifica in IGS con padl.status = 3(Check ok) e padl.segm = 65535. accade quando c'è stato un download ma ancora non c'è
                                //stato il reflash. In questa condizione non sarebbe possibile far partire un nuovo download perchè dentro sendFirmwareBy...  
                                //verrebbe calcolata una position del file che non parte dall'inizio e può andare oltre le dimensioni del file stesso.
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nessun download in corso ma padl.segm > 0", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }

                            sendPacketShortFrame(pckD, false, protocol);

                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inviato messaggio CTR_DownloadPacket di inizializzazione; in attesa della risposta",
                                anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);

                            byte[] receivedArray = receivePacket();
                            CtrPacket answPack = new CtrPacket();
                            int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);
                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAckV8, CTRStruct.None);
                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto Ack all'inizializzazione.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                //Quando il misuratore riceve l'inizializzazione mette il padl.status = Downloading ed il padl.segment = 0
                                //Lo faccio anche io per poter iniziare un nuovo download
                                padl.segm = 0;
                                padl.status = (byte)PadlStatus.Downloading;
                            }
                            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack all'inizializzazione; procedura di download abortita.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                return;
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack all'inizializzazione; procedura di download abortita.", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                return;
                            }
                        }

                        bool sent = false;
                        if (ldt == 0)
                        {
                            CTR_DownloadData_TC downloadData_TC = initializationData;
                            sent = sendFirmwareByTC(downloadData_TC, firmwareFile, channel, padl, sr, sendPacketShortFrame, receivePacket);
                        }
                        if (ldt == 1)
                        {
                            CTR_DownloadData_TL downloadData_TL = new CTR_DownloadData_TL();
                            copyToTL(downloadData_TL, initializationData);
                            sent = sendFirmwareByTL(downloadData_TL, firmwareFile, channel, padl, sr, sendPacketLongFrame, receivePacket);
                        }
                        if (sent == true)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Scaricamento del Firmware terminato", anagrafica.CODUTE, sent), LoggerLevel.Debug, LoggerTypes.TextFile);
                            //provo a dare comando eseguito solo dopo la fase di check
                            //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                        }
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                        anagrafica.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);

                    procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        private bool sendFirmwareByTC(CTR_DownloadData_TC downloadData_TC, FileStream firmwareFile, byte channel, PADL padl, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool retVal = false;
            bool groupRetVal = false;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo procedureData.firmwareDownloadData.totalSegments = {1};", anagrafica.CODUTE, procedureData.firmwareDownloadData.totalSegments), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                int segmLength = 116;

                //creo una lista vuota
                List<SegmItem> group = new List<SegmItem>();
                byte[] tmpSegment = new byte[segmLength];
                SegmItem segmItem;

                //Qui (o a monte) forse è il caso di agguingere qualche controllo su padl.segm.
                firmwareFile.Position = padl.segm * segmLength;
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nuova firmwareFile.Position = {1}", anagrafica.CODUTE, firmwareFile.Position), LoggerLevel.Debug, LoggerTypes.TextFile);

                //Potrebbe accadere che riprendo un download già iniziato, invio il primo blocco di 8 segmenti e non ricevo ack. 
                //In tal caso il download status non verrebbe inizializzato e rimarrebbe ad n/a. Per questo aggiungo una inizializzazione qui. 
                sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), procedureData.firmwareDownloadData.totalSegments.ToString());

                for (ushort segment = (ushort)(padl.segm + 1); segment <= procedureData.firmwareDownloadData.totalSegments; ++segment)
                {
                    if (segment == procedureData.firmwareDownloadData.totalSegments)
                    {
                        Array.Clear(tmpSegment, 0, tmpSegment.Length);
                    }

                    firmwareFile.Read(tmpSegment, 0, segmLength);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* lettura da file di un segmento, padl.status = {1}, segment = {2}, padl.segm = {3};",
                        anagrafica.CODUTE, padl.status, segment, padl.segm), LoggerLevel.Debug, LoggerTypes.TextFile);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* group.Count = {1} padl.gruppo = {2}, segment = {3}, procedureData.firmwareDownloadData.totalSegments = {4}",
                        anagrafica.CODUTE, group.Count, padl.gruppo, segment, procedureData.firmwareDownloadData.totalSegments), LoggerLevel.Debug, LoggerTypes.TextFile);

                    if ((group.Count < padl.gruppo) && (segment <= procedureData.firmwareDownloadData.totalSegments))
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* aggiungo il segmento {1} al gruppo da inviare;", anagrafica.CODUTE, segment), LoggerLevel.Debug, LoggerTypes.TextFile);
                        segmItem = new SegmItem(tmpSegment, segment);
                        group.Add(segmItem);
                    }

                    //dopo aver aggiunto il segmento al gruppo se sono arrivato all'ultimo segmento del gruppo 
                    //li invio. Ed attendo l'ack
                    if ((group.Count == padl.gruppo) || (segment == procedureData.firmwareDownloadData.totalSegments))
                    {
                        //invio il gruppo
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Invio il gruppo;", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        groupRetVal = sendGroupByTC(group, downloadData_TC, segment /*ultimo segmento del gruppo*/, channel, padl, sendPacket, receivePacket);

                        //dopo aver inviato il gruppo svuoto la lista sperando che il GC liberi la memoria degli array
                        group.Clear();
                        if (groupRetVal == false)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Download del gruppo fallito. Interrompo il download.", anagrafica.CODUTE), LoggerLevel.Information, LoggerTypes.TextFile);
                            break;
                        }
                        else
                        {
                            //Posso metterlo qui perchè dentro sendGroupByTC il campo procedureData.firmwareDownloadData.downloadedSegments viene aggiornato solo in caso di risposta ACK
                            sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", procedureData.firmwareDownloadData.downloadedSegments.ToString(), procedureData.firmwareDownloadData.totalSegments.ToString());
                        }
                        if ((groupRetVal == true) && (segment == procedureData.firmwareDownloadData.totalSegments))
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Trasferimento del firmware terminato", anagrafica.CODUTE), LoggerLevel.Information, LoggerTypes.TextFile);
                            procedureData.firmwareDownloadData.downloadedSegments = procedureData.firmwareDownloadData.totalSegments;
                            retVal = true;
                        }
                    }
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo prima di return: retVal = {1}", anagrafica.CODUTE, retVal), LoggerLevel.Debug, LoggerTypes.TextFile);
            return retVal;
        }

        private bool sendFirmwareByTL(CTR_DownloadData_TL downloadData_TL, FileStream firmwareFile, byte channel, PADL padl, StrategyResult sr,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame, Func<byte[]> receivePacket)
        {
            bool retVal = false;
            bool groupRetVal = false;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo procedureData.firmwareDownloadData.totalSegments = {1};", anagrafica.CODUTE, procedureData.firmwareDownloadData.totalSegments), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                int segmLength = 1000;

                //creo una lista vuota
                List<SegmItem> group = new List<SegmItem>();
                byte[] tmpSegment = new byte[segmLength];
                SegmItem segmItem;

                //Qui (o a monte) forse è il caso di agguingere qualche controllo su padl.segm.
                firmwareFile.Position = padl.segm * segmLength;
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Nuova firmwareFile.Position = {1}", anagrafica.CODUTE, firmwareFile.Position), LoggerLevel.Debug, LoggerTypes.TextFile);

                //Potrebbe accadere che riprendo un download già iniziato, invio il primo blocco di 8 segmenti e non ricevo ack. 
                //In tal caso il download status non verrebbe inizializzato e rimarrebbe ad n/a. Per questo aggiungo una inizializzazione qui. 
                sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), procedureData.firmwareDownloadData.totalSegments.ToString());

                for (ushort segment = (ushort)(padl.segm + 1); segment <= procedureData.firmwareDownloadData.totalSegments; ++segment)
                {
                    if (segment == procedureData.firmwareDownloadData.totalSegments)
                    {
                        Array.Clear(tmpSegment, 0, tmpSegment.Length);
                    }

                    firmwareFile.Read(tmpSegment, 0, segmLength);
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* lettura da file di un segmento, padl.status = {1}, segment = {2}, padl.segm = {3};",
                        anagrafica.CODUTE, padl.status, segment, padl.segm), LoggerLevel.Information, LoggerTypes.TextFile);

                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* group.Count = {1} padl.gruppo = {2}, segment = {3}, procedureData.firmwareDownloadData.totalSegments = {4}",
                        anagrafica.CODUTE, group.Count, padl.gruppo, segment, procedureData.firmwareDownloadData.totalSegments), LoggerLevel.Debug, LoggerTypes.TextFile);

                    if ((group.Count < padl.gruppo) && (segment <= procedureData.firmwareDownloadData.totalSegments))
                    {
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* aggiungo il segmento {1} al gruppo da inviare;", anagrafica.CODUTE, segment), LoggerLevel.Debug, LoggerTypes.TextFile);
                        segmItem = new SegmItem(tmpSegment, segment);
                        group.Add(segmItem);
                    }

                    //dopo aver aggiunto il segmento al gruppo se sono arrivato all'ultimo segmento del gruppo 
                    //li invio. Ed attendo l'ack
                    if ((group.Count == padl.gruppo) || (segment == procedureData.firmwareDownloadData.totalSegments))
                    {
                        //invio il gruppo
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Invio il gruppo;", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        groupRetVal = sendGroupByTL(group, downloadData_TL, segment /*ultimo segmento del gruppo*/, channel, padl, sendPacketLongFrame, receivePacket);

                        //dopo aver inviato il gruppo svuoto la lista sperando che il GC liberi la memoria degli array
                        group.Clear();
                        if (groupRetVal == false)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Download del gruppo fallito. Interrompo il download.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            break;
                        }
                        else
                        {
                            //Posso metterlo qui perchè dentro sendGroupByTL il campo procedureData.firmwareDownloadData.downloadedSegments viene aggiornato solo in caso di risposta ACK
                            sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", procedureData.firmwareDownloadData.downloadedSegments.ToString(), procedureData.firmwareDownloadData.totalSegments.ToString());
                        }
                        if ((groupRetVal == true) && (segment == procedureData.firmwareDownloadData.totalSegments))
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Trasferimento del firmware terminato", anagrafica.CODUTE), LoggerLevel.Information, LoggerTypes.TextFile);
                            procedureData.firmwareDownloadData.downloadedSegments = procedureData.firmwareDownloadData.totalSegments;
                            retVal = true;
                        }
                    }
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return retVal;
        }




        private bool sendGroupByTC(List<SegmItem> group, CTR_DownloadData_TC downloadData_TC, ushort segment, byte channel, PADL padl,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            bool sent = false;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                const byte maxNumAttempts = 254;
                byte numAttempts = 0;
                byte progressivo = 1;
                byte gruppoC = 1;
                dwldGroupAckResult ackResult = new dwldGroupAckResult();
                bool ackArrived = false;
                CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;
                byte segmentsInGroup = (byte)group.Count;

                if (executeResult == CommunicationResult.OK)
                {
                    while ((sent == false) && (numAttempts < maxNumAttempts))
                    {
                        gruppoC = 1;
                        foreach (SegmItem segmentItem in group)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* group.IndexOf(segmentItem) = {1}   segmentItem.correctlyReceived = {2}, segmentItem.orderNumber = {3}",
                                anagrafica.CODUTE, group.IndexOf(segmentItem), segmentItem.correctlyReceived, segmentItem.orderNumber),
                                LoggerLevel.Debug, LoggerTypes.TextFile);
                            if ((numAttempts == 0) || ((numAttempts > 0) && (segmentItem.correctlyReceived == false)))
                            {
                                downloadData_TC.byWDB = GetNextSessionWriteDataBlock();

                                //Se uso (byte)group.Count e progressivo ho che nella trasmissione normale MA ANCHE NELLA RITRASMISSIONE gruppoS 
                                //e' 8 e gruppoC e' il numero d'ordine all'interno del gruppo. 
                                //downloadData_TC.byGruppoS = (byte)group.Count;
                                //downloadData_TC.byGruppoC = progressivo;

                                //Se uso segmentsInGroup e gruppoC ho che nella trasmissione normale gruppoS e' 8 e gruppoC e' il numero d'ordine
                                //all'interno del gruppo. Nella ritrasmissione gruppoS e' pari al numero di segmenti trasmessi mentre gruppoC e' 
                                //ancora il numero d'ordine all'interno del gruppo.
                                downloadData_TC.byGruppoS = segmentsInGroup;
                                downloadData_TC.byGruppoC = gruppoC;

                                downloadData_TC.wSegmento = UintHelper.SwapUshort((ushort)(segment + progressivo - group.Count));
                                downloadData_TC.setByCodiceArray(segmentItem.segmData);

                                Thread.Sleep(50 * padl.to_pck);

                                //invio il segmento
                                //CTR_DownloadPacket pckD = new CTR_DownloadPacket(CTRBaseProtocol.broadcastAddress, 0, channel, downloadData_TC.structToByteArray());
                                CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, downloadData_TC);

                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTR_DownloadPacket per segmento {1} progressivo={2}/{3}",
                                    anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TC.wSegmento), progressivo, downloadData_TC.byGruppoS), LoggerLevel.Debug, LoggerTypes.TextFile);
                                sendPacket(pckD, false, protocol);
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Segmento {1} inviato", anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TC.wSegmento)),
                                    LoggerLevel.Debug, LoggerTypes.TextFile);

                                gruppoC++;
                            }
                            progressivo++;
                        }
                        Thread.Sleep(50 * padl.to_pck);


                        progressivo = 1;

                        //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                        byte[] receivedArray = receivePacket();
                        CtrPacket answPack = new CtrPacket();
                        int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length); LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attesa risposta al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        //int nRx = protocol.ReceiveUnpack(ref answPack, padl.to_ack * 1000 + AnswerTimeout);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Dopo la ReceiveUnpack: nRx = {1}", anagrafica.CODUTE, nRx), LoggerLevel.Debug, LoggerTypes.TextFile);
                        if (nRx > 0)
                        {
                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAckV8, CTRStruct.None);
                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto valido al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                                ackArrived = ((CTRV8_DataManager)BaseDataMan).groupAckExamin(answPack, ref ackResult);
                                if (ackArrived == true)
                                {
                                    //PROVVISORIO: In attesa che IGS corregga l'errore: Per errore IGS mette GroupS == GroupR anche quando non tutti i segmenti
                                    //del gruppo sono stati correttamente ricevuti. Percio' non posso usare tale controllo per verificare la corretta ricezione 
                                    //del gruppo, e sono costretto in ogni caso ad andare a vedere, segmento per segmento quale e' stato ricevuto correttamente 
                                    //e quale no.
                                    //if (ackResult.byGruppoR == group.Count)
                                    //{
                                    //    //ha ricevuto correttamente tutti i segmenti del gruppo
                                    //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto correttamente tutti i segmenti del gruppo", anagrafica.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
                                    //    sent = true;
                                    //}
                                    //else
                                    //{
                                    bool groupReceived = true;
                                    foreach (SegmItem segmentItem in group)
                                    {
                                        segmentItem.correctlyReceived = segmentItem.correctlyReceived || ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                        groupReceived = groupReceived & segmentItem.correctlyReceived;
                                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} segmentItem.orderNumber = {1}, segmentItem.correctlyReceived = {2}",
                                            anagrafica.CODUTE, segmentItem.orderNumber, segmentItem.correctlyReceived), LoggerLevel.Debug, LoggerTypes.TextFile);

                                        if (ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber))
                                        {
                                            segmentsInGroup--;
                                        }
                                    }
                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} groupReceived = {1}", anagrafica.CODUTE, groupReceived), LoggerLevel.Debug, LoggerTypes.TextFile);
                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} segmentsInGroup = {1}", anagrafica.CODUTE, segmentsInGroup), LoggerLevel.Debug, LoggerTypes.TextFile);
                                    sent = groupReceived;

                                    procedureData.firmwareDownloadData.downloadedSegments = (int)ackResult.wLastSegmReceived;
                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Percentuale di avanzamento: {1:0.0}%",
                                        anagrafica.CODUTE,
                                        ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                        (float)procedureData.firmwareDownloadData.totalSegments) * (float)100),
                                        LoggerLevel.Information, LoggerTypes.TextFile);
                                    //}
                                }
                            }
                            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack al CTR_DownloadPacket di fine gruppo; procedura di download abortita", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                break; //Esco dal while, non faccio nemmeno un secondo tentativo
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack al CTR_DownloadPacket di fine gruppo; procedura di download abortita", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                break; //Esco dal while, non faccio nemmeno un secondo tentativo
                            }
                        }
                        else
                        {
                            //qui non devo mettere procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                            //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;
                            executeResult = protocol.mapReceiveError(nRx);
                            break;
                        }
                        if (sent == false)
                        {
                            numAttempts++;

                            if (numAttempts == maxNumAttempts)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Download del gruppo fallito. Interrompo il download.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Alcuni segmenti non ricevuti. Tento un nuovo invio.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non avvio il download del gruppo.",
                        anagrafica.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return sent;
        }


        //Dichiaro il metodo protected virtual perchè ne devo fare l'override in CTRV8_Socket_Elster_Rx_Strategy.
        //N.B. Non lo faccio per sendGroupByTC perchè in Elster, nelle vecchie versioni, il firmware si sacrica solo con trama lunga.
        protected virtual bool sendGroupByTL(List<SegmItem> group, CTR_DownloadData_TL downloadData_TL, ushort segment, byte channel, PADL padl,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame, Func<byte[]> receivePacket)
        {
            bool sent = false;
            LoggerManager.GetInstance().Write(string.Format("PDR:{0} Inizio metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            try
            {
                const byte maxNumAttempts = 3;
                byte numAttempts = 0;
                byte progressivo = 1;
                //Questo serve per fare in modo che nella ritrasmissione GruppoC abbia effettivamente il valore
                //del numero di segmenti contenuti nel gruppo (prima ci mettevo sempre progressivo che vale 8)
                byte gruppoC = 1;
                dwldGroupAckResult ackResult = new dwldGroupAckResult();
                bool ackArrived = false;
                CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;
                byte segmentsInGroup = (byte)group.Count;

                if (executeResult == CommunicationResult.OK)
                {
                    while ((sent == false) && (numAttempts < maxNumAttempts))
                    {
                        gruppoC = 1;
                        foreach (SegmItem segmentItem in group)
                        {
                            LoggerManager.GetInstance().Write(string.Format("PDR:{0} *XX* group.IndexOf(segmentArray) = {1}   segmentItem.correctlyReceived = {2}, segmentItem.orderNumber = {3}",
                                anagrafica.CODUTE, group.IndexOf(segmentItem), segmentItem.correctlyReceived, segmentItem.orderNumber),
                                LoggerLevel.Debug, LoggerTypes.TextFile);
                            if ((numAttempts == 0) || ((numAttempts > 0) && (segmentItem.correctlyReceived == false)))
                            {
                                downloadData_TL.byWDB = GetNextSessionWriteDataBlock();
                                //Se uso (byte)group.Count e progressivo ho che nella trasmissione normale MA ANCHE NELLA RITRASMISSIONE gruppoS 
                                //e' 8 e gruppoC e' il numero d'ordine all'interno del gruppo. 
                                //downloadData_TL.byGruppoS = (byte)group.Count;
                                //downloadData_TL.byGruppoC = progressivo;

                                //Se uso segmentsInGroup e gruppoC ho che nella trasmissione normale gruppoS e' 8 e gruppoC e' il numero d'ordine
                                //all'interno del gruppo. Nella ritrasmissione gruppoS e' pari al numero di segmenti trasmessi mentre gruppoC e' 
                                //ancora il numero d'ordine all'interno del gruppo.
                                downloadData_TL.byGruppoS = segmentsInGroup;
                                downloadData_TL.byGruppoC = gruppoC;

                                downloadData_TL.wSegmento = UintHelper.SwapUshort((ushort)(segment + progressivo - group.Count));
                                downloadData_TL.setByCodiceArray(segmentItem.segmData);

                                Thread.Sleep(50 * padl.to_pck);

                                //invio il segmento
                                //CTR_DownloadPacket pckD = new CTR_DownloadPacket(CTRBaseProtocol.broadcastAddress, 128, channel, downloadData_TL.structToByteArray());
                                CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 128, channel, downloadData_TL);

                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Preparato messaggio CTR_DownloadPacket per segmento {1} progressivo={2}/{3}",
                                    anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TL.wSegmento), progressivo, downloadData_TL.byGruppoS), LoggerLevel.Debug, LoggerTypes.TextFile);

                                //protocol.PackSendTramaLunga(pckD, false);
                                sendPacketLongFrame(pckD, false, protocol);
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Segmento {1} inviato", anagrafica.CODUTE, UintHelper.SwapUshort(downloadData_TL.wSegmento)),
                                    LoggerLevel.Debug, LoggerTypes.TextFile);

                                gruppoC++;
                            }
                            progressivo++;
                        }
                        Thread.Sleep(50 * padl.to_pck);

                        progressivo = 1;

                        //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                        byte[] receivedArray = receivePacket();
                        CtrPacket answPack = new CtrPacket();
                        int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Attesa risposta al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                        //int nRx = protocol.ReceiveUnpack(ref answPack, padl.to_ack * 1000 + AnswerTimeout);
                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} Dopo la ReceiveUnpack: nRx = {1}", anagrafica.CODUTE, nRx), LoggerLevel.Debug, LoggerTypes.TextFile);
                        if (nRx > 0)
                        {
                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAckV8, CTRStruct.None);
                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto valido al CTR_DownloadPacket di fine gruppo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                                ackArrived = ((CTRV8_DataManager)BaseDataMan).groupAckExamin(answPack, ref ackResult);
                                if (ackArrived == true)
                                {
                                    //PROVVISORIO: In attesa che IGS corregga l'errore: Per errore IGS mette GroupS == GroupR anche quando non tutti i segmenti
                                    //del gruppo sono stati correttamente ricevuti. Percio' non posso usare tale controllo per verificare la corretta ricezione 
                                    //del gruppo, e sono costretto in ogni caso ad andare a vedere, segmento per segmento quale e' stato ricevuto correttamente 
                                    //e quale no.
                                    //if (ackResult.byGruppoR == group.Count)
                                    //{
                                    //    //ha ricevuto correttamente tutti i segmenti del gruppo
                                    //    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto correttamente tutti i segmenti del gruppo", anagrafica.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
                                    //    sent = true;
                                    //}
                                    //else
                                    //{
                                    bool groupReceived = true;
                                    foreach (SegmItem segmentItem in group)
                                    {
                                        //segmentItem.correctlyReceived = ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                        segmentItem.correctlyReceived = segmentItem.correctlyReceived || ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber);
                                        groupReceived = groupReceived & segmentItem.correctlyReceived;
                                        LoggerManager.GetInstance().Write(string.Format("PDR:{0} segmentItem.orderNumber = {1}, segmentItem.correctlyReceived = {2}", anagrafica.CODUTE,
                                            segmentItem.orderNumber, segmentItem.correctlyReceived), LoggerLevel.Debug, LoggerTypes.TextFile);

                                        if (ackResult.isSegmCorrectlyReceived(segmentItem.orderNumber))
                                        {
                                            segmentsInGroup--;
                                        }
                                    }
                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} groupReceived = {1}", anagrafica.CODUTE, groupReceived), LoggerLevel.Debug, LoggerTypes.TextFile);
                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} segmentsInGroup = {1}", anagrafica.CODUTE, segmentsInGroup), LoggerLevel.Debug, LoggerTypes.TextFile);
                                    sent = groupReceived;
                                    //}

                                    procedureData.firmwareDownloadData.downloadedSegments = (int)ackResult.wLastSegmReceived;
                                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Percentuale di avanzamento: {1:0.0}%",
                                        anagrafica.CODUTE,
                                        ((float)procedureData.firmwareDownloadData.downloadedSegments /
                                        (float)procedureData.firmwareDownloadData.totalSegments) * (float)100),
                                        LoggerLevel.Debug, LoggerTypes.TextFile);
                                }
                            }
                            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Nack al CTR_DownloadPacket di fine gruppo; procedura di download abortita", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                break; //Esco dal while, non faccio nemmeno un secondo tentativo
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack al CTR_DownloadPacket di fine gruppo; procedura di download abortita", anagrafica.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                                break; //Esco dal while, non faccio nemmeno un secondo tentativo
                            }
                        }
                        else
                        {
                            //qui non devo mettere procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                            //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;
                            executeResult = protocol.mapReceiveError(nRx);
                            break;
                        }
                        if (sent == false)
                        {
                            numAttempts++;

                            if (numAttempts == maxNumAttempts)
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Download del gruppo fallito. Interrompo il download.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                            else
                            {
                                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Alcuni segmenti non ricevuti. Tento un nuovo invio.", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Per un errore di tipo {1} non avvio il download del gruppo.",
                        anagrafica.CODUTE, executeResult), LoggerLevel.Information, LoggerTypes.TextFile);
                }
            }
            finally
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Fine metodo", anagrafica.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
            return sent;
        }

        //Metodo per inviare il comando F_PDL dopo il download. Necessario solo per i domestici (Classe A2 CAP AA2)
        protected void sendFPDLCommand(byte byChannel, byte[] passw, StrategyResult sr, byte[] identify, byte[] Key, byte[] MAC, ref bool commandExecuted)
        {
            commandExecuted = true;
            CTRV8Q_ExecuteData reqData = prepareFPDLPacket(passw, identify, Key, MAC);
            StatoComando esito = StatoComando.Ok;
            executeResult = SendWriteExecutePacket(CTRFunction.ExecuteV8, reqData, byChannel, sr.CODUTE, out esito);
            procedureData.firmwareDownloadData.mcr.Esito = esito;
        }

        protected void sendFirmwareDownloadReset(Action<CtrPacket, bool, CTRBaseProtocol> sendPacket)
        {
            CTR_DownloadData_TC initializationData = new CTR_DownloadData_TC();
            DateTime now = DateTime.Now;
            initializationData.setByDVElementAtIndex((byte)(now.Year - 2000), 0);
            initializationData.setByDVElementAtIndex((byte)now.Month, 1);
            initializationData.setByDVElementAtIndex((byte)now.Day, 2);
            initializationData.byWDB = GetNextSessionWriteDataBlock();
            CtrPacket pckD = protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, initializationData);
            sendPacket(pckD, false, protocol);
        }

        #endregion


        #region Funzioni per l'uso del palmare

        public override bool GetChangeBatteriesInfo(byte[] passw, StrategyResult sr)
        {
            bool bResultFilled = false;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.SostituzioneBatterie }, 0, passw, sr, ref bResultFilled, false);
            if (bResultFilled)
            {   //Se la funzione ha avuto successo ma per strani motivi i campi sono vuoti provvedo a mettere dei valori plausibili
                //Ad es. succede con Elster
                //if (sr.InternalInfo == null)              <-- Già inizializzata nel costruttore della StrategyResult
                //    sr.InternalInfo = new ExtraInfo();
                if (sr.InternalInfo.InfoSostituzioneBatteria == null)
                {
                    sr.InternalInfo.InfoSostituzioneBatteria = new InfoSostituzioneBatterie[4];
                    for (int i = 0; i < sr.InternalInfo.InfoSostituzioneBatteria.Length; ++i)
                    {
                        sr.InternalInfo.InfoSostituzioneBatteria[i] = new InfoSostituzioneBatterie(15, 15);
                    }
                }
            }
            return bResultFilled;
        }
        protected override bool SetChangeBatteriesInfo(byte[] passw, StrategyResult sr, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            InfoSostituzioneBatterie[] gruppoBatterie = sr.InternalInfo.InfoSostituzioneBatteria;
            string sParametri = string.Empty;
            for (int i = 0; i < 4; ++i)
                sParametri += ";" + gruppoBatterie[i].uNumero.ToString() + ";" + gruppoBatterie[i].uTipo.ToString();
            return SendCTRcommand(passw, CTRObj.SostituzioneBatterie, sParametri.Substring(1), sendPacket, receivePacket);
        }
        protected override bool SetWakeUpWindow(byte[] passw, StrategyResult sr)
        {
            StrategyWindow sw = sr.ConfigurazioneCorrente.WakeUpConfiguration;
            string sParametri = string.Empty;
            sParametri = sw.DON.ToString() +
                   ";" + sw.DOFF.ToString() +
                   ";" + sw.ODAY +
                   ";" + "00011000" +
                   ";" + "SW" +
                   ";" + (sw.TimeON / 60).ToString() +
                   ";" + (sw.TimeON % 60).ToString() +
                   ";" + (sw.TimeOFF / 60).ToString() +
                   ";" + (sw.TimeOFF % 60).ToString() +
                   ";" + (sw.HTimeON / 60).ToString() +
                   ";" + (sw.HTimeON % 60).ToString() +
                   ";" + (sw.HTimeOFF / 60).ToString() +
                   ";" + (sw.HTimeOFF % 60).ToString();
            //sParametri = "65535;0;01111111111111111111111111111111;00011000;SW;0;0;255;255;0;0;255;255";
            return SendCTRcommand(passw, CTRObj.WakeUp, sParametri, null, null);
        }
        #endregion

        public override void ParseAnswer(CtrPacket answPack, StrategyResult sr)
        {
            bool tmCheck = false;
            CTRObj[] objectsToQuery = null; //if tmCheck, objectsToQuery is not useful
            int index = 0;
            bool bResultFilled = false;
            bool toBreak = false;
            ParseAnswer(answPack, sr, tmCheck, objectsToQuery, index, ref bResultFilled, ref toBreak);
        }

        private void ParseAnswer(CtrPacket answPack, StrategyResult sr, bool tmCheck, CTRObj[] objectsToQuery, int index, ref bool bResultFilled, ref bool toBreak)
        {
            toBreak = false;
            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.Register);
            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                if (!BaseDataMan.EstraiDati(answPack, sr))
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati fallita", sr.CODUTE), LoggerLevel.Warning, LoggerTypes.TextFile);
                }
                else
                {
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} Estrazione dati riuscita", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
                    if (tmCheck)
                    {
                        registerMeasureAcquired(anagrafica.CODUTE, objectsToQuery[index], DateTime.Today);
                    }
                }

                // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                bResultFilled = true;
            }
            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
            {
                AckNackPacket nackPkt = new AckNackPacket(answPack);
                if (nackPkt.AckNackCode == CTRAckNackCode.AccDen)
                {
                    //Password errata
                    executeResult = CommunicationResult.WrongPassword;
                    toBreak = true;
                }
            }
            else
            {
                LoggerManager.GetInstance().Write(string.Format("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE), LoggerLevel.Debug, LoggerTypes.TextFile);
            }
        }

        public override void ParseTableTraceCAnyAux(CtrPacket answPack, StrategyResult sr)
        {
            ushort numbOfConsecutiveNacks = 0;
            int numberOfTraceRequested = 0;
            bool bResultFilled = false;
            bool toBreak = false;
            ParseTableTraceCAnyAux(answPack, sr, ref numbOfConsecutiveNacks, ref numberOfTraceRequested, ref bResultFilled, null, null, ref toBreak);
        }

        private void ParseTableTraceCAnyAux(CtrPacket answPack, StrategyResult sr, ref ushort numbOfConsecutiveNacks, ref int numberOfTraceRequested, ref bool bResultFilled,
            Action actionTraceMeasure, Action actionNullValidityTrace,
            ref bool toBreak)
        {
            toBreak = false;
            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AnswerV8, CTRStruct.TraceC);
            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
            {
                if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
                {
                    //E' la prima risposta dopo un certo numero di NACK iniziali.
                    LoggerManager.GetInstance().Write(string.Format("PDR:{0} E' la prima risposta dopo {1} NACK iniziali", sr.CODUTE, numbOfConsecutiveNacks), LoggerLevel.Debug, LoggerTypes.TextFile);
                    ((CTR_DataManager)BaseDataMan).addNullValidityTracesToSr(sr);
                }

                //Incremento il contatore solo se ricevo ANSWER
                numberOfTraceRequested++;

                //Azzero il numero dei NACK consecutivi
                numbOfConsecutiveNacks = 0;

                LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                if (!BaseDataMan.EstraiDati(answPack, sr))
                {
                    LoggerManager.Warn("PDR:{0} Estrazione dati fallita", sr.CODUTE);
                }
                else
                {
                    LoggerManager.Debug("PDR:{0} Estrazione dati riuscita", sr.CODUTE);
                    //Questo metodo qui non fa niente. Serve soltanto in IGS per richiedere il TotVmeG per sostituire il valore sbagliato che arriva con le traces PH
                    //////AskForMissingTotalizers(categoryIDs[index], byChannel, passw, when, sr);
                }

                // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                bResultFilled = true;
                if (actionTraceMeasure != null)
                    actionTraceMeasure();
            }
            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
            {
                LoggerManager.Debug("PDR:{0} Ricevuto pacchetto NACK", sr.CODUTE);
                AckNackPacket nackPkt = new AckNackPacket(answPack);

                //Incremento il numero dei NACK consecutivi
                numbOfConsecutiveNacks++;
                sr.risposteNackAlleTrace++;
                if (nackPkt.AckNackCode == CTRAckNackCode.AccDen)
                {
                    //Password errata
                    executeResult = CommunicationResult.WrongPassword;
                    toBreak = true;
                    return;
                }

                if ((!protocol.isATemporaryNack(nackPkt.AckNackCode)) && (!customExceptionCondition(nackPkt.AckNackCode)))
                {
                    if (actionNullValidityTrace != null)
                        actionNullValidityTrace();
                    if (actionTraceMeasure != null)
                        actionTraceMeasure();
                }
            }
            else
            {
                LoggerManager.Debug("PDR:{0} Ricevuto pacchetto non atteso", sr.CODUTE);
            }
        }

        public CtrPacket GetCambioBatteriePacket(byte channel, InfoSostituzioneBatterie[] infoBattery, byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = prepareF_SOSBATPacket(infoBattery, passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        internal CtrPacket GetSostSensPacket(int v, byte[] user0Password)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(user0Password, CTRObj.FiotecFSostSens);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, reqData);
        }

        protected CTRV8Q_ExecuteData prepareF_SOSBATPacket(InfoSostituzioneBatterie[] infoBattery, byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SostituzioneBatterie);
            int byteCounter = 0;
            foreach (InfoSostituzioneBatterie infoB in infoBattery)
            {
                uint battByteValue = (infoB.uTipo << 4) + infoB.uNumero;
                reqData.setByFDataElementAtIndex((byte)battByteValue, byteCounter);
                byteCounter++;
            }
            return reqData;
        }

        internal override CtrPacket GetDisattivaSigilloPacket(IDeviceModel model, Sigilli sigillo)
        {
            CTRV8Q_ExecuteData reqData = prepareFDSIGPacket(model.User0Password, sigillo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, reqData);
        }

        internal override CtrPacket GetAttivaSigilloPacket(IDeviceModel model, Sigilli sigillo)
        {
            CTRV8Q_ExecuteData reqData = prepareFASIGPacket(model.User0Password, sigillo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, reqData);
        }

        protected new virtual CtrPacket GetSetClockPacket(byte[] passw, ClockValue currentDeviceClock)
        {
            return null;
            // DA VERIFICARE OCCORRE LEGGERE L'ORA PER POTER IMPOSTARE IL FUSO ORARIO 
            //CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.AttivaSigilli);
            //reqData.setByFDataElementAtIndex((byte)sigillo, 0);
            //return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        protected CTRV8Q_ExecuteData PrepareFRCEPacket(byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.ResetCodaEventi);
            reqData.setByFDataElementAtIndex(255, 0);
            reqData.setByFDataElementAtIndex(255, 1);
            return reqData;
        }

        public CtrPacket GetResetNumeroEventiMetrologiciPacket(byte channel, byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = PrepareFRCEPacket(passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        public override CtrPacket GetSendConfigurationStatusPacket(byte channel, byte[] passw, ConfigurationChange modo)
        {
            CTRV8Q_ExecuteData reqData = prepareFSMODPacket(passw, modo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        protected CTRV8Q_ExecuteData PrepareFCALLPacket(byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.ForceCall);
            reqData.setByFDataElementAtIndex(1, 0);
            reqData.setByFDataElementAtIndex(2, 1);
            return reqData;
        }

        public CtrPacket GetChiamataAlSacPacket(byte channel, byte[] passw)
        {
            CTRV8Q_ExecuteData reqData = PrepareFCALLPacket(passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        public override void PerformFirmwareUpdate(string firmwareFullName, byte[] passw, StrategyResult sr,
        Action<CtrPacket, bool, CTRBaseProtocol> sendPacketShortFrame,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacketLongFrame,
            Func<byte[]> receivePacket)
        {
            bool isResultFilled = false;
            byte[] password = passw;
            AskForCategoryRegisterAnyAux(new CTRObj[] { CTRObj.AllPa }, 0, password, sr, ref isResultFilled, false, sendPacketShortFrame, receivePacket);

            string firmwareInfo = firmwareFullName;
            List<StrategyCommand> strategyCommands = new List<StrategyCommand>();
            StrategyCommand myComm = new StrategyCommand();
            myComm.Command = CommandName.Download;
            myComm.Key = string.Empty; ;
            myComm.Ticket = Guid.NewGuid();
            myComm.DataRichiesta = DateTime.Now;
            myComm.Value = firmwareInfo;
            strategyCommands.Add(myComm);

            GroupAndSendProcedureCommands(0, password, sr, strategyCommands, BaseStrategy.CommandQueue.Inbox, sendPacketShortFrame, sendPacketLongFrame, receivePacket);
        }

        public override CtrPacket BuildIdentificationPacket(byte[] puk)
        {
            CTRV8IdentifData idData = new CTRV8IdentifData();
            idData.bySACTerm = (byte)(CTRSACTermFlag.SAC);
            idData.wSTId = UintHelper.SwapUshort(0);
            idData.byPUK_S = puk;

            CtrPacket packet = CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 0, idData);
            return packet;
        }

        public override CtrPacket BuildAuthenticationPacket(byte[] puk, byte[] KEY_GARANTE, CTRV2IdentifAnsw identifAnsw)
        {
            throw new NotImplementedException();
        }

        protected CtrPacket CreateCtrPacket(uint address, byte byProfi, byte byChan, GeneralPacket genPkt)
        {
            CtrPacket packet = new CtrPacket(address, byProfi, byChan, genPkt.structToByteArray());
            Type dataType = genPkt.GetType();
            //LoggerManager.GetInstance().Write(string.Format("Data type is {0}", dataType.ToString()), LoggerLevel.Debug, LoggerType.TextFile);

            if (dataType == typeof(CTRV8IdentifData))
            {
                packet.byFunct = (byte)(CTRFunction.IdentifV8);
                packet.byStruct = (byte)(CTRStruct.Identif);
            }
            if (dataType == typeof(CTRQ_RegisterData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.Register);
            }
            if (dataType == typeof(CTRQ_WriteRegisterData))
            {
                packet.byFunct = (byte)(CTRFunction.WriteV8);
                packet.byStruct = (byte)(CTRStruct.Register);
            }
            if (dataType == typeof(CTRQ_TraceData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.Trace);
            }
            if (dataType == typeof(CTRQ_TraceCData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.TraceC);
            }
            if (dataType == typeof(CTRQ_TableData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
            }
            if (dataType == typeof(CTRQ_ArrayEventData))
            {
                packet.byFunct = (byte)(CTRFunction.QueryV8);
                packet.byStruct = (byte)(CTRStruct.ArrayEV);
            }
            if (dataType == typeof(CTRV8Q_ExecuteData))
            {
                packet.byFunct = (byte)(CTRFunction.ExecuteV8);
                packet.byStruct = (byte)(CTRStruct.None);
            }
            //if(dataType == typeof(CTRQ_ExecuteData))
            if (dataType == typeof(CTR_DownloadData_TC))
            {
                packet.byFunct = (byte)(CTRFunction.DownloadV8);
                packet.byStruct = (byte)(CTRStruct.None);
            }
            if (dataType == typeof(CTR_DownloadData_TL))
            {
                packet.byFunct = (byte)(CTRFunction.DownloadV8);
                packet.byStruct = (byte)(CTRStruct.None);
            }

            return packet;
        }

        public override CtrPacket BuildGetRegisterPacket(CTRObj objId, byte profile, byte channel, byte[] passw)
        {
            CTRQ_RegisterData reqData = new CTRQ_RegisterData();
            reqData.byPASSW = passw;
            reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
            reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)objId), 0);
            reqData.byNObjs = 1;
            CtrPacket pckQR = CreateCtrPacket(CTRBaseProtocol.broadcastAddress, profile, channel, reqData);
            return pckQR;
        }

        public override List<CtrPacket> GetTableTraceCAnyAuxPackets(CTRObj objId, byte profile, byte byChannel, byte[] passw, byte byPeriod)
        {
            List<CtrPacket> packets = new List<CtrPacket>();

            int numberOfTraceRequested = 0;
            bool executeQuery = false;
            DateTime when = DateTime.Today.AddDays(-TraceMeasures.MaxDaysStored - 1);

            if (executeResult == CommunicationResult.OK)
            {
                bool firstQuery = true;
                //Qui si chiedono le traceC: period puo' essere 1,2,3
                for (numberOfTraceRequested = 0; numberOfTraceRequested <= IndicativeNumberOfTraceRequests;)
                {
                    if (executeResult == CommunicationResult.OK)
                    {
                        string stringaLog = string.Empty; //Serve solo per il log
                        computeNewTraceCQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery);

                        if (!executeQuery)
                        {
                            break;
                        }

                        CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)objId);
                        if (objProps == null)
                        {
                            continue;
                        }

                        //Incremento il contatore solo se ricevo ACK o ANSWER
                        //numberOfTraceRequested++;

                        CTRQ_TraceCData reqData = fillCTRTraceCDataPkt(objId, passw, byPeriod, when);
                        CtrPacket pckTC = CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData);
                        packets.Add(pckTC);

                        if (when.Year == DateTime.Today.Year && when.DayOfYear == DateTime.Today.DayOfYear)
                            break;
                    }
                }
            }

            return packets;
        }
    }
}
