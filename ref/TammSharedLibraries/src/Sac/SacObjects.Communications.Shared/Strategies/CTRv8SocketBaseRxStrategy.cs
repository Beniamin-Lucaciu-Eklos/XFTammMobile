using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SocketBaseRxStrategy : CtrBaseStrategy
    {
        protected const ushort MAX_NUMBER_OF_EVENTS_IN_A_PDU = 6;
        public CtrV8CommandManager ctrV8CommandManager
        {
            get { return (CtrV8CommandManager)ctrCommandManager; }
            set { ctrCommandManager = value; }
        }

        protected CtrV8SocketProtocol ctrv8SocketProtocol { get { return (CtrV8SocketProtocol)ctrBaseProtocol; } }

        public CtrV8SocketBaseRxStrategy(CtrV8SocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            IndicativeNumberOfTraceRequests = 16;
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            SET_CLOCK_MODE = 0;
            AnswerFunction = CtrFunctions.ANSWER_V8;

            ctrV8CommandManager = new CtrV8CommandManager(protocol, anagrafica, commands, (CtrV8DataManager)BaseDataMan, IgnoreCondition);

            //Del CTRCommandManager
            ctrV8CommandManager.ExecuteGetValue = ExecuteGetValue;

            //Del CTRV8CommandManager
            ctrV8CommandManager.customPreprocessCommands = CustomPreprocessCommands;
            ctrV8CommandManager.ChooseSeal = ChooseSeal;
            ctrV8CommandManager.SendFirmware = SendFirmware;
            ctrV8CommandManager.sendFirmwareDownloadReset = SendFirmwareDownloadReset;
            ctrV8CommandManager.SendWriteExecutePacket = SendWriteExecutePacket;
        }

        #region Fill CTR Packets

        protected override GeneralPacket FillCtrTraceCDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CtrTraceCData reqData = new CtrTraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPeriod = byPeriod;
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = byPeriod == 3 ? (byte)0 : (byte)when.Day;
            return reqData;
        }

        protected override GeneralPacket FillCtrTraceDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CtrTraceData reqData = new CtrTraceData();
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPASSW = passw;
            reqData.byPeriod = byPeriod;

            switch (byPeriod)
            {
                case (byte)TracePeriod.period15min:
                case (byte)TracePeriod.period1h:
                    //ogni quarto d'ora del giorno a partire dal quarto d'ora specificato
                    //ogni ora del giorno a partire dall'ora specificata
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = (byte)when.Day;
                    reqData.byDataStartHQ = 0xFF; //tutti
                    reqData.byCountQ = 0;  //Non viene considerato
                    break;

                case (byte)TracePeriod.period1g:
                    //ogni giorno del mese a partire dal giorno specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = 0xFF; //Tutti
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.period1m:
                    //ogni mese dell'anno a partire dal mese specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = 0xFF; //Tutti
                    reqData.byDataStartG = 0;
                    reqData.byDataStartHQ = 0;
                    reqData.byCountQ = 0;
                    break;

                case (byte)TracePeriod.period1y:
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

        protected override GeneralPacket FillCtrQueryRegisterPacket(byte[] passw)
        {
            CtrRegisterData reqData = new CtrRegisterData();
            reqData.byPASSW = passw;
            reqData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
            return reqData;
        }

        protected override void CompleteCtrQueryRegisterPacket(GeneralPacket reqData, ushort value, ref byte indexInWIdObjArray)
        {
            (reqData as CtrRegisterData).SetWIdObjElementAtIndex(value, indexInWIdObjArray++);
            (reqData as CtrRegisterData).byNObjs = indexInWIdObjArray;
        }

        #endregion Fill CTR Packets


        #region Missing totalizers

        protected virtual void PerformAskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            //Questo metodo codifica il comportamento da tenere nella maggior parte dei casi in cui si devono recuperare i totalizzatori. 
            //In alcune strategie i totalizzatori che arrivano nelle trace non vanno bene, e vengono richiesti a parte.
            //Tra queste strategie molte di esse devono assumere lo stesso comportamento ed è per questo che metto questo metodo nella 
            //strategia base.

            CtrObj totalizer;
            bool found = CtrObjsInfo.GetTotForTraceOf(grandezza, out totalizer);
            if (!found)
            {
                return;
            }

            //Questo metodo funziona solo se si richiedono dei totalizzatori giornalieri.
            //Se il totalizzatore che devo chiedere non è giornaliero allora esco e non faccio le richieste.
            if (!totalizer.ToString().EndsWith("_g"))
            {
                return;
            }

            OutType totalizerOt = CtrObjsInfo.GetObjProps(totalizer).destNameCode;

            //Attenzione!! il metodo funziona solo per trace giornaliere
            if (anagrafica.Parameters.IsMeasurePresent(totalizerOt, when))
                return;

            AskForTotalizer(totalizer, byChannel, passw, when, sr);
        }

        protected void AskForTotalizer(CtrObj totObj, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            //Attenzione!! I totalizzatori devono esser chiesti con delle trace_C. 
            //Ho visto che nel PicoElcor se li chiedo con delle trace ottengo dei valori shiftati.
            //Negli MX3000 sono shiftati anche se li chiedo con le trace_C.
            if (when >= DateTime.Today)
            {
                when = DateTime.Today.AddDays(-1); //Il totalizzatore di oggi non si è ancora chiuso
            }
            CtrTraceCData reqData = new CtrTraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)totObj);
            reqData.byPeriod = 2;
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = (byte)when.Day;

            CtrPacket pckTC = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);
            ctrBaseProtocol.PackSend(pckTC, true);

            // attende il pacchetto di Answer Trace e lo interpreta
            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER_V8, CtrStructs.TRACE_C);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    CtrObjProps objProps = CtrObjsInfo.GetObjProps(totObj);
                    LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto di tipo Answer");
                    if (EstraiDatiAndMeasureAcquireTrace(answPack, sr))
                        LoggerManager.Debug($"ID {sr.IDTLT} Estrazione dati riuscita");
                    else
                        LoggerManager.Warn($"ID {sr.IDTLT} Estrazione dati fallita");
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto non di tipo Answer!");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }
        }

        #endregion Missing totalizers



        //Questo va lasciato nelle classi specializzate perche' i vari produttori  assumono comportamenti diversi
        public override bool SetClock(byte[] passw, ClockValue currentDeviceClock)
        {
            bool result = false;
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFsyncPacket(passw, currentDeviceClock, SET_CLOCK_MODE);
                executeResult = SendWriteExecutePacket(reqData, 0).CommunicRes;
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    syncroClockSent = true;
                    result = true;
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }

            return result;
        }

        public override void SendConfigurationStatus(byte byChannel, byte[] passw, CtrConfigurationChange modo)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFsmodPacket(passw, modo);
                executeResult = SendWriteExecutePacket(reqData, 0).CommunicRes;
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected void AskForTables(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrStructs[] tableStructures = new CtrStructs[] { CtrStructs.TABLE_DEC };//{ CTRStructs.TABLE_DE0, CTRStructs.TABLE_DEC };
                foreach (CtrStructs tableStructure in tableStructures)
                {
                    if (executeResult == MeterCommunicationResult.OK_OK)
                    {
                        AskForTable(byChannel, passw, tableStructure, sr, ref bResultFilled);
                    }
                    else
                    {
                        break;
                    }
                }
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        public override void AskForTable(byte byChannel, byte[] passw, CtrStructs tableStructure, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //qui uso CtrTableData di 128 bytes perchè dentro il CtrV8SocketProtocol.packSend uso CtrDataPacket che ha un packetData di 128 bytes.
                CtrTableData reqTableData = new CtrTableData();
                reqTableData.byPASSW = passw;

                CtrPacket pckQTable = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqTableData);
                pckQTable.ByStruct = (byte)tableStructure;
                ctrBaseProtocol.PackSend(pckQTable, true);

                // attende il pacchetto di Answer Table e lo interpreta
                CtrPacket answPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER_V8, CtrStructs.S_IGNORE);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto di tipo Answer");
                        if (!EstraiDati(answPack, sr))
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT}  Estrazione dati fallita");
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} Estrazione dati riuscita");
                        }
                        // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                        bResultFilled = true;
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto non di tipo Answer");
                    }
                }
                else
                {
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected void AskForABlockOfEvents(ushort indexQ, byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled, out ushort firstSeenID, out ushort lastSeenID, out ushort indexA, out ushort sizeCoda)
        {
            firstSeenID = lastSeenID = 0;
            indexA = sizeCoda = 0;

            int initialEventCount = sr.Events.Count;
            LoggerManager.Debug($"ID {sr.IDTLT} indexQ: {indexQ}");

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrArrayEventData reqData = new CtrArrayEventData();
                reqData.byPASSW = passw;
                reqData.wIndexQ = UintHelper.SwapUshort(indexQ);
                LoggerManager.Debug($"ID {sr.IDTLT} Richiesta array di eventi: IndexQ: {indexQ}");

                CtrPacket pckAE = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);
                ctrBaseProtocol.PackSend(pckAE, true);

                CtrPacket answPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER_V8, CtrStructs.ARRAY_EV);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto di tipo Answer");
                        if (EstraiDati(answPack, sr))
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} Estrazione dati riuscita");
                            // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                            bResultFilled = true;
                            if (sr.Events.Count > initialEventCount)
                            {
                                firstSeenID = (ushort)sr.Events[initialEventCount].ProgressivoEvento;
                                //TODO: il lastSeenID deve essere è il progressivo dell'ultimo evento estratto.
                                //Suppongo che sia l'ultimo evento aggionto alla lista. Fino ad ora ha sempre funzionato ma 
                                //in effetti è un po' debole. Si potrebbe usare il progressivo più alto tra quelli estratti,
                                //le due cose dovrebbero coincidere. Per adesso lascio così ma potrei usare istruzione
                                //commentata qui sotto.
                                //lastSeenID = (ushort)(sr.Events.Max(me => me.ProgressivoEvento));
                                lastSeenID = (ushort)sr.Events.Last().ProgressivoEvento;
                            }
                            //Non posso usare la using perchè CtrArrayEventAnsw non implementa IDisposable
                            CtrArrayEventAnsw tmp = new CtrArrayEventAnsw(answPack.PacketData);
                            {
                                indexA = (ushort)System.Net.IPAddress.NetworkToHostOrder((short)tmp.wIndexA);
                                sizeCoda = (ushort)System.Net.IPAddress.NetworkToHostOrder((short)tmp.wNEM);
                            }
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} Estrazione dati fallita");
                        }
                    }
                    else
                    {
                        bResultFilled = false;
                        lastSeenID = 0;
                        LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto non di tipo Answer");
                    }
                }
                else
                {
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        //A differenza di quanto avviene nel CTRV2 dove il NEM può essere ricavato dalla risposta alla autenticazione,
        //nel CTRV8 si deve sempre fare la richiesta con indexQ == 0. A questa richiesta il meter risponde con i 7 
        //eventi più recenti. Da qui ricavo il limite superiore degli eventi da chiedere e comincio a chiedere gli eventi
        //dal più vecchio su su fino a tale limite superiore.
        //Questo algoritmo presenta due problemi: 
        //1) Se, dopo aver ricevuto la risposta al primo pacchetto, contenente i 7 eventi più recenti, la comunicazione si
        //   interrompe allora nella StrategyResult ho ottenuto una lista di eventi contigui, ma si creano comunque dei buchi
        //   nello scaricamento degli eventi del meter.
        //2) Se, quando comincio a chiedere gli eventi dal più vecchio al più recente, la comunicazione si interrompe prima di
        //   ricongiungermi ai 7 eventi più recenti letti col primo pacchetto, nella StrategyResult viene immagazzinata una 
        //   lista di eventi non contigui e si crea un buco negli eventi immagazzinati della StrategyResult.
        //Dobbiamo anche ipotizzare il caso (visto in un CPL) in cui il buco non sia causato dalla interruzione della
        //comunicazione, ma dal fatto che il meter stesso ha perso uno o più eventi e non è più in grado di inviarlo.
        //In tal caso non possiamo cancellare tutti gli eventi letti oltre il buco, altrimenti finiremmo per leggerli a tutte
        //le chiamate e non salvarli mai.
        //Tutti questi casi vengono affrontati e risolti nel metodo trimEvents della strategia e non più nel datamanager.
        public override void AskForEvents(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            sr.Bookmark = BookMarks.Events;
            bool maxNumOfEventQueryReached = false;
            try
            {
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    ushort lastKnownEventID = (ushort)codeves.GetLastKnown(LogSource.standard);

                    ushort sizeCodaEventi, indexA;
                    uint lastAvailableEventID;
                    ushort wDummyID;

                    ushort wNewestID;
                    //Prima interrogazione per conoscere l'Index dell'evento più recente. Alcuni dispositivi memorizzano gli eventi in ordine inverso!!
                    ((CtrDataManager)BaseDataMan).IsFirstPacketEvent = true;
                    AskForABlockOfEvents(0, byChannel, passw, sr, ref bResultFilled, out wNewestID, out wDummyID, out indexA, out sizeCodaEventi);
                    ((CtrDataManager)BaseDataMan).IsFirstPacketEvent = false;

                    if (!bResultFilled)
                        return;
                    lastAvailableEventID = wNewestID;
                    sr.InternalInfo.wNumberOfEventsInQueue = sizeCodaEventi;

                    LoggerManager.Info($"ID {sr.IDTLT} - UltimoIDEventoConosciuto:{lastKnownEventID}, UltimoIDEventoDisponibile:{lastAvailableEventID}, Eventi in coda:{sizeCodaEventi}");
                    if (lastAvailableEventID == lastKnownEventID) //Non ci sono nuovi eventi da leggere
                        return;
                    if (lastAvailableEventID < lastKnownEventID)
                    {
                        //Questo è un caso complicato: stando alla specifica si dovrebbe presentare solo in caso di overflow del campo ID
                        //dell'evento o in caso di reset apparato.
                        //Già così sarebbe difficile capire quando è overflow e quando è reset per gestire le due cose in maniera diversa.
                        //In realtà questa condizione si presenta anche in caso di reset della coda di eventi (in tal caso l'id non dovrebbe
                        //venire azzerato, ma abbiamo visto che almeno IGS e Tecnosystem lo azzerano), oppure in caso di sostituzione del
                        //misuratore.
                        //Quindi abbiamo quattro casi:
                        //1) Overflow  2) Reset apparato 3) Reset coda eventi 4) Sostituzione misuratore.
                        //Potrei riconoscere l'overflow dal fatto che il LastKnownEventId sia molto alto, prossimo, o meglio ancora
                        //uguale alla dimensione del buffer. 
                        //In caso di  Overflow, Reset apparato, Reset coda eventi devo ripartire da 0, ma nel caso di sostituzione del misuratore?
                        //Spero che questo caso non si presenti, nel senso che al momento della sostituzione del misuratore venga aggiornato
                        //sul db anche il codeve. Altrimenti il rischio è quello di leggere eventi vecchi, relativi a quando il meter era
                        //assegnato ad un'altra utenza.

                        //Non serve impostare qui il laskKnownCodeve a 0 perchè, nel metodo trimEvents, che viene chiamato nella clausola
                        //finally di questo metodo, il laskKnownCodeve viene impostato con il massimo progressivo degli eventi letti.
                        //codeves.SetLastKnown(LogSource.standard, 0);
                        //Imposto il LastKnowneventID a 0
                        lastKnownEventID = 0;
                    }

                    if (lastAvailableEventID - lastKnownEventID > MAX_NUMBER_OF_EVENTS_IN_A_PDU)  //verifica per accertarsi se occorra fare altre richieste
                    {
                        //Verifica introdotta per accertare che qualcun altro non abbia effettuato un RESET EVENTI quando alcuni eventi non erano ancora stati acquisiti
                        if (lastAvailableEventID - lastKnownEventID > sizeCodaEventi)
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} - ATTENZIONE {lastAvailableEventID - lastKnownEventID - sizeCodaEventi} eventi non sono più disponibili!");
                            //In questo caso deve essere recuperato almeno il possibile
                            lastKnownEventID = (ushort)(lastAvailableEventID - sizeCodaEventi);
                        }
                        //Calcolo IndexQ per andare a richiedere gli eventi più vecchi non ancora letti, per poi procedere fino al più recente
                        //I valore di Index iniziale, finale e lo step variano a seconda dell'ordine di memorizzazione degli eventi
                        ushort wFirstIndexToRequest, wLastIndexToRequest;
                        int step;
                        //l'ordine di memorizzazione degli eventi viene riconosciuto dal valore di IndexA restituito dalla richiesta con IndexQ = 0
                        if (indexA <= MAX_NUMBER_OF_EVENTS_IN_A_PDU) //Ordine inverso (Elster e altri)
                        {
                            wFirstIndexToRequest = (ushort)(lastAvailableEventID - lastKnownEventID - MAX_NUMBER_OF_EVENTS_IN_A_PDU);   //START
                            wLastIndexToRequest = 1; //Valore minimo che potrebbe essere richiesto per arrivare a leggere l'evento di Indice 7 
                            step = -MAX_NUMBER_OF_EVENTS_IN_A_PDU;  //L'ID più vecchio ha indice maggiore e noi vogliamo dal più vecchio al meno vecchio
                        }
                        else  //Ordine diretto (Tecnosystem Group)
                        {
                            wFirstIndexToRequest = (ushort)(lastKnownEventID + MAX_NUMBER_OF_EVENTS_IN_A_PDU - (lastAvailableEventID - indexA));   //START // (lastAvailableEventID - indexA) serve nel caso il reset introduca un offset tra indice e ID
                            wLastIndexToRequest = indexA; //Gli eventuali rimanenti sono già stati letti con la prima AskForABlockOFEvents
                            step = MAX_NUMBER_OF_EVENTS_IN_A_PDU;  //L'ID più vecchio ha indice minore e noi vogliamo dal più vecchio al meno vecchio
                        }
                        LoggerManager.Debug($"ID {sr.IDTLT} - Ciclo letture da indice {wFirstIndexToRequest} a indice {wLastIndexToRequest} con passo {step}");
                        ushort wDummy2ID;
                        int iIndexQ = wFirstIndexToRequest;
                        int queryIndex = 0;
                        for (queryIndex = 0; queryIndex < MAX_NUMBER_OF_EVENTS_QUERIES; ++queryIndex)//Limitazione generica per evitare troppe letture 
                        {
                            AskForABlockOfEvents((ushort)iIndexQ, byChannel, passw, sr, ref bResultFilled, out wDummyID, out wDummy2ID, out indexA, out sizeCodaEventi);
                            LoggerManager.Debug($"ID {sr.IDTLT} - Letti gli eventi da ID {wDummyID} a ID {wDummy2ID} (index = {indexA})");
                            iIndexQ = iIndexQ + step;

                            //Se ci sono errori di comunicazione o se ho letto tutto mi fermo
                            if ((executeResult != MeterCommunicationResult.OK_OK) ||
                                (iIndexQ * Math.Sign(step) > wLastIndexToRequest * Math.Sign(step)))
                                break;
                        }
                        maxNumOfEventQueryReached = queryIndex == MAX_NUMBER_OF_EVENTS_QUERIES;
                        if (maxNumOfEventQueryReached)
                            LoggerManager.Debug($"ID {sr.IDTLT} maximum number {MAX_NUMBER_OF_EVENTS_QUERIES} of event queries reached");
                    }
                }
                else
                {
                    LoggerManager.Info($"ID {sr.IDTLT} - Per un errore di tipo {executeResult} non eseguo il metodo.");
                }
            }
            catch (Exception)
            {
                LoggerManager.Error($"ID {sr.IDTLT}");
            }
            finally
            {
                TrimEvents(sr);
            }
        }


        protected virtual CtrV8ExecuteData PrepareFprintPacket(byte[] passw, string message)
        {
            CtrObj ctrObj = CtrObj.VisualizzaStampaMessaggio;
            string valueToSend = "0;255;10110100;10123123;" + message;
            byte[] value = mDataManager.FormatValue(ctrObj, valueToSend);
            if (value == null)
            {
                throw new ArgumentException($"Unsupported value type for object 0x{(ushort)ctrObj:X4}");
            }

            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFprintPacket(passw, value);
            reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.VisualizzaStampaMessaggio);
            reqData.SetFData(value);

            return (CtrV8ExecuteData)reqData;
        }

        protected virtual void CustomPreprocessCommands(byte byChannel, byte[] passw, IStrategyResult sr, List<StrategyCommand> commands)
        {
        }

        //Il metodo formatValveCommand per la gestione del comando di valvola per i CTR è nel
        //CTRV8_DataManager, quindi vale per tutti i meter CTR.
        //Questo perchè il comportamento è descritto nella appendice B al CTRV20 def 5-2013, quindi
        //è standard ed bene che sia nel DataManager base del protocollo CTRV8.
        //Per lo stesso motivo metto questo metodo nella CTRV8_Socket_Base_Rx_Strategy, anche se il
        //comando di valvola è presente solo per gli Zenner. Purtroppo così si introduce per tutte le
        //strategie, la esecuzione di un metodo che serve solo per i comandi di valvola.
        protected override bool IgnoreCondition(StrategyCommand command)
        {
            //Se non è un comando di valvola deve essere processato, quindi non devo
            //rimuoverlo e restituisco false
            if (command.Key != "11.2.0")
                return false;

            //Se è un comando di valvola, ma non ha 7 argomenti sicuramente deve essere
            //processato, quindi non devo rimuoverlo e restituisco false
            if (command.Value.Split(';').Length != 7)
                return false;

            //Se è un comando di valvola con 7 argomenti devo esaminate il 7mo argomento.
            //* Se il 7mo argomento è mal formattato il comando deve andare in KO, quindi 
            //   deve essere processato, quindi non devo rimuoverlo, quindi restituisco false
            //* Se il 7mo argomento è ben formattato, contiene una lista di date, se tra le
            //   date non c'è la data di oggi devo processare il comando quindi restituisco false
            //* Resta soltanto il caso in cui il comando è di valvola ha 7 argomenti, il 7mo
            //  argomento è ben formattato, è composto da una lista di date che contiene la data
            //  di oggi. In tal caso il comando non deve essere procesato e restituisco true.
            //  In questo modo il comando verrà ricaricato alla chiamata successiva
            try
            {
                //Se il 7mo argomento è ben formattato, è composto da n date. Se nessuna di esse 
                //corrisponde ad oggi il comando deve essere processato e devo restituire false
                if (command.Value.Split(';')[6].Split(',').All(t => SACUtils.UnpackDate(t) != DateTime.Today))
                    return false;
            }
            catch
            {
                //Se il 7mo argomento è mal formattato si deve restituire false.
                //Così facendo il comando viene processato, ci si accorge dell'errore, ed il
                //comando va in Ko.
                //Se restituissi true il comando verrebbe rimosso dalla lista dei comandi da processare,
                //non verrebbe processato e si ripresenterebbe alla chiamata successiva.
                return false;
            }

            //Resta soltanto il caso in cui il comando è di valvola ha 7 argomenti, il 7mo
            //argomento è ben formattato, è composto da una lista di date che contiene la data
            //di oggi. In tal caso il comando non deve essere procesato e restituisco true.
            //In questo modo il comando verrà ricaricato alla chiamata successiva
            return true;
        }

        //IL sigillo può essere sbliccato solo dal canale 0.
        //Pertanto è inutile passare canali diversi
        private bool DisattivaSigilloDownload(byte[] passw)
        {
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFdsigPacket(passw, Sigilli.SoftwareDownload);

            (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) sendResult = SendWriteExecutePacket(reqData, 0);
            executeResult = sendResult.CommunicRes;
            if ((sendResult.CommunicRes != MeterCommunicationResult.OK_OK) || (sendResult.PacketStatus != StatoPacchetto.Pacchetto_atteso))
                return false;
            return true;
        }

        //IL sigillo può essere sbliccato solo dal canale 0.
        //Pertanto è inutile passare canali diversi
        private void AttivaSigilloDownload(byte[] passw)
        {
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFasigPacket(passw, Sigilli.SoftwareDownload);
            executeResult = SendWriteExecutePacket(reqData, 0).CommunicRes;
        }


        protected virtual void GetPadl(ref PADL padl, byte channel, byte[] passw, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} richiesta del PADL");

            //Questo metodo puo' stare fuori dal controllo del timeout expired perche' lo stesso controllo c'e'
            //anche al suo interno. Anzi e' opportuno che sia fuori perche' al suo interno il timeout puo' scadere. 
            bool PADLReceived = GetPadlInfo(ref padl, channel, passw, sr);

            //Se PADLReceived e' false non avvio lo scaricamento.
            if (!PADLReceived)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} richiesta del PADL non e' andata a buon fine, non avvio il download");
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
        }

        protected virtual void CheckDwldStatusBeforeDwld(PADL padl, IStrategyResult sr)
        {
            object objA = padl.ident;
            object objB = ctrV8CommandManager.procedureData.firmwareDownloadData.identify;
            PerformCheckDwldStatusBeforeDwld(objA, objB, padl, sr);
        }


        protected void PerformCheckDwldStatusBeforeDwld(object objA, object objB, PADL padl, IStrategyResult sr)
        {
            ctrV8CommandManager.procedureData.firmwareDownloadData.canProceed = false;
            if (ctrV8CommandManager.cmdQueue == CommandQueue.Inbox)
            {
                //Se il comando viene dalla coda Inbox voglio interrompere lo scaricamento in corso e farne uno nuovo. 
                //Perciò procedo al download.
                ctrV8CommandManager.procedureData.firmwareDownloadData.canProceed = true;
                return;
            }

            //Qui il comando arriva dalla coda Running: riprendo un download lasciato in sospeso.
            //Se c'è un download in corso riprendo il download solo se l'identify era la stessa
            if ((padl.status == (byte)padlStatus.Downloading) && (IsSameFirmware(objA, objB)))
            {
                //Riprendo il download.
                ctrV8CommandManager.procedureData.firmwareDownloadData.canProceed = true;
                return;
            }

            //Il check non è OK se la versione firmware è la stessa allora il comando è fallito
            if ((padl.status == (byte)padlStatus.CheckNoOk) && (IsSameFirmware(objA, objB)))
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Check fallito, non faccio partire il download.");
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                return;
            }

            //Se c'è un check in corso non faccio partire il download
            //Se sto facendo il check dello stesso firmware di cui voglio riprendere lo scaricamento allora
            //vuol dire che il downloda dei pacchetti è terminato. non faccio partire il download
            if ((padl.status == (byte)padlStatus.Checking) && (IsSameFirmware(objA, objB)))
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Check in corso, non faccio partire il download.");
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                return;
            }

            //L'apparato va nello stato di "Not downloading" quando il firmware viene attivato.
            //L'attivazione del firmware riporta anche l'identify restituita dal PADL al valore 0.0.0.0
            //quindi se sono nello stato di NotDownloading non posso usare la identify per fare dei confronti 
            //e capire se sto terminando uno scaricamento del firmware o se ne sto iniziano uno nuovo.
            if (padl.status == (byte)padlStatus.NotDownloading)
            {
                //Se il comando viene dalla coda running e trova il meter nello stato "pulito" ossia senza nessuno
                //scaricamento in corso e con l'identify azzerata allora vuol dire che il download dei pacchetti era 
                //terminato nella chiamata precedente, ci si era fermati alla verifica del firmware e nel frattempo
                //il meter ha fatto anche quella. Non devo fare niente e dichiaro il comando eseguito.
                if (padl.ident.All(b => b == 0))
                {
                    //Attenzione. Se l'identify del firmware nel comando è 0.0.0.0 non posso sapere se l'apparato ha 
                    //effettivamente finito o se sta ancora facendo la verifica. In tal caso dovrei ricadere nel 
                    //caso sottostante in cui i due identify sono uguali. Non posso saperlo, pertanto gestisco quel caso qui.
                    LoggerManager.Debug($"ID {sr.IDTLT} Firmware già scaricato validato ed attivato.");
                    ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                    return;
                }

                //Se il comando viene dalla coda running e trova il meter nello stato Not Downloading ma l'identify 
                //non è ancora stata azzerata ed è uguale a quella del comando allora vuol dire che il download dei 
                //pacchetti era terminato nella chiamata precedente, ci si era fermati alla verifica del firmware e 
                //ancora il processo non è terminato.
                //I pacchetti comunque sono stati tutti scaricati e non posso fare altro. Dichiaro il comando eseguito.
                if (IsSameFirmware(objA, objB))
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} Firmware già scaricato.");
                    ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                    return;
                }
            }


            if ((padl.status == (byte)padlStatus.CheckOk) && (IsSameFirmware(objA, objB)))
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Firmware scaricato e validato ma non ancora attivato.");
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                return;
            }

            //Se il comando proviene dalla coda running ma l'identify è diverso da quello del comando c'è qualcosa che non va. 
            //Annullo il comando.
            LoggerManager.Warn("ID {0} Comando da coda Running: stato download: {1}. Identify del PADL: {2} Identify del comando: {3} annullo il comando.",
                sr.IDTLT,
                Enum.IsDefined(typeof(padlStatus), padl.status) ? ((padlStatus)padl.status).ToString() : padl.status.ToString(),
                StringByteHelper.ByteArrayToString(padl.ident), StringByteHelper.ByteArrayToString(ctrV8CommandManager.procedureData.firmwareDownloadData.identify));
            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Canceled; //Annullato o Ko?
        }

        private bool IsSameFirmware(byte[] identA, byte[] identB)
        {
            uint uiIdentA = UintHelper.ByteArrToUInt(identA, 0, 4);
            uint uiIdentB = UintHelper.ByteArrToUInt(identB, 0, 4);
            return uiIdentA == uiIdentB;
        }

        protected virtual bool IsSameFirmware(object objA, object objB)
        {
            return IsSameFirmware((byte[])objA, (byte[])objB);
        }

        //IL sigillo può essere sbliccato solo dal canale 0.
        //Pertanto è inutile passare canali diversi
        protected virtual void SbloccaSigilloDownload(byte[] passw, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Sblocco sigillo SoftwareDownload");

            //Qui è necesserio conoscere l'esito del comando di sblocco del sigillo perciò non posso usare la 
            //PerformExecuteStatementsForInitialization ma è necessario un metodo dedicato.
            bool sigilloSbloccato = DisattivaSigilloDownload(passw);
            if (sigilloSbloccato)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Lo sblocco sigillo SoftwareDownload è riuscito");
            }
            else
            {
                //La disattivazione del sigillo è fallita
                LoggerManager.Warn($"ID {sr.IDTLT} - Lo sblocco sigillo SoftwareDownload è fallito");
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
        }

        //IL sigillo può essere sbliccato solo dal canale 0.
        //Pertanto è inutile passare canali diversi
        protected virtual void RiattivaSigilloDownload(byte[] passw, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Riattivazione sigillo SoftwareDownload");

            //Qui non è necesserio conoscere l'esito del comando di blocco perchè Il download è già terminato ed il 
            //comando di blocco del sigillo non influisce sul risultato della procedura
            AttivaSigilloDownload(passw);
        }

        protected virtual void CheckDwldStatusAfterDwld(PADL padl, byte channel, byte[] passw, IStrategyResult sr)
        {
            if (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko)
            {
                bool gotPadl = GetPadlInfo(ref padl, channel, passw, sr);
                if (!gotPadl)
                {
                    //Qualcosa è andato storto nalla richiesta del padl dopo lo scaricamento. Probabilmente il meter non ha risposto 
                    //perchè è impegnato nel check o nella attivazione. Lascio il comando in esecuzione e verifico la prossima volta.
                    return;
                }

                DateTime activationDate = new DateTime(ctrV8CommandManager.procedureData.firmwareDownloadData.activationDate[0] + 2000,
                ctrV8CommandManager.procedureData.firmwareDownloadData.activationDate[1],
                ctrV8CommandManager.procedureData.firmwareDownloadData.activationDate[2]);
                LoggerManager.Debug($"ID {sr.IDTLT} - Data di attivazione impostata: {activationDate}");
                switch ((padlStatus)padl.status)
                {
                    case padlStatus.CheckNoOk:
                        LoggerManager.Warn($"ID {sr.IDTLT} - Attenzione. Errore nel check del firmware.");
                        if (activationDate <= DateTime.Today)
                        {
                            //Attenzione. La data di attivazione è passata ed il check del firmware è fallito. Il firmware non è stato attivato.
                            LoggerManager.Warn($"ID {sr.IDTLT} - Attenzione. La data di attivazione e' passata ed il check del firmware e' fallito. Il firmware non e' stato attivato.");
                        }
                        else
                        {
                            //Attenzione. La data di attivazione è futura  ed il check del firmware è fallito. Il firmware non sarà attivato.
                            LoggerManager.Warn($"ID {sr.IDTLT} - Attenzione. La data di attivazione e' futura  ed il check del firmware e' fallito. Il firmware non sara' attivato.");
                        }

                        //Se la attivazione fallisce metto il comando Ko
                        ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        break;


                    case padlStatus.CheckOk:
                        LoggerManager.Debug($"ID {sr.IDTLT} - Firmware scaricato e validato ma non ancora attivato.");
                        ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                        break;

                    case padlStatus.NotDownloading:
                        LoggerManager.Debug($"ID {sr.IDTLT} - Firmware scaricato validato ed attivato.");
                        ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                        break;

                    case padlStatus.Checking:
                        LoggerManager.Debug($"ID {sr.IDTLT} - Firmware scaricato e validazione in corso");
                        //Lascio il comando in esecuzione
                        break;

                    default:
                        //Lascio il comando in esecuzione
                        break;
                }
            }
        }



        protected virtual void SendFirmware(byte channel, byte[] passw, IStrategyResult sr)
        {
            PADL padl = new PADL();
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //La procedura è iniziata (Faccio iniziare la procedura col primo pacchetto inviato al misuratore)
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;

                GetPadl(ref padl, channel, passw, sr);

                if ((executeResult == MeterCommunicationResult.OK_OK) && (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    CheckDwldStatusBeforeDwld(padl, sr);
                }

                //Qui non faccio la verifica sullo StatoComando, ma su un nuovo flag perchè c'è un 
                //caso in cui mi devo fermare ma devo lasciare lo stato del comando "In Progress".
                //In tutti gli altri step è sufficiente verificare lo stato del comando e/o lo stato della comunicazione.
                if (!ctrV8CommandManager.procedureData.firmwareDownloadData.canProceed)
                {
                    return;
                }

                if ((executeResult == MeterCommunicationResult.OK_OK) && (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    SbloccaSigilloDownload(passw, sr);
                }

                if ((executeResult == MeterCommunicationResult.OK_OK) && (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    if (sr.MeterInfo.CAP == "AA2")
                    {
                        bool res = true;
                        SendFpdlCommand(0, passw, sr, ctrV8CommandManager.procedureData.firmwareDownloadData, ref res);
                    }
                }

                if ((executeResult == MeterCommunicationResult.OK_OK) && (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    DownloadFirmware(ctrV8CommandManager.procedureData.firmwareDownloadData.firmwareFileName, 0, this.anagrafica, padl, sr);
                }

                if ((executeResult == MeterCommunicationResult.OK_OK) && (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    RiattivaSigilloDownload(passw, sr);
                }

                if ((executeResult == MeterCommunicationResult.OK_OK) && (ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito != StatoComando.Ko))
                {
                    CheckDwldStatusAfterDwld(padl, channel, passw, sr);
                }
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");

                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
        }

        protected virtual string ChooseSeal(string Key)
        {
            string retString = string.Empty;
            string lowerKey = Key.ToLower();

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

        public virtual IStrategyResult CreateStrategyResult()
        {
            return SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = CreateStrategyResult();
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            bool bResultFilled = false;
            try
            {
                if (!EstraiDati(ctrBaseProtocol.identificationAnswer, sr))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Estrazione dati identificationAnswer fallita");
                }
                else
                {
                    identExtracted = true;
                    meterInfo = sr.MeterInfo;
                    UpdateEventMapper(sr);
                    LoggerManager.Debug($"ID {sr.IDTLT} Estrazione dati identificationAnswer riuscita");
                }

                //Recupero la password di profilo 0
                string strPwd = CtrKeyHelper.GetPassword(anagrafica, 0);
                if (string.IsNullOrEmpty(strPwd))
                {
                    //Password non presenti in anagrafica
                    LoggerManager.Warn($"ID {sr.IDTLT} password non trovata");
                    sr.CommunicationResult = MeterCommunicationResult.KO_UnknownDevice;
                    return sr;
                }

                byte[] passw = StringByteHelper.StringToByteArray(strPwd);

                executeResult = MeterCommunicationResult.OK_OK;

                sr.Bookmark = BookMarks.Configuration;
                if (sr.CurrentDeviceConfiguration.DeviceStatus != null)
                {
                    //Se status == 0 non è configurato
                    this.isNotConfigured = (sr.CurrentDeviceConfiguration.DeviceStatus == 0);
                }
                else
                {
                    //Questo nel caso in cui la estrazione dei dati della authentication answer sia fallita
                    this.isNotConfigured = IsDeviceStateNotConfigured(channel, passw, sr, ref bResultFilled);
                }

                AdjustClock(channel, passw, sr);
                //InitializeMeterIfNeeded(byChannel, passw, sr);

                AskForPeriodicData(channel, passw, sr, ref bResultFilled);
                AskForDataByCategoryAndSla(channel, passw, sr, ref bResultFilled);
                AskForEvents(channel, passw, sr, ref bResultFilled);
                SendCommands(channel, passw, sr, ref bResultFilled);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
                if (bResultFilled || sr.Trace.Any() || sr.Readings.Any())
                    executeResult = MeterCommunicationResult.NOK_InternalError;
                else
                    executeResult = MeterCommunicationResult.KO_InternalError;
            }
            sr.CommunicationResult = executeResult;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} sr.CommunicationResult: {sr.CommunicationResult}");
            // se non e' stato certamente acquisito nessun dato, lo segnalo
            if ((!bResultFilled) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Nessun risultato acquisito");
                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            }
            return sr;
        }

        //Per default non fa nulla (usare in caso di cicli, attese, etc.)
        public override void Terminate()
        {
        }

        protected override void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrV8ExecuteData reqData = PrepareFprintPacket(passw, message);
                executeResult = SendWriteExecutePacket(reqData, 0).CommunicRes;
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        protected override bool IsDeviceStateNotConfigured(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrRegisterData reqData = new CtrRegisterData();
                reqData.byPASSW = passw;
                reqData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
                reqData.SetWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CtrObj.StatoDispositivo), 0);
                reqData.byNObjs = 1;

                CtrPacket pckQR = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData);
                ctrBaseProtocol.PackSend(pckQR, true);

                CtrPacket answPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER_V8, CtrStructs.REGISTER);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto di tipo Answer");
                        if (EstraiDati(answPack, sr))
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} Estratto stato dispositivo: {sr.CurrentDeviceConfiguration.DeviceStatus ?? 0}");
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT} Estrazione stato dispositivo fallita");
                        }
                        bResultFilled = true;
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} Ricevuto pacchetto non di tipo Answer");
                    }
                }
                else
                {
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
            }

            const byte deviceIsConfigured = 1;
            return (sr.CurrentDeviceConfiguration.DeviceStatus ?? deviceIsConfigured) == 0;
        }

        #region Metodi per il download del firmware

        protected virtual bool GetPadlInfo(ref PADL padl, byte byChannel, byte[] passw, IStrategyResult sr)
        {
            bool retVal = true;

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                CtrRegisterData regData = new CtrRegisterData();
                regData.byPASSW = passw;
                regData.byNObjs = 1;
                regData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
                regData.SetWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CtrObj.PADL), 0);

                CtrPacket pckQR = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, regData);
                ctrBaseProtocol.PackSend(pckQR, true);

                CtrPacket answPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER_V8, CtrStructs.REGISTER);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} - Ricevuto pacchetto di tipo Answer");
                        if (((CtrV8DataManager)BaseDataMan).ExtractPADLValue(answPack.PacketData, padl, sr))
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} - Estratto PADL dal dispositivo");
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {sr.IDTLT} - Estrazione PADL dal dispositivo fallita");
                            retVal = false;
                        }
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} - Ricevuto pacchetto non di tipo Answer");
                        retVal = false;
                    }
                }
                else
                {
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                    retVal = false;
                }
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
                retVal = false;
            }

            return retVal;
        }


        protected virtual void FillDataForDownloadInitialization(ref CtrDownloadDataTC data, int fileSize, int numberOfSegments, FirmwareDownloadData firmwareDownloadData)
        {
            DateTime now = DateTime.Now;

            data.SetByDVElementAtIndex((byte)(now.Year - 2000), 0);
            data.SetByDVElementAtIndex((byte)now.Month, 1);
            data.SetByDVElementAtIndex((byte)now.Day, 2);
            data.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();

            data.SetByIdentifyElementAtIndex(firmwareDownloadData.identify[0], 0);
            data.SetByIdentifyElementAtIndex(firmwareDownloadData.identify[1], 1);
            data.SetByIdentifyElementAtIndex(firmwareDownloadData.identify[2], 2);
            data.SetByIdentifyElementAtIndex(firmwareDownloadData.identify[3], 3);

            data.byGruppoS = 0;
            data.byGruppoC = 0;
            data.wSegmento = 0;

            data.SetByCodiceElementAtIndex(firmwareDownloadData.activationDate[0], 0);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.activationDate[1], 1);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.activationDate[2], 2);

            // CIA.val (comunicato dal costruttore) (5 bytes)
            data.SetByCodiceElementAtIndex(firmwareDownloadData.cia[0], 3);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.cia[1], 4);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.cia[2], 5);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.cia[3], 6);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.cia[4], 7);

            // FV.val (comunicato dal costruttore) (6 bytes)
            data.SetByCodiceElementAtIndex(firmwareDownloadData.vf[0], 8);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.vf[1], 9);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.vf[2], 10);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.vf[3], 11);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.vf[4], 12);
            data.SetByCodiceElementAtIndex(firmwareDownloadData.vf[5], 13);

            // LS lunghezza in bytes del file (4 bytes)
            data.SetByCodiceElementAtIndex((byte)((fileSize >> 24) & 0xFF), 14);
            data.SetByCodiceElementAtIndex((byte)((fileSize >> 16) & 0xFF), 15);
            data.SetByCodiceElementAtIndex((byte)((fileSize >> 8) & 0xFF), 16);
            data.SetByCodiceElementAtIndex((byte)(fileSize & 0xFF), 17);

            // NS numero di segmenti (2 bytes)
            data.SetByCodiceElementAtIndex((byte)((numberOfSegments >> 8) & 0xFF), 18);
            data.SetByCodiceElementAtIndex((byte)(numberOfSegments & 0xFF), 19);
        }

        protected virtual void CopyToTL(CtrDownloadDataTL destTL, CtrDownloadDataTC sourceTC)
        {
            destTL.SetByDVElementAtIndex(sourceTC.GetByDVElementAtIndex(0), 0);
            destTL.SetByDVElementAtIndex(sourceTC.GetByDVElementAtIndex(1), 1);
            destTL.SetByDVElementAtIndex(sourceTC.GetByDVElementAtIndex(2), 2);
            destTL.byWDB = sourceTC.byWDB;

            destTL.SetByIdentifyElementAtIndex(sourceTC.GetByIdentifyElementAtIndex(0), 0);
            destTL.SetByIdentifyElementAtIndex(sourceTC.GetByIdentifyElementAtIndex(1), 1);
            destTL.SetByIdentifyElementAtIndex(sourceTC.GetByIdentifyElementAtIndex(2), 2);
            destTL.SetByIdentifyElementAtIndex(sourceTC.GetByIdentifyElementAtIndex(3), 3);

            destTL.byGruppoS = sourceTC.byGruppoS;
            destTL.byGruppoC = sourceTC.byGruppoC;
            destTL.wSegmento = sourceTC.wSegmento;

            for (int i = 0; i < 20; i++)
            {
                destTL.SetByDVElementAtIndex(sourceTC.GetByDVElementAtIndex(i), i);
            }
        }


        //Questo potrei lasciarlo nella CTRBaseStrategy
        //TMBL [CTR_SAC] Aggiornamento Firmware
        protected virtual void DownloadFirmware(string firmwareFileName, byte channel, StrategyRegistryEnhanced anagrafica, PADL padl, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} firmwareFileName: '{firmwareFileName}'");

            for (int i = 0; i < ctrV8CommandManager.procedureData.firmwareDownloadData.identify.Length; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}  *XX* softwareId[{i}]: {ctrV8CommandManager.procedureData.firmwareDownloadData.identify[i]}");
            }
            for (int i = 0; i < ctrV8CommandManager.procedureData.firmwareDownloadData.cia.Length; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}  *XX* cia[{i}]: {ctrV8CommandManager.procedureData.firmwareDownloadData.cia[i]}");
            }
            for (int i = 0; i < ctrV8CommandManager.procedureData.firmwareDownloadData.vf.Length; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}  *XX* vf[{i}]: {ctrV8CommandManager.procedureData.firmwareDownloadData.vf[i]}");
            }
            for (int i = 0; i < ctrV8CommandManager.procedureData.firmwareDownloadData.activationDate.Length; i++)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}  *XX* activationDate[{i}]: {ctrV8CommandManager.procedureData.firmwareDownloadData.activationDate[i]}");
            }

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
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

                const int answerTimeout = 60000;

                //using (FileStream firmwareFile = new FileStream(firmwareFilePathName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    //CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;

                    int fileSize = (int)availableCommands.FirmwareCache.GetSize(firmwareFileName);
                    if (fileSize <= 0)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Firmware file {firmwareFileName} non trovato, procedura di download abortita");
                        ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        return;
                    }

                    int numberOfSegments = fileSize / segmLength;
                    if (fileSize % segmLength > 0)
                        numberOfSegments++;

                    LoggerManager.Debug($"ID {anagrafica.IDTLT} fileSize: {fileSize}, segmLength: {segmLength}");

                    int lastGroupNumOfSegs = numberOfSegments % padl.gruppo;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} numberOfSegments: {numberOfSegments}, lastGroupNumOfSegs: {lastGroupNumOfSegs}");

                    //Il pacchetto di init e' sempre a trama corta
                    CtrDownloadDataTC initializationData = new CtrDownloadDataTC();
                    FillDataForDownloadInitialization(ref initializationData, fileSize, numberOfSegments, ctrV8CommandManager.procedureData.firmwareDownloadData);
                    CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, channel, initializationData);

                    if ((padl.status == (byte)padlStatus.Downloading) && (IsSameFirmware(padl.ident, ctrV8CommandManager.procedureData.firmwareDownloadData.identify)) && (padl.segm <= numberOfSegments))
                    {
                        //Ho aggiunto la condizione padl.segm <= numberOfSegments per sicurezza. In realtà padl.segm può essere maggiore del numero di segmenti 
                        //totali solo per un errore nel padl.segm o perchè un download che era stato iniziato con trama corta è stato interrotto ed è stato ripreso 
                        //usando la trama lunga. In ambedue i casi conviene ricominciare da capo il download.

                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Sto continuando un download gia' avviato. Non mando la inizializzazione.");

                        ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)padl.segm;
                        ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments = numberOfSegments;
                        LoggerManager.Debug("ID {0} Percentuale di avanzamento di partenza = {1:0.0}%. Segmento {2} di {3}",
                            anagrafica.IDTLT,
                            ((float)ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                            (float)ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100,
                            ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments,
                            ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments);
                    }
                    else
                    {
                        ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments = 0;
                        ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments = numberOfSegments;

                        LoggerManager.Debug($"ID {anagrafica.IDTLT} padl.status: {padl.status}, padl.segm: {padl.segm}");
                        if ((padl.status != (byte)padlStatus.Downloading) && (padl.segm > 0))
                        {
                            //Questa è una situazione strana: padl.status non è un downloading quindi devo iniziare un nuovo download, ma padl.segm non è zero.
                            //Si verifica in IGS con padl.status = 3(Check ok) e padl.segm = 65535. accade quando c'è stato un download ma ancora non c'è
                            //stato il reflash. In questa condizione non sarebbe possibile far partire un nuovo download perchè dentro sendFirmwareBy...  
                            //verrebbe calcolata una position del file che non parte dall'inizio e può andare oltre le dimensioni del file stesso.
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Nessun download in corso ma padl.segm > 0");
                        }

                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Devo iniziare un nuovo download. Preparato messaggio di inizializzazione.");
                        ctrBaseProtocol.PackSend(pckD, false);
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Inviato messaggio di inizializzazione; in attesa della risposta");

                        CtrPacket answPack;
                        ctrBaseProtocol.ReceiveUnpack(out answPack, answerTimeout);
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuto pacchetto Ack all'inizializzazione.");
                            //Quando il misuratore riceve l'inizializzazione mette il padl.status = Downloading ed il padl.segment = 0
                            //Lo faccio anche io per poter iniziare un nuovo download
                            padl.segm = 0;
                            padl.status = (byte)padlStatus.Downloading;
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuto pacchetto di tipo Nack all'inizializzazione; procedura di download abortita.");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            return;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Ricevuto pacchetto non di tipo Ack o Nack all'inizializzazione; procedura di download abortita.");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            return;
                        }
                    }

                    bool sent = false;
                    if (ldt == 0)
                    {
                        CtrDownloadDataTC downloadData_TC = initializationData;
                        sent = SendFirmwareByTC(downloadData_TC, firmwareFileName, channel, padl, sr);
                    }
                    if (ldt == 1)
                    {
                        CtrDownloadDataTL downloadData_TL = new CtrDownloadDataTL();
                        CopyToTL(downloadData_TL, initializationData);
                        sent = SendFirmwareByTL(downloadData_TL, firmwareFileName, channel, padl, sr);
                    }
                    if (sent)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Scaricamento del Firmware terminato");
                        //provo a dare comando eseguito solo dopo la fase di check
                        //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                    }
                }
            }
            else
            {
                LoggerManager.Info($"ID {sr.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
                ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            }
        }

        private bool SendFirmwareByTC(CtrDownloadDataTC downloadData_TC, string firmwareFileName, byte channel, PADL padl, IStrategyResult sr)
        {
            bool retVal = false;
            bool groupRetVal = false;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} procedureData.firmwareDownloadData.totalSegments: {ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments}");

            int segmLength = 116;

            //creo una lista vuota
            List<SegmItem> group = new List<SegmItem>();
            byte[] tmpSegment = new byte[segmLength];
            byte[] readChunk;
            SegmItem segmItem;

            //Qui (o a monte) forse è il caso di aggiungere qualche controllo su padl.segm.
            long position = padl.segm * segmLength;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} Nuova position: {position}");

            //Potrebbe accadere che riprendo un download già iniziato, invio il primo blocco di 8 segmenti e non ricevo ack. 
            //In tal caso il download status non verrebbe inizializzato e rimarrebbe ad n/a. Per questo aggiungo una inizializzazione qui. 
            sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", (ushort)(padl.segm + 1), ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments.ToString());

            for (ushort segment = (ushort)(padl.segm + 1); segment <= ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments; ++segment)
            {
                if (segment == ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments)
                {
                    Array.Clear(tmpSegment, 0, tmpSegment.Length);
                }

                int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, (uint)position, (uint)segmLength, out readChunk);
                if (readResult == 0)
                {
                    //Devo inviare sempre un segmento lungo 116 bytes
                    if (readChunk.Length == segmLength)
                    {
                        tmpSegment = readChunk;
                    }
                    else if (readChunk.Length < segmLength)
                    {
                        Array.Copy(readChunk, 0, tmpSegment, 0, readChunk.Length);
                    }
                    else
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Numero di bytes letti superiore alla lunghezza del segmento. Interrompo il download");
                    }
                    position = position + segmLength;
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                    break;
                }

                LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* lettura da file di un segmento: padl.status: {padl.status}, segment: {segment}, padl.segm: {padl.segm}");

                LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* group.Count: {group.Count} padl.gruppo: {padl.gruppo}, segment: {segment}, procedureData.firmwareDownloadData.totalSegments: {ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments}");

                if ((group.Count < padl.gruppo) && (segment <= ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* aggiungo il segmento {segment} al gruppo da inviare");
                    segmItem = new SegmItem(tmpSegment, segment);
                    group.Add(segmItem);
                }

                //dopo aver aggiunto il segmento al gruppo se sono arrivato all'ultimo segmento del gruppo 
                //li invio. Ed attendo l'ack
                if ((group.Count == padl.gruppo) || (segment == ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments))
                {
                    //invio il gruppo
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Invio il gruppo");
                    groupRetVal = SendGroupByTC(group, downloadData_TC, segment /*ultimo segmento del gruppo*/, channel, padl);

                    //dopo aver inviato il gruppo svuoto la lista sperando che il GC liberi la memoria degli array
                    group.Clear();
                    if (!groupRetVal)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Download del gruppo fallito. Interrompo il download");
                        break;
                    }
                    else
                    {
                        //Posso metterlo qui perchè dentro sendGroupByTC il campo procedureData.firmwareDownloadData.downloadedSegments viene aggiornato solo in caso di risposta ACK
                        sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments.ToString(), ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments.ToString());
                    }
                    if ((groupRetVal) && (segment == ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments))
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Trasferimento del firmware terminato.");
                        ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments = ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments;
                        retVal = true;
                    }
                }
            }

            return retVal;
        }

        private bool SendFirmwareByTL(CtrDownloadDataTL downloadData_TL, string firmwareFileName, byte channel, PADL padl, IStrategyResult sr)
        {
            bool retVal = false;
            bool groupRetVal = false;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} procedureData.firmwareDownloadData.totalSegments: {ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments}");

            int segmLength = 1000;

            //creo una lista vuota
            List<SegmItem> group = new List<SegmItem>();
            byte[] tmpSegment = new byte[segmLength];
            byte[] readChunk;
            SegmItem segmItem;

            //Qui (o a monte) forse è il caso di agguingere qualche controllo su padl.segm.
            long position = padl.segm * segmLength;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} Nuova position: {position}");

            //Potrebbe accadere che riprendo un download già iniziato, invio il primo blocco di 8 segmenti e non ricevo ack. 
            //In tal caso il download status non verrebbe inizializzato e rimarrebbe ad n/a. Per questo aggiungo una inizializzazione qui. 
            sr.MeterInfo.DownloadStatus = $"{padl.segm + 1}/{ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments}";

            for (ushort segment = (ushort)(padl.segm + 1); segment <= ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments; ++segment)
            {
                if (segment == ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments)
                {
                    Array.Clear(tmpSegment, 0, tmpSegment.Length);
                }

                //firmwareFile.Read(tmpSegment, 0, segmLength);
                int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, (uint)position, (uint)segmLength, out readChunk);
                if (readResult == 0)
                {
                    //Devo inviare sempre un segmento lungo 1000 bytes
                    if (readChunk.Length == segmLength)
                    {
                        tmpSegment = readChunk;
                    }
                    else if (readChunk.Length < segmLength)
                    {
                        Array.Copy(readChunk, 0, tmpSegment, 0, readChunk.Length);
                    }
                    else
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Numero di bytes letti superiore alla lunghezza del segmento. Interrompo il download");
                    }
                    position = position + segmLength;
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                    break;
                }


                LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* lettura da file di un segmento: padl.status: {padl.status}, segment: {segment}, padl.segm: {padl.segm}");

                LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* group.Count: {group.Count} padl.gruppo: {padl.gruppo}, segment: {segment}, procedureData.firmwareDownloadData.totalSegments: {ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments}");

                if ((group.Count < padl.gruppo) && (segment <= ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* aggiungo il segmento {segment} al gruppo da inviare");
                    segmItem = new SegmItem(tmpSegment, segment);
                    group.Add(segmItem);
                }

                //dopo aver aggiunto il segmento al gruppo se sono arrivato all'ultimo segmento del gruppo 
                //li invio. Ed attendo l'ack
                if ((group.Count == padl.gruppo) || (segment == ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments))
                {
                    //invio il gruppo
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Invio il gruppo");
                    groupRetVal = SendGroupByTL(group, downloadData_TL, segment /*ultimo segmento del gruppo*/, channel, padl);

                    //dopo aver inviato il gruppo svuoto la lista sperando che il GC liberi la memoria degli array
                    group.Clear();
                    if (!groupRetVal)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Download del gruppo fallito. Interrompo il download");
                        break;
                    }
                    else
                    {
                        //Posso metterlo qui perchè dentro sendGroupByTL il campo procedureData.firmwareDownloadData.downloadedSegments viene aggiornato solo in caso di risposta ACK
                        sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments.ToString(), ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments.ToString());
                    }
                    if ((groupRetVal) && (segment == ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments))
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Trasferimento del firmware terminato");
                        ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments = ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments;
                        retVal = true;
                    }
                }
            }

            return retVal;
        }




        private bool SendGroupByTC(List<SegmItem> group, CtrDownloadDataTC downloadData_TC, ushort segment, byte channel, PADL padl)
        {
            bool sent = false;

            const byte maxNumAttempts = 3;
            byte numAttempts = 0;
            byte progressivo = 1;
            byte gruppoC = 1;
            byte segmentsInGroup = (byte)group.Count;

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                while ((!sent) && (numAttempts < maxNumAttempts))
                {
                    gruppoC = 1;
                    foreach (SegmItem segmentItem in group)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* group.IndexOf(segmentItem): {group.IndexOf(segmentItem)}, segmentItem.correctlyReceived: {segmentItem.correctlyReceived}, segmentItem.orderNumber: {segmentItem.orderNumber}");
                        if ((numAttempts == 0) || ((numAttempts > 0) && (!segmentItem.correctlyReceived)))
                        {
                            downloadData_TC.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();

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
                            downloadData_TC.SetByCodiceArray(segmentItem.segmData);

                            Thread.Sleep(50 * padl.to_pck);

                            //invio il segmento
                            CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, channel, downloadData_TC);

                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Preparato messaggio per segmento {UintHelper.SwapUshort(downloadData_TC.wSegmento)} progressivo: {progressivo}/{downloadData_TC.byGruppoS}");
                            ctrBaseProtocol.PackSend(pckD, false);
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Segmento {UintHelper.SwapUshort(downloadData_TC.wSegmento)} inviato");

                            gruppoC++;
                        }
                        progressivo++;
                    }
                    Thread.Sleep(50 * padl.to_pck);

                    progressivo = 1;

                    //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                    CtrPacket answPack;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Attesa risposta al di fine gruppo");
                    int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, padl.to_ack * 1000 + AnswerTimeout);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Dopo la ReceiveUnpack: nRx: {nRx}");
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuto pacchetto valido di fine gruppo");
                            //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                            DwldGroupAckResult ackResult = ((CtrV8DataManager)BaseDataMan).GroupAckExamin(answPack);
                            if (ackResult != null)
                            {
                                CheckGroupReception(ackResult, group, ref sent, ref segmentsInGroup);
                            }
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuto pacchetto di tipo Nack di fine gruppo; procedura di download abortita");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Ricevuto pacchetto non di tipo Ack o Nack di fine gruppo; procedura di download abortita");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                    }
                    else
                    {
                        //qui non devo mettere procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                        //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                        executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                        break;
                    }
                    if (!sent)
                    {
                        numAttempts++;

                        if (numAttempts == maxNumAttempts)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Download del gruppo fallito. Interrompo il download");
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Alcuni segmenti non ricevuti. Tento un nuovo invio");
                        }
                    }
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non avvio il download del gruppo");
            }

            return sent;
        }


        //Dichiaro il metodo protected virtual perchè ne devo fare l'override in CTRV8_Socket_Elster_Rx_Strategy.
        //N.B. Non lo faccio per sendGroupByTC perchè in Elster, nelle vecchie versioni, il firmware si sacrica solo con trama lunga.
        protected virtual bool SendGroupByTL(List<SegmItem> group, CtrDownloadDataTL downloadData_TL, ushort segment, byte channel, PADL padl)
        {
            bool sent = false;

            const byte maxNumAttempts = 3;
            byte numAttempts = 0;
            byte progressivo = 1;
            //Questo serve per fare in modo che nella ritrasmissione GruppoC abbia effettivamente il valore
            //del numero di segmenti contenuti nel gruppo (prima ci mettevo sempre progressivo che vale 8)
            byte gruppoC = 1;
            //CTRBaseProtocol protocol = (CTRBaseProtocol)baseProtocol;
            byte segmentsInGroup = (byte)group.Count;

            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                while ((!sent) && (numAttempts < maxNumAttempts))
                {
                    gruppoC = 1;
                    foreach (SegmItem segmentItem in group)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} *XX* group.IndexOf(segmentItem): {group.IndexOf(segmentItem)}, segmentItem.correctlyReceived: {segmentItem.correctlyReceived}, segmentItem.orderNumber: {segmentItem.orderNumber}");
                        if ((numAttempts == 0) || ((numAttempts > 0) && (segmentItem.correctlyReceived == false)))
                        {
                            downloadData_TL.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();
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
                            downloadData_TL.SetByCodiceArray(segmentItem.segmData);

                            Thread.Sleep(50 * padl.to_pck);

                            //invio il segmento
                            CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 128, channel, downloadData_TL);

                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Preparato messaggio per segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)} progressivo: {progressivo}/{downloadData_TL.byGruppoS}");
                            ctrv8SocketProtocol.PackSendTramaLunga(pckD, false);
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Segmento {UintHelper.SwapUshort(downloadData_TL.wSegmento)} inviato");

                            gruppoC++;
                        }
                        progressivo++;
                    }
                    Thread.Sleep(50 * padl.to_pck);

                    progressivo = 1;

                    //Adesso che ho inviato tutti i segmenti del gruppo attendo l'ack
                    CtrPacket answPack;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Attesa risposta di fine gruppo");
                    int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, padl.to_ack * 1000 + AnswerTimeout);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Dopo la ReceiveUnpack: nRx: {nRx}");
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK_V8, CtrStructs.NONE);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuto pacchetto valido di fine gruppo");
                            //qui devo esaminare il pacchetto ack e vedere se ho ricevuto tutti i pacchetti.
                            DwldGroupAckResult ackResult = ((CtrV8DataManager)BaseDataMan).GroupAckExamin(answPack);
                            if (ackResult != null)
                            {
                                CheckGroupReception(ackResult, group, ref sent, ref segmentsInGroup);
                            }
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuto pacchetto di tipo Nack di fine gruppo; procedura di download abortita");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Ricevuto pacchetto non di tipo Ack o Nack di fine gruppo; procedura di download abortita");
                            ctrV8CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                            break; //Esco dal while, non faccio nemmeno un secondo tentativo
                        }
                    }
                    else
                    {
                        //qui non devo mettere procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                        //perchè potrebbe essere scaduto il timeout, nel qual caso deve restare
                        //procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InProgress;
                        executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                        break;
                    }
                    if (!sent)
                    {
                        numAttempts++;

                        if (numAttempts == maxNumAttempts)
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Download del gruppo fallito. Interrompo il download");
                        }
                        else
                        {
                            LoggerManager.Debug($"ID {anagrafica.IDTLT} Alcuni segmenti non ricevuti. Tento un nuovo invio");
                        }
                    }
                }
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non avvio il download del gruppo");
            }

            return sent;
        }

        protected virtual void CheckGroupReception(DwldGroupAckResult ackResult, List<SegmItem> group, ref bool sent, ref byte segmentsInGroup)
        {

            if (ackResult.byGruppoR == group.Count)
            {
                //ha ricevuto correttamente tutti i segmenti del gruppo
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Ricevuti correttamente tutti i segmenti del gruppo");
                sent = true;
            }
            else
            {
                bool groupReceived = true;
                foreach (SegmItem segmentItem in group)
                {
                    segmentItem.correctlyReceived = segmentItem.correctlyReceived || ackResult.IsSegmCorrectlyReceived(segmentItem.orderNumber);
                    groupReceived = groupReceived && segmentItem.correctlyReceived;
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}  segmentItem.orderNumber {segmentItem.orderNumber}, segmentItem.correctlyReceived: {segmentItem.correctlyReceived}");

                    if (ackResult.IsSegmCorrectlyReceived(segmentItem.orderNumber))
                    {
                        segmentsInGroup--;
                    }
                }
                LoggerManager.Debug($"ID {anagrafica.IDTLT} groupReceived: {groupReceived}");
                LoggerManager.Debug($"ID {anagrafica.IDTLT} segmentsInGroup: {segmentsInGroup}");
                sent = groupReceived;
            }

            ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)ackResult.wLastSegmReceived;
            LoggerManager.Debug("ID {0} Percentuale di avanzamento: {1:0.0}%",
                anagrafica.IDTLT,
                ((float)ctrV8CommandManager.procedureData.firmwareDownloadData.downloadedSegments /
                (float)ctrV8CommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);
        }

        //Metodo per inviare il comando F_PDL dopo il download. Necessario solo per i domestici (Classe A2 CAP AA2)
        private void SendFpdlCommand(byte byChannel, byte[] passw, IStrategyResult sr, byte[] identify, byte[] durata, byte[] Key, byte[] MAC, ref bool commandExecuted)
        {
            commandExecuted = true;
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFpdlPacket(passw, identify, durata, Key, MAC);

            (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) sendResult = SendWriteExecutePacket(reqData, byChannel);
            executeResult = sendResult.CommunicRes;
            StatoComando esito = StatoComando.Ok;
            UpdateStatoComando(sendResult, ref esito);

            //L'esito dell'invio deve influenzare l'esito del comando solo se è negativo. Altrimenti il comando deve restare in Progress
            if (esito == StatoComando.Ko)
                ctrCommandManager.procedureData.firmwareDownloadData.mcr.Esito = esito;
        }

        private void SendFpdlCommand(byte byChannel, byte[] passw, IStrategyResult sr, FirmwareDownloadData firmwareDownloadData, ref bool commandExecuted)
        {
            SendFpdlCommand(byChannel, passw, sr, firmwareDownloadData.identify, firmwareDownloadData.Durata, firmwareDownloadData.Key, firmwareDownloadData.MAC, ref commandExecuted);
        }


        protected void SendFirmwareDownloadReset()
        {
            CtrDownloadDataTC initializationData = new CtrDownloadDataTC();
            DateTime now = DateTime.Now;
            initializationData.SetByDVElementAtIndex((byte)(now.Year - 2000), 0);
            initializationData.SetByDVElementAtIndex((byte)now.Month, 1);
            initializationData.SetByDVElementAtIndex((byte)now.Day, 2);
            initializationData.byWDB = ctrBaseProtocol.GetNextSessionWriteDataBlock();
            CtrPacket pckD = ctrBaseProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, 0, initializationData);
            ctrBaseProtocol.PackSend(pckD, false);
        }

        #endregion

        #region Metodi per il mobile

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetEvents(byte[] passw)
        {
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFrcePacket(passw);
            return CtrV8SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFcall(byte[] passw, byte dceNumber, CtrFcallMode modo)
        {
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFcallPacket(passw, dceNumber, modo);
            return CtrV8SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFsosbat(byte[] passw, InfoSosBat[] infoSosBats)
        {
            CtrV8ExecuteData reqData = PrepareFSostBatPacket(passw, infoSosBats);
            return CtrV8SendWriteExecutePacket(reqData);
        }

        public CtrV8ExecuteData PrepareFSostBatPacket(byte[] passw, InfoSosBat[] infoSosBats)
        {
            if (infoSosBats?.Length != 4)
                throw new ArgumentException("Array of Infos for battery substitution is null or doesn't contains four entries");

            byte[] bytes = infoSosBats.Select(isos => isos.BatteryTypeAndNumber).ToArray();

            return ctrv8SocketProtocol.PrepareFSostBatPacket(passw, bytes);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFdsig(byte[] passw, Sigilli idSigillo)
        {
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFdsigPacket(passw, idSigillo);
            return CtrV8SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFasig(byte[] passw, Sigilli idSigillo)
        {
            CtrV8ExecuteData reqData = ctrv8SocketProtocol.PrepareFasigPacket(passw, idSigillo);
            return CtrV8SendWriteExecutePacket(reqData);
        }

        public (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) CtrV8SendWriteExecutePacket(CtrV8ExecuteData ctrV8ExecuteData)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
                return (executeResult, StatoPacchetto.Pacchetto_atteso);
            }

            (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) retVal = SendWriteExecutePacket(ctrV8ExecuteData, 0);
            executeResult = retVal.CommunicRes;
            return retVal;
        }

        #endregion Metodi per il mobile
    }
}
