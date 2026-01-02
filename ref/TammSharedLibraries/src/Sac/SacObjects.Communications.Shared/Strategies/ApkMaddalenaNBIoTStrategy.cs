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
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class ApkMaddalenaNbiotStrategy : BaseUDPSessionStrategy
    {
        private ApkCommandStateMachine currentCommandStateMachine;
        private readonly CtrV8CommandManager ctrCommandManager;

        protected Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> RunningCmdsDictionary;
        protected Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> NewCmdsDictionary;

        const byte CHANNEL = 1;
        readonly byte[] passw;

        public ApkMaddalenaNbiotStrategy(CtrV8ApkNBIoTProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer) : base(protocol, anagrafica, commandsContainer)
        {
            executeResult = MeterCommunicationResult.OK_OK;

            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;

            BaseDataMan = new CtrV8ApkDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST.ToString());

            commandListManager = new CommandListsManager(availableCommands);

            ctrCommandManager = new CtrV8CommandManager(protocol, anagrafica, availableCommands, (CtrV8DataManager)BaseDataMan, IgnoreCondition);

            passw = StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0);
        }

        protected bool IgnoreCondition(StrategyCommand command)
        {
            return false;
        }

        private CtrV8ApkNBIoTProtocol CtrApkProtocol
        {
            get { return (CtrV8ApkNBIoTProtocol)baseProtocol; }
        }

        private CtrV8ApkDataManager CtrApkDataManager
        {
            get { return (CtrV8ApkDataManager)BaseDataMan; }
        }

        public override IStrategyResult CreateStrategyResult()
        {
            return SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.WaterMeter);
        }

        public override void ReadyToStart()
        {
            phase = UDPStrategyPhase.BeforePush;
        }

        public override bool HasComeToEnd()
        {
            return phase == UDPStrategyPhase.Finished;
        }

        #region Esecuzione degli step
        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            //Verificare il tipo di pacchetto ricevuto: 
            // Se è una push o una risposta
            // Se è una risposta verificare a quale oggetto 

            //if (!checkPacket(receivedPacketType, phase))
            //{
            //    //Termino la sessione
            //    phase = exitPhase;
            //    return ExecuteStep(null, sr);
            //}

            switch (phase)
            {
                case UDPStrategyPhase.BeforePush:
                    return ExecuteIdentificationOnPush(receivedPacket, sr);

                case UDPStrategyPhase.PushReceived:
                    return ExecutePushReceived(sr);

                case UDPStrategyPhase.DataRequest:
                    return ExecuteDataRequest(receivedPacket, sr);

                case UDPStrategyPhase.ClockSetting:
                    return ExecuteClockSetting(receivedPacket, sr);

                case UDPStrategyPhase.Commands:
                    return ExecuteCommands(receivedPacket, sr);

                case UDPStrategyPhase.CommandResults:
                    return ExecuteCommandResults(sr);

                case UDPStrategyPhase.EndSession:
                    return ExecuteEndSession(receivedPacket, sr);
            }
            return null;
        }

        private PacketsContainer ExecuteIdentificationOnPush(byte[] receivedPacket, IStrategyResult sr)
        {
            string pdr = CtrApkProtocol.GetPacketIdtlt(receivedPacket);
            IdentifyData identifData = new IdentifyData(pdr, Costruttore.MADDALENA_APK_NBIOT);

            IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

            if (pdrInfoSource.GetRegistryByIDTLT(identifData, out anagrafica))
            {
                CtrApkProtocol.anagrafica = anagrafica;
                int profi = 0; //Recuperarlo dal pacchetto
                LoggerManager.Debug($"ID {pdr} Trovate chiavi profilo {profi}");
                sr.IDTLT = pdr;

                CtrApkDataManager.codeves = new Codeves(anagrafica.Parameters.parameters);
                CtrApkDataManager.EstraiIdentificationPush(receivedPacket, sr);

                CtrApkProtocol.SetEncryptionKey(StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT));
            }
            else
            {
                // PDR non presente nel DB
                LoggerManager.Warn($"ID {pdr} Dati misuratore non presenti nel DB");
                executeResult = MeterCommunicationResult.KO_UnknownDevice;
            }

            //Passo alla fase successiva in cui decido se continuare la strategia o uscire
            PhaseUpdate();
            return ExecuteStep(null, sr);
        }

        private PacketsContainer ExecutePushReceived(IStrategyResult sr)
        {
            //Vado alla richiesta di dati
            PhaseUpdate();
            return ExecuteStep(null, sr);
        }

        private PacketsContainer ExecuteTraceCStep(byte[] receivedPacket, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                //Inutile scomodare la TraceMeasureLastTime, tanto chiedo sempre gli ultimi 15 giorni
                PacketsContainer res = CtrApkProtocol.CreateTraceCRequestPacket(CtrObj.Tot_Vm_g, 0, StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0), DateTime.Today, sr.IDTLT);
                return res;
            }
            else
            {
                MeterCommunicationResult mcr = CtrApkProtocol.ReceiveBytePacket(receivedPacket, out CtrPacket answPack);
                if (mcr != MeterCommunicationResult.OK_OK)
                {
                    sr.CommunicationResult = mcr;
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto non valido");
                    PhaseUpdate();
                    return ExecuteStep(null, sr);
                }

                StatoPacchetto pktStatus = CtrApkProtocol.ValidaPacchettoRx(answPack, CtrFunctions.ANSWER_V8, CtrStructs.TRACE_C);
                if (pktStatus == StatoPacchetto.Pacchetto_atteso)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Answer");
                    if (EstraiDatiAndMeasureAcquireTrace(answPack, sr))
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati riuscita");
                        sr.Bookmark = BookMarks.Readings;
                    }
                    else
                        LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati fallita");
                }
                else
                {
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Answer!");
                }
            }

            PhaseUpdate();
            return ExecuteStep(null, sr);
        }

        private PacketsContainer ExecuteDataRequest(byte[] receivedPacket, IStrategyResult sr)
        {
            //Richiedo una traceC/estraggo la risposta alla trace C
            return ExecuteTraceCStep(receivedPacket, sr);
        }

        private PacketsContainer ExecuteClockSetting(byte[] receivedPacket, IStrategyResult sr)
        {
            //Per adesso temino qui la strategia: passo direttamente in fase EndSession 
            //Popolare ClockValue
            if (receivedPacket == null)
            {
                var clock = new ClockValue();
                clock.When = DateTime.Now;
                PacketsContainer packet = CtrApkProtocol.CreateFsyncPacket(StringByteHelper.StringToByteArray(anagrafica.Profile.PSW0), clock, sr.IDTLT);
                return packet;
                //return packet;
            }
            else
            {
                sr.Bookmark = BookMarks.Clock;
                //ack arrived
                PhaseUpdate();
            }

            return ExecuteStep(null, sr);
        }

        private PacketsContainer ExecuteCommands(byte[] receivedPacket, IStrategyResult sr)
        {
            //sr.Bookmark = BookMarks.Commands;
            //if (availableCommands.Count == 0)
            //{
            //    LoggerManager.Debug($"ID {sr.IDTLT} No commands present for this meter");
            //    phaseUpdate();
            //    return ExecuteStep(null, sr);
            //}

            //Se non ci sono comandi (o li ho esauriti) esco.
            //Qui in raltà sarebbe comodo differenziare: se non ci sono comandi vado in 
            //EndSession, se invece i comandi c'erano ma li ho esauriti vado in CommandResults
            if (commandListManager.currentCommandList == CommandListsManager.ListType.None)
            {
                if (commandListManager.anyCommandPresent)
                {
                    //Non devo processare nessun comando, ma ce ne sono stati, quindi ho finito di processarli,
                    //Metto a null la currentCommandStateMachine e passo alla fase CommandResults per scrivere 
                    //il risultato dei comandi processati.
                    currentCommandStateMachine = null;
                    PhaseUpdate();
                }
                else
                {
                    //Non devo processare nessun comando, e non ce ne sono mai stati,
                    //vado direttamente nella fase EndSession
                    phase = UDPStrategyPhase.EndSession;
                }
                return ExecuteStep(null, sr);
            }

            commandListManager.SetCurrentList();

            //Se sono al primo comando inizializzo o dizionari
            if (currentCommandStateMachine == null)
            {
                List<StrategyCommand> failedCommands = ctrCommandManager.commandConverter.TranslateToCtrCommandList(availableCommands.News);
                ctrCommandManager.ResultsNotAdmittedCommands(sr, failedCommands, "Failed CTR encoding");
                _ = ctrCommandManager.commandConverter.TranslateToCtrCommandList(availableCommands.Runnings);

                bool bResultFilled = false;
                RunningCmdsDictionary = ctrCommandManager.GroupCommandsAndExecute(CHANNEL, passw, sr, ref bResultFilled, availableCommands.Runnings, BaseStrategy.CommandQueue.Running);
                NewCmdsDictionary = ctrCommandManager.GroupCommandsAndExecute(CHANNEL, passw, sr, ref bResultFilled, availableCommands.News, BaseStrategy.CommandQueue.Inbox);
            }

            //Se non c'è nessuna state machine dei comandi significa che sto per processare il primo comando.
            //Se il ticket della state machine è diverso dal ticket del comando che devo processare significa 
            //che la state machine è relativa al comando precedente. La sostituisco con quella per il prossimo comando. 
            if ((currentCommandStateMachine == null) || (currentCommandStateMachine.ticket != commandListManager.currentCommand.Ticket))
            {
                StrategyCommand currStratComm = GetNextUnprocessedCommand();
                if (currStratComm == null)
                {
                    //Sono finiti i comandi da processare
                    PhaseUpdate();
                    return ExecuteStep(null, sr);
                }
                currentCommandStateMachine = GetCommandStateMachine(currStratComm, sr);
                if (currentCommandStateMachine == null)
                {
                    //C'è stato un errore nella creazione della macchina a stati del comando.
                    //Questo significa che il comando è sbagliato. 
                    //Devo dichiarare il comando KO ed uscire.
                    MeterCommandResult mcr = new MeterCommandResult
                    {
                        Ticket = commandListManager.currentCommand.Ticket,
                        Esito = StatoComando.Ko,
                        DataExe = CtrApkDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow)
                    };
                    sr.CommandResults.Add(mcr);

                    //Passo al comando successivo
                    currStratComm = GetNextUnprocessedCommand();
                    if (currStratComm == null)
                    {
                        //Sono finiti i comandi da processare
                        PhaseUpdate();
                    }
                    return ExecuteStep(null, sr);
                }
                //allowedPackets[UDPStrategyPhase.Commands] = currentCommandStateMachine.allowedPackets;
            }

            PacketsContainer retVal = currentCommandStateMachine.ExecuteStep(receivedPacket, sr);
            //Se la execute della macchina a stati del comando restituisce null c'è stato un errore, ma la 
            //macchina a stati dei comandi deve provvedere ad aggiornare correttamente lo stato del comando. 
            if (currentCommandStateMachine.commandProcessed)
            {
                //Aggiorno l'indice del comando da processare spostandomi sul comando successivo.
                commandListManager.updateCurrentCommandIndex();
                return ExecuteStep(null, sr);
            }
            return retVal;
        }

        private PacketsContainer ExecuteCommandResults(IStrategyResult sr)
        {
            sr.CommunicationResult = executeResult;

            //Questo controllo è necessario nel caso in cui scada il timeout durante l'esecuzione di un comando
            if (currentCommandStateMachine != null)
            {
                if ((executeResult != MeterCommunicationResult.OK_OK) && (executeResult != MeterCommunicationResult.OK_WarningUserCode) && (executeResult != MeterCommunicationResult.NOK_HostNotResponding))
                {
                    currentCommandStateMachine.forceFail(sr);
                }
            }

            if (sr.CommandResults.Count > 0)
                availableCommands.SetResult(sr.CommandResults);

            PhaseUpdate();
            return ExecuteStep(null, sr);
        }

        private PacketsContainer ExecuteEndSession(byte[] receivedPacket, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                PacketsContainer retVal = CtrApkProtocol.CreateEndSessionPacket();
                //Non aspetto l'ack del meter e chiudo subito
                sr.Bookmark = BookMarks.Logout;
                PhaseUpdate();
                return retVal;
            }
            else
            {
                //ricevuto ack
                //sr.Bookmark = BookMarks.Logout;
                //phaseUpdate();
                return ExecuteStep(null, sr);
            }
        }

        protected virtual bool PhaseUpdate()
        {
            UDPStrategyPhase nextPhase = UDPStrategyPhase.None;
            switch (phase)
            {
                case UDPStrategyPhase.BeforePush:
                    nextPhase = UDPStrategyPhase.PushReceived;
                    break;

                case UDPStrategyPhase.PushReceived:
                    nextPhase = UDPStrategyPhase.DataRequest;
                    break;

                case UDPStrategyPhase.DataRequest:
                    nextPhase = UDPStrategyPhase.ClockSetting;
                    break;

                case UDPStrategyPhase.ClockSetting:
                    nextPhase = UDPStrategyPhase.Commands;
                    break;

                case UDPStrategyPhase.Commands:
                    nextPhase = UDPStrategyPhase.CommandResults;
                    break;

                case UDPStrategyPhase.CommandResults:
                    nextPhase = UDPStrategyPhase.EndSession;
                    break;

                case UDPStrategyPhase.EndSession:
                    nextPhase = UDPStrategyPhase.Finished;
                    break;
            }

            if (nextPhase == UDPStrategyPhase.None)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} execution error: current phase is {phase}. Can't step to next phase");
                return false;
            }
            else
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} stepping from phase {phase} to phase {nextPhase}");
                phase = nextPhase;
                return true;
            }
        }

        #endregion Esecuzione degli step

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException();
        }

        public override void PostProcess(IStrategyResult sr)
        {
            ////Divido per 1000 il valore dei totalizzatori che il meter ha inviato.
            //foreach (MeterReading mr in sr.Readings.Where(mr => mr.PhysicalQuantity == OutType.Tot_Vm_g))
            //{
            //    mr.Value /= 1000.0;
            //}

            if (sr.Readings.Any())
            {
                foreach (KeyValuePair<OutType, DateTime> kvp in anagrafica.Parameters.MeasuresLastTime)
                {
                    LoggerManager.Debug($"ID {anagrafica.KPDR} {anagrafica.Parameters.CreateTmLastTimeRecordString(kvp)}");
                }
            }
        }


        public override void SessionTimeoutExpired(IStrategyResult sr)
        {
            executeResult = MeterCommunicationResult.NOK_HostNotResponding;
            BookMarks? b = sr.Bookmark;
            phase = UDPStrategyPhase.Finished;
            ExecuteStep(null, sr);
            sr.Bookmark = b;
        }

        public override void Terminate()
        {
            throw new NotImplementedException();
        }

        #region Estrazione Traces
        public bool EstraiDatiAndMeasureAcquireTrace(object dataPack, IStrategyResult sr)
        {
            CtrPacket ctrPack = (CtrPacket)dataPack;

            if (((CtrStructs)ctrPack.ByStruct != CtrStructs.TRACE) &&
                ((CtrStructs)ctrPack.ByStruct != CtrStructs.TRACE_C))
            {
                return BaseDataMan.EstraiDati(dataPack, sr);
            }

            OutType outType = ((CtrDataManager)BaseDataMan).GetTraceOutType(ctrPack, (CtrStructs)ctrPack.ByStruct, (CtrFunctions)ctrPack.ByFunct);
            if (outType == OutType.None)
                return BaseDataMan.EstraiDati(dataPack, sr);


            List<MeterTrace> tracesBefore = sr.Trace.Where(mr => mr.PhysicalQuantity == outType).ToList();
            List<MeterReading> readingsBefore = sr.Readings.Where(mr => mr.PhysicalQuantity == outType).ToList();


            //Anche in caso di errore durante la estrazione posso aver estratto qualcosa
            bool retVaL = BaseDataMan.EstraiDati(dataPack, sr);




            List<MeterTrace> tracesAfter = sr.Trace.Where(mr => mr.PhysicalQuantity == outType).ToList();
            List<MeterReading> readingsAfter = sr.Readings.Where(mr => mr.PhysicalQuantity == outType).ToList();

            List<MeterTrace> tracesAdded = tracesAfter.Where(mr => !tracesBefore.Contains(mr)).ToList();
            List<MeterReading> readingAdded = readingsAfter.Where(mr => !readingsBefore.Contains(mr)).ToList();


            //Divido per 1000 il valore dei totalizzatori che il meter ha inviato.
            foreach (MeterReading mr in readingAdded.Where(mr => mr.PhysicalQuantity == OutType.Tot_Vm_g))
            {
                mr.Value /= 1000.0;
            }


            //Ho selezionato tutte e sole le MeterReading/MeterTrace che ho estratto dal pacchetto
            //* Se la MeterReading/MeterTrace era già in traceMeasure allora devo toglierla
            //  dalla strategyResult perchè è già presente.
            //* Se la data non era già in traceMeasure allora devo lasciarla nella strategyResult
            //  ma devo chiamare la MeasureAcquired per inserirla nella TraceMeasure.


            //Utilizzo la TraceMeasureLastTime per evitare di inserire in StrategyResult delle MeterReading
            //o delle MeterTraces che ho già.

            //Processo prima le MeterTraces
            List<MeterTrace> tracesToBeRemoved = new List<MeterTrace>();
            foreach (MeterTrace mt in tracesAdded)
            {
                //* Se la MeterTrace era già presente in TraceMeasure la metto tra quelle che
                //  devono essere rimosse dalla strategyResult.
                //* Se la MeterTrace non era già presente in TraceMeasure acquisisco
                //* Acquisendo subito la MeterTrace evito di inserire eventuali doppioni
                //  (che comunque non ci saranno mai)
                //  Rimuovendo le MeterTrace tutte insieme alla fine evito errori in caso di 
                //  doppioni (che comunque non ci saranno mai)

                DateTime lastKnownTimeStamp = anagrafica.Parameters.GetLastTimestampReadFromLog(mt.PhysicalQuantity);
                if (mt.ReferenceDate <= lastKnownTimeStamp)
                    tracesToBeRemoved.Add(mt);
                else
                    anagrafica.Parameters.UpdateLast(mt.PhysicalQuantity, mt.ReferenceDate);
            }
            //Rimuovo tutte le MeterTrace che devo rimuovere
            sr.Trace.RemoveAll(mt => tracesToBeRemoved.Contains(mt));





            //Poi processo le MeterReading
            DateTime tmTimestamp;
            List<MeterReading> readingsToBeRemoved = new List<MeterReading>();
            foreach (MeterReading mr in readingAdded)
            {
                //* Se la MeterReading era già presente in TraceMeasure la metto tra quelle che
                //  devono essere rimosse dalla strategyResult.
                //* Se la MeterReading non era già presente in TraceMeasure acquisisco
                //* Acquisendo subito la MeterReading evito di inserire eventuali doppioni
                //  (che comunque non ci saranno mai)
                //  Rimuovendo le MeterReading tutte insieme alla fine evito errori in caso di 
                //  doppioni (che comunque non ci saranno mai)

                //Attenzione!! la data dei totalizzatori nelle MeterReading è impostata alla OFG del 
                //giorno successivo alla data di riferimento del campione nella Trace.
                //Quando vado a fare le richieste all'apparato la data che uso è la data di riferimento
                //del campione e della Trace, pertando mi farebbe comodo che la data inserita nella
                //TraceMeasure per un certo totalizzatore non sia la data di chiusura del campione,
                //ma sia la data di riferimento. Quindi se una meterReading ha il timestamp alle ore
                //OFG del giorno X devo inserire in TM le ore 00 del giorno X-1. questo solo per le 
                //MeterReading perchè contengono i totalizzatori, non si fa per le meterTrace che
                //contengono le curve.

                //Nel caso degli APK OFG è 0, in questo caso il timestamp del totalizzatore della 
                //meteReading, che deve riportare l'istante di campionamento, è uguale alla data
                //di riferimento del totalizzatore alla OFG, ossia alle 00:00, quindi è uguale alla data
                //di riferimento.
                //Quando vado a fare le richieste all'apparato la data che uso è la data di riferimento
                //del campione e della Trace, pertando mi farebbe comodo che la data inserita nella
                //TraceMeasure per un certo totalizzatore non sia la data di chiusura del campione,
                //ma sia la data di riferimento. Quindi, per APK metto nella TMLastTime la data presente
                //nella MeterReading.

                tmTimestamp = mr.Timestamp;
                //tmTimestamp = mr.Timestamp.AddDays(-1).AddHours(-anagrafica.OFGC);

                DateTime lastKnownTimeStamp = anagrafica.Parameters.GetLastTimestampReadFromLog(mr.PhysicalQuantity);
                if (tmTimestamp <= lastKnownTimeStamp)
                    readingsToBeRemoved.Add(mr);
                else
                    anagrafica.Parameters.UpdateLast(mr.PhysicalQuantity, tmTimestamp);
            }

            //Rimuovo tutte le MeterReading che devo rimuovere
            sr.Readings.RemoveAll(mr => readingsToBeRemoved.Contains(mr));



            if (retVaL)
                LoggerManager.Debug($"ID {sr.IDTLT}: Estrazione dati riuscita");
            else
                LoggerManager.Warn($"ID {sr.IDTLT}: Estrazione dati fallita");

            return retVaL;
        }
        #endregion

        #region comandi

        private StrategyCommand GetNextUnprocessedCommand()
        {
            return ((commandListManager.currentCommandList == CommandListsManager.ListType.New && NewCmdsDictionary.ContainsKey(commandListManager.currentCommand.Ticket))
                 || (commandListManager.currentCommandList == CommandListsManager.ListType.Running && RunningCmdsDictionary.ContainsKey(commandListManager.currentCommand.Ticket)))
                ? commandListManager.currentCommand
                : null;
        }


        private ApkCommandStateMachine GetCommandStateMachine(StrategyCommand stratComm, IStrategyResult sr)
        {
            //MdmCommand commandCode;
            //if (!Enum.TryParse(stratComm.Key, out commandCode))
            //{
            //    LoggerManager.Warn($"Invalid command name {stratComm.Key}");
            //    return null;
            //}
            try
            {
                ApkCommandStateMachine CommandStateMachine = new ApkCommandStateMachine(stratComm, CtrApkProtocol, CtrApkDataManager.BaseTime, anagrafica.IDTLT);
                CommandStateMachine.Initialize(RunningCmdsDictionary, NewCmdsDictionary, CHANNEL, passw);
                return CommandStateMachine;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error in creating state machine for command {stratComm.Ticket} ({stratComm.Key}) Error: {e.Message}");
            }
            return null;
        }

        #endregion comandi
    }



    #region macchine a stati per i comandi

    public class ApkCommandStateMachine : CommandStateMachine
    {
        protected byte byChannel = 1;
        protected byte[] passw;
        //protected bool bResultFilled;
        protected bool initialized = false;

        //protected CtrV8CommandManager ctrCommandManager;
        //protected IStrategyResult sr;
        //protected CommandsContainer availableCommands;

        protected CtrV8ApkNBIoTProtocol CtrApkProtocol;
        protected Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> RunningCmdsDictionary;
        protected Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> NewCmdsDictionary;

        protected List<CtrV8Command> currentCmdList = null;
        (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent) currTupla;
        protected int packetIndex = 0;
        protected PacketsContainer packetsContainer;


        public ApkCommandStateMachine(StrategyCommand stratComm, CtrV8ApkNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(stratComm, idtlt, timeZoneHelper)
        {
            this.CtrApkProtocol = protocol;
        }

        public void Initialize(Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> RunningCmdsDictionary,
                               Dictionary<Guid, (List<CtrV8Command> cmdList, MeterCommandResult mcr, bool valvePresent)> NewCmdsDictionary,
                               byte byChannel, byte[] passw)
        {
            this.RunningCmdsDictionary = RunningCmdsDictionary;
            this.NewCmdsDictionary = NewCmdsDictionary;
            //this.sr = sr;
            this.byChannel = byChannel;
            this.passw = new byte[passw.Length]; //La password è 000000  VERIFICA IN ANAGRAFICA
            Array.Copy(passw, this.passw, passw.Length);
            initialized = true;
        }

        protected override bool checkMdmCommandKey()
        {
            return CtrObjVal.TryParseObjectId(stratComm.Key, out CtrObj ctrObject);
        }

        public PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                return PrepareNextCommand(sr);
            }
            else
            {
                return ReactToAckNack(receivedPacket, sr);
            }
        }

        private PacketsContainer ReactToAckNack(byte[] receivedPacket, IStrategyResult sr)
        {
            //ricevuto ACK o NACK
            StatoPacchetto pktStatus = CtrApkProtocol.ValidaPacchettoRx(receivedPacket, new CtrFunctions[] { CtrFunctions.APP_ACK_V8 }, CtrStructs.NONE);
            if (pktStatus == StatoPacchetto.Pacchetto_atteso)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto ACK");

                //Se ho inviato tutti i pacchetti che dovevo inviare per il comando dichiaro il comando ok
                if (packetIndex == currentCmdList.Count - 1)
                {
                    currTupla.mcr.Esito = StatoComando.Ok;
                    sr.CommandResults.Add(currTupla.mcr);
                    commandFinished();
                    LoggerManager.Debug($"ID {sr.IDTLT}: terminato comando {ticket} con esito {currTupla.mcr.Esito}");
                    return null;
                }

                //Invio il pacchetto successivo.
                packetIndex++;
                CtrPacket pkt = CtrApkProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, currentCmdList[0].packetData);
                packetsContainer = CtrApkProtocol.SendPacket(pkt);
                return packetsContainer;
            }
            else
            {
                if (pktStatus == StatoPacchetto.Pacchetto_NACK)
                    LoggerManager.Debug($"ID {sr.IDTLT}: Ricevuto pacchetto di tipo Nack");
                else
                    LoggerManager.Warn($"ID {sr.IDTLT}: Ricevuto pacchetto non di tipo Ack o Nack");
            }
            currTupla.mcr.Esito = StatoComando.Ko;
            sr.CommandResults.Add(currTupla.mcr);
            commandFinished();
            LoggerManager.Debug($"ID {sr.IDTLT}: terminato comando {ticket} con esito {currTupla.mcr.Esito}");
            return null;
        }

        private PacketsContainer PrepareNextCommand(IStrategyResult sr)
        {
            if (!initialized)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Command state machine not initialized. Can't send commands");
                return null;
            }

            //if (availableCommands.Count == 0)  //Questo è null Verificare!!!!
            //{
            //    LoggerManager.Warn($"ID {sr.IDTLT} No commands present for this meter");
            //    return null;
            //}

            if ((currentCmdList == null) && (RunningCmdsDictionary.TryGetValue(stratComm.Ticket, out currTupla)))
                currentCmdList = currTupla.cmdList;

            if ((currentCmdList == null) && (NewCmdsDictionary.TryGetValue(stratComm.Ticket, out currTupla)))
                currentCmdList = currTupla.cmdList;

            if (currentCmdList == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT} No packets present for command {stratComm.Ticket} {stratComm.Key} {stratComm.Value}");
                return null;
            }

            //Invio il primo pacchetto della lista
            CtrPacket pkt = CtrApkProtocol.CreateCtrPacket(CtrBaseProtocol.BROADCASTADDRESS, 0, byChannel, currentCmdList[0].packetData);
            packetsContainer = CtrApkProtocol.SendPacket(pkt);
            return packetsContainer;
        }
    }

    #endregion macchine a stati per i comandi
}
