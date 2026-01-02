using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.HAL.Protocols;
using System.Globalization;
using System.IO;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Collections;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public class CTRV2_Socket_PF_Rx_Strategy : CTRBaseStrategy
    {
        protected new const int IndicativeNumberOfTraceRequests = 40;
        protected const byte MaxNumberOfEventsInAQuery = 10;
        private bool authExtracted = false;
        private const string CiaExplorerMini = "ExM-1";
        private const string CiaExplorerZero = "ExZ-1";

        //Desidero sovrascrivere ProcedureData perchè è una classe diversa da quella 
        //descritta in CTRBaseStrategy.cs. Modifica apportata per il download fiorentini
        protected new ProcedureData procedureData = new ProcedureData();
        private bool setClockAnswerOk = false;


        public CTRV2_Socket_PF_Rx_Strategy(CTRV2SocketProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new CTRV2_PF_DataManager();
            //waitForEndSessionAnswer = true; //in realta' e' inutile perche' e' inizializzato a true anche nella classe CTRBaseStrategy
            waitForEndSessionAnswer = false; //qui e' necessario perche' nella classe CTRBaseStrategy e' a true
        }

        private CTRV2SocketProtocol protocol
        {
            get
            {
                //LoggerManager.Debug("baseProtocol.GetType() = {0}", baseProtocol.GetType();
                if (baseProtocol.GetType() == typeof(CTRV2SocketProtocolPF))
                {
                    return (CTRV2SocketProtocolPF)baseProtocol;
                }
                else
                {
                    return (CTRV2SocketProtocol)baseProtocol;
                }
            }
        }

        protected CTRV2Q_ExecuteData prepareExecutePacket(byte[] passw, CTRObj ctrObject)
        {
            CTRV2Q_ExecuteData reqData = new CTRV2Q_ExecuteData();
            DateTime validityDate = DateTime.Now;
            byte[] bytesValidityDate = new byte[] { (byte)(validityDate.Year - 2000), (byte)validityDate.Month, (byte)validityDate.Day };

            reqData.byPASSW = passw;
            reqData.byPSES = 0;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObject);
            return reqData;

        }

        protected virtual CTRV2Q_ExecuteData prepareFDSIGPacket(byte[] passw, Sigilli sigillo)
        {

            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.DisattivaSigilli);
            reqData.setByFDataElementAtIndex((byte)sigillo, 0);
            //Era 1, portato a 6 perchè alcuni vecchi IGS lo interpretano come numero di minuti e non numero di ore.
            reqData.setByFDataElementAtIndex(6, 1);
            return reqData;
        }

        public CtrPacket GetResetNumeroEventiMetrologiciPacket(byte channel, byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = PrepareFRCEPacket(passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        public CtrPacket GetResetDiagnosticaPacket(byte channel, byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = prepareFRDiagnPacket(passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        public CtrPacket GetChiamataAlSacPacket(byte channel, byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = PrepareFCALLPacket(passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        protected CTRV2Q_ExecuteData PrepareFCALLPacket(byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.ForceCall);
            reqData.setByFDataElementAtIndex(1, 0);
            reqData.setByFDataElementAtIndex(2, 1);
            return reqData;
        }

        private CTRV2Q_ExecuteData prepareFRDiagnPacket(byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.ResetDiagnosticaV2);
            return reqData;
        }

        protected virtual CTRV2Q_ExecuteData prepareFSMODPacket(byte[] passw, ConfigurationChange modo)
        {
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SetConfigurationStatus);
            reqData.setByFDataElementAtIndex((byte)modo, 0);
            return reqData;
        }

        public override CtrPacket GetSendConfigurationStatusPacket(byte channel, byte[] passw, ConfigurationChange modo)
        {
            CTRV2Q_ExecuteData reqData = prepareFSMODPacket(passw, modo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        protected CTRV2Q_ExecuteData PrepareFRCEPacket(byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.ResetCodaEventi);
            return reqData;
        }

        protected virtual CTRV2Q_ExecuteData prepareFASIGPacket(byte[] passw, Sigilli sigillo)
        {
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.AttivaSigilli);
            reqData.setByFDataElementAtIndex((byte)sigillo, 0);
            return reqData;
        }

        internal override CtrPacket GetDisattivaSigilloPacket(IDeviceModel model, Sigilli sigillo)
        {
            CTRV2Q_ExecuteData reqData = prepareFDSIGPacket(model.User0Password, sigillo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 1, reqData);
        }

        internal override CtrPacket GetAttivaSigilloPacket(IDeviceModel model, Sigilli sigillo)
        {
            CTRV2Q_ExecuteData reqData = prepareFASIGPacket(model.User0Password, sigillo);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, 1, reqData);
        }

        public override CtrPacket GetAdjustClockPacket(int channel, int stato, int timezone, byte[] passw)
        {
            ClockValue currentTime = SyncNow(timezone);
            currentTime.When = DateTime.UtcNow.AddHours(currentTime.Gmt + (currentTime.IsLegal ? 1 : 0));
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SetClock);
            reqData.byPASSW = passw;
            reqData.byPSES = 0;
            // reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.SetClock);           
            reqData.setByFDataElementAtIndex(stato != 0 ? (byte)0 : (byte)2, 0);
            reqData.setByFDataElementAtIndex((byte)(currentTime.When.Year - 2000), 1);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Month, 2);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Day, 3);
            reqData.setByFDataElementAtIndex(currentTime.DayOfWeek, 4);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Hour, 5);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Minute, 6);
            reqData.setByFDataElementAtIndex((byte)currentTime.When.Second, 7);
            reqData.setByFDataElementAtIndex((byte)currentTime.Gmt, 8);
            reqData.setByFDataElementAtIndex(currentTime.IsLegal ? (byte)1 : (byte)0, 9);

            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, (byte)channel, reqData);
        }

        public CtrPacket GetCambioBatteriePacket(byte channel, InfoSostituzioneBatterie[] infoBattery, byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = prepareF_SOSBATPacket(infoBattery, passw);
            return protocol.CreateCtrPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData);
        }

        protected CTRV2Q_ExecuteData prepareF_SOSBATPacket(InfoSostituzioneBatterie[] infoBattery, byte[] passw)
        {
            CTRV2Q_ExecuteData reqData = prepareExecutePacket(passw, CTRObj.SostituzioneBatterieXpPf);
            int byteCounter = 0;
            foreach (InfoSostituzioneBatterie infoB in infoBattery)
            {
                uint battByteValue = (infoB.uTipo << 4) + infoB.uNumero;
                reqData.setByFDataElementAtIndex((byte)battByteValue, byteCounter);
                byteCounter++;
            }
            return reqData;
        }

        public override void AskForMeterConfigurationParameters(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                List<CTRObj> ctrObjectList = new List<CTRObj>();
                if (identExtracted == false)
                {
                    LoggerManager.Debug("PDR:{0} Non sono riuscito a recuperare i dati dalla authentication", sr.CODUTE);
                    ctrObjectList.Add(CTRObj.StatoDispositivo);
                }
                ctrObjectList.Add(CTRObj.StatoSigilli);
                ctrObjectList.Add(CTRObj.WakeUp);
                ctrObjectList.Add(CTRObj.RifTelSAC1);
                ctrObjectList.Add(CTRObj.RifTelSAC2);
                ctrObjectList.Add(CTRObj.CfgSpontanee0);
                ctrObjectList.Add(CTRObj.CfgSpontanee1);
                //ctrObjectList.Add(CTRObj.CfgSpontanee2);  non supportato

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
                //ctrObjectList.Add(CTRObj.ZbI); Questo oggetto non esiste in CTRV2.
                ctrObjectList.Add(CTRObj.PCSIV2);
                //Composizione del gas

                //Riferimenti del server
                ctrObjectList.Add(CTRObj.RifTelServer1);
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
                ctrObjectList.Add(CTRObj.ImpVm);
                //La risposta dei misuratori Fiorentini ad una richiesta dell'oggetto Imp_Vbs (13.7.2) è uguale a quella che si ottiene per i 
                //riferimenti del server successivi al primo: ottengo un NACK con causale 0x41 (Accesso negato) se la versione del firmware è
                //la 02v50, ed ottengo una risposta con qualificatore ad invalido (FF) se la versione del firmware è la 02v51. Anche in questo
                //caso non riesco mai ad ottenere l'oggetto richiesto.
                //ctrObjectList.Add(CTRObj.Imp_Vbs);
                ctrObjectList.Add(CTRObj.Pb);
                ctrObjectList.Add(CTRObj.Pris);
                ctrObjectList.Add(CTRObj.Tb);
                ctrObjectList.Add(CTRObj.Tris);

                CTRObj[] registerBIDs = ctrObjectList.ToArray();
                AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        //Per Fiorentini, oltre all'oggetto AllPa che contiene la versione firmware leggo anche l'oggetto 9.2.5 che contiene
        //la maior e minor version. (Li ricavo dalle risposte ad identification ed authentication
        protected override void AskForMeterInformation(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    List<CTRObj> ctrObjectList = new List<CTRObj>();
                    if (identExtracted == false)
                    {
                        //LoggerManager.Debug("PDR:{0} Non sono riuscito a recuperare AllPa dalla authentication", sr.CODUTE);
                        ctrObjectList.Add(CTRObj.AllPa);
                    }

                    ctrObjectList.Add(CTRObj.BatterieAutonomiaResidua);

                    if (authExtracted == false)
                    {
                        //Non sono riuscito a recuperare il software id dalla authentication
                        //LoggerManager.Debug("PDR:{0} Non sono riuscito a recuperare SFTW dalla authentication", sr.CODUTE);
                        ctrObjectList.Add(CTRObj.IdentifSW);
                    }
                    CTRObj[] registerBIDs = ctrObjectList.ToArray();

                    AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        public override void AskForCategoryRegisterAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, bool tmCheck)
        {
            if (executeResult == CommunicationResult.OK)
            {
                byte numberOfIDsInAQuery = 0;
                CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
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

                    if ((numberOfIDsInAQuery == MaxNumberOfIDsInAQuery) || (index == objectsToQuery.Length - 1))
                    {
                        CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                        LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket per categoria={1} sla={2}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA);
                        protocol.PackSend(pckQR, true);
                        LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                        // attende il pacchetto di Answer Register e lo interpreta
                        CtrPacket answPack = new CtrPacket();
                        int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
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
                        //LoggerManager.Debug("PDR:{0} Ancora la PDU non è piena", sr.CODUTE);
                    }

                    if ((numberOfIDsInAQuery == MaxNumberOfIDsInAQuery) && (index < objectsToQuery.Length - 1))
                    {
                        //Ho riempito la PDU, ma ancora non ho finito gli oggetti: devo creare una nuova PDU.
                        //LoggerManager.Debug("PDR:{0} Ho riempito la PDU, ma ancora non ho finito gli oggetti. Creo una nuova PDU.", sr.CODUTE), LoggerLevel.Information, LoggerType.TextFile);
                        reqData = new CTRV2Q_RegisterData();
                        numberOfIDsInAQuery = 0;
                        reqData.byPASSW = passw;
                        reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    }
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected override void AskForTableTraceAnyAux(CTRObj[] categoryIDs, byte byChannel, byte[] passw, byte byPeriod, StrategyResult sr, ref bool bResultFilled)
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

                                CTRV2Q_TraceData reqData = fillCTRTraceDataPkt(categoryIDs[index], passw, byPeriod, when);
                                CTRQ_TracePacket pckT = new CTRQ_TracePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TracePacket per classe={1} sla={1} ID={3:x2}, CtrObj:{4}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA, UintHelper.SwapUshort((ushort)reqData.wIdObj), categoryIDs[index]);
                                protocol.PackSend(pckT, true);
                                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TracePacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                                // attende il pacchetto di Answer Trace e lo interpreta
                                CtrPacket answPack = new CtrPacket();
                                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                                if (nRx > 0)
                                {
                                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Trace);
                                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                                    {
                                        if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
                                        {
                                            //E' la prima risposta dopo un certo numero di NACK iniziali.
                                            LoggerManager.Debug("PDR:{0} E' la prima risposta dopo {1} NACK iniziali", sr.CODUTE, numbOfConsecutiveNacks);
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
                                            if (categoryIDs[index] == CTRObj.PH)
                                            {
                                                AskForErrorTotalizers(byChannel, passw, when, objProps, sr, ref bResultFilled);
                                            }
                                        }
                                        if (categoryIDs[index] != CTRObj.PH)
                                        {
                                            // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                                            bResultFilled = true;
                                            if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
                                                TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
                                        }
                                    }
                                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                                    {
                                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto NACK", sr.CODUTE);
                                        AckNackPacket nackPkt = new AckNackPacket(answPack);
                                        //Incremento il numero dei NACK consecutivi
                                        numbOfConsecutiveNacks++;
                                        sr.risposteNackAlleTrace++;

                                        if (nackPkt.AckNackCode == CTRAckNackCode.AccDen)
                                        {
                                            //Password errata
                                            executeResult = CommunicationResult.WrongPassword;
                                            break;
                                        }

                                        if (!protocol.isATemporaryNack(nackPkt.AckNackCode))
                                        {
                                            ((CTR_DataManager)BaseDataMan).addNullValidityTrace(sr, when, objProps.destNameCode);
                                            if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
                                                TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
                                        }
                                    }
                                    else
                                    {
                                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non atteso", sr.CODUTE);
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
                    LoggerManager.Debug("PDR:{0} Lista degli oggetti da richiedere vuota", sr.CODUTE);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }

            if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
            {
                //Sono arrivato in fondo senza risposte valide.
                LoggerManager.Debug("PDR:{0} Fine metodo, nessuna risposta, {1} NACK consecutivi, esito {2} data rif = {3}", sr.CODUTE, numbOfConsecutiveNacks, executeResult, when.ToString());
            }
            ((CTR_DataManager)BaseDataMan).clearNullValidityTraceList();
            LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
        }

        //Questo è identico a quello nella CTRBase ma differisce per il tipo ritornato.
        //TODO: Sarebbe bello riuscire ad eliminare il CTRV2Q_TraceData
        protected new CTRV2Q_TraceData fillCTRTraceDataPkt(CTRObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CTRV2Q_TraceData reqData = new CTRV2Q_TraceData();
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
                    //Attenzione!! Gli Explorer plus di Fiorentini non segue lo standard. Gli Explorer mini si.
                    //La specifica dice che se nelle query trace orarie metto h = 0xFF il misuratore deve rispondere con tutti i campioni del 
                    //giorno gas, indipendentemente dal valore di count. I Fiorentini lo fanno solo alcune volte. Per avere la certezza di 
                    //ricevere la risposta con tutti i campioni bisogna mettere h = 1 (prima ora del giorno gas) e Count = 0x19 (25 campioni)
                    //reqData.byDataStartHQ = 0xFF; //Tutti 
                    //reqData.byCountQ = 0;
                    reqData.byDataStartHQ = 0x01; //OFG
                    reqData.byCountQ = 0x19;  //25 campioni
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

        //Questo è identico a quello nella CTRBase ma differisce per il tipo ritornato.
        //TODO: Sarebbe bello riuscire ad eliminare il CTRV2Q_TraceData
        protected new CTRV2Q_TraceCData fillCTRTraceCDataPkt(CTRObj ctrObj, byte[] passw, byte byPeriod, DateTime when)
        {
            CTRV2Q_TraceCData reqData = new CTRV2Q_TraceCData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)ctrObj);
            reqData.byDataRifA = (byte)(when.Year - 2000);
            reqData.byDataRifM = (byte)when.Month;
            reqData.byDataRifG = byPeriod == 3 ? (byte)0 : (byte)when.Day;
            return reqData;
        }


        private void AskForErrorTotalizers(byte byChannel, byte[] passw, DateTime when, CTRObjProps objProps, StrategyResult sr, ref bool bResultFilled)
        {
            bool received = false;

            //L'Explorer Mini e l'Explorer Zero non registrano il TotVmeG, quando gli viene chiesto il TotVmeG ad rispondono con un NACK con codice 0x46
            //(campi dati errato). Quindi tanto vale non fare la richiesta e risparmiare un pacchetto.
            if ((sr.MeterInfo.CIA != CiaExplorerMini) && (sr.MeterInfo.CIA != CiaExplorerZero))
            {
                received = AskForTotVmeg(byChannel, passw, when, objProps, sr, ref bResultFilled);
            }

            if (!received)
            {
                AskForTotVmePF(byChannel, passw, when, objProps, sr, ref bResultFilled);
            }

            //Chiamo comunque il metodo per la rimozione, tanto al suo interno scorre tutte le traces PH e rimuove solo quella che non ha il totalizzatore     
            removePHEntry(byChannel, passw, when, objProps, sr, ref bResultFilled);
        }

        private bool AskForTotVmeg(byte byChannel, byte[] passw, DateTime when, CTRObjProps objProps, StrategyResult sr, ref bool bResultFilled)
        {
            bool received = false;
            CTRV2Q_TraceData reqData = new CTRV2Q_TraceData();
            reqData = new CTRV2Q_TraceData();
            reqData.byPASSW = passw;
            reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.TotVmeG);
            reqData.byPeriod = 3;
            reqData.byDataStartA = (byte)(when.Year - 2000);
            reqData.byDataStartM = (byte)when.Month;
            reqData.byDataStartG = (byte)when.Day;
            reqData.byDataStartHQ = 0;
            reqData.byCountQ = 1;        //chiede solo il valore per il giorno relativo alle traces

            CTRQ_TracePacket pckT = new CTRQ_TracePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

            LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TraceCPacket per richiesta ID={1:x2}", sr.CODUTE, UintHelper.SwapUshort((ushort)reqData.wIdObj));
            protocol.PackSend(pckT, true);
            LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TraceCPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

            // attende il pacchetto di Answer Trace e lo interpreta
            CtrPacket answPack = new CtrPacket();
            int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
            if (nRx > 0)
            {
                StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Trace);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                    if (!((CTRV2_PF_DataManager)(BaseDataMan)).EstraiTotVmeG(answPack, sr))
                    {
                        LoggerManager.Debug("PDR:{0} Estrazione dati fallita", sr.CODUTE);
                    }
                    else
                    {
                        LoggerManager.Debug("PDR:{0} Estrazione dati riuscita", sr.CODUTE);
                        received = true;
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                }
            }
            else
            {
                executeResult = protocol.mapReceiveError(nRx);
            }

            // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
            bResultFilled = true;
            return received;
        }

        private void AskForTotVmePF(byte byChannel, byte[] passw, DateTime when, CTRObjProps objProps, StrategyResult sr, ref bool bResultFilled)
        {
            //Devo chiedere il valore di TotVmePf
            //Se la data della richiesta del Tot_vme_g è nel mese corrente (periodo di fatturazione corrente) 
            //allora posso sostituire il tot_vme_g con il tot_vme_pf
            if ((when.Year == DateTime.Today.Year) &&
                (when.Month == DateTime.Today.Month))
            {
                LoggerManager.Debug("PDR:{0} La richiesta di TotVmeG era nel mese corrente, posso sostituirlo con il tot_vme_pf", sr.CODUTE);
                CTRObj[] registerBIDs = new CTRObj[] { CTRObj.TotVmePf };
                AskForCategoryRegisterAnyAux(registerBIDs, byChannel, passw, sr, ref bResultFilled, false);
            }
            else
            {
                LoggerManager.Debug("PDR:{0} La richiesta di TotVmeG era in un mese diverso dal corrente, non posso sostituirlo con il tot_vme_pf", sr.CODUTE);
            }
        }

        private void removePHEntry(byte byChannel, byte[] passw, DateTime when, CTRObjProps objProps, StrategyResult sr, ref bool bResultFilled)
        {

            //Se non ho ottenuto anche il tot_vme_g (o il tot_vme_pf) devo rimuovere la trace PH appena inserita.
            //Ma solo se è relativa al mese corrente altrimenti potrei perdere la trace per sempre.
            //Supponendo di avere un explorer mini che non risponde alle richieste di tot_Vme_g devo sostituire
            //con le tot_vme_pf, ma le richieste della tot_vme_pf le faccio solo per il mese corrente quindi, se
            //rimuovessi una trace p_h senza totalizzatore, ma relativa al mese passato, il giorno successivo verrebbe
            //chiesta nuovamente, ma alla fine mancherebbe ancora il valore del totalizzatore perchè l'explorer mini 
            //non risponde al tot_vme_g ed io non farei la richiesta per il tot_vme_pf, quindi rimuoverei nuovamente la trace
            //ed entrerei in un circolo vizioso.
            bool missingTotVme = false;
            MeterTrace currTrace;
            for (int i = 0; i < sr.Trace.Count; i++)
            {
                currTrace = sr.Trace.ElementAt(i);

                ////Debug
                //if (currTrace.Grandezza == OutType.PH)
                //{
                //    LoggerManager.Debug("PDR:{0} currTrace.DataRif.Day = {1}, currTrace.CheckTot = {2}", sr.CODUTE, currTrace.DataRif.Day, currTrace.CheckTot);
                //}
                ////Debug

                if ((currTrace.Grandezza == OutType.PH) && (currTrace.DataRif.Date == when.Date) &&
                    //(currTrace.DataRif.Year == when.Year) &&
                    //(currTrace.DataRif.Month == when.Month) &&
                    //(currTrace.DataRif.Day == when.Day) &&
                    //Devo eliminarle solo se sono di questo mese
                    (currTrace.DataRif.Year == DateTime.Today.Year) &&
                    (currTrace.DataRif.Month == DateTime.Today.Month) &&
                    (currTrace.CheckTot == TMDeviceReadingValidity.SkipSavingForBug)
                    )
                {
                    LoggerManager.Debug("PDR:{0} Rimuovo la meterTrace del PH per il giorno {1}/{2}/{3}", sr.CODUTE, currTrace.DataRif.Day, currTrace.DataRif.Month, currTrace.DataRif.Year);
                    sr.Trace.RemoveAt(i);
                    missingTotVme = true;
                }
            }

            if (missingTotVme == false)
            {
                if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
                    TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
            }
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

                            LoggerManager.Debug("PDR:{0} Inizio " + stringaLog, sr.CODUTE, byPeriod, when);

                            for (int index = 0; index < categoryIDs.Length; index++)
                            {
                                CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)categoryIDs[index]);

                                if (objProps == null)
                                {
                                    LoggerManager.Warn("PDR:{0} Proprietà non definite per l'oggetto 0x{1:x2}", sr.CODUTE, (ushort)categoryIDs[index]);
                                    continue;
                                }

                                if (TraceMeasures.Instance.IsMeasurePresent(anagrafica.CODUTE, objProps.destNameCode.ToString(), when))
                                    continue;

                                //Incremento il contatore solo se ricevo ACK o ANSWER
                                //numberOfTraceRequested++;

                                CTRV2Q_TraceCData reqData = fillCTRTraceCDataPkt(categoryIDs[index], passw, byPeriod, when);
                                CTRQ_TraceCPacket pckTC = new CTRQ_TraceCPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TraceCPacket per classe={1} sla={2} ID={3:x2}", sr.CODUTE, anagrafica.CLA, anagrafica.CODSLA, UintHelper.SwapUshort((ushort)reqData.wIdObj));
                                protocol.PackSend(pckTC, true);
                                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TraceCPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                                // attende il pacchetto di Answer Trace e lo interpreta
                                CtrPacket answPack = new CtrPacket();
                                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                                if (nRx > 0)
                                {
                                    bool toBreak = false;
                                    ParseTableTraceCAnyAux(answPack, sr, ref numberOfTraceRequested, ref numberOfTraceRequested, ref bResultFilled,
                                        () =>
                                        {
                                            if (!TraceMeasures.IsCtrTraceMeasuredAcquired(sr, when, objProps))
                                                TraceMeasures.Instance.MeasureAcquired(anagrafica.CODUTE, objProps.destNameCode.ToString(), when);
                                        },
                                        () => { ((CTR_DataManager)BaseDataMan).addNullValidityTrace(sr, when, objProps.destNameCode); },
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
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
            if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
            {
                //Sono arrivato in fondo senza risposte valide.
                LoggerManager.Debug("PDR:{0} Fine metodo, nessuna risposta, {1} NACK consecutivi, esito {2} data rif = {3}", sr.CODUTE, numbOfConsecutiveNacks, executeResult, when.ToString());
            }
            ((CTR_DataManager)BaseDataMan).clearNullValidityTraceList();
            LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
        }

        public override void ParseTableTraceCAnyAux(CtrPacket answPack, StrategyResult sr)
        {
            int numbOfConsecutiveNacks = 0;
            int numberOfTraceRequested = 0;
            bool bResultFilled = false;
            bool toBreak = false;
            ParseTableTraceCAnyAux(answPack, sr, ref numbOfConsecutiveNacks, ref numberOfTraceRequested, ref bResultFilled, null, null, ref toBreak);
        }

        private void ParseTableTraceCAnyAux(CtrPacket answPack, StrategyResult sr, ref int numbOfConsecutiveNacks, ref int numberOfTraceRequested, ref bool bResultFilled,
            Action actionTraceMeasure, Action actionNullValidityTrace,
            ref bool toBreak)
        {
            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.TraceC);
            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
            {
                if ((numberOfTraceRequested == 0) && (numbOfConsecutiveNacks > 0))
                {
                    //E' la prima risposta dopo un certo numero di NACK iniziali.
                    LoggerManager.Debug("PDR:{0} E' la prima risposta dopo {1} NACK iniziali", sr.CODUTE, numbOfConsecutiveNacks);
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
                }

                // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                bResultFilled = true;
                if (actionTraceMeasure != null)
                    actionTraceMeasure();
            }
            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
            {
                LoggerManager.Warn("PDR:{0} Ricevuto pacchetto NACK", sr.CODUTE);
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

                if (!protocol.isATemporaryNack(nackPkt.AckNackCode))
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

        protected override void AskForTableAnyAux(byte byChannel, byte[] passw, CTRStruct tableStructure, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    //qui uso CTRV2Q_TableData di 130 bytes perchè dentro il CTRV2SocketProtocol.packSend uso CTRDataPacket che ha un packetData di 130 bytes.
                    CTRV2Q_TableData reqTableData = new CTRV2Q_TableData();
                    reqTableData.byPASSW = passw;
                    CTRQ_TablePacket pckQTable = new CTRQ_TablePacket(CTRV2SocketProtocol.broadcastAddress, 0, byChannel, (byte)tableStructure, reqTableData.structToByteArray());

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TablePacket", sr.CODUTE);
                    protocol.PackSend(pckQTable, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TablePacket; in attesa della risposta", sr.CODUTE);

                    // attende il pacchetto di Answer Table e lo interpreta
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.SIgnore);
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
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        //public override ClockValue GetDeviceClockValue(byte[] passw)
        //{
        //    LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
        //    ClockValue clockValue = null;
        //    try
        //    {
        //        if (executeResult == CommunicationResult.OK)
        //        {
        //            CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
        //            reqData.byPASSW = passw;
        //            reqData.byTypeAttr = (byte)CTRTypeAttr.VAL | (byte)CTRTypeAttr.QLF;
        //            reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.ClockLongFormat), 0);
        //            reqData.byNObjs = 1;

        //            CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, 0, reqData.structToByteArray());

        //            LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", anagrafica.CODUTE);
        //            protocol.PackSend(pckQR, true);
        //            LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", anagrafica.CODUTE);

        //            CtrPacket answPack = new CtrPacket();
        //            int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
        //            if (nRx > 0)
        //            {
        //                StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunctions.ANSWER, CTRStructs.REGISTER);
        //                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
        //                {
        //                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", anagrafica.CODUTE);
        //                    clockValue = new ClockValue();
        //                    if (((CTRV2_PF_DataManager)BaseDataMan).ExtractClockValue(answPack.packetData, 2, clockValue))
        //                    {
        //                        LoggerManager.Debug("PDR:{0} Estratto clock dal dispositivo: {1}", anagrafica.CODUTE, clockValue.When);
        //                    }
        //                    else
        //                    {
        //                        LoggerManager.Debug("PDR:{0} Estrazione clock dal dispositivo fallita", anagrafica.CODUTE);
        //                    }
        //                }
        //                else
        //                {
        //                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto non di tipo Answer", anagrafica.CODUTE);
        //                }
        //            }
        //            else
        //            {
        //                executeResult = protocol.mapReceiveError(nRx);
        //            }
        //        }
        //        else
        //        {
        //            LoggerManager.Debug("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
        //        }
        //    }
        //    finally
        //    {
        //        LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
        //    }
        //    return clockValue;
        //}

        // Generalizzata e spostata in CTRBaseStrategy
        //public override bool GetClock(byte[] passw, out ClockValue clockValue)
        //{
        //    LoggerManager.Debug("Inizio metodo");
        //    clockValue = null;
        //    try
        //    {
        //        CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
        //        reqData.byPASSW = passw;
        //        reqData.byTypeAttr = (byte)CTRTypeAttr.VAL | (byte)CTRTypeAttr.QLF;
        //        reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.ClockLongFormat), 0);
        //        reqData.byNObjs = 1;

        //        CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, 0, reqData.structToByteArray());

        //        LoggerManager.Debug("Preparato messaggio CTRQ_RegisterPacket");
        //        protocol.PackSend(pckQR, true);
        //        LoggerManager.Debug("Inviato messaggio CTRQ_RegisterPacket");

        //        CtrPacket answPack = new CtrPacket();
        //        int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
        //        if (nRx > 0)
        //        {
        //            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunctions.ANSWER, CTRStructs.REGISTER);
        //            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
        //            {
        //                LoggerManager.Debug("Ricevuto pacchetto di tipo Answer");
        //                if (2 + answPack.packetData.Length <= 11)
        //                {
        //                    LoggerManager.Debug("valore raw del clock troppo corto", LoggerLevel.Warning, LoggerType.TextFile);
        //                    return CommunicationResult.OK;
        //                }
        //                ushort clockObjectId = (ushort)(answPack.packetData[2 + 0] << 8 + answPack.packetData[2 + 1]);
        //                if (clockObjectId != (ushort)CTRObj.ClockLongFormat)
        //                {
        //                    LoggerManager.Debug("id dell'oggetto {0:x2} non è uguale a quello del clock", clockObjectId), LoggerLevel.Warning, LoggerType.TextFile);
        //                    return CommunicationResult.OK;
        //                }

        //                if (BaseDataManager.isAValidDate(2000 + answPack.packetData[2 + 3],
        //                   answPack.packetData[2 + 4],
        //                   answPack.packetData[2 + 5],
        //                   answPack.packetData[2 + 7],
        //                   answPack.packetData[2 + 8],
        //                   answPack.packetData[2 + 9]))
        //                {
        //                    clockValue = new ClockValue();
        //                    clockValue.When = new DateTime(
        //                    2000 + answPack.packetData[2 + 3],
        //                    answPack.packetData[2 + 4],
        //                    answPack.packetData[2 + 5],
        //                    answPack.packetData[2 + 7],
        //                    answPack.packetData[2 + 8],
        //                    answPack.packetData[2 + 9],
        //                    DateTimeKind.Local);

        //                    clockValue.DayOfWeek = answPack.packetData[2 + 6];
        //                    clockValue.Gmt = (sbyte)answPack.packetData[2 + 10];
        //                    clockValue.IsLegal = answPack.packetData[2 + 11] != 0;

        //                    return CommunicationResult.OK;
        //                }
        //                else
        //                {
        //                    LoggerManager.Debug("Errore nella lettura della data", LoggerLevel.Warning, LoggerType.TextFile);
        //                    return CommunicationResult.OK;
        //                }
        //            }
        //            else
        //            {
        //                LoggerManager.Debug("Ricevuto pacchetto non di tipo Answer");
        //            }
        //        }
        //        else
        //        {
        //            return protocol.mapReceiveError(nRx);
        //        }
        //    }
        //    finally
        //    {
        //        LoggerManager.Debug("Fine metodo");
        //    }
        //    return CommunicationResult.OK;
        //}




        //protected override void SendSetDateTime(byte byChannel, byte[] passw, DateTime currentDeviceClock)
        protected override bool SetClock(byte[] passw, ClockValue desiredClock, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket) //In ClockValue ci deve essere il valore desiderato
        {
            setClockAnswerOk = false;
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    //DateTime now = DateTime.Now;
                    //DateTime nowSized = CalendarHelper.GetNowTranslatedToSite(currentDeviceClock.Gmt); // anagrafica.TMZ);
                    DateTime desiredTime = desiredClock.When;

                    LoggerManager.Debug("PDR:{0} desiredTime = {1}, now = {2}", anagrafica.CODUTE, desiredTime.ToString(), DateTime.Now.ToString());

                    CTRV2Q_ExecuteData reqData = new CTRV2Q_ExecuteData();
                    reqData.byPASSW = passw;
                    reqData.byPSES = 0;
                    reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.SetClock);

                    byte mode = 0;
                    if (isNotConfigured)
                    {
                        LoggerManager.Debug("PDR:{0} Apparato in stato NON CONFIGURATO.  Metto mode = 2", anagrafica.CODUTE);
                        mode = 2;
                    }

                    LoggerManager.Debug("PDR:{0} mode = {1}", anagrafica.CODUTE, mode);

                    reqData.setByFDataElementAtIndex(mode, 0);
                    reqData.setByFDataElementAtIndex((byte)(desiredTime.Year - 2000), 1);
                    reqData.setByFDataElementAtIndex((byte)desiredTime.Month, 2);
                    reqData.setByFDataElementAtIndex((byte)desiredTime.Day, 3);
                    reqData.setByFDataElementAtIndex(desiredTime.DayOfWeek != DayOfWeek.Sunday ? (byte)desiredTime.DayOfWeek : (byte)7, 4);
                    reqData.setByFDataElementAtIndex((byte)desiredTime.Hour, 5);
                    reqData.setByFDataElementAtIndex((byte)desiredTime.Minute, 6);
                    reqData.setByFDataElementAtIndex((byte)desiredTime.Second, 7);

                    reqData.setByFDataElementAtIndex((byte)desiredClock.Gmt, 8);  //ATTENZIONE A QUESTO CAST
                    reqData.setByFDataElementAtIndex((byte)(desiredClock.IsLegal ? 1 : 0), 9); //0 ora SOLARE  1: ora LEGALE


                    CTRQ_ExecutePacket pckE = new CTRQ_ExecutePacket(CTRBaseProtocol.broadcastAddress, 0, 0, reqData.structToByteArray());

                    pckE.byStruct = (byte)(CTRStruct.Register);

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ExecutePacket", anagrafica.CODUTE);
                    sendPacket(pckE, true, protocol);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ExecutePacket; in attesa della risposta CTRV2_PF_DataManager", anagrafica.CODUTE);

                    byte[] receivedArray = receivePacket();
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);

                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", anagrafica.CODUTE);
                            setClockAnswerOk = true;
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto di tipo Nack", anagrafica.CODUTE);
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", anagrafica.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
            return setClockAnswerOk;
        }


        protected void SendSetDateTimeTemp(byte byChannel, byte[] passw, ClockValue currentDeviceClock, TimeSpan tsDifference)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    //Workaround per deriva dell'orario sui Fiorentini (Edison)
                    //DateTime nowSized = currentDeviceClock.AddMinutes(Math.Sign(tsDifference.TotalSeconds) * 2);
                    //nowSized = nowSized.AddSeconds(Math.Sign(tsDifference.TotalSeconds) * 59);

                    //Workaround per deriva dell'orario sui Fiorentini (Edison)
                    ClockValue desiredClock = new ClockValue();
                    desiredClock.IsLegal = currentDeviceClock.IsLegal;
                    desiredClock.Gmt = currentDeviceClock.Gmt;
                    desiredClock.When = currentDeviceClock.When.AddHours(Math.Sign(tsDifference.TotalSeconds) * 1);
                    desiredClock.When = desiredClock.When.AddMinutes(Math.Sign(tsDifference.TotalSeconds) * 59);

                    SetClock(passw, desiredClock, null, null);
                }

                //    LoggerManager.Debug("PDR:{0} nowSized = {1}", anagrafica.CODUTE, nowSized.ToString());

                //    CTRV2Q_ExecuteData reqData = new CTRV2Q_ExecuteData();
                //    reqData.byPASSW = passw;
                //    reqData.byPSES = 0;
                //    reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.SetClock);
                //    //Allocato nel costruttore e secondo me dovrebbero essere di 120
                //    //reqData.byFData = new byte[129];

                //    reqData.setByFDataElementAtIndex(0, 0);
                //    reqData.setByFDataElementAtIndex((byte)(nowSized.Year - 2000), 1);
                //    reqData.setByFDataElementAtIndex((byte)nowSized.Month, 2);
                //    reqData.setByFDataElementAtIndex((byte)nowSized.Day, 3);
                //    reqData.setByFDataElementAtIndex(nowSized.DayOfWeek != DayOfWeek.Sunday ? (byte)nowSized.DayOfWeek : (byte)7, 4);
                //    reqData.setByFDataElementAtIndex((byte)nowSized.Hour, 5);
                //    reqData.setByFDataElementAtIndex((byte)nowSized.Minute, 6);
                //    reqData.setByFDataElementAtIndex((byte)nowSized.Second, 7);
                //    //reqData.setByFDataElementAtIndex(anagrafica.TMZ, 8);
                //    reqData.setByFDataElementAtIndex((byte)currentDeviceClock.Gmt, 8);  //ATTENZIONE A QUESTO CAST
                //    //reqData.setByFDataElementAtIndex((byte)(TimeZone.CurrentTimeZone.IsDaylightSavingTime(nowSized) ? 1 : 0), 9); //0 ora SOLARE  1: ora LEGALE
                //    reqData.setByFDataElementAtIndex((byte)(currentDeviceClock.IsLegal ? 1 : 0), 9); //0 ora SOLARE  1: ora LEGALE

                //    CTRQ_ExecutePacket pckE = new CTRQ_ExecutePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                //    pckE.byStruct = (byte)(CTRStructs.REGISTER);

                //    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ExecutePacket", anagrafica.CODUTE);
                //    protocol.PackSend(pckE, true);
                //    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ExecutePacket; in attesa della risposta CTRV2_PF_DataManager", anagrafica.CODUTE);

                //    CtrPacket answPack = new CtrPacket();
                //    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                //    if (nRx > 0)
                //    {
                //        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunctions.APP_ACK, CTRStructs.NONE);
                //        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                //        {
                //            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", anagrafica.CODUTE);
                //        }
                //        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                //        {
                //            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", anagrafica.CODUTE);
                //        }
                //        else
                //        {
                //            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", anagrafica.CODUTE), LoggerLevel.Warning, LoggerType.TextFile);
                //        }
                //    }
                //    else
                //    {
                //        executeResult = protocol.mapReceiveError(nRx);
                //    }
                //}
                //else
                //{
                //    LoggerManager.Debug("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.",
                //            anagrafica.CODUTE, executeResult);
                //}
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
        }


        protected override void AdjustClock(byte byChannel, byte[] passw, StrategyResult sr)
        {
            int upperLimitOfMinutesOfDistanceToSkipSetDateTime = 120;
            int lowerLimitOfMinutesOfDistanceToSkipSetDateTime = 1;

            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    ClockValue deviceClockValue;
                    if (sr.InternalInfo.clockValue == null)
                    {
                        GetClock(passw, out deviceClockValue);
                    }
                    else
                    {
                        deviceClockValue = sr.InternalInfo.clockValue;
                        LoggerManager.Warn("PDR:{0} Uso il clockValue che ho dalla risposta alla auth", anagrafica.CODUTE);
                    }
                    if (deviceClockValue == null)
                    {
                        LoggerManager.Warn("PDR:{0} No clock time got from device", anagrafica.CODUTE);
                        return;
                    }
                    if (!isNotConfigured)
                    {
                        TimeSpan tsDifference = DateTime.Now.Subtract(deviceClockValue.When);
                        sr.MeterInfo.ClockDisplacement = tsDifference.TotalSeconds;

                        LoggerManager.Debug("PDR:{0} deviceClockValue.When = {1}", anagrafica.CODUTE, deviceClockValue.When);
                        LoggerManager.Debug("PDR:{0} tsDifference.TotalSeconds = {1}", anagrafica.CODUTE, tsDifference.TotalSeconds);

                        if ((tsDifference.TotalMinutes >= lowerLimitOfMinutesOfDistanceToSkipSetDateTime && tsDifference.TotalMinutes <= upperLimitOfMinutesOfDistanceToSkipSetDateTime) ||
                            (tsDifference.TotalMinutes >= -upperLimitOfMinutesOfDistanceToSkipSetDateTime && tsDifference.TotalMinutes <= -lowerLimitOfMinutesOfDistanceToSkipSetDateTime))
                        {
                            LoggerManager.Warn("PDR:{0} Dispositivo è configurato e la differenza di orario è tale da consentire un cambio di orario", anagrafica.CODUTE);
                            //SetClock(passw, deviceClockValue);

                            //Workaround per deriva dell'orario sui Fiorentini (Edison)
                            //SetClock(passw, SyncNow(anagrafica.TMZ));
                            ClockValue cv = new ClockValue();
                            cv.When = DateTime.Now;
                            cv.IsLegal = deviceClockValue.IsLegal;
                            //cv.Gmt = (sbyte)anagrafica.TMZ;
                            cv.Gmt = (sbyte)deviceClockValue.Gmt;
                            SetClock(passw, cv, null, null);
                        }
                        else if ((tsDifference.TotalMinutes < -upperLimitOfMinutesOfDistanceToSkipSetDateTime) || (tsDifference.TotalMinutes > upperLimitOfMinutesOfDistanceToSkipSetDateTime))
                        {
                            LoggerManager.Warn("PDR:{0} Dispositivo è configurato e la differenza di orario è troppo alta, modifico l'orario di 1 ora e 59 minuti", anagrafica.CODUTE);
                            sr.Diagnostica.Add(MeterDiag.DisallineamentoClock);
                            SendSetDateTimeTemp(byChannel, passw, deviceClockValue, tsDifference);
                        }
                        else
                        {
                            LoggerManager.Debug("PDR:{0} Dispositivo è configurato e la differenza di orario è bassa, non effettuo il cambio di orario", anagrafica.CODUTE);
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
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);

            }
        }

        private void AskForInvoiceData(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    //-------------------------------------------------
                    // prepara ed invia un pacchetto Query Table per la lettura della tabella DECF
                    CTRV2Q_TableData reqTableData = new CTRV2Q_TableData();
                    reqTableData.byPASSW = passw;

                    CTRQ_TablePacket pckQTavle = new CTRQ_TablePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, (byte)CTRStruct.TableDEC, reqTableData.structToByteArray());

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_TablePacket", sr.CODUTE);
                    protocol.PackSend(pckQTavle, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_TablePacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                    // attende il pacchetto di Answer Table e lo interpreta
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.SIgnore);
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
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        private void AskForABlockOFEvents(ushort indexQ, byte byChannel, byte[] passw, StrategyResult sr, byte countQ, ref bool bResultFilled, out ushort lastSeenIndex,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            lastSeenIndex = 0;
            LoggerManager.Debug("PDR:{0} inizio metodo; indexQ={1}", sr.CODUTE, indexQ);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV2Q_ArrayData reqData = new CTRV2Q_ArrayData();
                    reqData.byPASSW = passw;
                    reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.Eventi);
                    reqData.wIndexQ = UintHelper.SwapUshort(indexQ);
                    reqData.byCountQ = countQ;
                    LoggerManager.Debug("PDR:{0} Richiesta array di eventi: IndexQ={1}, CountQ={2}", sr.CODUTE, indexQ, reqData.byCountQ);

                    CTRQ_ArrayPacket pckAE = new CTRQ_ArrayPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ArrayPacket", sr.CODUTE);
                    sendPacket(pckAE, true, protocol);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ArrayPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                    byte[] receivedArray = receivePacket();
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);

                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Array);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.Debug("PDR:{0} Estrazione dati riuscita", sr.CODUTE);
                                // anche in caso di errore di estrazione qualche dato puo' essere stato acquisito
                                bResultFilled = true;
                                lastSeenIndex = (ushort)sr.Eventi.Last().ProgressivoEvento;
                                return;
                            }
                            else
                            {
                                LoggerManager.Warn("PDR:{0} Estrazione dati fallita", sr.CODUTE);
                                lastSeenIndex = 0;
                                return;
                            }
                        }
                        else
                        {
                            bResultFilled = false;
                            lastSeenIndex = 0;
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                            return;
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} fine metodo; lastSeenIndex={1}", sr.CODUTE, lastSeenIndex);
            }
        }




        //Se si conosce il NEM perchè lo si è ricavato dal pacchetto di risposta alla autenticazione, la richiesta degli eventi
        //parte dagli eventi più vecchi e continua finchè non si è chiesto l'ultimo evento.
        //Se invece il NEM non è conosciuto si fa prima una richiesta con indexQ == 0, a questa richiesta il meter risponde con i 7
        //eventi più recenti. Da qui ricavo il limite superiore degli eventi da chiedere e comincio a chiedere gli eventi dal più 
        //vecchio su su fino a tale limite superiore.
        //l'inconveniente di questo algoritmo è che se dopo la richiesta con indexQ == 0 si interrompe la comunicazione il codeve 
        //viene aggiornato con l'indice dell'evento più recente de quindi mi perdo degli eventi.
        //Per questo motivo questo metodo è un po' pericoloso dovrei richiedere gli eventi partendo sempre dall'evento più vecchio.
        //Ho risolto questo problema nel CTRV2_DataManager. Ho fatto l'override della ProcessDati: se nella lista degli eventi raccolti
        //non c'è continuità nei valori del progressivo degli eventi rimuovo tutti gli eventiche hanno progressivo superiore al 
        //progressivo mancante.
        //Tipicamente, se per qualche motivo non riesco a ricavare il nem dalla Authentiction answer e faccio la prima richiesta eventi
        //con IndexQ == 0 recuperando i 7 eventi più recenti, e poi comincio a chiedere i rimanenti eventi dal pù vecchio, ma, 
        //prima di ricongiungermi ai 7 eventi più recenti la comunicazione si interrompe, nella StrategyResult viene immagazzinata una
        //lista di eventi non contigui. In tal caso, gli eventi al di sopra dell'intervallo vengono rimossi dal datamanager.
        //Anche in questo caso ho uno spreco di un pacchetto... Ma è un caso veramente remoto!
        public override void AskForEvents(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled, Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            //authExtracted = false;//DEBUGGGGGGGGGGGGGGGGG
            bool unknownNem = (sr.InternalInfo == null || authExtracted == false);
            if (unknownNem)
            {
                LoggerManager.Warn("PDR:{0} Il numero di eventi in coda non è stato ricavato dalla risposta alla richiesta di Authentication", sr.CODUTE);
            }
            ushort step = 7;//Numero di eventi per pacchetto
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    string codEve1 = string.Empty;
                    ushort lastKnownEventID = !string.IsNullOrEmpty(codEve1) ? ushort.Parse(codEve1, NumberStyles.Integer) : (ushort)0;
                    lastKnownEventID = Math.Max(sr.InternalInfo.wLastConsecutiveEventId, lastKnownEventID);

                    ushort lastAvailableEventID = unknownNem ? (ushort)0 : sr.InternalInfo.wNumberOfEventsInQueue;
                    lastKnownEventID = Math.Max(sr.InternalInfo.wLastConsecutiveEventId, lastKnownEventID);

                    LoggerManager.Debug("PDR:{0} UltimoIDEventoConosciuto={1}, UltimoIDEventoDisponibile={2}", sr.CODUTE, lastKnownEventID, lastAvailableEventID);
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
                        lastKnownEventID = 1;
                    }

                    ushort indexQ = 0;
                    byte CountQ = (byte)step;
                    ushort oldIndexQ = 0;
                    ushort lastSeenIndex;
                    ushort lastIndexQToQuery = 0;
                    if (unknownNem)
                    {
                        AskForABlockOFEvents(indexQ, byChannel, passw, sr, CountQ, ref bResultFilled, out lastSeenIndex, sendPacket, receivePacket);
                        lastIndexQToQuery = (ushort)(lastSeenIndex - 1);
                        LoggerManager.Debug("PDR:{0} lastIndexQToQuery={1}", sr.CODUTE, lastIndexQToQuery);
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

                    for (int i = 0; i < MAX_NUMBER_OF_EVENTS_QUERIES; ++i) //just for security; it should be an infinite cycle
                    {
                        if (executeResult == CommunicationResult.OK)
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
                            LoggerManager.Debug("PDR:{0} indexQ={1}, CountQ={2}", sr.CODUTE, indexQ, CountQ);
                            AskForABlockOFEvents(indexQ, byChannel, passw, sr, CountQ, ref bResultFilled, out lastSeenIndex, sendPacket, receivePacket);
                            //Questo controllo invece serve per evitare di ripetere all'infinito la richiesta con IndexQ == NEM.
                            //I doppi controlli , prima e dopo la chiamata sono un po' bruttini, ma sono necessari.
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
                            LoggerManager.Warn("PDR:{0} Rilevato errore di tipo {1}", sr.CODUTE, executeResult);
                            break;
                        }
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }

                if (sr.Eventi != null)
                    sr.Eventi = sr.Eventi.Distinct(new MeterEventEqualityComparer()).ToList();
            }
            catch (Exception ex)
            {
                LoggerManager.Error("PDR:{0}", sr.CODUTE, ex);
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        private CTRQV2_WriteRegisterData PrepareWriteRegisterDataForMultipleCommands(byte messageNumber)
        {
            CTRQV2_WriteRegisterData reqData = new CTRQV2_WriteRegisterData();
            reqData.byPSES = messageNumber;
            reqData.byNrObj = 0;
            reqData.byTypeAttw = 3;
            //Errore: Qui si hanno a disposizione 12 bytes soltanto. 
            //E' inutile allocarli qui perche', con le ultime modifiche, sono gia'
            //allocati nel costruttore del pacchetto
            //reqData.wObjects = new byte[129];
            return reqData;
        }

        private List<CTRQV2_WriteRegisterData> GetWriteRegisterDataListFromCommands(List<StrategyCommand> commands)
        {
            List<CTRQV2_WriteRegisterData> writeRegisterDataList = new List<CTRQV2_WriteRegisterData>();
            byte messageNumber = 0;
            CTRQV2_WriteRegisterData reqData = null;
            int index = 0;

            foreach (var command in commands)
            {
                //Qui dovrei fare in modo che questo metodo gestisca tutti i tipi di comando eccetto
                //Quelli che scatenano una procedura. Ad oggi solo Download scatena una procedura.
                //In realta' questo metodo non puo' gestire nemmeno il comando di tipo ExecuteFunction
                //Perche' non si tradurrebbe in un pacchetto di tipo write. 
                //Non so cosa avviene nei comandi di tipo SetList e SetInterval. Per ora li includo.
                if (command.Command == CommandName.SetValue)
                {
                    if (writeRegisterDataList.Count == 0)
                    {
                        reqData = PrepareWriteRegisterDataForMultipleCommands(messageNumber++);
                        writeRegisterDataList.Add(reqData);
                    }
                    LoggerManager.Debug("PDR:{0} Comando da processare Ticket={1} Key={2} Value={3}", anagrafica.CODUTE, command.Ticket, command.Key, command.Value);

                    CTRObj obj = CTRObjVal.ParseObjectId(command.Key);
                    ushort id = (ushort)obj;
                    byte[] value = BaseDataMan.FormatValue(obj, command.Value);
                    if (value == null)
                    {
                        throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                    }

                    int length = value.Length + 2 + 1; //2=length of id; 1=legth of qlf
                    if (index + length > reqData.getWObjectsLength())
                    {
                        LoggerManager.Debug("PDR:{0} Creazione nuovo RegisterData: Message number={1}", anagrafica.CODUTE, messageNumber);
                        reqData.byPSES |= 0x80;
                        reqData = PrepareWriteRegisterDataForMultipleCommands(messageNumber++);
                        writeRegisterDataList.Add(reqData);
                        index = 0;
                    }

                    //CTRObjProps objProps = CTRObjsInfo.GetObjProps(id);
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

            return writeRegisterDataList;
        }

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
                    commandConverter = new MDMCommandsToCTRV2ObjectsConverter();
                }
                commandConverter.translateToCTRCommandList(commands);
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands);
                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    MeterCommandResult mcr = new MeterCommandResult();
                    mcr.Ticket = commandsGroup.Ticket;
                    //mcr.Esito = commandsGroup.Commands.Count > 0 ? StatoComando.Ok : StatoComando.Ko;
                    List<CTRQV2_WriteRegisterData> writeRegisterDataList = GetWriteRegisterDataListFromCommands(commandsGroup.Commands);
                    LoggerManager.Debug("PDR:{0} writeRegisterDataList.Count = {1}", sr.CODUTE, writeRegisterDataList.Count);
                    mcr.Esito = writeRegisterDataList.Count > 0 ? StatoComando.Ok : StatoComando.Ko;
                    LoggerManager.Debug("PDR:{0} mcr.Esito = {1}", sr.CODUTE, mcr.Esito.ToString());
                    foreach (CTRQV2_WriteRegisterData reqData in writeRegisterDataList)
                    {
                        reqData.byPASSW = passw;
                        reqData.byPSES = 0;

                        CTRQ_WriteRegisterPacket pckWR = new CTRQ_WriteRegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                        LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_WriteRegisterPacket", sr.CODUTE);
                        sendPacket(pckWR, true, protocol);
                        LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_WriteRegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                        byte[] receivedArray = receivePacket();
                        CtrPacket answPack = new CtrPacket();
                        int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);

                        if (nRx > 0)
                        {
                            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                            {
                                LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE);
                            }
                            else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                            {
                                LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE);
                                mcr.Esito = StatoComando.Ko;
                            }
                            else
                            {
                                mcr.Esito = StatoComando.Ko;
                                LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE);
                            }
                        }
                        else
                        {
                            //Quando entro qui deve essere mcr.Esito = StatoComando.Ok ? Al momento e'
                            //cosi', ma secondo me non e' giusto. Forse dovrei scommentare la seguente riga.
                            //mcr.Esito = StatoComando.Ko;
                            executeResult = protocol.mapReceiveError(nRx);
                            break;
                        }
                    }
                    if (writeRegisterDataList.Count > 0)
                    {
                        bResultFilled = true;
                        sr.EsitoComandi.Add(mcr);
                        //if (mcr.Esito == StatoComando.Ok)
                        //{
                        //    commandsGroup.CommitAllCommands(anagrafica.CODUTE);
                        //}
                        //else
                        //{
                        //    commandsGroup.RejectAllCommands(anagrafica.CODUTE);
                        //}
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
                        LoggerManager.Debug("PDR:{0}  command.Command = {1}", anagrafica.CODUTE, command.Command.ToString());
                        LoggerManager.Debug("PDR:{0}  command.key = {1}", anagrafica.CODUTE, command.Key);
                        LoggerManager.Debug("PDR:{0}  command.value = {1}", anagrafica.CODUTE, command.Value);
                        LoggerManager.Debug("PDR:{0} Comando da processare Ticket={1} Key={2} Value={3}, CommandName={4}",
                            anagrafica.CODUTE,
                            command.Ticket,
                            command.Key,
                            command.Value,
                            command.Command.ToString());

                        switch (command.Command)
                        {
                            case CommandName.PreDownload:
                                LoggerManager.Debug("PDR:{0} Download del firmware. Comandi propedeutici al download", anagrafica.CODUTE);
                                getFirmwarePreDownloadData(command);
                                //Esecuzione della procedura di pre download
                                if (procedureData.preDownloadData.TOses_0 != 0)
                                {
                                    LoggerManager.Debug("PDR:{0} TOses_0 = {1} devo fare la configurazione pre download con cambio di sac", anagrafica.CODUTE, procedureData.preDownloadData.TOses_0);
                                    preDownloadSACChange(byChannel, passw, sr);

                                    if (procedureData.preDownloadData.mcr.Esito == StatoComando.Ok)
                                    {
                                        LoggerManager.Debug("PDR:{0} Sequenza di pre-download riuscita: preDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.preDownloadData.mcr.Esito);
                                        //potevo anche fare un controllo se executeResult == CommunicationResult.OK
                                        //commandsGroup.CommitSingleCommand(anagrafica.CODUTE, command.Command);
                                    }
                                    else
                                    {
                                        LoggerManager.Debug("PDR:{0} Sequenza di pre-download fallita: preDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.preDownloadData.mcr.Esito);
                                    }
                                }
                                else
                                {
                                    procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                                }
                                sr.EsitoComandi.Add(procedureData.preDownloadData.mcr);
                                break;

                            case CommandName.Download:
                                if (baseProtocol.GetType() == typeof(CTRV2SocketProtocolPF))
                                {
                                    bool preDwldOk = false;
                                    bool dwldProcOk = false;

                                    LoggerManager.Debug("PDR:{0} Download del firmware.", anagrafica.CODUTE);

                                    if (getFirmwareDownloadData(command, sr, procedureData.firmwareDownloadData))
                                    {
                                        uint TOses_0 = 1800;
                                        byte commType = 2;
                                        byte numbOfTries = 3;

                                        LoggerManager.Debug("PDR:{0} TOses_0 = {1} devo fare la configurazione pre download senza cambio di sac", anagrafica.CODUTE, TOses_0);
                                        //PER DEBUG
                                        getDwldCommunicationsParams(byChannel, passw, sr);
                                        //PER DEBUG

                                        //La procedura è iniziata (Faccio iniziare la procedura col primo pacchetto inviato al misuratore)
                                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.InEsecuzione;

                                        preDwldOk = preDownloadNOSACChange(byChannel, passw, sr, TOses_0, commType, numbOfTries);
                                        if (preDwldOk)
                                        {
                                            LoggerManager.Debug("PDR:{0} Sequenza di pre-download riuscita", anagrafica.CODUTE);
                                            dwldProcOk = downloadProcedure(byChannel, passw, sr);
                                            if (dwldProcOk)
                                            {
                                                LoggerManager.Debug("PDR:{0} Sequenza di download riuscita", anagrafica.CODUTE);
                                            }
                                            else
                                            {
                                                LoggerManager.Warn("PDR:{0} Sequenza di download fallita", anagrafica.CODUTE);
                                            }
                                        }
                                        else
                                        {
                                            LoggerManager.Debug("PDR:{0} Sequenza di pre-download fallita: firmwareDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.firmwareDownloadData.mcr.Esito);
                                        }
                                    }
                                    else
                                    {
                                        LoggerManager.Warn("PDR:{0} I dati necessari al download non sono stati caricati", anagrafica.CODUTE);
                                    }

                                    if (preDwldOk && dwldProcOk)
                                    {
                                        //commandsGroup.CommitSingleCommand(anagrafica.CODUTE, command.Command);
                                        procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ok;
                                    }
                                    else
                                    {
                                        procedureData.preDownloadData.mcr.Esito = StatoComando.InEsecuzione; //Inutile: è già in esecuzione.
                                        //commandsGroup.RejectSingleCommand(anagrafica.CODUTE, command.Command);
                                        //procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                                    }
                                }
                                else
                                {
                                    //commandsGroup.RejectSingleCommand(anagrafica.CODUTE, command.Command);
                                    procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                                    LoggerManager.Warn("PDR:{0} Per poter lanciare il download del firmware occorre modificare il file di configurazione", anagrafica.CODUTE);
                                }

                                sr.EsitoComandi.Add(procedureData.firmwareDownloadData.mcr);
                                break;

                            case CommandName.PostDownload:
                                LoggerManager.Debug("PDR:{0} Download del firmware. Comandi successivi al download", anagrafica.CODUTE);
                                getFirmwarePreDownloadData(command);
                                //Esecuzione della procedura di post download

                                LoggerManager.Debug("PDR:{0} Devo fare la configurazione post download con cambio di sac", anagrafica.CODUTE, procedureData.preDownloadData.TOses_0);
                                postDownloadSACChange(byChannel, passw, sr);

                                if (procedureData.preDownloadData.mcr.Esito == StatoComando.Ok)
                                {
                                    LoggerManager.Debug("PDR:{0} Sequenza di post-download riuscita: preDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.preDownloadData.mcr.Esito);
                                    //potevo anche fare un controllo se executeResult == CommunicationResult.OK
                                    //commandsGroup.CommitSingleCommand(anagrafica.CODUTE, command.Command);
                                }
                                else
                                {
                                    LoggerManager.Debug("PDR:{0} Sequenza di post-download fallita: preDownloadData.mcr.Esito = {1}", anagrafica.CODUTE, procedureData.preDownloadData.mcr.Esito);
                                    //commandsGroup.RejectSingleCommand(anagrafica.CODUTE, command.Command);
                                    //procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                                }

                                sr.EsitoComandi.Add(procedureData.preDownloadData.mcr);
                                break;


                            default:
                                LoggerManager.Debug("PDR:{0} Tipo di comando non gestito qui.", anagrafica.CODUTE);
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

        protected void getFirmwarePreDownloadData(StrategyCommand command)
        {
            procedureData.preDownloadData.dataReset();
            procedureData.preDownloadData.mcr.Ticket = command.Ticket;
            string[] valueParts = command.Value.Split(';');

            if (ParseHelper.TryParse(valueParts[0], out procedureData.preDownloadData.TOses_0))
            {
                //Questo puo' essere "Disattiva", "Sequenziale", o "Ciclica", ma in questo caso
                //Si accetta solo ciclica
                if (valueParts[1] == "Ciclica")
                {
                    procedureData.preDownloadData.commType = 2;
                    if (ParseHelper.TryParse(valueParts[2], out procedureData.preDownloadData.numbOfTries))
                    {
                        string[] ipAddAndPortParts = valueParts[3].Split(':');
                        if (ParseHelper.TryParse(ipAddAndPortParts[1], out procedureData.preDownloadData.cdlIpPort))
                        {
                            string[] ipAddParts = ipAddAndPortParts[0].Split('.');
                            byte[] byteArrIpAdd = new byte[4];

                            if ((ParseHelper.TryParse(ipAddParts[0], out byteArrIpAdd[0])) &&
                                (ParseHelper.TryParse(ipAddParts[1], out byteArrIpAdd[1])) &&
                                (ParseHelper.TryParse(ipAddParts[2], out byteArrIpAdd[2])) &&
                                (ParseHelper.TryParse(ipAddParts[3], out byteArrIpAdd[3])))
                            {
                                Array.Copy(byteArrIpAdd, procedureData.preDownloadData.cdlIpAdd, 4);
                            }
                            else
                            {
                                LoggerManager.Warn("PDR:{0} campo cdlIpAddr non valido", anagrafica.CODUTE);
                                procedureData.preDownloadData.dataReset();
                            }
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} campo cdlIpPort non valido", anagrafica.CODUTE);
                            procedureData.preDownloadData.dataReset();
                        }
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} campo numbOfTries non valido", anagrafica.CODUTE);
                        procedureData.preDownloadData.dataReset();
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} campo commType non valido", anagrafica.CODUTE);
                    procedureData.preDownloadData.dataReset();
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} campo TOses_0 non valido", anagrafica.CODUTE);
            }
        }


        protected void preDownloadSACChange(byte channel, byte[] passw, StrategyResult sr)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);

            if (executeResult == CommunicationResult.OK)
            {
                byte[][] rifTelSacTable = new byte[8][];
                getPreDownloadRifTelSacTable(channel, passw, sr, ref rifTelSacTable);

                dumpRifTelSacTable(rifTelSacTable);

                if ((executeResult == CommunicationResult.OK) && (procedureData.preDownloadData.mcr.Esito == StatoComando.Ok))
                {
                    setPreDownloadParamsSACChange(channel, passw, sr, rifTelSacTable);
                    if ((executeResult == CommunicationResult.OK) && (procedureData.preDownloadData.mcr.Esito == StatoComando.Ok))
                    {
                        LoggerManager.Debug("PDR:{0} Procedura terminata correttamente", sr.CODUTE);
                    }
                    else
                    {
                        LoggerManager.Debug("PDR:{0} Errore nella impostazione dei nuovi riferimenti del sac", sr.CODUTE);
                        procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                    }
                }
                else
                {
                    LoggerManager.Debug("PDR:{0} Errore nella richiesta dei riferimenti del sac", sr.CODUTE);
                    procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected void getPreDownloadRifTelSacTable(byte channel, byte[] passw, StrategyResult sr, ref byte[][] rifTelSacTable)
        {
            procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
            if (executeResult == CommunicationResult.OK)
            {
                CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
                reqData.byPASSW = passw;
                reqData.byNObjs = 3;
                reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;

                //chiedo solo 3 riferimenti per motivi di spazio nel pacchetto
                reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.RifTelSAC1), 0);
                reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.RifTelSAC2), 1);
                reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.RifTelSAC3), 2);

                CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData.structToByteArray());

                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                protocol.PackSend(pckQR, true);
                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                        if (((CTRV2_PF_DataManager)BaseDataMan).EstraiDatiRifSacPreDwld(answPack, sr, ref rifTelSacTable))
                        {
                            LoggerManager.Debug("PDR:{0} Estrazione dei riferimenti riuscita.", sr.CODUTE);
                            procedureData.preDownloadData.mcr.Esito = StatoComando.Ok;
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Estrazione dei riferimenti fallita", sr.CODUTE);
                        }
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected void setPreDownloadParamsSACChange(byte channel, byte[] passw, StrategyResult sr, byte[][] rifTelSacTable)
        {
            procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
            if (executeResult == CommunicationResult.OK)
            {
                CTRQV2_WriteRegisterData reqData = new CTRQV2_WriteRegisterData();
                reqData.byPASSW = passw;
                reqData.byPSES = 0;
                reqData.byNrObj = 5; //metto insieme il TOSess_0, il numero di tentativi ed i 3 riferimenti del sac
                reqData.byTypeAttw = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;


                //Inserisco i dati per l'oggetto E.9.1
                CTRObj obj = CTRObj.TOSes0;
                ushort id = (ushort)obj;
                int index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore (3 bytes)
                if ((procedureData.preDownloadData.TOses_0 & 0x00FFFFFF) == 0)
                {
                    LoggerManager.Debug("PDR:{0} il byte piu' alto dell'uint e' 0. il valore e' di 3 bytes", anagrafica.CODUTE);
                }

                reqData.setWObjectsElementAtIndex((byte)((procedureData.preDownloadData.TOses_0 & 0x00FF0000) >> 16), index++);
                reqData.setWObjectsElementAtIndex((byte)((procedureData.preDownloadData.TOses_0 & 0x0000FF00) >> 8), index++);
                reqData.setWObjectsElementAtIndex((byte)(procedureData.preDownloadData.TOses_0 & 0x000000FF), index++);

                //Inserisco i dati per l'oggetto E.1.1
                //Obj.id
                obj = CTRObj.CallDataCenterForDataStrategy;

                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                reqData.setWObjectsElementAtIndex(procedureData.preDownloadData.commType, index++);
                reqData.setWObjectsElementAtIndex(procedureData.preDownloadData.numbOfTries, index++);

                //PRIMA entry dei riferimenti
                obj = CTRObj.RifTelSAC1;

                //Obj.id
                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                byte[] cdlIpAdd = new byte[21];
                cdlIpAdd[0] = 4;
                cdlIpAdd[15] = procedureData.preDownloadData.cdlIpAdd[0];
                cdlIpAdd[16] = procedureData.preDownloadData.cdlIpAdd[1];
                cdlIpAdd[17] = procedureData.preDownloadData.cdlIpAdd[2];
                cdlIpAdd[18] = procedureData.preDownloadData.cdlIpAdd[3];
                cdlIpAdd[19] = (byte)((procedureData.preDownloadData.cdlIpPort >> 8) & 0xFF);
                cdlIpAdd[20] = (byte)(procedureData.preDownloadData.cdlIpPort & 0xFF);

                for (int j = 0; j < 21; j++)
                {
                    reqData.setWObjectsElementAtIndex(cdlIpAdd[j], index++);
                }

                //SECONDA entry dei riferimenti
                obj = CTRObj.RifTelSAC2;

                //Obj.id
                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                //Attenzione!! nel documento di Fiorentini si raccomanda di disabilitare l'invio di SMS
                //Durante il download quindi dove il tipo era 2 o 3 devo mettere 0
                reqData.setWObjectsElementAtIndex(rifTelSacTable[0][0] == 2 || rifTelSacTable[0][0] == 3 ? (byte)0 : rifTelSacTable[0][0], index++);
                for (int j = 1; j < 21; j++)
                {
                    reqData.setWObjectsElementAtIndex(rifTelSacTable[0][j], index++);
                }

                //TERZA entry dei riferimenti
                obj = CTRObj.RifTelSAC3;

                //Obj.id
                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                //Attenzione!! nel documento di Fiorentini si raccomanda di disabilitare l'invio di SMS
                //Durante il download quindi dove il tipo era 2 o 3 devo mettere 0
                reqData.setWObjectsElementAtIndex(rifTelSacTable[1][0] == 2 || rifTelSacTable[1][0] == 3 ? (byte)0 : rifTelSacTable[1][0], index++);
                for (int j = 1; j < 21; j++)
                {
                    reqData.setWObjectsElementAtIndex(rifTelSacTable[1][j], index++);
                }

                CTRQ_WriteRegisterPacket pckQR = new CTRQ_WriteRegisterPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData.structToByteArray());

                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                protocol.PackSend(pckQR, true);
                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE);
                        procedureData.preDownloadData.mcr.Esito = StatoComando.Ok;
                    }
                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE);
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected void dumpRifTelSacTable(byte[][] rifTelSacTable)
        {
            for (int i = 0; i < 8; i++)
            {
                if (rifTelSacTable[i] != null)
                {
                    LoggerManager.Debug("riferimento {0}: {1}", i, LogHelper.HexFormat(rifTelSacTable[i]));
                }
            }
        }

        //Qui il PreDownloadData in realta' non servirebbe. Lo uso per poter chiamare di nuovo il metodo getPreDownloadRifTelSacTable
        //che ne ha bisogno. In realta' nessun dato viene letto da PreDownloadData, ma getPreDownloadRifTelSacTable ci scrive
        //l'esito del comando. Questo e' importante nella procedura di pre-download ma non serve nella procedura di post download.
        protected void postDownloadSACChange(byte channel, byte[] passw, StrategyResult sr)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            LoggerManager.Debug("PDR:{0} sr.MeterInfo.VF = {1}", anagrafica.CODUTE, sr.MeterInfo.VF);
            LoggerManager.Debug("PDR:{0} anagrafica.VF = {1}", anagrafica.CODUTE, anagrafica.VF);

            if (executeResult == CommunicationResult.OK)
            {
                if ((!string.IsNullOrEmpty(sr.MeterInfo.VF)) && (!string.IsNullOrEmpty(anagrafica.VF)) && (sr.MeterInfo.VF != anagrafica.VF))
                {
                    //C'e' stato un cambiamento di firmware (ma non di protocollo) dall'ultima comunicazione
                    byte[][] rifTelSacTable = new byte[8][];
                    getPreDownloadRifTelSacTable(channel, passw, sr, ref rifTelSacTable);

                    dumpRifTelSacTable(rifTelSacTable);

                    if ((executeResult == CommunicationResult.OK) && (procedureData.preDownloadData.mcr.Esito == StatoComando.Ok))
                    {
                        //TODO: FRANCESCO: Per sicurezza sarebbe bene introdurre qui un controllo sull'indirizzo
                        //contenuto nella prima entry dei riferimenti del SAC dell'apparato.
                        //Se tale indirizzo e' diverso dal riferimento del SAC che ho sulla anagrafica si presume che 
                        //sia ancora l'indirizzo del CDL e faccio lo shift.

                        setPostDownloadParamsSACChange(channel, passw, sr, rifTelSacTable);
                        if ((executeResult == CommunicationResult.OK) && (procedureData.preDownloadData.mcr.Esito == StatoComando.Ok))
                        {
                            LoggerManager.Debug("PDR:{0} Procedura terminata correttamente", sr.CODUTE);
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Errore nella impostazione dei nuovi riferimenti del sac", sr.CODUTE);
                            procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                        }
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Errore nella richiesta dei riferimenti del sac", sr.CODUTE);
                        procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
                    }
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected void setPostDownloadParamsSACChange(byte channel, byte[] passw, StrategyResult sr, byte[][] rifTelSacTable)
        {
            procedureData.preDownloadData.mcr.Esito = StatoComando.Ko;
            if (executeResult == CommunicationResult.OK)
            {
                CTRQV2_WriteRegisterData reqData = new CTRQV2_WriteRegisterData();
                reqData.byPASSW = passw;
                reqData.byPSES = 0;
                reqData.byNrObj = 5; //metto insieme il TOSess_0, il numero di tentativi ed i 3 riferimenti del sac
                reqData.byTypeAttw = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;


                //Inserisco i dati per l'oggetto E.9.1
                CTRObj obj = CTRObj.TOSes0;
                ushort id = (ushort)obj;
                int index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore (3 bytes)
                uint toSess = 300;
                if ((toSess & 0x00FFFFFF) == 0)
                {
                    LoggerManager.Debug("PDR:{0} il byte piu' alto dell'uint e' 0. il valore e' di 3 bytes", anagrafica.CODUTE);
                }

                reqData.setWObjectsElementAtIndex((byte)((toSess & 0x00FF0000) >> 16), index++);
                reqData.setWObjectsElementAtIndex((byte)((toSess & 0x0000FF00) >> 8), index++);
                reqData.setWObjectsElementAtIndex((byte)(toSess & 0x000000FF), index++);

                //Inserisco i dati per l'oggetto E.1.1
                //Obj.id
                obj = CTRObj.CallDataCenterForDataStrategy;

                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                reqData.setWObjectsElementAtIndex(1, index++); //Sequenziale
                reqData.setWObjectsElementAtIndex(1, index++); //1 retry

                //PRIMA entry dei riferimenti
                obj = CTRObj.RifTelSAC1;

                //Obj.id
                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Per debug, al posto della entry della tabella ci metto 
                //un indirizzo noto per non perdere l'apparato
                //04 00 00 00 00 00 00 00 00 00 00 00 00 00 00 5D 3F F0 E6 13 89
                //byte[] debugFirstEntry = { 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 93, 63, 240, 230, 19, 137 };
                //Array.Copy(debugFirstEntry, rifTelSacTable[1], 21);

                //Valore
                for (int j = 0; j < 21; j++)
                {
                    reqData.setWObjectsElementAtIndex(rifTelSacTable[1][j], index++);
                }

                //SECONDA entry dei riferimenti
                obj = CTRObj.RifTelSAC2;

                //Obj.id
                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                for (int j = 0; j < 21; j++)
                {
                    reqData.setWObjectsElementAtIndex(rifTelSacTable[2][j], index++);
                }

                //TERZA entry dei riferimenti
                obj = CTRObj.RifTelSAC3;

                //Obj.id
                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                for (int j = 0; j < 21; j++)
                {
                    reqData.setWObjectsElementAtIndex(0, index++);
                }

                CTRQ_WriteRegisterPacket pckQR = new CTRQ_WriteRegisterPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData.structToByteArray());

                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                protocol.PackSend(pckQR, true);
                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE);
                        procedureData.preDownloadData.mcr.Esito = StatoComando.Ok;
                    }
                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE);
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected bool preDownloadNOSACChange(byte channel, byte[] passw, StrategyResult sr, uint TOses_0, byte commType, byte numbOfTries)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            bool setParamsOk = false;

            if (executeResult == CommunicationResult.OK)
            {
                LoggerManager.Debug("PDR:{0} Procedura di invio dati pre-download: TOses_0 = {1}, commType = {2}, numbOfTries ={3}", sr.CODUTE, TOses_0, commType, numbOfTries);

                setParamsOk = setDwldCommunicationsParams(channel, passw, sr, TOses_0, commType, numbOfTries);
                if (setParamsOk)
                {
                    LoggerManager.Debug("PDR:{0} Procedura di invio dati pre-download terminata correttamente", sr.CODUTE);
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Errore nella procedura di invio dati pre-download", sr.CODUTE);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }

            return setParamsOk;
        }

        //PER DEBUG
        protected bool getDwldCommunicationsParams(byte byChannel, byte[] passw, StrategyResult sr)
        {
            bool retVal = false;
            if (executeResult == CommunicationResult.OK)
            {
                procedureData.firmwareDownloadData.mcr.Esito = StatoComando.Ko;
                CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
                reqData.byPASSW = passw;
                reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.TOSes0), 0);
                reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.CallDataCenterForDataStrategy), 1);

                reqData.byNObjs = 2;

                CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                protocol.PackSend(pckQR, true);
                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                        if (((CTRV2_PF_DataManager)BaseDataMan).EstraiDatiDwldCommParams(answPack, sr))
                        {
                            LoggerManager.Debug("PDR:{0} Estratti dati di pre-download", sr.CODUTE);
                            retVal = true;
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Estrazione dati di pre-download fallita", sr.CODUTE);
                        }
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
            return retVal;
        }

        protected bool setDwldCommunicationsParams(byte channel, byte[] passw, StrategyResult sr, uint TOses_0, byte commType, byte numbOfTries)
        {
            bool retVal = false;
            if (executeResult == CommunicationResult.OK)
            {
                CTRQV2_WriteRegisterData reqData = new CTRQV2_WriteRegisterData();
                reqData.byPASSW = passw;
                reqData.byPSES = 0;
                reqData.byNrObj = 2; //metto insieme il TOSess_0, ed il numero di tentativi.
                reqData.byTypeAttw = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;


                //Inserisco i dati per l'oggetto E.9.1
                CTRObj obj = CTRObj.TOSes0;
                ushort id = (ushort)obj;
                int index = 0;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore (3 bytes)
                if ((TOses_0 & 0x00FFFFFF) == 0)
                {
                    LoggerManager.Debug("PDR:{0} il byte piu' alto dell'uint e' 0. il valore e' di 3 bytes", anagrafica.CODUTE);
                }

                reqData.setWObjectsElementAtIndex((byte)((TOses_0 & 0x00FF0000) >> 16), index++);
                reqData.setWObjectsElementAtIndex((byte)((TOses_0 & 0x0000FF00) >> 8), index++);
                reqData.setWObjectsElementAtIndex((byte)(TOses_0 & 0x000000FF), index++);

                //Inserisco i dati per l'oggetto E.1.1
                //Obj.id
                obj = CTRObj.CallDataCenterForDataStrategy;

                id = (ushort)obj;
                reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
                reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

                //Qualificatore
                reqData.setWObjectsElementAtIndex(0, index++);

                //Valore
                reqData.setWObjectsElementAtIndex(commType, index++);
                reqData.setWObjectsElementAtIndex(numbOfTries, index++);

                CTRQ_WriteRegisterPacket pckQR = new CTRQ_WriteRegisterPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData.structToByteArray());

                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                protocol.PackSend(pckQR, true);
                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE);
                        retVal = true;
                    }
                    else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE);
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
            return retVal;
        }


        protected bool downloadProcedure(byte channel, byte[] passw, StrategyResult sr)
        {
            bool retVal = true;
            string firmwareFilePathName = ConfigurationHelper.GetFirmwareCompletePathName(procedureData.firmwareDownloadData.firmwareFileName);

            LoggerManager.Debug("PDR:{0} firmwareFilePathName = {1}", sr.CODUTE, firmwareFilePathName);

            //if (executeResult == CommunicationResult.OK)
            //{
            //    //leggere il file, e calcolarne il crc tramite calc_crc()
            //    using (FileStream firmwareFile = new FileStream(firmwareFilePathName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            //    {
            //        //Calcola il CRC del file
            //        //Questo calcolo implica la lettura in memoria dell'intero file. Dal momento che il CRC viene usato solo a fine download,
            //        //nel processo di attivazione, procedo al calcolo a pezzi via via che vengono letti e spediti
            //        //ushort CRC = ((CTRV2SocketProtocolPF)protocol).calc_crc(firmwareFile);
            //        //LoggerManager.Debug("PDR:{0} CRC = {1}", sr.CODUTE, CRC);
            //        UInt16 CRC = CRC16_MODBUS_l.Crc.Calculate(new byte[0]); //Inizializzazione del seed usando un array di dati vuoto

            //        //Devo inviare il comando di cancellazione e subito dopo un comando di 
            //        //scrittura
            //        LoggerManager.Debug("PDR:{0} firmwareFile.Length = {1}", sr.CODUTE, firmwareFile.Length);

            //        byte[] segmentToSend = new byte[((CTRV2SocketProtocolPF)protocol).segmentSize];

            //        int numberOfSegments = (int)(firmwareFile.Length / ((CTRV2SocketProtocolPF)protocol).segmentSize);
            //        if (firmwareFile.Length % ((CTRV2SocketProtocolPF)protocol).segmentSize > 0)
            //            numberOfSegments++;

            //        procedureData.firmwareDownloadData.totalSegments = numberOfSegments;

            //        LoggerManager.Debug("PDR:{0} procedureData.firmwareDownloadData.totalSegments = {1}", sr.CODUTE, procedureData.firmwareDownloadData.totalSegments);

            //        firmwareFile.Position = 0;
            //        ushort blockIndex = 0;
            //        for (ushort segmentIndex = 0; segmentIndex < procedureData.firmwareDownloadData.totalSegments; ++segmentIndex)
            //        {
            //            if (retVal)
            //            {
            //                if (segmentIndex + 1 == procedureData.firmwareDownloadData.totalSegments)
            //                {
            //                    Array.Clear(segmentToSend, 0, segmentToSend.Length);
            //                }

            //                //prima devo inviare il comando di cancellazione
            //                while ((blockIndex * ((CTRV2SocketProtocolPF)protocol).erasingBlockSize <= (segmentIndex + 1) * ((CTRV2SocketProtocolPF)protocol).segmentSize) && (retVal))
            //                {
            //                    LoggerManager.Debug("PDR:{0} sto cancellando il blockIndex {1} ossia fino all'indirizzo (blockIndex + 1 )* protocol.erasingBlockSize = {2}", sr.CODUTE, blockIndex, (blockIndex + 1) * ((CTRV2SocketProtocolPF)protocol).erasingBlockSize);
            //                    cmdId = ((CTRV2SocketProtocolPF)protocol).sendEraseCmd(blockIndex);
            //                    nRx = ((CTRV2SocketProtocolPF)protocol).receiveCmdAnswer(ref retVal, AnswerTimeout, (byte)DwldCommand.EraseBlock, cmdId);
            //                    LoggerManager.Debug("PDR:{0} dopo la receiveCmdAnswer retVal = {1}, nRx = {2}", sr.CODUTE, retVal, nRx);
            //                    if (nRx > 0)
            //                    {
            //                        if (retVal == true)
            //                        {
            //                            blockIndex++;
            //                        }
            //                        else
            //                        {
            //                            LoggerManager.Warn("PDR:{0} Errore nella cancellazione del blocco n. {1} ", sr.CODUTE, blockIndex);
            //                        }
            //                    }
            //                    else
            //                    {
            //                        LoggerManager.Warn("PDR:{0} Errore nella cancellazione del blocco n. {1} ", sr.CODUTE, blockIndex);
            //                        retVal = false;
            //                    }
            //                }

            //                if (retVal)
            //                {
            //                    nRx = 0;
            //                    int readBytes = firmwareFile.Read(segmentToSend, 0, ((CTRV2SocketProtocolPF)protocol).segmentSize);
            //                    LoggerManager.Debug("Ho letto: {0} bytes", readBytes);
            //                    LoggerManager.Debug("firmwareFile.Position = {0}", firmwareFile.Position);
            //                    CRC = CRC16_MODBUS_l.Crc.CalculateContinue(CRC, segmentToSend, 0, readBytes);   //Aggiornamento del CRC con la nuova lettura

            //                    string sSegment = LogHelper.HexFormat(segmentToSend);
            //                    LoggerManager.Debug("devo inviare il segmento: {0} esimo: {1}", segmentIndex, sSegment);

            //                    cmdId = ((CTRV2SocketProtocolPF)protocol).sendSegment(segmentToSend, (uint)(segmentIndex * ((CTRV2SocketProtocolPF)protocol).segmentSize));
            //                    nRx = ((CTRV2SocketProtocolPF)protocol).receiveCmdAnswer(ref retVal, AnswerTimeout, (byte)DwldCommand.WriteSegment, cmdId);
            //                    LoggerManager.Debug("PDR:{0} dopo la receiveCmdAnswer retVal = {1}, nRx = {2}", sr.CODUTE, retVal, nRx);
            //                    if (nRx > 0)
            //                    {
            //                        if (retVal == true)
            //                        {
            //                            LoggerManager.Debug("PDR:{0} Segmento n. {1} ricevuto correttamente", sr.CODUTE, segmentIndex);

            //                            procedureData.firmwareDownloadData.downloadedSegments = (int)segmentIndex + 1;
            //                            LoggerManager.Debug("PDR:{0} Percentuale di avanzamento: {1:0.0}%",
            //                                anagrafica.CODUTE,
            //                                ((float)procedureData.firmwareDownloadData.downloadedSegments / (float)procedureData.firmwareDownloadData.totalSegments) * (float)100);

            //                            sr.MeterInfo.DownloadStatus = string.Format("{0}/{1}", procedureData.firmwareDownloadData.downloadedSegments.ToString(), procedureData.firmwareDownloadData.totalSegments.ToString());
            //                        }
            //                        else
            //                        {
            //                            LoggerManager.Warn("PDR:{0} Errore nell'invio del segmento n. {1} ", sr.CODUTE, segmentIndex);
            //                        }
            //                    }
            //                    else
            //                    {
            //                        LoggerManager.Warn("PDR:{0} Errore nell'invio del segmento n. {1} ", sr.CODUTE, segmentIndex);
            //                        retVal = false;
            //                    }
            //                }
            //            }
            //        }

            //        //al termine della scrittura inviare il comando di validazione:
            //        if (retVal)
            //        {
            //            nRx = 0;
            //            //A questo punto il calcolo del CRC è completo e si può procedere con lo swap dei byte come richiesto dal tipo di calcolo del CTR fiorentini
            //            CRC = (UInt16)((CRC << 8) | (CRC >> 8));
            //            LoggerManager.Debug("PDR:{0} CRC = {1}", sr.CODUTE, CRC);
            //            //if ((procedureData.firmwareDownloadData.activationDate[0] == 0) &&
            //            //    (procedureData.firmwareDownloadData.activationDate[1] == 0) &&
            //            //    (procedureData.firmwareDownloadData.activationDate[2] == 0))
            //            //{
            //            //non è stata data la data di validità
            //            LoggerManager.Debug("PDR:{0} Comando validate senza data", sr.CODUTE);
            //            cmdId = ((CTRV2SocketProtocolPF)protocol).sendValidationCmd(CRC, (uint)firmwareFile.Length);
            //            //}
            //            //else
            //            //{
            //            //    DateTime dt = new DateTime((int)procedureData.firmwareDownloadData.activationDate[0] + 2000,
            //            //        (int)procedureData.firmwareDownloadData.activationDate[1],
            //            //        (int)procedureData.firmwareDownloadData.activationDate[2]);

            //            //    LoggerManager.Debug("PDR:{0} Comando validate con data {1} ", sr.CODUTE, dt.ToString());
            //            //    //Il comando di validazione con data non è ancora stato implementato
            //            //    cmdId = protocol.sendValidationCmdDt(CRC, (uint)firmwareFile.Length, dt);
            //            //}

            //            nRx = ((CTRV2SocketProtocolPF)protocol).receiveCmdAnswer(ref retVal, AnswerTimeout, (byte)DwldCommand.ValidateFirmware, cmdId);
            //            if (nRx > 0)
            //            {
            //                if (retVal == true)
            //                {
            //                    LoggerManager.Debug("PDR:{0} Validazione del firmware andata a buon fine", sr.CODUTE);
            //                }
            //                else
            //                {
            //                    LoggerManager.Warn("PDR:{0} Errore nella validazione del firmware", sr.CODUTE);
            //                }
            //            }
            //            else
            //            {
            //                LoggerManager.Warn("PDR:{0} Errore nella validazione del firmware", sr.CODUTE);
            //                retVal = false;
            //            }
            //        }
            //    }
            //}
            //else
            //{
            //    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            //    retVal = false;
            //}
            return retVal;
        }


        //Questo metodo di fatto non serve a niente, e dove viene chiamato si potrebbe chiamare
        //direttamente il metodo setDwldCommunicationsParams. Lo ho scritto solo per 
        //conformita' col caso download col cambio di SAC
        protected bool postDownloadNOSACChange(byte channel, byte[] passw, StrategyResult sr)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            bool setDwldOk = false;

            uint TOses_0 = 300;
            byte commType = 1;
            byte numbOfTries = 1;

            LoggerManager.Debug("PDR:{0} TOses_0 = {1}", anagrafica.CODUTE, TOses_0);
            LoggerManager.Debug("PDR:{0} commType = {1}", anagrafica.CODUTE, commType);
            LoggerManager.Debug("PDR:{0} numbOfTries = {1}", anagrafica.CODUTE, numbOfTries);

            if (executeResult == CommunicationResult.OK)
            {
                setDwldOk = setDwldCommunicationsParams(channel, passw, sr, TOses_0, commType, numbOfTries);
                if (setDwldOk)
                {
                    LoggerManager.Debug("PDR:{0} Procedura terminata correttamente", sr.CODUTE);
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Errore nella impostazione successive al download", sr.CODUTE);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }

            return setDwldOk;
        }

        public override StrategyResult Execute(CTRCommunicationMode communicationMode)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            StrategyResult sr = new StrategyResult(MeterConfiguration.TExtension.CTR);
            bool bResultFilled = false;
            try
            {
                sr.CODUTE = anagrafica.CODUTE;
                sr.ModoComunicazione = communicationMode;

                if (!BaseDataMan.EstraiDati(protocol.identificationAnswer, sr))
                {
                    LoggerManager.Warn("PDR:{0} Estrazione dati identificationAnswer fallita", sr.CODUTE);
                }
                else
                {
                    identExtracted = true;
                    LoggerManager.Debug("PDR:{0} Estrazione dati identificationAnswer riuscita", sr.CODUTE);
                }

                if (!BaseDataMan.EstraiDati(protocol.authenticationAnswer, sr))
                {
                    LoggerManager.Warn("PDR:{0} Estrazione dati authenticationAnswer fallita", sr.CODUTE);
                }
                else
                {
                    authExtracted = true;
                    LoggerManager.Debug("PDR:{0} Estrazione dati authenticationAnswer riuscita", sr.CODUTE);
                }
                //const byte deviceIsConfigured = 1;
                //this.isNotConfigured = (sr.ConfigurazioneCorrente.StatoDispositivo ?? deviceIsConfigured) == 0;


                int ixProf = 0;     // profilo @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                //int ixUte = 0;      // utente  @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                byte byChannel = 1; // canale  @@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@@
                //byte[] passw = PDRCache.GetPSW0(anagrafica, ixProf);
                byte[] passw = StringByteHelper.StringToByteArray(anagrafica.Profiles[ixProf].PSW0);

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
                LoggerManager.Debug("PDR:{0} isNotConfigured = {1}", anagrafica.CODUTE, isNotConfigured);
                LoggerManager.Debug("PDR:{0} setClockAnswerOk = {1}", anagrafica.CODUTE, setClockAnswerOk);

                if ((isNotConfigured == true))
                {
                    executeResult = CommunicationResult.OkNoData;
                    sr.EsitoComunicazione = executeResult;
                }
                else
                {
                    InitializeMeterIfNeeded(byChannel, passw, sr);

                    AskForPeriodicData(byChannel, passw, sr, ref bResultFilled);

                    if ((!string.IsNullOrEmpty(sr.MeterInfo.VF)) && (!string.IsNullOrEmpty(anagrafica.VF)) && (sr.MeterInfo.VF != anagrafica.VF))
                    {
                        LoggerManager.Debug("PDR:{0} sr.MeterInfo.VF = {1}", anagrafica.CODUTE, sr.MeterInfo.VF);
                        LoggerManager.Debug("PDR:{0} anagrafica.VF = {1}", anagrafica.CODUTE, anagrafica.VF);
                        postDownloadNOSACChange(byChannel, passw, sr);
                    }

                    //AskForDigitalOutput(byChannel, passw, sr, ref bResultFilled);
                    AskForDataByCategoryAndSla(byChannel, passw, sr, ref bResultFilled);
                    //AskForInvoiceData(byChannel, passw, sr, ref bResultFilled);

                    AskForEvents(byChannel, passw, sr, ref bResultFilled, null, null);
                    SendCommands(byChannel, passw, sr, ref bResultFilled, null, null);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
                executeResult = CommunicationResult.TimeoutExpired;
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
            sr.EsitoComunicazione = executeResult;
            LoggerManager.Debug("PDR:{0} sr.EsitoComunicazione = {1}", anagrafica.CODUTE, sr.EsitoComunicazione);
            // se non e' stato certamente acquisito nessun dato, lo segnalo
            if ((!bResultFilled) && (sr.EsitoComunicazione == CommunicationResult.OK))
            {
                LoggerManager.Debug("PDR:{0} Nessun risultato acquisito", anagrafica.CODUTE);
                sr.EsitoComunicazione = CommunicationResult.OkNoData;
            }
            return sr;
        }

        public override void Terminate()
        {
            return;     // per default non fa nulla (usare in caso di cicli, attese, etc.)
        }

        protected override void WriteRegistersForInitialization(byte byChannel, byte[] passw, StrategyResult sr, List<object> writeRegisterDataList)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    if (writeRegisterDataList != null)
                    {
                        foreach (CTRQV2_WriteRegisterData reqData in writeRegisterDataList)
                        {
                            reqData.byPASSW = passw;

                            CTRQ_WriteRegisterPacket pckWR = new CTRQ_WriteRegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                            LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_WriteRegisterPacket", sr.CODUTE);
                            protocol.PackSend(pckWR, true);
                            LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_WriteRegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                            CtrPacket answPack = new CtrPacket();
                            int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                            if (nRx > 0)
                            {
                                StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                                {
                                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE);
                                }
                                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                                {
                                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE);
                                }
                                else
                                {
                                    LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE);
                                }
                            }
                            else
                            {
                                executeResult = protocol.mapReceiveError(nRx);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        protected override void PerformExecuteStatementsForInitialization(byte byChannel, byte[] passw, StrategyResult sr, List<object> executeDataList)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    if (executeDataList != null)
                    {
                        foreach (CTRV2Q_ExecuteData reqData in executeDataList)
                        {
                            reqData.byPASSW = passw;

                            CTRQ_ExecutePacket pckE = new CTRQ_ExecutePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                            pckE.byStruct = (byte)(CTRStruct.Register);

                            LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ExecutePacket", sr.CODUTE);
                            protocol.PackSend(pckE, true);
                            LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ExecutePacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                            CtrPacket answPack = new CtrPacket();
                            int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                            if (nRx > 0)
                            {
                                StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                                {
                                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", sr.CODUTE);
                                }
                                else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                                {
                                    LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", sr.CODUTE);
                                }
                                else
                                {
                                    LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", sr.CODUTE);
                                }
                            }
                            else
                            {
                                executeResult = protocol.mapReceiveError(nRx);
                                break;
                            }
                        }
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
        }

        protected override List<object> FetchWriteRegisterDataListFromRifTelSACs()
        {
            List<object> writeRegisterDataList = new List<object>();
            byte messageNumber = 0;

            XmlSerializableDictionary<string, SACReferenceGroup> dictRifTel = null; // TODO Store.SACRefReader.GetSACReferences();

            if (string.IsNullOrEmpty(anagrafica.RIFSAC))
            {
                LoggerManager.Warn("PDR:{0} RiferimentiSAC non esiste in anagrafica per il PDR {1}", anagrafica.CODUTE, anagrafica.CODUTE);
            }
            else if (!dictRifTel.ContainsKey(anagrafica.RIFSAC))
            {
                LoggerManager.Warn("PDR:{0} anagrafica.RiferimentiSAC non presente nel dizionario RifTel per il PDR {1}", anagrafica.CODUTE, anagrafica.CODUTE);
            }
            else
            {
                SACReferenceGroup rifTel = dictRifTel[anagrafica.RIFSAC];

                CTRQV2_WriteRegisterData reqData = PrepareWriteRegisterData(messageNumber++);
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
                            LoggerManager.Warn("PDR:{0} Tipo comunicazione sconosciuto", anagrafica.CODUTE);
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

        protected override List<object> FetchWriteRegisterDataFromStrategyWindow(StrategyWindow strategyWindow)
        {
            CTRQV2_WriteRegisterData reqData = null;
            reqData = PrepareWriteRegisterData(0);

            CTRObj obj = CTRObj.WakeUp;
            ushort id = (ushort)obj;
            StringBuilder sb = new StringBuilder();
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.TimeON);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.TimeOFF);
            for (int i = 0; i < 4; i++)
            {
                byte b = Convert.ToByte(strategyWindow.ODAY.Substring(i * 8, 8), 2);
                sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", b);
            }
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DON);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DOFF);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DON);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", 0);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0};", strategyWindow.DOFF);
            sb.AppendFormat(CultureInfo.InvariantCulture, "{0}", 0);
            byte[] value = BaseDataMan.FormatValue(obj, sb.ToString());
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

        //protected override List<object> FetchWriteRegisterDataFromIndirizzo(NameValueCollection configSACSettings)
        //{
        //    List<object> queries = new List<object>();

        //    CTRQV2_WriteRegisterData reqData = null;

        //    if (configSACSettings.AllKeys.Contains("Indirizzo"))
        //    {
        //        reqData = PrepareWriteRegisterData(0);

        //        CTRObj obj = CTRObj.Indirizzo;
        //        ushort id = (ushort)obj;
        //        byte[] value = BaseDataMan.FormatValue(obj, configSACSettings["Indirizzo"]);
        //        if (value == null)
        //        {
        //            throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
        //        }

        //        int index = 0;
        //        reqData.setWObjectsElementAtIndex((byte)((id >> 8) & 0xFF), index++);
        //        reqData.setWObjectsElementAtIndex((byte)(id & 0xFF), index++);

        //        for (int i = 0; i < value.Length; i++)
        //        {
        //            reqData.setWObjectsElementAtIndex(value[i], index + i);
        //        }

        //        reqData.byNrObj++;
        //    }

        //    queries.Add(reqData);
        //    return queries;
        //}

        protected override List<object> FetchExecuteDataListFromProfiles(byte[] passw, XmlSerializableDictionary<int, ProfileEntry> profiles)
        {
            List<object> executeDataList = new List<object>();

            if (profiles != null)
            {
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

        protected override List<object> FetchWriteRegisterVoluntaryIssues(CTRObj[] traceBIDs, CTRObj[] traceCBIDs)
        {
            if (traceBIDs.Length == 0)
                return null;

            List<object> writeRegisterDataList = new List<object>();

            int maxNumberOfIDs = 4;
            int messageCountForCfgSpontanee = traceBIDs.Length > maxNumberOfIDs ? 2 : 1;

            byte messageNumber = 0;

            CTRQV2_WriteRegisterData reqData;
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
                int to = Math.Min((i + 1) * maxNumberOfIDs, traceBIDs.Length);
                for (int j = from; j < to; j++)
                {
                    sb.Append(((ushort)traceBIDs[j]).ToString("X4"));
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

            for (int i = 0; i < value.Length; i++)
            {
                reqData.setWObjectsElementAtIndex(value[i], index + i);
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

            for (int i = 0; i < value.Length; i++)
            {
                reqData.setWObjectsElementAtIndex(value[i], index + i);
            }

            reqData.byNrObj++;

            return writeRegisterDataList;
        }

        public CTRQV2_WriteRegisterData PrepareWriteRegisterData(byte messageNumber)
        {
            CTRQV2_WriteRegisterData reqData = new CTRQV2_WriteRegisterData();
            reqData.byPSES = messageNumber;
            reqData.byNrObj = 0;
            reqData.byTypeAttw = 3;
            //Errore: Qui si hanno a disposizione 12 bytes soltanto. 
            //E' inutile allocarli qui perche', con le ultime modifiche, sono gia'
            //allocati nel costruttore del pacchetto
            //reqData.wObjects = new byte[129];
            return reqData;
        }

        protected override void SendDisplayString(byte byChannel, byte[] passw, string message)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV2Q_ExecuteData reqData = new CTRV2Q_ExecuteData();
                    reqData.byPASSW = passw;
                    reqData.byPSES = 0;
                    reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.VisualizzaStampaMessaggio);
                    //Allocato nel costruttore e secondo me dovrebbero essere di 120
                    //reqData.byFData = new byte[129];

                    ushort id = (ushort)CTRObj.VisualizzaStampaMessaggio;
                    string valueToSend = "0;255;10110100;10123123;" + message;
                    byte[] value = BaseDataMan.FormatValue(CTRObj.VisualizzaStampaMessaggio, valueToSend);
                    if (value == null)
                    {
                        throw new ArgumentException("Unsupported value type for object 0x" + id.ToString("X4"));
                    }

                    //int index = 0;
                    //CTRObjProps objProps = CTRObjsInfo.GetObjProps(id);
                    for (int i = 0; i < value.Length; i++)
                    {
                        reqData.setByFDataElementAtIndex(value[i], /*index +*/ i);
                    }

                    CTRQ_ExecutePacket pckE = new CTRQ_ExecutePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());
                    pckE.byStruct = (byte)(CTRStruct.Register);

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ExecutePacket", anagrafica.CODUTE);
                    protocol.PackSend(pckE, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ExecutePacket; in attesa della risposta CTRV2_PF_DataManager", anagrafica.CODUTE);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", anagrafica.CODUTE);
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", anagrafica.CODUTE);
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", anagrafica.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
        }

        protected override ushort GetStatoSigilliValue(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
                    reqData.byPASSW = passw;
                    reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.StatoSigilli), 0);
                    reqData.byNObjs = 1;

                    CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                    protocol.PackSend(pckQR, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.Debug("PDR:{0} Estatto stato sigilli: {1}", sr.CODUTE, ((CTRConf)sr.ConfigurazioneCorrente).StatoSigilli ?? 0);
                            }
                            else
                            {
                                LoggerManager.Warn("PDR:{0} Estrazione stato sigilli fallita", sr.CODUTE);
                            }
                            bResultFilled = true;
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
            return ((CTRConf)sr.ConfigurazioneCorrente).StatoSigilli ?? 0;
        }

        protected override bool IsDeviceStateNotConfigured(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
                    reqData.byPASSW = passw;
                    reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.StatoDispositivo), 0);
                    reqData.byNObjs = 1;

                    CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                    protocol.PackSend(pckQR, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.Debug("PDR:{0} Estratto stato dispositivo: {1}", sr.CODUTE, sr.ConfigurazioneCorrente.StatoDispositivo ?? 0);
                            }
                            else
                            {
                                LoggerManager.Warn("PDR:{0} Estrazione stato dispositivo fallita", sr.CODUTE);
                            }
                            bResultFilled = true;
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
            const byte deviceIsConfigured = 1;
            return (sr.ConfigurazioneCorrente.StatoDispositivo ?? deviceIsConfigured) == 0;
        }

        protected override ushort GetSacIndirizzo(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", sr.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
                    reqData.byPASSW = passw;
                    reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                    reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.Indirizzo), 0);
                    reqData.byNObjs = 1;

                    CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                    protocol.PackSend(pckQR, true);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                            if (BaseDataMan.EstraiDati(answPack, sr))
                            {
                                LoggerManager.Debug("PDR:{0} Estratto indirizzo: {1}", sr.CODUTE, sr.ConfigurazioneCorrente.Indirizzo ?? 0);
                            }
                            else
                            {
                                LoggerManager.Warn("PDR:{0} Estrazione indirizzo fallita", sr.CODUTE);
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
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", sr.CODUTE);
            }
            return sr.ConfigurazioneCorrente.Indirizzo ?? 0;
        }

        protected void AskForGSM1(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == CommunicationResult.OK)
            {
                CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
                reqData.byPASSW = passw;
                reqData.byTypeAttr = (byte)CTRTypeAttr.Val | (byte)CTRTypeAttr.Qlf;
                reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)CTRObj.GSM1), 0);
                reqData.byNObjs = 1;

                CTRQ_RegisterPacket pckQR = new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_RegisterPacket", sr.CODUTE);
                protocol.PackSend(pckQR, true);
                LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_RegisterPacket; in attesa della risposta CTRV2_PF_DataManager", sr.CODUTE);

                CtrPacket answPack = new CtrPacket();
                int nRx = protocol.ReceiveUnpack(ref answPack, AnswerTimeout);
                if (nRx > 0)
                {
                    StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
                    if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                    {
                        LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Answer", sr.CODUTE);
                        if (BaseDataMan.EstraiDati(answPack, sr))
                        {
                            LoggerManager.Debug("PDR:{0} Estratto indirizzo: {1}", sr.CODUTE, sr.ConfigurazioneCorrente.Indirizzo ?? 0);
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Estrazione indirizzo fallita", sr.CODUTE);
                        }
                        bResultFilled = true;
                    }
                    else
                    {
                        LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
                    }
                }
                else
                {
                    executeResult = protocol.mapReceiveError(nRx);
                }
            }
            else
            {
                LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
            }
        }

        protected override void SendConfigurationStatus(byte byChannel, byte[] passw, ConfigurationChange modo,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket, Func<byte[]> receivePacket)
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                if (executeResult == CommunicationResult.OK)
                {
                    CTRV2Q_ExecuteData reqData = new CTRV2Q_ExecuteData();
                    reqData.byPASSW = passw;
                    reqData.byPSES = 0;
                    reqData.wIdObj = UintHelper.SwapUshort((ushort)CTRObj.SetConfigurationStatus);

                    reqData.setByFDataElementAtIndex((byte)modo, 0);

                    CTRQ_ExecutePacket pckE = new CTRQ_ExecutePacket(CTRBaseProtocol.broadcastAddress, 0, byChannel, reqData.structToByteArray());

                    pckE.byStruct = (byte)(CTRStruct.Register);

                    LoggerManager.Debug("PDR:{0} Preparato messaggio CTRQ_ExecutePacket", anagrafica.CODUTE);
                    sendPacket(pckE, true, protocol);
                    LoggerManager.Debug("PDR:{0} Inviato messaggio CTRQ_ExecutePacket; in attesa della risposta CTRV2_PF_DataManager", anagrafica.CODUTE);

                    byte[] receivedArray = receivePacket();
                    CtrPacket answPack = new CtrPacket();
                    int nRx = protocol.Unpack(ref answPack, receivedArray, receivedArray.Length);

                    if (nRx > 0)
                    {
                        StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.AppAck, CTRStruct.None);
                        if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Ack", anagrafica.CODUTE);
                        }
                        else if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                        {
                            LoggerManager.Debug("PDR:{0} Ricevuto pacchetto di tipo Nack", anagrafica.CODUTE);
                        }
                        else
                        {
                            LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Ack o Nack", anagrafica.CODUTE);
                        }
                    }
                    else
                    {
                        executeResult = protocol.mapReceiveError(nRx);
                    }
                }
                else
                {
                    LoggerManager.Warn("PDR:{0} Per un errore di tipo {1} non eseguo il metodo.", anagrafica.CODUTE, executeResult);
                }
            }
            finally
            {
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
        }

        protected override void InitializeMeterIfNeeded(byte byChannel, byte[] passw, StrategyResult sr)
        {
            if (this.isNotConfigured)
            {
                InitializeMeter(byChannel, passw, sr);
            }
        }

        protected override bool InitializeMeter(byte byChannel, byte[] passw, StrategyResult sr)
        {
            LoggerManager.Debug("Inizializzazione dispositivo...");

            try
            {
                LoggerManager.Debug("Inizializzazione periodo ora legale");
                WriteRegistersForInitialization(byChannel, passw, sr, FetchDailySavingInterval());
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
            }

            LoggerManager.Debug("Impostazione stato a 'Configurato'");

            SendConfigurationStatus(byChannel, passw, ConfigurationChange.ValidaPrimaConfigurazione, null, null);
            return true;
        }

        protected override List<object> FetchDailySavingInterval()
        {
            LoggerManager.Debug("PDR:{0} Inizio metodo", anagrafica.CODUTE);
            try
            {
                CTRQV2_WriteRegisterData reqData = null;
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
                LoggerManager.Debug("PDR:{0} Fine metodo", anagrafica.CODUTE);
            }
        }

        public override void AskForPeriodicDataPeriod0(byte byChannel, byte[] passw, StrategyResult sr, ref bool bResultFilled)
        {
            //LoggerManager.Debug("Base method was called"), LoggerLevel.Warning, LoggerType.TextFile);
            this.sacIndirizzo = GetSacIndirizzo(byChannel, passw, sr, ref bResultFilled);
            AskForMeterInformation(byChannel, passw, sr, ref bResultFilled);
            AskForGSM1(byChannel, passw, sr, ref bResultFilled);
        }

        protected new class ProcedureData
        {
            public FirmwareDownloadData firmwareDownloadData;
            public PreDownloadData preDownloadData;

            public ProcedureData()
            {
                firmwareDownloadData = new FirmwareDownloadData();
                preDownloadData = new PreDownloadData();
            }
        }

        protected class PreDownloadData
        {
            public uint TOses_0;
            public byte commType;
            public byte numbOfTries;
            public byte[] cdlIpAdd;
            public uint cdlIpPort;

            public MeterCommandResult mcr;

            public PreDownloadData()
            {
                TOses_0 = 0;
                commType = 0;
                numbOfTries = 0;
                cdlIpAdd = new byte[4];
                cdlIpPort = 0;
                mcr = new MeterCommandResult();
            }

            public void dataReset()
            {
                TOses_0 = 0;
                commType = 0;
                numbOfTries = 0;
                cdlIpPort = 0;

                for (int i = 0; i < 4; i++)
                {
                    cdlIpAdd[i] = 0;
                }
            }
        }

        protected class MDMCommandsToCTRV2ObjectsConverter : MDMCommandsToCTRObjectsConverter
        {
            protected override void createCmdDictionary()
            {
                base.createCmdDictionary();
                cmdDictionary.Remove(MdmCommand.PCS);
                cmdDictionary.Add(MdmCommand.PCS, new CTRCommandObjectDuo(CommandName.SetValue, CTRObj.PCSIV2));
            }
        }

        public override CtrPacket BuildIdentificationPacket(byte[] puk)
        {
            CTRV2IdentifData idData = new CTRV2IdentifData();
            idData.byPUK_S = puk;
            idData.byProfilo = 0;

            CtrPacket packetIdentify = new CTRIdentifPacket(CTRBaseProtocol.broadcastAddress, 0, idData.structToByteArray());
            return packetIdentify;
        }

        public override CtrPacket BuildAuthenticationPacket(byte[] puk,
                                                            byte[] keyGarante,
                                                            CTRV2IdentifAnsw identifAnsw)
        {
            CTRAuthentPacket packetAuth;
            const byte DefaultProfile = 0;

            byte[] computedMAC = CTRBaseProtocol.CalcolaVIS(puk, keyGarante);

            if (computedMAC[3] != identifAnsw.getByMACAtIndex(3)
                || computedMAC[2] != identifAnsw.getByMACAtIndex(2)
                || computedMAC[1] != identifAnsw.getByMACAtIndex(1)
                || computedMAC[0] != identifAnsw.getByMACAtIndex(0))
            {
                throw new InvalidOperationException("Wrong MAC");
            }

            CTRV2AuthentData authData = new CTRV2AuthentData();
            authData.byMAC = CTRBaseProtocol.CalcolaVIS(identifAnsw.getByPUKSCopy(), keyGarante);
            authData.byProfilo = DefaultProfile;

            packetAuth = new CTRAuthentPacket(CTRBaseProtocol.broadcastAddress, authData.structToByteArray());
            return packetAuth;
        }

        public override CtrPacket BuildGetRegisterPacket(CTRObj objId, byte profile, byte channel, byte[] passw)
        {
            CTRV2Q_RegisterData reqData = new CTRV2Q_RegisterData();
            reqData.byPASSW = passw;
            reqData.byTypeAttr = (byte)(CTRTypeAttr.Val | CTRTypeAttr.Qlf);
            reqData.setWIdObjElementAtIndex(UintHelper.SwapUshort((ushort)objId), 0);
            reqData.byNObjs = 1;
            return new CTRQ_RegisterPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData.structToByteArray());
        }

        public override List<CtrPacket> GetTableTraceCAnyAuxPackets(CTRObj objId, byte profile, byte channel, byte[] passw, byte byPeriod)
        {
            List<CtrPacket> packets = new List<CtrPacket>();

            int numberOfTraceRequested = 0;
            bool executeQuery = false;
            DateTime when = DateTime.Today.AddDays(-TraceMeasures.MaxDaysStored - 1);

            bool firstQuery = true;
            //Qui si chiedono le traceC: period puo' essere 1,2,3
            for (numberOfTraceRequested = 0; numberOfTraceRequested <= IndicativeNumberOfTraceRequests;)
            {
                if (executeResult == CommunicationResult.OK)
                {
                    string stringaLog = string.Empty; //Serve solo per il log
                    computeNewTraceCQueryData(byPeriod, ref when, ref executeQuery, ref stringaLog, ref firstQuery);

                    if (!executeQuery)
                        break;

                    CTRObjProps objProps = CTRObjsInfo.GetObjProps((ushort)objId);
                    if (objProps == null)
                        continue;

                    CTRV2Q_TraceCData reqData = fillCTRTraceCDataPkt(objId, passw, byPeriod, when);
                    CTRQ_TraceCPacket pckTC = new CTRQ_TraceCPacket(CTRBaseProtocol.broadcastAddress, 0, channel, reqData.structToByteArray());
                    packets.Add(pckTC);

                    if (when.Year == DateTime.Today.Year && when.DayOfYear == DateTime.Today.DayOfYear)
                        break;
                }
            }

            return packets;
        }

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
            StatoPacchetto pktStatus = protocol.ValidaPacchettoRx(answPack, CTRFunction.Answer, CTRStruct.Register);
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
                LoggerManager.Warn("PDR:{0} Ricevuto pacchetto non di tipo Answer", sr.CODUTE);
            }
        }
    }
}