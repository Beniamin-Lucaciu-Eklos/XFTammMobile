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
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_Panasonic_Strategy : BaseUDPSessionStrategy
    {
        private readonly ClockHandlerPanasonic clockHandler;
        public byte[] setClockRequestBytes = null;

        private PanasonicDummyDlmsStrategy panaDummystrategy;
        private PanaCommandStateMachine currentCommandStateMachine;
        public const int MAX_NUM_RETRY = 3;
        public int retry;

        //Per la lettura dei dati storici
        protected int profileElementsIndex = 0;
        protected int timeSelectorsIndex = 0;
        protected DlmsProfileElement[] profileElements;
        protected DlmsTimeSelector[] timeSelectors;

        //Per la lettura degli eventi
        readonly Codeves codeves;
        LogSource[] sourceTypeArray;
        protected int logSourceIndex = 0;
        Dlms_DataManager.Dlms_LogSourceInfo currentLogSource;
        uint lastEventsInCurrentLog;
        uint lastKnownEventInCurrentLog;
        uint fromEvent;
        uint toEvent;

        protected DlmsBlockRequestHelper blockRequestHelper;


        public Dlms_Panasonic_Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer) : base(protocol, anagrafica, commandsContainer)
        {
            commandListManager = new CommandListsManager(availableCommands);

            executeResult = MeterCommunicationResult.OK_OK;
            phase = UDPStrategyPhase.None;

            TimeZoneHelper.Zone remoteZoneCode;
            TimeZoneHelper.Zone deviceZoneCode;

            remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeSpan ofgSpan = new TimeSpan(anagrafica.OFGC, 0, 0);

            BaseDataMan = new Dlms_Panasonic_DataManager(ofgSpan, remoteZoneCode, deviceZoneCode);
            clockHandler = new ClockHandlerPanasonic(this, (Dlms_Panasonic_DataManager)BaseDataMan, (PanasonicDlmsNBIoTProtocol)protocol);

            //panaDummystrategy = new PanasonicDummyDlmsStrategy((PanasonicDlmsNBIoTProtocol)protocol, anagrafica, commandsContainer);
            panaDummystrategy = null;

            blockRequestHelper = new DlmsBlockRequestHelper(anagrafica, (Dlms_DataManager)BaseDataMan, LOAD_TODAY_UNCOMPLETE_TRACES);
            blockRequestHelper.maxDaysNumberPerRequestOfDay = 7; //era ushort.MaxValue;
            blockRequestHelper.maxDaysNumberPerRequestOfQuarter = 3;
            blockRequestHelper.maxDaysNumberPerRequestOfHour = 10;

            codeves = new Codeves(anagrafica.Parameters.parameters);
        }

        protected PanasonicDlmsNBIoTProtocol panasonicProtocol
        {
            get { return (PanasonicDlmsNBIoTProtocol)baseProtocol; }
        }

        protected Dlms_Panasonic_DataManager panasonicDataManager
        {
            get { return (Dlms_Panasonic_DataManager)BaseDataMan; }
        }

        public override IStrategyResult CreateStrategyResult()
        {
            return SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
        }


        public override void ReadyToStart()
        {
            phase = UDPStrategyPhase.BeforePush;
        }

        public override bool HasComeToEnd()
        {
            return phase == UDPStrategyPhase.Finished;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException();
        }

        protected virtual byte[] GetDeviceSysT
        {
            get
            {
                return DlmsProtocol.GetSysT(anagrafica.IDTLT);
            }
        }

        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            if (phase == UDPStrategyPhase.BeforePush)
                return ExecuteSetup(receivedPacket, sr);
            else
            {
                DlmsReceivedData dlmsReceivedData = null;
                EncodingRequest lastRequest = null;

                if (receivedPacket != null)
                {
                    //Potrei unire queste due in una unica entità da passare ai metodi di Execute
                    //La last request serve anche per sapere quale oggett ho chiesto, nel caso in
                    //cui non sia presente nel Data che esce dal Wrapper (Quasi empre)
                    dlmsReceivedData = panasonicProtocol.decodeReceivedPacket(receivedPacket);
                    lastRequest = panasonicProtocol.getLastRequest();

                    if (dlmsReceivedData == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Not understandable packet type received");
                        sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                        phase = UDPStrategyPhase.Finished;
                        return null;
                    }
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Received packet type: {dlmsReceivedData.dlmsServiceType}");

                    if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.EventNotification)
                    {
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} Received event notification: {StringByteHelper.ByteArrayToString((byte[])dlmsReceivedData.dlmsValueAndType.value)}");
                        panasonicDataManager.ExtractEventNotification(dlmsReceivedData, sr);
                        panasonicProtocol.updateLocalFrameCounter(sr.InternalInfo.localFrameCounter);
                        LoggerManager.Info($"Id {sr.IDTLT} - Updated online frame counter to {sr.InternalInfo.localFrameCounter}");

                        if (retry < MAX_NUM_RETRY)
                        {
                            retry++;
                            byte[] lastDecoded = panasonicProtocol.repeatLastEncoding();
                            if (lastDecoded != null)
                                return new PacketsContainer(lastDecoded);
                        }
                    }
                    else
                    {
                        retry = 0;
                    }
                }

                //Qui devo mettere anche l'estrazione del pacchetto
                switch (phase)
                {
                    case UDPStrategyPhase.PushReceived:
                        return ExecutePushReceived(receivedPacket, dlmsReceivedData, sr);

                    case UDPStrategyPhase.ClockSetting:
                        return ExecuteAdjustClock(receivedPacket, dlmsReceivedData, sr);

                    case UDPStrategyPhase.DataRequest:
                        return ExecuteDataRequest(receivedPacket, dlmsReceivedData, sr);

                    case UDPStrategyPhase.EventsRequest:
                        return ExecuteEventsRequest(receivedPacket, dlmsReceivedData, sr);

                    case UDPStrategyPhase.Commands:
                        return ExecuteCommand(receivedPacket, dlmsReceivedData, sr);

                    case UDPStrategyPhase.CommandResults:
                        return ExecuteCommandResults(sr);

                    case UDPStrategyPhase.EndSession:
                        return ExecuteEndSession(sr);
                }
            }
            return null;
        }

        protected PacketsContainer ExecuteSetup(byte[] receivedPacket, IStrategyResult sr)
        {
            //uint counter = anagrafica.Profiles[0].FCON.HasValue ? (uint)(anagrafica.Profiles[0].FCON.Value) : (uint)1;
            uint counter = (uint)(anagrafica.Parameters.parameters.FCON ?? 1);
            panasonicProtocol.SetupSecurityMaterial(anagrafica.Profile, CipheringType.GloGeneral, counter, DlmsProtocol.UNITS_MANAGEMENT_SYSTEM_TITLE, GetDeviceSysT);
            panasonicProtocol.createDlmsDecoder();
            panasonicProtocol.setHeaderLog(anagrafica.IDTLT);

            //LoggerManager.Debug($"ID {anagrafica.IDTLT} Received packet: {StringByteHelper.ByteArrayToString(receivedPacket)}");

            //Eseguo un cambio di fase non sollecitato dalla ricezione di un pacchetto
            //phase = UDPStrategyPhase.PushReceived;

            //Mi carico la lista dei profili da richiedere quando sarà il momento
            List<DlmsProfileElement> tmpProfileElements = new List<DlmsProfileElement>();
            foreach (DataHelper.Period period in Enum.GetValues(typeof(DataHelper.Period)))
            {
                tmpProfileElements.AddRange(panasonicDataManager.ActualDBases.GetPeriodicProfiles(period));
            }
            profileElements = tmpProfileElements.ToArray();
            profileElementsIndex = 0;

            phaseUpdate();
            return ExecuteStep(receivedPacket, sr);
        }

        //if ((sr.CurrentDeviceConfiguration as GasMeterConfiguration).FCON == dataMessage.FC + 1)
        protected PacketsContainer ExecutePushReceived(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} Received packet: {StringByteHelper.ByteArrayToString(receivedPacket)}");

            if (receivedPacket == null)
            {
                phase = UDPStrategyPhase.Finished;
                return null;
            }

            if (!acceptPacket(dlmsReceivedData.dlmsServiceType, DlmsServiceType.DataNotification))
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                phase = UDPStrategyPhase.Finished;
                return null;
            }


            PushMessage pushMessage = new PushMessage() { IDTLT = anagrafica.IDTLT, Payload = receivedPacket, UtcTimestamp = DateTime.Now };
            //pushMessage.InfoIP = new IPNetworkInfo() { ReceiverIP = data.sender_address };

            if (!panasonicDataManager.ExtractDataNotification(dlmsReceivedData, pushMessage, sr))
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                phase = UDPStrategyPhase.Finished;
                return null;
            }

            //Eseguo un cambio di fase non sollecitato dalla ricezione di un pacchetto
            //phase = UDPStrategyPhase.ClockSetting;
            phaseUpdate();
            return ExecuteStep(null, sr);
        }


        protected PacketsContainer ExecuteAdjustClock(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                if (!sr.MeterInfo.ClockDisplacement.HasValue)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Missing clock value. Can't set clock");
                    phase = UDPStrategyPhase.Commands;
                    return ExecuteStep(null, sr);
                }

                TimeSpan tsDifference = new TimeSpan(0, 0, (int)(sr.MeterInfo.ClockDisplacement));
                TimeSpan netLag = new TimeSpan(0, 0, 0);

                if (!string.IsNullOrEmpty(anagrafica.Registry.NCLK) && anagrafica.Registry.NCLK.ToUpper() == "X")
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Skip set clock");
                    //phase = UDPStrategyPhase.Commands;         
                    //phase = UDPStrategyPhase.DataRequest;         
                    phaseUpdate();
                    return ExecuteStep(null, sr);
                }

                bool packetReady = clockHandler.SetConditionedClock(tsDifference, netLag, ClockHandler.AdjustPolicy.IfNeeded);

                if (packetReady && (setClockRequestBytes != null))
                {
                    return new PacketsContainer(setClockRequestBytes);
                }
                else
                {
                    //Se packetReady è false significa che c'è stato un errore.
                    if (!packetReady)
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet for set clock. Can't set clock");
                    //phase = UDPStrategyPhase.Commands;
                    //phase = UDPStrategyPhase.DataRequest;         
                    phaseUpdate();
                    return ExecuteStep(null, sr);
                }
            }
            else
            {
                DlmsServiceType[] expected = new DlmsServiceType[] { DlmsServiceType.SetResponse, DlmsServiceType.EventNotification };
                if (!acceptPacket(dlmsReceivedData.dlmsServiceType, expected))
                {
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    phase = UDPStrategyPhase.Finished;
                    return null;
                }

                LoggerManager.Warn($"ID {anagrafica.IDTLT} Received set clock response di tipo {dlmsReceivedData.dlmsServiceType}");

                if (dlmsReceivedData.dlmsServiceType == DlmsServiceType.SetResponse)
                {
                    //Ho impostato il clock con successo passo alla prossima fase
                    //phase = UDPStrategyPhase.Commands;
                    //phase = UDPStrategyPhase.DataRequest;         
                    phaseUpdate();
                    return ExecuteStep(null, sr);
                }
                else
                {
                    //Ho ricevuto una EventNotification che contiene una CF21 che mi
                    //dice che il framecounter era sbagliato
                    phase = UDPStrategyPhase.Finished;
                    return null;
                }
            }
        }

        #region Data request

        protected PacketsContainer ExecuteDataRequest(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                timeSelectors = null;
                while (((timeSelectors == null) || (timeSelectors.Length == 0)) &&
                    (profileElementsIndex < profileElements.Length))
                {
                    loadSelectorsForProfile();
                    if (timeSelectors.Length == 0)
                        profileElementsIndex++;
                }

                //Se è arrivato in fondo senza trovare nessun selettore per i profili si passa alla fase successiva
                if (profileElementsIndex == profileElements.Length)
                {
                    phaseUpdate();
                    return ExecuteStep(null, sr);
                }


                //prepara il pacchetto per il selettore corrente
                byte[] bytesToSend = createPacketForCurrentSelectorRequest();
                return new PacketsContainer(bytesToSend);
            }
            else
            {
                //if called with a response packet then decode/log the response
                if (!acceptPacket(dlmsReceivedData.dlmsServiceType, DlmsServiceType.GetResponse))
                {
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    phase = UDPStrategyPhase.Finished;
                    return ExecuteStep(null, sr);
                }

                //E' arrivata la risposta alla richiesta del profilo
                //profileElements[profileElementsIndex] con selettore
                //timeSelectors[timeSelectorsIndex]
                //é un array di DLMSData
                if (!panasonicDataManager.ExtractProfile(dlmsReceivedData, profileElements[profileElementsIndex], sr))
                {
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    phase = UDPStrategyPhase.Finished;
                    return ExecuteStep(null, sr);
                }
                UpdateTraceMeasures(profileElements[profileElementsIndex], timeSelectors[timeSelectorsIndex].startTime, timeSelectors[timeSelectorsIndex].endTime);


                //Devo passare al selettore successivo
                timeSelectorsIndex++;
                //Se per questo profilo ho finito i selettori passo al profilo successivo
                if (timeSelectorsIndex == timeSelectors.Length)
                {
                    timeSelectorsIndex = 0;
                    profileElementsIndex++;
                    //Se ho finito anche i profili cambio fase ed esco
                    //altrimenti carico i selettori per il nuovo profilo
                    if (profileElementsIndex == profileElements.Length)
                    {
                        phaseUpdate();
                        return ExecuteStep(null, sr);
                    }
                }

                return ExecuteStep(null, sr);
            }
        }

        protected void loadSelectorsForProfile()
        {
            List<DlmsTimeSelector> tmpTimeSelectors = new List<DlmsTimeSelector>();
            List<DaysInterval> diMissingDaysList = blockRequestHelper.getDaysIntervalListForRequest(profileElements[profileElementsIndex]);
            foreach (DaysInterval daysInterval in diMissingDaysList)
            {
                tmpTimeSelectors.Add(blockRequestHelper.getSelector(profileElements[profileElementsIndex], daysInterval));
            }
            timeSelectors = tmpTimeSelectors.ToArray();
            timeSelectorsIndex = 0;
        }

        protected byte[] createPacketForCurrentSelectorRequest()
        {
            DlmsTimeSelector currSelector = timeSelectors[timeSelectorsIndex];
            DlmsFullObject dlmsFullObj = GetDlmsFullObject_Default(currSelector.profileElement.Obis);
            byte[] bytesToSend = panasonicProtocol.GetBytesForTimedSelectiveAccess(dlmsFullObj, DlmsAttributeId.Attr2, currSelector.startTime, currSelector.endTime);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} bytesToSend: {StringByteHelper.ByteArrayToString(bytesToSend)}");
            return bytesToSend;
        }

        #endregion Data request

        #region Events request


        protected PacketsContainer ExecuteEventsRequest(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                sr.Bookmark = BookMarks.Events;

                if (sourceTypeArray == null)
                {
                    List<LogSource> sourceTypesList = new List<LogSource>();
                    foreach (Dlms_DataManager.Dlms_LogSourceInfo logSource in panasonicDataManager.ActualLogSources)
                    {
                        sourceTypesList.Add(logSource.EventType);
                    }
                    sourceTypeArray = sourceTypesList.ToArray();
                }

                if (sourceTypeArray.Length == 0)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} No event log sources for this device");
                    phaseUpdate();
                    return ExecuteStep(null, sr);
                }

                if (logSourceIndex == sourceTypeArray.Length)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} No more event log sources for this device");
                    phaseUpdate();
                    return ExecuteStep(null, sr);
                }

                updateLogSource();

                //Per prima cosa richiedo l'ultimo evento noto
                return askForLogSourceEventCounter(sr);
            }
            else
            {
                //if called with a response packet then decode/log the response
                if (!acceptPacket(dlmsReceivedData.dlmsServiceType, DlmsServiceType.GetResponse))
                {
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    phase = UDPStrategyPhase.Finished;
                    return ExecuteStep(null, sr);
                }

                //Bruttissimo, ma nella risposte non ci sono altre informazioni
                /*
                <GloGeneral>
                  <OctetString Value='2E40034000000003' />
                  <GetResponse>
                    <GetResponsenormal>
                      <InvokeIdAndPriority Value='C1' />
                      <Result>
                        <Data>
                          <LongUnsigned Value='0036' />
                        </Data>
                      </Result>
                    </GetResponsenormal>
                  </GetResponse>
                </GloGeneral>
                */
                if (dlmsReceivedData.dlmsValueAndType.dlmsDataType == DlmsDataType.LongUnsigned)
                {
                    ushort tmp = (ushort)dlmsReceivedData.dlmsValueAndType.value;
                    lastEventsInCurrentLog = (uint)tmp;
                    lastKnownEventInCurrentLog = codeves.GetLastKnown(currentLogSource.EventType);
                    fromEvent = lastKnownEventInCurrentLog;
                    toEvent = Math.Min(fromEvent + 8, lastEventsInCurrentLog);
                    return askEventsFromLogSourceRangeSelected();
                }

                //E' arrivata la risposta alla richiesta di eventi del log source.
                //E' un array di DLMSData
                if (dlmsReceivedData.dlmsValueAndType.dlmsDataType == DlmsDataType.Array)
                {
                    if (!panasonicDataManager.ExtractEvents(dlmsReceivedData, sr))
                    {
                        sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                        phase = UDPStrategyPhase.Finished;
                        return ExecuteStep(null, sr);
                    }


                    if (toEvent < lastEventsInCurrentLog)
                    {
                        fromEvent = toEvent + 1;
                        toEvent = Math.Min(fromEvent + 8, lastEventsInCurrentLog);
                        return askEventsFromLogSourceRangeSelected();
                    }

                    //Ho chiesto tutti gli eventi, devo passare al log successivo.
                    //Per fare questo eseguo nuovamente questo step con null
                    return ExecuteStep(null, sr);
                }
            }
            return null;
        }

        protected void updateLogSource()
        {
            currentLogSource = panasonicDataManager.ActualLogSources.GetInfoForLog(sourceTypeArray[logSourceIndex++]);
        }

        protected PacketsContainer askEventsFromLogSourceRangeSelected()
        {
            //Dlms_DataManager.Dlms_LogSourceInfo currentLogSource = panasonicDataManager.ActualLogSources.GetInfoForLog(sourceTypeArray[logSourceIndex++]);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking event logs from source {currentLogSource.EventType}");
            //uint lastKnownEvent = codeves.GetLastKnown(currentLogSource.EventType);

            //DlmsDataParameter selectionStart = new DlmsDataParameter(DlmsDataType.LongUnsigned, lastKnownEventInCurrentLog.ToString("X"));
            //DlmsDataParameter selectionEnd = new DlmsDataParameter(DlmsDataType.LongUnsigned, lastEventsInCurrentLog.ToString("X"));

            DlmsDataParameter selectionStart = new DlmsDataParameter(DlmsDataType.LongUnsigned, fromEvent.ToString("X"));
            DlmsDataParameter selectionEnd = new DlmsDataParameter(DlmsDataType.LongUnsigned, toEvent.ToString("X"));


            DlmsFullObject dlmsLogSourceFO = new DlmsFullObject(currentLogSource.LogObjId, DlmsObjectInfo_Default.GetInfo(currentLogSource.LogObjId));
            DlmsFullObject dlmsSelectorFO = new DlmsFullObject(currentLogSource.SelectorId, DlmsObjectInfo_Default.GetInfo(currentLogSource.SelectorId));

            byte[] bytesToSend = panasonicProtocol.GetBytesForRangeSelectiveAccessGetRequest(dlmsLogSourceFO, DlmsAttributeId.Attr2, dlmsSelectorFO, DlmsAttributeId.Attr2, selectionStart, selectionEnd);

            return new PacketsContainer(bytesToSend);
        }

        protected PacketsContainer askForLogSourceEventCounter(IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking for event counter for log source {currentLogSource.EventType}");
            DlmsFullObject dlmsFO = new DlmsFullObject(currentLogSource.SelectorId, DlmsObjectInfo_Default.GetInfo(currentLogSource.SelectorId));
            byte[] bytesToSend = panasonicProtocol.GetBytesForGetRequest(dlmsFO, DlmsAttributeId.Attr2);
            return new PacketsContainer(bytesToSend);
        }

        protected PacketsContainer askEventsFromLogSourceTimeSelected(IStrategyResult sr)
        {
            Dlms_DataManager.Dlms_LogSourceInfo currentLogSource = panasonicDataManager.ActualLogSources.GetInfoForLog(sourceTypeArray[logSourceIndex++]);
            LoggerManager.Debug($"ID {sr.IDTLT} - Asking event logs from source {currentLogSource.EventType}");
            uint lastKnownEvent = codeves.GetLastKnown(currentLogSource.EventType);
            DateTime lastKnownEventTime = EpochLibrary.Millenniumm.ToDateTime(lastKnownEvent);

            DateTime dtSelectiveaccessStart;
            dtSelectiveaccessStart = (anagrafica.DTI.Date > lastKnownEventTime) ? anagrafica.DTI.Date : lastKnownEventTime.AddSeconds(1);

            string message = string.Format("ID {0} - Installation date: {1}; date of last event locally retrieved: {2}; starting date: {3}",
                anagrafica.IDTLT,
                anagrafica.DTI.Date.ToString("dd/MM/yyyy"),
                lastKnownEventTime.ToString("dd/MM/yyyy HH:mm:ss"),
                dtSelectiveaccessStart.ToString("dd/MM/yyyy HH:mm:ss"));
            LoggerManager.Debug(message);

            DateTime localTimeOfRequest = panasonicDataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
            dtSelectiveaccessStart = panasonicDataManager.BaseTime.ConvertRemoteToDeviceTime(dtSelectiveaccessStart);

            byte[] bytesToSend = createPacketForCurrentLogSourceRequest(dtSelectiveaccessStart, localTimeOfRequest);
            return new PacketsContainer(bytesToSend);
        }

        protected byte[] createPacketForCurrentLogSourceRequest(DateTime startTime, DateTime endTime)
        {
            Dlms_DataManager.Dlms_LogSourceInfo currentLogSource = panasonicDataManager.ActualLogSources.GetInfoForLog(sourceTypeArray[logSourceIndex++]);
            DlmsFullObject dlmsFO = new DlmsFullObject(currentLogSource.LogObjId, DlmsObjectInfo_Default.GetInfo(currentLogSource.LogObjId));
            byte[] bytesToSend = panasonicProtocol.GetBytesForTimedSelectiveAccess(dlmsFO, DlmsAttributeId.Attr2, startTime, endTime);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} bytesToSend: {StringByteHelper.ByteArrayToString(bytesToSend)}");
            return bytesToSend;
        }

        #endregion Events request

        private PacketsContainer ExecuteCommand(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Commands;
            //Se non ci sono comandi (o li ho esauriti) esco.
            //Qui in realtà sarebbe comodo differenziare: se non ci sono comandi vado in 
            //EndSession, se invece i comandi c'erano ma li ho esauriti vado in CommandResults
            if (commandListManager.currentCommandList == CommandListsManager.ListType.None)
            {
                if (commandListManager.anyCommandPresent)
                {
                    //Non devo processare nessun comando, ma ce ne sono stati, quindi ho finito di processarli,
                    //Metto a null la currentCommandStateMachine e passo alla fase CommandResults per scrivere 
                    //il risultato dei comandi processati.
                    currentCommandStateMachine = null;
                    //phase = UDPStrategyPhase.CommandResults;
                    phaseUpdate();
                    return ExecuteStep(null, sr);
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

            //Se non c'è nessuna state machine dei comandi significa che sto per processare il primo comando.
            //Se il ticket della state machine è diverso dal ticket del comando che devo processare significa 
            //che la state machine è relativa al comando precedente. La sostituisco con quella per il prossimo comando. 
            if ((currentCommandStateMachine == null) || (currentCommandStateMachine.ticket != commandListManager.currentCommand.Ticket))
            {
                currentCommandStateMachine = getCommandStateMachine(commandListManager.currentCommand);
                if (currentCommandStateMachine == null)
                {
                    //C'è stato un errore nella creazione della macchina a stati del comando.
                    //Questo significa che il comando è sbagliato. 
                    //Devo dichiarare il comando KO ed uscire.
                    MeterCommandResult mcr = new MeterCommandResult();
                    mcr.Ticket = commandListManager.currentCommand.Ticket;
                    sr.CommandResults.Add(mcr);
                    mcr.Esito = StatoComando.Ko;
                    mcr.DataExe = panasonicDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

                    phase = UDPStrategyPhase.CommandResults;
                    return ExecuteStep(null, sr);
                }
                //allowedPackets[UDPStrategyPhase.Commands] = currentCommandStateMachine.allowedPackets;
            }

            //////if (receivedPacketType == CtzPacketType.Read)
            //////{
            //////    //Qui controllo il risultato ma in caso di fallimento non faccio niente e continuo tentando di 
            //////    //inviare i comandi
            //////    //La lettura degli oggetti durante le procedure di invio comandi avviene tutte le volte che si 
            //////    //deve leggere un oggetto dal device, modificarne una parte e poi riscriverlo sul device.
            //////    //Questo avviene per quasi tutti i comandi (RIFTEL10, RIFTEL20, GPRSAPN, AUTOCONNECT) pertanto, 
            //////    //diventa fondamentale per la corretta esecuzione del comando essere sicuri di aver scaricato 
            //////    //ed estratto correttamente l'oggetto. Perciò in caso di fallimento della estrazione dichiaro
            //////    //fallita anche l'esecuzione del comando.
            //////    bool extracted = ctzDataManager.EstraiDati(packet, sr);
            //////    if (!extracted)
            //////    {
            //////        CtzObjects ctZobj = (CtzObjects)packet[3];
            //////        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting object {ctZobj}");
            //////        currentCommandStateMachine.forceFail(sr);
            //////        if (currentCommandStateMachine.commandProcessed)
            //////        {
            //////            //Aggiorno l'indice del comando da processare spostandomi sul comando successivo.
            //////            cml.updateCurrentCommandIndex();
            //////            return ExecuteStep(null, sr);
            //////        }
            //////    }
            //////}

            PacketsContainer retVal = currentCommandStateMachine.ExecuteStep(receivedPacket, dlmsReceivedData, sr);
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

        //Identico a quello di contazara. Vedi se si può togliere la duplicazione
        protected PacketsContainer ExecuteCommandResults(IStrategyResult sr)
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

            //phase = UDPStrategyPhase.EndSession;
            phaseUpdate();
            return ExecuteStep(null, sr);
        }


        protected PacketsContainer ExecuteEndSession(IStrategyResult sr)
        {
            //phase = UDPStrategyPhase.Finished;
            phaseUpdate();
            sr.Bookmark = BookMarks.Logout;
            sr.CommunicationResult = executeResult;
            return null;
        }

        //questo potrebbe anche eessere messo nella strategia base a step
        protected virtual bool phaseUpdate()
        {
            UDPStrategyPhase nextPhase = UDPStrategyPhase.None;
            switch (phase)
            {
                case UDPStrategyPhase.BeforePush:
                    nextPhase = UDPStrategyPhase.PushReceived;
                    break;

                /////////DEBUGGGGG
                //case UDPStrategyPhase.PushReceived:
                //    nextPhase = UDPStrategyPhase.ClockSetting;
                //    break;

                //case UDPStrategyPhase.ClockSetting:
                //    nextPhase = UDPStrategyPhase.DataRequest;
                //    break;

                //case UDPStrategyPhase.DataRequest:
                //    nextPhase = UDPStrategyPhase.EventsRequest;
                //    break;

                case UDPStrategyPhase.PushReceived:
                    nextPhase = UDPStrategyPhase.EventsRequest;
                    break;
                /////////DEBUGGGGG

                case UDPStrategyPhase.EventsRequest:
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


        #region accettazione del pacchetto

        //TODO: Francesco: per adesso lascio "out AcceptablePacketType receivedPacketType".
        //Quando la strategia sarà più sviluppata verificare che sia davvero necessario.
        private bool acceptPacket(DlmsServiceType receivedPacketType, DlmsServiceType[] expectedPacketTypes)
        {
            if (!expectedPacketTypes.Contains(receivedPacketType))
            {
                if (expectedPacketTypes.Length == 1)
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Unwaited packet type: received:{receivedPacketType} expected: {expectedPacketTypes[0]}");
                else
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Unwaited packet type: received:{receivedPacketType} is not an expected packet");
                return false;
            }
            return true;
        }

        private bool acceptPacket(DlmsServiceType receivedPacketType, DlmsServiceType expectedPacketType)
        {
            return acceptPacket(receivedPacketType, new DlmsServiceType[] { expectedPacketType });
        }

        #endregion accettazione del pacchetto

        #region comandi
        private PanaCommandStateMachine getCommandStateMachine(StrategyCommand stratComm)
        {
            MdmCommand commandCode;
            if (!Enum.TryParse(stratComm.Key, out commandCode))
            {
                LoggerManager.Warn($"Invalid command name {stratComm.Key}");
                return null;
            }
            try
            {
                switch (commandCode)
                {
                    case MdmCommand.PUSH_UNITS12_1:
                        //case MdmCommand.PUSH_UNITS12_2:
                        //case MdmCommand.PUSH_UNITS12_3:
                        //case MdmCommand.PUSH_UNITS12_4:
                        return new PushSetupCommandStateMachine(panaDummystrategy, GetDlmsFullObject_Default, stratComm, panasonicProtocol, panasonicDataManager.BaseTime, anagrafica.IDTLT);

                    default:
                        LoggerManager.Warn($"Command {stratComm.Key} not available for Panasonic devices");
                        return null;
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error in creating state machine for command {stratComm.Ticket} ({stratComm.Key}) Error: {e.Message}");
                return null;
            }
            //return null;
        }

        #endregion comandi

        #region PostProcess

        public override void PostProcess(IStrategyResult sr)
        {
            //Inserimento contatore finale su strategy result
            ReportCurrentFrameCounters(sr.CurrentDeviceConfiguration);
            //Aggiornamento contatore finale in anagrafica (a rischio perdita in caso di riavvio)
            UpdateAnagraficaFrameCounters(0);

            panasonicDataManager.postProcess(sr);
            UpdateTraceMeasureDTM(sr);
        }

        protected void ReportCurrentFrameCounters(DeviceConfiguration dc)
        {
            if (dc is GasMeterConfiguration)
            {
                //(dc as GasMeterConfiguration).FCON = (int?)(_Protocol.FrameCounterLocal ?? _Protocol.online_frame_counter);
                (dc as GasMeterConfiguration).FCON = (int?)panasonicProtocol.online_frame_counter;
                (dc as GasMeterConfiguration).FCOF = (int?)panasonicProtocol.offline_frame_counter;
            }
        }
        protected void UpdateAnagraficaFrameCounters(int profile_id)    //Al momento usiamo sempre PROFILE_ID = 0 ma non si sa mai
        {
            if (profile_id != 0)
                throw new ArgumentException("Multiple profiles not supported", "profile_id");

            if (panasonicProtocol.online_frame_counter.HasValue && anagrafica.Parameters.parameters.FCON != panasonicProtocol.online_frame_counter)
            {
                anagrafica.Parameters.parameters.FCON = (int)panasonicProtocol.online_frame_counter;
            }
            if (panasonicProtocol.offline_frame_counter.HasValue && anagrafica.Parameters.parameters.FCOFF != panasonicProtocol.offline_frame_counter)
            {
                anagrafica.Parameters.parameters.FCOFF = (int)panasonicProtocol.offline_frame_counter;
            }
        }

        #endregion PostProcess


        public override void SessionTimeoutExpired(IStrategyResult sr)
        {
            executeResult = MeterCommunicationResult.NOK_HostNotResponding;
        }

        public override void Terminate()
        {
        }

        //Copiata dalla DlmsBaseStrategy
        //public DlmsBaseStrategy.GetDlmsFullObjectDelegate GetDlmsFullObjectForActualDevice;
        public virtual DlmsFullObject GetDlmsFullObject_Default(DlmsObjectId oId)
        {
            DlmsFullObject oResult = new DlmsFullObject(oId, DlmsObjectInfo_Default.GetInfo(oId));
            return oResult;
        }


        //Copiata dalla DlmsBaseStrategy

        /// <summary>
        /// Aggiornamento della TraceMeasures in base ai dati appena ricevuti
        /// </summary>
        /// <param name="profileElement">Profile generic interrogato</param>
        /// <param name="dtStart">Inizio della selezione in orario del meter</param>
        /// <param name="dtEnd">Fine della selezione in orario del meter</param>
        protected virtual void UpdateTraceMeasures(DlmsProfileElement profileElement, DateTime dtStart, DateTime dtEnd)
        {
            foreach (CapturedEntityDescriptor outType in profileElement.CapturedEntity)
            {
                if (outType.GrandezzaTM != OutType.None)
                {
                    if (profileElement.Periodo == DataHelper.Period.Billing)
                    {
                        //In caso di periodo mensile segno come ricevuti tutti i giorni del mese
                        for (DateTime ciclo = new DateTime(dtStart.Year, dtStart.Month, 1); ciclo.Month == dtEnd.Month; ciclo += TimeSpan.FromDays(1))
                            // TraceMeasures.Instance.MeasureAcquired(anagrafica.KPDR, outType.GrandezzaTM, ciclo);
                            anagrafica.Parameters.MeasureAcquired(outType.GrandezzaTM, ciclo);
                    }
                    else
                    {
                        //Il seguente ciclo non parte se la richiesta è di un solo giorno con OFG a mezzanotte
                        //for (DateTime dt = dtStart.Date; dt < dtEnd.Date; dt += TimeSpan.FromDays(1))
                        //{
                        //    TraceMeasures.Instance.MeasureAcquired(anagrafica.IDTLT, outType.GrandezzaTM, dt);
                        //}
                        DateTime dt = dtStart.Date;
                        //DateTime oggi = DateTime.Today;
                        do
                        {
                            //if (dt.Date != oggi)  Commentata il 15-10-2021 per il PES3. Nel caso alcune strategie ne avessero bisogno specializzare il metodo
                            //TraceMeasures.Instance.MeasureAcquired(anagrafica.KPDR, outType.GrandezzaTM, dt);
                            anagrafica.Parameters.MeasureAcquired(outType.GrandezzaTM, dt);
                            dt += TimeSpan.FromDays(1);
                        } while (dt < dtEnd.Date);
                    }
                }
            }
        }

        public List<DlmsDataParameter> BuildDataParametersList(DlmsObjectId objectId, DlmsAttributeId attributeId, DateTime value)
        {
            DlmsFullObject fo = GetDlmsFullObject_Default(objectId);
            DlmsDataType dataType = fo.oProperty.GetAttributeDataType(attributeId);
            DataParametersBuilder dataParameter = new DataParametersBuilder();
            if (dataType == DlmsDataType.DateTime)
            {
                dataParameter.AddDateTime(value);
            }
            else if (dataType == DlmsDataType.OctetString)
            {
                //dataParameter.AddOctetString(Dlms_DataManager.DateTimeToCosemString(value));
                dataParameter.AddOctetString(panasonicDataManager.PanasonicDateTimeToCosemString(value));
            }
            else
            {
                throw new Exception($"Invalid type {dataType} for Datetime");
            }
            return dataParameter.Lista;
        }
    }

    public class EventsRequestStateMachine
    {

    }

    #region clock handler
    public class ClockHandlerPanasonic : ClockHandler
    {
        public ClockHandlerPanasonic(Dlms_Panasonic_Strategy activeStrategy, Dlms_Panasonic_DataManager dataManager, PanasonicDlmsNBIoTProtocol protocol) : base(activeStrategy)
        {
            this.dataManager = dataManager;
            this.protocol = protocol;
        }

        public IStrategyResult currentStrategyResult;
        private Dlms_Panasonic_DataManager dataManager;
        private PanasonicDlmsNBIoTProtocol protocol;

        protected Dlms_Panasonic_Strategy currStrategy
        {
            get { return ActiveStrategy as Dlms_Panasonic_Strategy; }
        }

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            TimeDifference = new TimeSpan(0, 0, 0);
            NetLag = new TimeSpan(0, 0, 0);
            cv = null;
            return false;
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            currStrategy.setClockRequestBytes = null;
            DlmsFullObject dlmsFullObj = currStrategy.GetDlmsFullObject_Default(DlmsObjectId.Date_Time);
            DateTime dt = dataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);

            List<DlmsDataParameter> setParameters = currStrategy.BuildDataParametersList(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, dt);
            currStrategy.setClockRequestBytes = protocol.GetBytesForSetRequest(dlmsFullObj, DlmsAttributeId.Attr2, setParameters);
            return true;
        }
    }

    #endregion clock handler


    public abstract class PanaCommandStateMachine : CommandStateMachine
    {
        protected readonly PanasonicDlmsNBIoTProtocol protocol;
        protected PanaCommandsFromMDM commandEncoder;
        public delegate DlmsFullObject GetDlmsFullObjectMethod(DlmsObjectId oId);

        protected GetDlmsFullObjectMethod getDlmsFullObject;



        protected PanaCommandStateMachine(PanasonicDummyDlmsStrategy panaDummystrategy, GetDlmsFullObjectMethod getDlmsFullObject, StrategyCommand stratComm, PanasonicDlmsNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(stratComm, idtlt, timeZoneHelper)
        {
            this.protocol = protocol;
            this.getDlmsFullObject = getDlmsFullObject;
            commandEncoder = new PanaCommandsFromMDM(panaDummystrategy);
        }

        public abstract PacketsContainer ExecuteStep(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr);

        //protected bool discardWrongPacket(CtzPacketType receivedPacketType, byte[] packet, StrategyResult sr, CtzPacketType expectedPacketType, CtzObjects expectedObj, byte commandStep, bool updateCommand = true)
        //{
        //    return discardWrongPacket(receivedPacketType, packet, sr, expectedPacketType, new CtzObjects[] { expectedObj }, commandStep, updateCommand);
        //}

        //protected bool discardWrongPacket(CtzPacketType receivedPacketType, byte[] packet, StrategyResult sr, CtzPacketType expectedPacketType, CtzObjects[] expectedObjects, byte commandStep, bool updateCommand = true)
        //{
        //    //Verifico che il pacchetto ricevuto sia del tipo atteso
        //    if (receivedPacketType != expectedPacketType)
        //    {
        //        LoggerManager.Warn($"ID {idtlt} Unwaited packet type for command {stratComm.Key} at step {commandStep}: received {receivedPacketType} expected {expectedPacketType}");
        //        LoggerManager.Warn($"ID {idtlt} Unwaited packet {StringByteHelper.ByteArrayToString(packet)}");
        //        if (updateCommand)
        //            updateCommandResult(sr, StatoComando.Ko);
        //        else
        //            commandFinished();
        //        return true;
        //    }

        //    //Verifico che oltre ad essere del tipo atteso si riferisca anche all'oggetto atteso
        //    CtzObjects ctZobj = (CtzObjects)packet[3];
        //    if (!expectedObjects.Contains(ctZobj))
        //    {
        //        string expectedObjString = string.Empty;
        //        if (expectedObjects.Length == 1)
        //            expectedObjString = expectedObjects[0].ToString();
        //        else
        //            for (int i = 0; i < expectedObjects.Length; i++)
        //            {
        //                expectedObjString = expectedObjString + expectedObjects[i].ToString();
        //                if (i != expectedObjString.Length - 1)
        //                    expectedObjString = expectedObjString + " or ";
        //            }

        //        LoggerManager.Warn($"ID {idtlt} Unwaited object for packet type {expectedPacketType} for command {stratComm.Key} at step {commandStep}: received {ctZobj} expected {expectedObjString}");
        //        LoggerManager.Warn($"ID {idtlt} Unwaited packet {StringByteHelper.ByteArrayToString(packet)}");
        //        if (updateCommand)
        //            updateCommandResult(sr, StatoComando.Ko);
        //        else
        //            commandFinished();
        //        return true;
        //    }

        //    return false;
        //}

        protected virtual byte[] getBytesForRequest(DlmsRequestData requestData)
        {
            DlmsFullObject dlmsFullObj = getDlmsFullObject(requestData.ObjectId);

            if (requestData is DlmsGetRequestData)
            {
                byte[] bytesToSend = protocol.GetBytesForGetRequest(dlmsFullObj, ((DlmsGetRequestData)requestData).Attrib);
                LoggerManager.Debug($"ID {idtlt} bytesToSend: {StringByteHelper.ByteArrayToString(bytesToSend)}");
                return bytesToSend;
            }
            else if (requestData is DlmsSetRequestData)
            {
                byte[] bytesToSend = protocol.GetBytesForSetRequest(dlmsFullObj, ((DlmsSetRequestData)requestData).Attrib, ((DlmsSetRequestData)requestData).lParamList);
                LoggerManager.Debug($"ID {idtlt} bytesToSend: {StringByteHelper.ByteArrayToString(bytesToSend)}");
                return bytesToSend;
            }
            else
            {
                LoggerManager.Debug($"ID {idtlt} request type not implemente yet");
            }
            return null;
        }
    }

    public class PushSetupCommandStateMachine : PanaCommandStateMachine
    {
        public PushSetupCommandStateMachine(PanasonicDummyDlmsStrategy panaDummystrategy, GetDlmsFullObjectMethod getDlmsFullObject, StrategyCommand stratComm, PanasonicDlmsNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(panaDummystrategy, getDlmsFullObject, stratComm, protocol, timeZoneHelper, idtlt)
        {
        }

        List<DlmsRequestData> requests;
        public override PacketsContainer ExecuteStep(byte[] receivedPacket, DlmsReceivedData dlmsReceivedData, IStrategyResult sr)
        {
            if (receivedPacket == null)
            {
                //se sono in fase 0 allora è il primo step del comando altrimenti è un errore
                if (commandStep != 0)
                {
                    LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                    updateCommandResult(sr, StatoComando.Ko);
                    //qui devo anche cambiare fase?
                    return null;
                }
                else
                {
                    requests = commandEncoder.Command_PUSH_UNITS12(stratComm.Value, true);

                    //Nella email di lunedì 15/11/2021 05:33 Yusuke dice che le push setup sono fisse.
                    //O meglio, la PushSetup1 e la PushSetup2 sono dedicate alla CF40 e CF41 e non sono modificabili
                    //Pertanto rimuovo tutti le richieste di modifica di PushSetup1 e PushSetup2
                    //Era venuto fuori già in una precedente email.
                    DlmsObjectId[] pushSetup = new DlmsObjectId[] { DlmsObjectId.PushSetup1, DlmsObjectId.PushSetup2/*, DlmsObjectId.PushSetup3, DlmsObjectId.PushSetup4*/ };
                    requests.RemoveAll(dataRequest => pushSetup.Contains(dataRequest.ObjectId));
                    DlmsRequestData currentRequest = requests[0];
                    byte[] buffer = getBytesForRequest(currentRequest);
                    if (buffer == null)
                    {
                        updateCommandResult(sr, StatoComando.Ko);
                        //qui devo anche cambiare fase?
                        return null;
                    }
                    commandStep = 1;
                    return new PacketsContainer(buffer);
                }
            }
            else
            {
                //Devo verificare che il messaggio ricevuto sia dello stesso tipo della precedente richiesta inviata.
                if (requests == null)
                {
                    updateCommandResult(sr, StatoComando.Ko);
                    //qui devo anche cambiare fase?
                    return null;
                }

                if (!(((requests[commandStep - 1] is DlmsGetRequestData) && (dlmsReceivedData.dlmsServiceType == DlmsServiceType.GetResponse)) ||
                   ((requests[commandStep - 1] is DlmsSetRequestData) && (dlmsReceivedData.dlmsServiceType == DlmsServiceType.SetResponse))))
                {
                    LoggerManager.Warn($"ID {idtlt} Unexpected response type: Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                    updateCommandResult(sr, StatoComando.Ko);
                    //qui devo anche cambiare fase?
                    return null;
                }

                if (commandStep == requests.Count)
                {
                    updateCommandResult(sr, StatoComando.Ok);
                    //qui devo anche cambiare fase?
                    return new PacketsContainer(new byte[0]);
                }
                else
                {

                    DlmsRequestData currentRequest = requests[commandStep];
                    byte[] buffer = getBytesForRequest(currentRequest);
                    if (buffer == null)
                    {
                        updateCommandResult(sr, StatoComando.Ko);
                        //qui devo anche cambiare fase?
                        return null;
                    }
                    commandStep++;
                    return new PacketsContainer(buffer);
                }
            }
        }
    }

    public class PanaCommandsFromMDM : UniTsCommandsFromMDM
    {
        public PanaCommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy)
        {
        }

        protected override List<DlmsRequestData> Encode(MdmCommand CommandCode, string value)
        {
            return base.Encode(CommandCode, value);
        }

        //Necessario per la codifica del comando di push setup
        public override DlmsDateTime CreateDlmsDateTime(string date, bool utcTime)
        {
            DlmsDateTime dt = new DlmsDateTime();
            string[] s = date.Split(',');
            if (s.Length != 4)
                throw new ArgumentException("Invalid number of parameters");

            //Se è presente solo l'orario considero tutti i giorni.
            //Non posso mettere FF FF perchè lo rifiutano
            if ((string.IsNullOrEmpty(s[0])) && (string.IsNullOrEmpty(s[1])))
            {
                dt.day = 1;
                dt.dayofweek = utcTime ? 0xD9 : 0xD8;
            }
            else
            {
                dt.day = ValidInt(s[0], 1, 31, "day");
                dt.dayofweek = DayOfWeek(s[1], utcTime);
            }

            dt.hour = ValidInt(s[2], 0, 23, "hour");
            dt.minute = ValidInt(s[3], 0, 59, "minute");
            dt.second = 0;
            dt.hundredths = 0;   //Da blue book: The two octet-strings contain time and date, in this order; time and date are formatted as specified in 4.1.6.1. Hundredths of seconds shall be zero.
            return dt;
        }
    }
    public class PanasonicDummyDlmsStrategy : Dlms_UNITS_Strategy
    {
        public PanasonicDummyDlmsStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException();
        }
    }
}
