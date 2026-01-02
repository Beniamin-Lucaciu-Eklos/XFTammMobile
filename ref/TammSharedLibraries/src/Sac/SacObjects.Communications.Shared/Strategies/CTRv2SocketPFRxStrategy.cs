using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;

namespace SACObjects.Communications.Strategies
{
    public class CtrV2SocketPfRxStrategy : CtrBaseStrategy
    {

        protected const byte MaxNumberOfEventsInAQuery = 10;
        private bool authExtracted = false;
        private const string CiaExplorerMini = "ExM-1";
        private const string CiaExplorerZero = "ExZ-1";

        //Desidero sovrascrivere ProcedureData perchè è una classe diversa da quella 
        //descritta in CTRBaseStrategy.cs. Modifica apportata per il download fiorentini
        private bool setClockAnswerOk = false;

        public CtrV2CommandManager ctrV2CommandManager
        {
            get { return (CtrV2CommandManager)ctrCommandManager; }
            set { ctrCommandManager = value; }
        }

        public CtrV2SocketPfRxStrategy(CtrV2PfSocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //commandConverter = new MDMCommandsToCTRV2ObjectsConverter();
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV2PfDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            TraceCString = "TraceQ";

            //waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
            SET_CLOCK_MODE = 0;

            ctrV2CommandManager = new CtrV2CommandManager(protocol, anagrafica, commands, (CtrV2PfDataManager)BaseDataMan, IgnoreCondition);
            //Del CTRCommandManager
            ctrV2CommandManager.ExecuteGetValue = ExecuteGetValue;

            //Del CTRV2CommandManager
            ctrV2CommandManager.downloadProcedure = DownloadProcedure;
            ctrV2CommandManager.preDownloadNOSACChange = PreDownloadNoSacChange;
        }

        protected CtrV2PfSocketProtocol ctrv2PfSocketProtocol { get { return (CtrV2PfSocketProtocol)ctrBaseProtocol; } }

        //protected override void customIdsCorrection(CTRObjectLists objectListsToQuery)
        //{
        //    //Nei Fiorentini CTRV2 la Trace_C del P_h non porta con sè il giusto valore del totalizzatore Tot_Vme_g.
        //    //E la traces del T_h non porta con sè il giusto valore di Qbc_max_g.
        //    //Non mi interessa della Qbc_max_g, ma il Tot_Vme_g è necessario, quindi lo chiedo a parte.
        //    //Purtroppo però l'Explorer Mini e l'Explorer Zero non registrano il Tot_Vme_g, e quando gli viene
        //    //chiesto il Tot_Vme_g ad rispondono con un NACK con codice 0x46 (campi dati errato).
        //    //Quindi tanto vale non fare la richiesta e risparmiare un pacchetto.
        //    //Pertanto aggiungo la richiesta del Tot_Vme_g solo quando l'apparato non è un explorer mini o un
        //    //explorer zero, e questo lo capisco dal CIA.
        //    if ((objectListsToQuery != null) && (meterInfo != null) && (!string.IsNullOrEmpty(meterInfo.CAP)) &&
        //        (meterInfo.CIA != CiaExplorerMini) && (meterInfo.CIA != CiaExplorerZero))
        //    {
        //            objectListsToQuery.addCtrObjToTraceCDList(CTRObj.Tot_Vme_g);
        //    }
        //}

        protected override List<CtrObj> GetMeterConfigurationObjectList(string pdr)
        {
            List<CtrObj> ctrObjectList = new List<CtrObj>();
            if (!identExtracted)
            {
                LoggerManager.Debug($"ID {pdr} Non sono riuscito a recuperare i dati dalla authentication");
                ctrObjectList.Add(CtrObj.StatoDispositivo);
            }
            ctrObjectList.Add(CtrObj.StatoSigilli);
            ctrObjectList.Add(CtrObj.WakeUp);
            ctrObjectList.Add(CtrObj.RifTelSAC1);
            ctrObjectList.Add(CtrObj.RifTelSAC2);
            ctrObjectList.Add(CtrObj.CfgSpontanee0);
            ctrObjectList.Add(CtrObj.CfgSpontanee1);
            //ctrObjectList.Add(CTRObj.CfgSpontanee2);  non supportato

            //Composizione del gas
            ctrObjectList.Add(CtrObj.Z_i);
            ctrObjectList.Add(CtrObj.RELDENSITY);
            ctrObjectList.Add(CtrObj.AIRDENSITY);
            ctrObjectList.Add(CtrObj.GASDENSITY);
            ctrObjectList.Add(CtrObj.H2C);
            ctrObjectList.Add(CtrObj.COC);
            ctrObjectList.Add(CtrObj.CH4C);
            ctrObjectList.Add(CtrObj.N2C);
            ctrObjectList.Add(CtrObj.CO2C);
            //ctrObjectList.Add(CTRObj.Zb_i); Questo oggetto non esiste in CTRV2.
            ctrObjectList.Add(CtrObj.PCS_i_V2);
            //Composizione del gas

            //Riferimenti del server
            ctrObjectList.Add(CtrObj.RifTelServer1);
            //Nei Fiorentini l'unico riferimento del Server che posso chiedere è il primo. 
            //Se in un Fiorentini con versione firmware 02v50 chiedo uno degli altri riferimenti del server ottengo in risposta un NACK
            //con causale 0x41 (Accesso negato). Se invece la versione Firmware è 02v51 ottengo delle Answer con qualidficatore af FF.
            //In ogni caso non ottengo il dato. Posso quindi rimuovere le richieste.
            //ctrObjectList.Add(CTRObj.RifTelServer2);
            //ctrObjectList.Add(CTRObj.RifTelServer3);
            //ctrObjectList.Add(CTRObj.RifTelServer4);
            //Riferimenti del server

            //Parametri. Gli oggetti contenuti in ConfigParametersGroup. In ConfigParametersGroup ci sono anche molti oggetti commentati.
            //Se fosse necessario fare delle richiesta anche per qualcuno di essi dovrei inserirli qui.
            ctrObjectList.Add(CtrObj.Imp_Vm);
            //La risposta dei misuratori Fiorentini ad una richiesta dell'oggetto Imp_Vbs (13.7.2) è uguale a quella che si ottiene per i 
            //riferimenti del server successivi al primo: ottengo un NACK con causale 0x41 (Accesso negato) se la versione del firmware è
            //la 02v50, ed ottengo una risposta con qualificatore ad invalido (FF) se la versione del firmware è la 02v51. Anche in questo
            //caso non riesco mai ad ottenere l'oggetto richiesto.
            //ctrObjectList.Add(CTRObj.Imp_Vbs);
            ctrObjectList.Add(CtrObj.Pb);
            ctrObjectList.Add(CtrObj.Pris);
            ctrObjectList.Add(CtrObj.Tb);
            ctrObjectList.Add(CtrObj.Tris);

            return ctrObjectList;
        }

        //Per Fiorentini, oltre all'oggetto ALL_PA che contiene la versione firmware leggo anche l'oggetto 9.2.5 che contiene
        //la maior e minor version. (Li ricavo dalle risposte ad identification ed authentication)
        protected override List<CtrObj> GetMeterInformationObjectList(IStrategyResult sr)
        {
            List<CtrObj> ctrObjectList = base.GetMeterInformationObjectList(sr);
            if (!authExtracted)
            {
                //Non sono riuscito a recuperare il software id dalla authentication
                //LoggerManager.Debug("ID {0}: Non sono riuscito a recuperare SFTW dalla authentication", sr.IDTLT);
                ctrObjectList.Add(CtrObj.IdentifSW);
            }
            return ctrObjectList;
        }


        #region Fill CTR Packets

        protected override GeneralPacket FillCtrTraceDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CtrV2TraceData reqData = new CtrV2TraceData();
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byPASSW = passw;
            reqData.byPeriod = byPeriod;

            switch (byPeriod)
            {
                case (byte)TracePeriod.period15min:
                    //ogni quarto d'ora del giorno a partire dal quarto d'ora specificato
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = (byte)when.Day;
                    reqData.byDataStartHQ = 0xFF; //tutti
                    reqData.byCountQ = 0;  //Non viene considerato
                    break;

                case (byte)TracePeriod.period1h:
                    //ogni ora del giorno a partire dall'ora specificata
                    reqData.byDataStartA = (byte)(when.Year - 2000);
                    reqData.byDataStartM = (byte)when.Month;
                    reqData.byDataStartG = (byte)when.Day;
                    //Attenzione!! Gli Explorer plus di Fiorentini non segue lo standard. Gli Explorer mini si.
                    //La specifica dice che se nelle query trace orarie metto h = 0xFF il misuratore deve rispondere con tutti i campioni del 
                    //giorno gas, indipendentemente dal valore di count. I Fiorentini lo fanno solo alcune volte. Per avere la certezza di 
                    //ricevere la risposta con tutti i campioni bisogna mettere h = 1 (prima ora del giorno gas) e Count = 0x19 (25 campioni)
                    //reqData.byDataStartHQ = 0xFF; //Tutti 
                    //reqData.byCountQ = 0;
                    reqData.byDataStartHQ = 0x01; //OFG
                    reqData.byCountQ = 0x19;  //25 campioni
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

        protected override GeneralPacket FillCtrTraceCDataPkt(CtrObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CtrV2TraceCData reqData = new CtrV2TraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = byPeriod == 3 ? (byte)0 : (byte)when.Day;
            return reqData;
        }

        protected override GeneralPacket FillCtrQueryRegisterPacket(byte[] passw)
        {
            CtrV2RegisterData reqData = new CtrV2RegisterData();
            reqData.byPASSW = passw;
            reqData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
            return reqData;
        }

        protected override void CompleteCtrQueryRegisterPacket(GeneralPacket reqData, ushort value, ref byte indexInWIdObjArray)
        {
            (reqData as CtrV2RegisterData).SetWIdObjElementAtIndex(value, indexInWIdObjArray++);
            (reqData as CtrV2RegisterData).byNObjs = indexInWIdObjArray;
        }

        #endregion Fill CTR Packets

        #region Missing totalizers

        protected override void AskForMissingTotalizers(CtrObj grandezza, byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            if (grandezza == CtrObj.P_h)
            {
                AskForErrorTotalizers(byChannel, passw, when, sr);
            }
        }


        private void AskForErrorTotalizers(byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            bool received = false;

            //L'Explorer Mini e l'Explorer Zero non registrano il Tot_Vme_g, quando gli viene chiesto il Tot_Vme_g
            //rispondono con un NACK con codice 0x46 (campo dati errato).
            //Quindi tanto vale non fare la richiesta e risparmiare un pacchetto.
            if ((sr.MeterInfo.CIA != CiaExplorerMini) && (sr.MeterInfo.CIA != CiaExplorerZero))
            {
                received = AskForTotVmeg(byChannel, passw, when, sr);
            }

            if (!received)
            {
                AskForTotVmePF(byChannel, passw, when, sr);
            }
        }

        private bool AskForTotVmeg(byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            bool received = false;
            CtrV2TraceData reqData = new CtrV2TraceData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.Tot_Vme_g);
            reqData.byPeriod = 3;
            reqData.byDataStartA = (byte)(when.Year - 2000);
            reqData.byDataStartM = (byte)when.Month;
            reqData.byDataStartG = (byte)when.Day;
            reqData.byDataStartHQ = 0;
            reqData.byCountQ = 1;        //chiede solo il valore per il giorno relativo alle traces

            CtrTracePacket pckT = new CtrTracePacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckT, true);

            // attende il pacchetto di Answer Trace e lo interpreta
            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER, CtrStructs.TRACE);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Answer");
                    if (!EstraiDatiAndMeasureAcquireTrace(answPack, sr))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati fallita");
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati riuscita");
                        received = true;
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Answer");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }

            return received;
        }

        private void AskForTotVmePF(byte byChannel, byte[] passw, DateTime when, IStrategyResult sr)
        {
            bool bResultFilled = false;

            //Devo chiedere il valore di Tot_Vme_pf
            //Se la data della richiesta del Tot_vme_g è nel mese corrente (periodo di fatturazione corrente) 
            //allora posso sostituire il tot_vme_g con il tot_vme_pf
            if ((when.Year == DateTime.Today.Year) &&
                (when.Month == DateTime.Today.Month))
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: La richiesta di Tot_Vme_g era nel mese corrente, posso sostituirlo con il Tot_Vme_pf");
                CtrObj[] registerBIDs = new CtrObj[] { CtrObj.Tot_Vme_pf };
                AskForRegister(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                //Chiedo la Tot_Vme_pf in sostituzione delle Tot_Vme_g. Rinomino la MeterReading appena estratta.
                foreach (MeterReading mr in sr.Readings.Where(mr => mr.PhysicalQuantity == OutType.Tot_Vme_pf))
                {
                    mr.PhysicalQuantity = OutType.Tot_Vme_g;
                    DateTime newDt = mr.Timestamp.Date;
                    if (mr.Timestamp.Hour < anagrafica.OFGC)
                        newDt = newDt.AddDays(-1);
                    newDt = newDt.AddHours(anagrafica.OFGC);
                    mr.Timestamp = newDt;
                }
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: La richiesta di Tot_Vme_g era in un mese diverso dal corrente, non posso sostituirlo con il Tot_Vme_pf");
            }
        }

        #endregion Missing totalizers

        public override void AskForTable(byte byChannel, byte[] passw, CtrStructs tableStructure, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            //qui uso CtrV2TableData di 130 bytes perchè dentro il CTRV2SocketProtocol.packSend uso CTRDataPacket che ha un packetData di 130 bytes.
            CtrV2TableData reqTableData = new CtrV2TableData();
            reqTableData.byPASSW = passw;
            CtrTablePacket pckQTable = new CtrTablePacket(CtrV2SocketProtocol.BROADCASTADDRESS, 0, byChannel, (byte)tableStructure, reqTableData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckQTable, true);

            //Attende il pacchetto di Answer Table e lo interpreta
            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER, CtrStructs.S_IGNORE);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Answer");
                    if (!EstraiDati(answPack, sr))
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati fallita");
                    }
                    else
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati riuscita");
                    }
                    // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                    bResultFilled = true;
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Answer");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }
        }

        public override bool SetClock(byte[] passw, ClockValue currentDeviceClock) //In ClockValue ci deve essere il valore desiderato
        {
            setClockAnswerOk = false;
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                DateTime desiredTime = currentDeviceClock.When;
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: desiredTime: {desiredTime.ToString()}, now: {DateTime.Now}");
                CtrV2ExecuteData reqData = ctrv2PfSocketProtocol.PrepareFsyncPacket(passw, currentDeviceClock, SET_CLOCK_MODE);
                CtrExecutePacket pckE = new CtrExecutePacket(CtrBaseProtocol.BROADCASTADDRESS, 0, 0, reqData.StructToByteArray());
                pckE.ByStruct = (byte)(CtrStructs.REGISTER);

                ctrBaseProtocol.PackSend(pckE, true);

                CtrPacket answPack;
                int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK, CtrStructs.NONE);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Ack");
                        setClockAnswerOk = true;
                    }
                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Nack");
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack");
                    }
                }
                else
                {
                    executeResult = ctrBaseProtocol.MapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
            return setClockAnswerOk;
        }


        protected override void SendSetDateTimeTemp(byte byChannel, byte[] passw, ClockValue currentDeviceClock, TimeSpan tsDifference)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                //Workaround per deriva dell'orario sui Fiorentini (Edison)
                //Devo inviare una set clock che abbia una differenza di 1 ora e 59 minuti rispetto al clock dell'apparato
                //Vedi email di Marco Palestro giovedì 6 settembre 2012 16:17.
                ClockValue desiredClock = new ClockValue();
                desiredClock.IsLegal = currentDeviceClock.IsLegal;
                desiredClock.Gmt = currentDeviceClock.Gmt;
                int sign = Math.Sign(tsDifference.TotalSeconds) * 1;
                desiredClock.When = currentDeviceClock.When.AddHours(sign);
                desiredClock.When = desiredClock.When.AddMinutes(sign * 59);

                SetClock(passw, desiredClock);
            }
        }

        public override bool GetClock(byte[] passw, IStrategyResult sr)
        {
            if (sr.InternalInfo.clockValue == null)
            {
                return base.GetClock(passw, sr);
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Uso il clockValue che ho dalla risposta alla auth");
            }
            return true;
        }


        private void AskForABlockOFEvents(ushort indexQ, byte byChannel, byte[] passw, IStrategyResult sr, byte countQ, ref bool bResultFilled, out ushort lastSeenIndex)
        {
            lastSeenIndex = 0;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: indexQ: {indexQ}");

            CtrV2ArrayData reqData = new CtrV2ArrayData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.Eventi);
            reqData.wIndexQ = UintHelper.SwapUshort(indexQ);
            reqData.byCountQ = countQ;
            LoggerManager.Debug($"ID {sr.IDTLT}: Richiesta array di eventi: IndexQ: {indexQ}, CountQ: {reqData.byCountQ}");

            CtrArrayPacket pckAE = new CtrArrayPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckAE, true);

            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER, CtrStructs.ARRAY);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Answer");
                    if (EstraiDati(answPack, sr))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati riuscita");
                        // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                        bResultFilled = true;
                        //Il lastSeenIndex deve essere è il progressivo più basso tra quelli rivevuti nel pacchetto.
                        //Coincide con il progressivo dell'ultimo evento del pacchetto, e quindi coincide con il
                        //progressivo dell'ultimo evento estratto ed aggiunto alla StrategyResult.
                        lastSeenIndex = (ushort)sr.Events.Last().ProgressivoEvento;
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati fallita");
                        lastSeenIndex = 0;
                    }
                }
                else
                {
                    bResultFilled = false;
                    lastSeenIndex = 0;
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Answer");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }
        }



        //Se si conosce il NEM perchè lo si è ricavato dal pacchetto di risposta alla autenticazione, la richiesta degli eventi
        //parte dagli eventi più vecchi e continua finchè non si è chiesto l'ultimo evento.
        //Se invece il NEM non è conosciuto si fa prima una richiesta con indexQ == 0, a questa richiesta il meter risponde con
        //i 7 eventi più recenti. Da qui ricavo il limite superiore degli eventi da chiedere e comincio a chiedere gli eventi
        //dal più vecchio su su fino a tale limite superiore.
        //Questo algoritmo presenta due problemi: 
        //1) Se, dopo aver ricevuto la risposta al primo pacchetto, contenente i 7 eventi più recenti, la comunicazione si
        //   interrompe allora nella StrategyResult ho ottenuto una lista di eventi contigui, ma si crea comunque un buchi
        //   nella lista di tutti gli eventi letti.
        //2) Se, quando comincio a chiedere gli eventi dal più vecchio al più recente, la comunicazione si interrompe prima di
        //   ricongiungermi ai 7 eventi più recenti letti col primo pacchetto, nella StrategyResult viene immagazzinata una 
        //   lista di eventi non contigui e si crea un buco negli eventi immagazzinati della StrategyResult.
        //Tutti qesti casi vengono affrontati e risolti nel metodo trimEvents della strategia e non più nel datamanager.

        public override void AskForEvents(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            sr.Bookmark = BookMarks.Events;
            bool maxNumOfEventQueryReached = false;
            bool unknownNem = ((sr.InternalInfo == null) || (!authExtracted));
            if (unknownNem)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Il numero di eventi in coda non è stato ricavato dalla risposta alla richiesta di Authentication");
            }
            ushort step = 7;//Numero di eventi per pacchetto
            try
            {
                ushort lastKnownEventID = (ushort)codeves.GetLastKnown(LogSource.standard);
                ushort lastAvailableEventID = unknownNem ? (ushort)0 : sr.InternalInfo.wNumberOfEventsInQueue;

                LoggerManager.Debug($"ID {sr.IDTLT}: UltimoIDEventoConosciuto:{lastKnownEventID} UltimoIDEventoDisponibile:{lastAvailableEventID}");
                if ((!unknownNem) && (lastAvailableEventID == lastKnownEventID))
                {
                    //non ci sono nuovi eventi da leggere
                    return;
                }

                if ((!unknownNem) && (lastAvailableEventID < lastKnownEventID))
                {
                    //Potrebbe essere un caso di overflow o di reset coda eventi.
                    //In tal caso non ha senso cominciare a chiedere dall'ultimo evento conosciuto perchè il conteggio degli 
                    //eventi potrebbe essere ripartito da zero. Metto a 1 il lastKnownEventId che prima era letto da CODEVE1
                    //Non serve impostare qui il laskKnownCodeve a 1 perchè, nel metodo trimEvents, che viene chiamato nella clausola
                    //finally di questo metodo, il laskKnownCodeve viene impostato con il massimo progressivo degli eventi letti.
                    //codeves.SetLastKnown(LogSource.standard, 1);
                    lastKnownEventID = 1;
                }

                ushort indexQ = 0;
                byte CountQ = (byte)step;
                ushort oldIndexQ = 0;
                ushort lastSeenIndex;
                ushort lastIndexQToQuery = 0;
                if (unknownNem)
                {
                    //Attenzione! Se non metto questo flag a true la estrazione degli eventi avviene senza tenere
                    //conto del fatto che sono eventi del primo pacchetto, e quindi senza poi tentare di evitare
                    //di lasciare il buco tra gli eventi chiesti nel primo pacchetto e gli altri.
                    //Almeno per adesso nel CTRV2 va bene così, perchè nel CTRV2 il numero di eventi in coda è
                    //ricavabile dalla risposta alla richiesta di Authentication, pertanto, non dovrebbe essere
                    //necessario richiedere separatamete gli eventi più recenti.
                    //((CTR_DataManager)BaseDataMan).isFirstPacketEvent = true;
                    AskForABlockOFEvents(indexQ, byChannel, passw, sr, CountQ, ref bResultFilled, out lastSeenIndex);
                    //((CTR_DataManager)BaseDataMan).isFirstPacketEvent = false;
                    lastIndexQToQuery = (ushort)(lastSeenIndex - 1);
                    LoggerManager.Debug($"ID {sr.IDTLT}: lastIndexQToQuery: {lastIndexQToQuery}");
                    if (lastKnownEventID >= lastIndexQToQuery)
                    {
                        //Con la prima richiesta ho già chiesto tutti gli eventi che mancano
                        return;
                    }
                }
                else
                {
                    lastIndexQToQuery = sr.InternalInfo.wNumberOfEventsInQueue;
                }

                CountQ = (byte)Math.Min(step, (ushort)(lastIndexQToQuery - lastKnownEventID));
                indexQ = (ushort)(lastKnownEventID + CountQ);

                int queryIndex = 0;
                for (queryIndex = 0; queryIndex < MAX_NUMBER_OF_EVENTS_QUERIES; ++queryIndex) //just for security; it should be an infinite cycle
                {
                    if (executeResult == MeterCommunicationResult.OK_OK)
                    {
                        //Questo controllo serve a fare in modo che non si facciano richieste con IndexQ > NEM. 
                        //Ho fatto una prova ed ho visto che fiorentini non si accorge che la richiesta non è 
                        //legittima e risponde con un evento vecchio. No solo! ma nel pacchetto di risposta mette
                        //IndexA = IndexQ dicendo che mi ha risposto inviandomi degli eventi con indice superiore
                        //al NEM. Questo non puo' essere.
                        if (indexQ > lastIndexQToQuery)
                        {
                            break;
                        }
                        LoggerManager.Debug($"ID {sr.IDTLT}: indexQ:{indexQ} CountQ:{CountQ}");
                        AskForABlockOFEvents(indexQ, byChannel, passw, sr, CountQ, ref bResultFilled, out lastSeenIndex);
                        //Questo controllo invece serve per evitare di ripetere all'infinito la richiesta con IndexQ == NEM.
                        //I doppi controlli, prima e dopo la chiamata sono un po' bruttini, ma sono necessari.
                        //P.S. basterebbe ==
                        if (indexQ >= lastIndexQToQuery)
                        {
                            break;
                        }
                        oldIndexQ = indexQ;
                        indexQ = Math.Min((ushort)(indexQ + step), lastIndexQToQuery);
                        CountQ = (byte)Math.Min(step, (ushort)(lastIndexQToQuery - oldIndexQ));
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT}: Rilevato errore di tipo {executeResult}");
                        break;
                    }
                }
                maxNumOfEventQueryReached = queryIndex == MAX_NUMBER_OF_EVENTS_QUERIES;
                if (maxNumOfEventQueryReached)
                    LoggerManager.Debug($"ID {sr.IDTLT}: maximum number {MAX_NUMBER_OF_EVENTS_QUERIES} of event queries reached");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT}", ex);
            }
            finally
            {
                TrimEvents(sr);
            }
        }

        protected override void TrimEvents(IStrategyResult sr)
        {
            //È quello che era nella DTM prima della chiamata
            ushort lastKnownEventID = (ushort)codeves.GetLastKnown(LogSource.standard);

            //Rimuovo dalla strategyResult tutti gli eventi che sono stati aggiunti ma che hanno un EventID
            //minore di quello riportato nella DTM. In questo modo non inserisco eventi già noti.
            sr.Events.RemoveAll(me => me.ProgressivoEvento <= lastKnownEventID);

            //Aggiorno il progressivo solo se ho qualche evento da salvare
            if (sr.Events.Count > 0)
            {
                uint MaxProgressivo = sr.Events.Max(me => me.ProgressivoEvento);
                codeves.SetLastKnown(LogSource.standard, MaxProgressivo);
                codeves.UpdateAnagrafica(sr.Events);
            }
        }

        protected bool PreDownloadNoSacChange(byte channel, byte[] passw, IStrategyResult sr, uint TOses_0, byte commType, byte numbOfTries)
        {
            bool setParamsOk = false;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return setParamsOk;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: Procedura di invio dati pre-download: TOses_0: {TOses_0} commType: {commType} numbOfTries: {numbOfTries}");

            setParamsOk = SetDwldCommunicationsParams(channel, passw, sr, TOses_0, commType, numbOfTries);
            if (setParamsOk)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Procedura di invio dati pre-download terminata correttamente");
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella procedura di invio dati pre-download");
            }

            return setParamsOk;
        }

        //PER DEBUG
        protected bool GetDwldCommunicationsParams(byte byChannel, byte[] passw, IStrategyResult sr)
        {
            bool retVal = false;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return retVal;
            }

            ctrV2CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
            CtrV2RegisterData reqData = new CtrV2RegisterData();
            reqData.byPASSW = passw;
            reqData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
            reqData.SetWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CtrObj.TOSes_0), 0);
            reqData.SetWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CtrObj.CallDataCenterForDataStrategy), 1);

            reqData.byNObjs = 2;

            CtrRegisterPacket pckQR = new CtrRegisterPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckQR, true);

            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER, CtrStructs.REGISTER);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Answer");
                    if (((CtrV2PfDataManager)BaseDataMan).EstraiDatiDwldCommParams(answPack, sr))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estratti dati di pre-download");
                        retVal = true;
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati di pre-download fallita");
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Answer");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }

            return retVal;
        }

        protected bool SetDwldCommunicationsParams(byte channel, byte[] passw, IStrategyResult sr, uint TOses_0, byte commType, byte numbOfTries)
        {
            bool retVal = false;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return retVal;
            }

            CtrBaseWriteRegisterData reqData = new CtrV2WriteRegisterData();
            reqData.byPASSW = passw;
            reqData.byPSES = 0;
            reqData.byNrObj = 2; //metto insieme il TOSess_0, ed il numero di tentativi.
            reqData.byTypeAttw = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;


            //Inserisco i dati per l'oggetto E.9.1
            CtrObj obj = CtrObj.TOSes_0;
            ushort id = (ushort)obj;
            int index = 0;
            reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            //Qualificatore
            reqData.SetWObjectsElementAtIndex(0, index++);

            //Valore (3 bytes)
            if ((TOses_0 & 0x00FFFFFF) == 0)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: il byte piu' alto dell'uint e' 0. il valore e' di 3 bytes");
            }

            reqData.SetWObjectsElementAtIndex((byte)((TOses_0 & 0x00FF0000) >> 16), index++);
            reqData.SetWObjectsElementAtIndex((byte)((TOses_0 & 0x0000FF00) >> 8), index++);
            reqData.SetWObjectsElementAtIndex((byte)(TOses_0 & 0x000000FF), index++);

            //Inserisco i dati per l'oggetto E.1.1
            //Obj.id
            obj = CtrObj.CallDataCenterForDataStrategy;

            id = (ushort)obj;
            reqData.SetWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
            reqData.SetWObjectsElementAtIndex((byte)(id & 0xFF), index++);

            //Qualificatore
            reqData.SetWObjectsElementAtIndex(0, index++);

            //Valore
            reqData.SetWObjectsElementAtIndex(commType, index++);
            reqData.SetWObjectsElementAtIndex(numbOfTries, index);

            CtrWriteRegisterPacket pckQR = new CtrWriteRegisterPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, channel, reqData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckQR, true);

            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK, CtrStructs.NONE);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Ack");
                    retVal = true;
                }
                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Nack");
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }

            return retVal;
        }

        protected bool DownloadProcedure(byte channel, byte[] passw, IStrategyResult sr)
        {
            int nRx = 0;
            bool retVal = true;
            ushort cmdId = 0;
            long position = 0;

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                retVal = false;
                return retVal;
            }

            //string firmwareFilePathName = ConfigurationHelper.GetFirmwareCompletePathName(procedureData.firmwareDownloadData.firmwareFileName);
            string firmwareFileName = ctrV2CommandManager.procedureData.firmwareDownloadData.firmwareFileName;
            LoggerManager.Debug($"ID {sr.IDTLT}: firmwareFileName: {firmwareFileName}");

            //leggere il file, e calcolarne il crc tramite calc_crc()
            //using (FileStream firmwareFile = new FileStream(firmwareFilePathName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))

            //Calcola il CRC del file
            //Questo calcolo implica la lettura in memoria dell'intero file. Dal momento che il CRC viene usato solo a fine download,
            //nel processo di attivazione, procedo al calcolo a pezzi via via che vengono letti e spediti
            //ushort CRC = ((CTRV2SocketProtocolPF)ctrv2SocketProtocol).calc_crc(firmwareFile);
            //LoggerManager.Debug("ID {0}: CRC = {1}", sr.IDTLT, CRC);
            UInt16 CRC = CRC16_MODBUS_l.Crc.Calculate(new byte[0]); //Inizializzazione del seed usando un array di dati vuoto

            //Devo inviare il comando di cancellazione e subito dopo un comando di 
            //scrittura
            int fileSize = (int)availableCommands.FirmwareCache.GetSize(firmwareFileName);
            if (fileSize <= 0)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Firmware file {firmwareFileName} non trovato, procedura di download abortita");
                ctrV2CommandManager.procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                return false;
            }
            LoggerManager.Debug($"ID {sr.IDTLT}: fileSize: {fileSize}");

            byte[] segmentToSend = new byte[(ctrv2PfSocketProtocol).segmentSize];

            int numberOfSegments = fileSize / ctrv2PfSocketProtocol.segmentSize;
            if (fileSize % ctrv2PfSocketProtocol.segmentSize > 0)
                numberOfSegments++;

            ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments = numberOfSegments;

            LoggerManager.Debug($"ID {sr.IDTLT}: ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments: {ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments}");

            position = 0;
            ushort blockIndex = 0;
            for (ushort segmentIndex = 0; segmentIndex < ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments; ++segmentIndex)
            {
                if (retVal)
                {
                    if (segmentIndex + 1 == ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments)
                    {
                        Array.Clear(segmentToSend, 0, segmentToSend.Length);
                    }

                    //prima devo inviare il comando di cancellazione
                    while ((blockIndex * ctrv2PfSocketProtocol.erasingBlockSize <= (segmentIndex + 1) * ctrv2PfSocketProtocol.segmentSize) && (retVal))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: sto cancellando il blockIndex {blockIndex} ossia fino all'indirizzo (blockIndex + 1 )* ctrv2SocketProtocol.erasingBlockSize: {(blockIndex + 1) * ctrv2PfSocketProtocol.erasingBlockSize}");
                        cmdId = ctrv2PfSocketProtocol.SendEraseCmd(blockIndex);
                        nRx = ctrv2PfSocketProtocol.ReceiveCmdAnswer(ref retVal, AnswerTimeout, (byte)DwldCommands.ERASE_BLOCK, cmdId);
                        LoggerManager.Debug($"ID {sr.IDTLT}: dopo la ReceiveCmdAnswer retVal: {retVal} nRx: {nRx}");
                        if (nRx > 0)
                        {
                            if (retVal)
                            {
                                blockIndex++;
                            }
                            else
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella cancellazione del blocco n. {blockIndex}");
                            }
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella cancellazione del blocco n. {blockIndex}");
                            retVal = false;
                        }
                    }

                    if (retVal)
                    {
                        int readBytes;
                        int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, (uint)position, (uint)ctrv2PfSocketProtocol.segmentSize, out byte[] readChunk);
                        if (readResult == 0)
                        {
                            if (readChunk.Length == ctrv2PfSocketProtocol.segmentSize)
                            {
                                segmentToSend = readChunk;
                            }
                            else if (readChunk.Length < ctrv2PfSocketProtocol.segmentSize)
                            {
                                Array.Copy(readChunk, 0, segmentToSend, 0, readChunk.Length);
                            }
                            else
                            {
                                LoggerManager.Info($"ID {sr.IDTLT}: Numero di bytes letti superiore alla lunghezza del segmento. Interrompo il download.");
                            }
                            position = position + ctrv2PfSocketProtocol.segmentSize;
                            readBytes = ctrv2PfSocketProtocol.segmentSize;
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                            break;
                        }

                        LoggerManager.Debug($"ID {sr.IDTLT}: Letti {readBytes} bytes, position: {position}");
                        CRC = CRC16_MODBUS_l.Crc.CalculateContinue(CRC, segmentToSend, 0, readBytes);   //Aggiornamento del CRC con la nuova lettura

                        string sSegment = LogHelper.HexFormat(segmentToSend);
                        LoggerManager.Debug($"ID {sr.IDTLT}: devo inviare il segmento: {segmentIndex} esimo: {sSegment}");

                        cmdId = ctrv2PfSocketProtocol.SendSegment(segmentToSend, (uint)(segmentIndex * ctrv2PfSocketProtocol.segmentSize));
                        nRx = ctrv2PfSocketProtocol.ReceiveCmdAnswer(ref retVal, AnswerTimeout, (byte)DwldCommands.WRITE_SEGMENT, cmdId);
                        LoggerManager.Debug($"ID {sr.IDTLT}: dopo la ReceiveCmdAnswer retVal: {retVal} nRx: {nRx}");
                        if (nRx > 0)
                        {
                            if (retVal)
                            {
                                LoggerManager.Debug($"ID {sr.IDTLT}: Segmento n. {segmentIndex} ricevuto correttamente");

                                ctrV2CommandManager.procedureData.firmwareDownloadData.downloadedSegments = (int)segmentIndex + 1;
                                LoggerManager.Debug("ID {0}: Percentuale di avanzamento: {1:0.0}%",
                                    anagrafica.IDTLT,
                                    ((float)ctrV2CommandManager.procedureData.firmwareDownloadData.downloadedSegments / (float)ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments) * (float)100);

                                sr.MeterInfo.DownloadStatus = $"{ctrV2CommandManager.procedureData.firmwareDownloadData.downloadedSegments}/{ctrV2CommandManager.procedureData.firmwareDownloadData.totalSegments}";
                            }
                            else
                            {
                                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nell'invio del segmento n. {segmentIndex}");
                            }
                        }
                        else
                        {
                            LoggerManager.Warn($"ID {sr.IDTLT}: Errore nell'invio del segmento n. {segmentIndex}");
                            retVal = false;
                        }
                    }
                }
            }

            //al termine della scrittura inviare il comando di validazione:
            if (retVal)
            {
                //A questo punto il calcolo del CRC è completo e si può procedere con lo swap dei byte come richiesto dal tipo di calcolo del CTR fiorentini
                CRC = (UInt16)((CRC << 8) | (CRC >> 8));
                LoggerManager.Debug($"ID {sr.IDTLT}: CRC: {CRC}");
                //if ((ctrV2CommandManager.procedureData.firmwareDownloadData.activationDate[0] == 0) &&
                //    (ctrV2CommandManager.procedureData.firmwareDownloadData.activationDate[1] == 0) &&
                //    (ctrV2CommandManager.procedureData.firmwareDownloadData.activationDate[2] == 0))
                //{
                //non è stata data la data di validità

                LoggerManager.Debug($"ID {sr.IDTLT}: Comando validate senza data");
                cmdId = ctrv2PfSocketProtocol.SendValidationCmd(CRC, (uint)fileSize);
                //}
                //else
                //{
                //    DateTime dt = new DateTime((int)ctrV2CommandManager.procedureData.firmwareDownloadData.activationDate[0] + 2000,
                //        (int)ctrV2CommandManager.procedureData.firmwareDownloadData.activationDate[1],
                //        (int)ctrV2CommandManager.procedureData.firmwareDownloadData.activationDate[2]);

                //    LoggerManager.Debug("ID {0}: Comando validate con data {1} ", sr.IDTLT, dt.ToString());
                //    //Il comando di validazione con data non è ancora stato implementato
                //    cmdId = protocol.sendValidationCmdDt(CRC, (uint)firmwareFile.Length, dt);
                //}

                nRx = ctrv2PfSocketProtocol.ReceiveCmdAnswer(ref retVal, AnswerTimeout, (byte)DwldCommands.VALIDATE_FIRMWARE, cmdId);
                if (nRx > 0)
                {
                    if (retVal)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Validazione del firmware andata a buon fine");
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella validazione del firmware");
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella validazione del firmware");
                    retVal = false;
                }
            }

            return retVal;
        }


        //Questo metodo di fatto non serve a niente, e dove viene chiamato si potrebbe chiamare
        //direttamente il metodo setDwldCommunicationsParams. Lo ho scritto solo per 
        //conformita' col caso download col cambio di SAC
        protected bool PostDownloadNoSacChange(byte channel, byte[] passw, IStrategyResult sr)
        {
            bool setDwldOk = false;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return setDwldOk;
            }

            uint TOses_0 = 300;
            byte commType = 1;
            byte numbOfTries = 1;

            LoggerManager.Debug($"ID {anagrafica.IDTLT}: TOses_0: {TOses_0} commType: {commType} numbOfTries: {numbOfTries}");

            setDwldOk = SetDwldCommunicationsParams(channel, passw, sr, TOses_0, commType, numbOfTries);
            if (setDwldOk)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Procedura terminata correttamente");
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Errore nella impostazione successive al download");
            }

            return setDwldOk;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;
            bool bResultFilled = false;
            try
            {

                if (!EstraiDati(ctrv2PfSocketProtocol.identificationAnswer, sr))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati identificationAnswer fallita");
                }
                else
                {
                    identExtracted = true;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati identificationAnswer riuscita");
                }

                if (!EstraiDati(ctrv2PfSocketProtocol.authenticationAnswer, sr))
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati authenticationAnswer fallita");
                }
                else
                {
                    authExtracted = true;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati authenticationAnswer riuscita");
                }

                //Recupero la password di profilo 0
                string strPwd = CtrKeyHelper.GetPassword(anagrafica, 0);
                if (string.IsNullOrEmpty(strPwd))
                {
                    //Password non presenti in anagrafica
                    LoggerManager.Warn($"ID {sr.IDTLT}: password non trovata");
                    sr.CommunicationResult = MeterCommunicationResult.KO_UnknownDevice;
                    return sr;
                }

                byte[] passw = StringByteHelper.StringToByteArray(strPwd);

                CheckConfigurationStatus(channel, passw, sr, ref bResultFilled);

                AdjustClock(channel, passw, sr);
                InitializeMeterIfNeeded(channel, passw);

                AskForPeriodicData(channel, passw, sr, ref bResultFilled);

                if ((!string.IsNullOrEmpty(sr.MeterInfo.VF)) && (!string.IsNullOrEmpty(anagrafica.VF)) && (sr.MeterInfo.VF != anagrafica.VF))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: sr.MeterInfo.VF: {sr.MeterInfo.VF} anagrafica.VF: {anagrafica.VF}");
                    PostDownloadNoSacChange(channel, passw, sr);
                }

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
            LoggerManager.Debug($"ID {anagrafica.IDTLT}: sr.CommunicationResult: {sr.CommunicationResult}");
            // se non e' stato certamente acquisito nessun dato, lo segnalo
            if ((!bResultFilled) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Nessun risultato acquisito");
                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
            }
            return sr;
        }

        private void CheckConfigurationStatus(byte channel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (sr.CurrentDeviceConfiguration.DeviceStatus != null)
            {
                //Se status == 0 non è configurato
                this.isNotConfigured = sr.CurrentDeviceConfiguration.DeviceStatus == 0;
            }
            else
            {
                //Questo nel caso in cui la estrazione dei dati della authentication answer sia fallita
                this.isNotConfigured = IsDeviceStateNotConfigured(channel, passw, sr, ref bResultFilled);
            }
            if (isNotConfigured)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT}: Apparato in stato NON CONFIGURATO. Metto mode a 2");
                SET_CLOCK_MODE = 2;
            }
        }

        //Per default non fa nulla (usare in caso di cicli, attese, etc.)
        public override void Terminate()
        {
        }

        protected override void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            CtrV2ExecuteData reqData = new CtrV2ExecuteData();
            reqData.byPASSW = passw;
            reqData.byPSES = 0;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.VisualizzaStampaMessaggio);

            CtrObj ctrObj = CtrObj.VisualizzaStampaMessaggio;
            string valueToSend = "0;255;10110100;10123123;" + message;
            byte[] value = mDataManager.FormatValue(ctrObj, valueToSend);
            if (value == null)
            {
                throw new ArgumentException($"Unsupported value type for object 0x{(ushort)ctrObj:X4}");
            }

            reqData.SetFData(value);


            CtrExecutePacket pckE = new CtrExecutePacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());
            pckE.ByStruct = (byte)(CtrStructs.REGISTER);

            ctrBaseProtocol.PackSend(pckE, true);

            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK, CtrStructs.NONE);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Ack");
                }
                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Nack");
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }
        }

        protected override bool IsDeviceStateNotConfigured(byte byChannel, byte[] passw, IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return false;
            }

            CtrV2RegisterData reqData = new CtrV2RegisterData();
            reqData.byPASSW = passw;
            reqData.byTypeAttr = (byte)CtrTypeAttr.VAL | (byte)CtrTypeAttr.QLF;
            reqData.SetWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CtrObj.StatoDispositivo), 0);
            reqData.byNObjs = 1;

            CtrRegisterPacket pckQR = new CtrRegisterPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckQR, true);

            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER, CtrStructs.REGISTER);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Answer");
                    if (EstraiDati(answPack, sr))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estratto stato dispositivo: {sr.CurrentDeviceConfiguration.DeviceStatus ?? 0}");
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione stato dispositivo fallita");
                    }
                    bResultFilled = true;
                }
                else
                {
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Answer");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }

            const byte deviceIsConfigured = 1;
            return (sr.CurrentDeviceConfiguration.DeviceStatus ?? deviceIsConfigured) == 0;
        }


        public override void SendConfigurationStatus(byte byChannel, byte[] passw, CtrConfigurationChange modo)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Per un errore di tipo {executeResult} non eseguo il metodo.");
                return;
            }

            CtrV2ExecuteData reqData = new CtrV2ExecuteData();
            reqData.byPASSW = passw;
            reqData.byPSES = 0;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)CtrObj.SetConfigurationStatus);

            byte[] fdata = new byte[1];
            fdata[0] = (byte)modo;
            reqData.SetFData(fdata);


            CtrExecutePacket pckE = new CtrExecutePacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, reqData.StructToByteArray());

            ctrBaseProtocol.PackSend(pckE, true);

            CtrPacket answPack;
            int nRx = ctrBaseProtocol.ReceiveUnpack(out answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = ctrBaseProtocol.ValidaPacchettoRx(answPack, CtrFunctions.APP_ACK, CtrStructs.NONE);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Ack");
                }
                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT}: Ricevuto pacchetto di tipo Nack");
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack");
                }
            }
            else
            {
                executeResult = ctrBaseProtocol.MapReceiveError(nRx);
            }
        }

        private void InitializeMeterIfNeeded(byte byChannel, byte[] passw)
        {
            if (this.isNotConfigured)
            {
                LoggerManager.Debug("Impostazione stato a 'Configurato'");
                SendConfigurationStatus(byChannel, passw, CtrConfigurationChange.ValidaPrimaConfigurazione);
            }
        }


        #region Metodi per il mobile

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetDiag(byte[] passw)
        {
            CtrV2ExecuteData reqData = (CtrV2ExecuteData)ctrv2PfSocketProtocol.PrepareFrdiagPacket(passw);
            return CtrV2SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendResetEvents(byte[] passw)
        {
            CtrV2ExecuteData reqData = ctrv2PfSocketProtocol.PrepareFrcePacket(passw);
            return CtrV2SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFcall(byte[] passw, byte dceNumber, CtrFcallMode modo)
        {
            CtrV2ExecuteData reqData = ctrv2PfSocketProtocol.PrepareFcallPacket(passw, dceNumber, modo);
            return CtrV2SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFsosbat(byte[] passw, InfoSosBat[] infoSosBats)
        {
            CtrV2ExecuteData reqData = PrepareFSostBatPacket(passw, infoSosBats);
            return CtrV2SendWriteExecutePacket(reqData);
        }
        public CtrV2ExecuteData PrepareFSostBatPacket(byte[] passw, InfoSosBat[] infoSosBats)
        {
            if (infoSosBats?.Length != 4)
                throw new ArgumentException("Array of Infos for battery substitution is null or doesn't contains four entries");

            byte[] bytes = infoSosBats.Select(isos => isos.BatteryTypeAndNumber).ToArray();

            return ctrv2PfSocketProtocol.PrepareFSostBatPacket(passw, bytes);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFdsig(byte[] passw, Sigilli idSigillo)
        {
            CtrV2ExecuteData reqData = ctrv2PfSocketProtocol.PrepareFdsigPacket(passw, idSigillo);
            return CtrV2SendWriteExecutePacket(reqData);
        }

        public override (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) SendFasig(byte[] passw, Sigilli idSigillo)
        {
            CtrV2ExecuteData reqData = ctrv2PfSocketProtocol.PrepareFasigPacket(passw, idSigillo);
            return CtrV2SendWriteExecutePacket(reqData);
        }


        public (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) CtrV2SendWriteExecutePacket(CtrV2ExecuteData ctrV2ExecuteData)
        {
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Per un errore di tipo {executeResult} non eseguo il metodo.");
                return (executeResult, StatoPacchetto.Pacchetto_atteso);
            }

            (MeterCommunicationResult CommunicRes, StatoPacchetto PacketStatus) retVal = SendWriteExecutePacket(ctrV2ExecuteData, 0);
            executeResult = retVal.CommunicRes;
            return retVal;
        }

        #endregion Metodi per il mobile
    }
}
