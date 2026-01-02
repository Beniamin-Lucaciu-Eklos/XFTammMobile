using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.DataManagers.GM3;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Gm3ObjectInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class Gm3Strategy : BaseUDPSessionStrategy
    {
        protected HeaderInfo currHeaderInfo;
        protected List<byte[]> currGm3Frames;
        private Gm3MessageType[] receivedMessageTypes;

        protected readonly TimeZoneHelper.Zone remoteZoneCode;
        protected readonly TimeZoneHelper.Zone deviceZoneCode;

        /// <summary>
        /// Array degli OutType che non devono entrare nelle strategy result.
        /// </summary>
        protected static OutType[] DeleteOutTypes = { OutType.Tot_Vb_h, OutType.Tot_Vm_h, OutType.Tot_Vme_h };

        /// <summary>
        /// Definisce quali pacchetti sono ammessi in ricezione durante ogni fase
        /// </summary>
        private Dictionary<UDPStrategyPhase, Gm3MessageType[]> AllowedPackets;
        private TimeSpan NetLag { get; /*private*/ set; } = TimeSpan.Zero;

        protected Gm3DataManager gm3DataManager => BaseDataMan as Gm3DataManager;

        private readonly Gm3CommandsFromMDM CmdManager;
        private Gm3Command[] Gm3CommandsToSend;
        private int currentCmd = 0;

        private readonly Gm3ClockHandler clockHandler;

        private readonly Codeves Events;

        /// <summary>
        /// Definisce il numero massimo di richieste di eventi per ogni chiamata
        /// </summary>
        private const byte MAX_EVENT_REQUEST = 15;

        /// <summary>
        /// Definisce il numero di richieste di eventi che sono già state effettuate
        /// </summary>
        private byte PerformedEventRequest;

        private Gm3HelperForDataRequest DataRequestHelper;


        private readonly string UserId;
        private readonly string Password;

        private Gm3Protocol gm3Protocol
        {
            get { return (Gm3Protocol)baseProtocol; }
        }

        public Gm3Strategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer) : base(protocol, anagrafica, commandsContainer)
        {
            executeResult = MeterCommunicationResult.OK_OK;
            phase = UDPStrategyPhase.None;

            remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            deviceZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;

            BaseDataMan = new Gm3DataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            CreateAllowedPacketsDict();

            clockHandler = new Gm3ClockHandler(this);

            CmdManager = new Gm3CommandsFromMDM(anagrafica);

            Events = new Codeves(anagrafica.Parameters.parameters);

            (UserId, Password) = GetUsnAndPwdFromAnagrafica();
        }

        bool IsAddOnMeter()
        {
            switch (gm3DataManager.PlumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                case PlumDeviceType.MacR6_Z0:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Recupera username e password dall'anagrafica del dispositivo
        /// </summary>
        /// <returns>una tupla (username,password) se seono enytrambi presenti, (null,null) altrimenti</returns>
        private (string Username, string pwd) GetUsnAndPwdFromAnagrafica()
        {
            byte[] usnPwdBa = StringByteHelper.StringToByteArray(anagrafica.PSW0);
            if (usnPwdBa?.Length > 0)
            {
                string usnPwdStr = Encoding.UTF8.GetString(usnPwdBa);
                string[] usnPwd = usnPwdStr.Split(';');
                if (usnPwd.Length != 2)
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Missing user or password. Can't set clock or send commands in this communication.");
                }
                return (usnPwd[0], usnPwd[1]);
            }
            else
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Missing user or password. Can't set clock or send commands in this communication.");
            return (null, null);
        }

        /// <summary>
        /// Inizializza il dizionario dei pacchetti ammessi durante ogni fase
        /// </summary>
        private void CreateAllowedPacketsDict()
        {
            AllowedPackets ??= new Dictionary<UDPStrategyPhase, Gm3MessageType[]>
                {
                    { UDPStrategyPhase.BeforePush, new Gm3MessageType[] { Gm3MessageType.DpTableStructAnswer, Gm3MessageType.CurrentValuesAnswer } },
                    { UDPStrategyPhase.ReceivingDpTableStruct, new Gm3MessageType[] { Gm3MessageType.DpTableStructAnswer, Gm3MessageType.ZdTableStructAnswer } },
                    { UDPStrategyPhase.ReceivingZdTableStruct, new Gm3MessageType[] {  Gm3MessageType.ZdTableStructAnswer, Gm3MessageType.CurrentValuesAnswer } },

                    { UDPStrategyPhase.ReceivingCurrentValues, new Gm3MessageType[] {  Gm3MessageType.CurrentValuesAnswer, Gm3MessageType.CurrentEventsAnswer, Gm3MessageType.IdentificationAnswer, Gm3MessageType.RegisteredDataAnswer, Gm3MessageType.RegisteredDataNextAnswer } },
                    { UDPStrategyPhase.ReceivingCurrentEvents, new Gm3MessageType[] {  Gm3MessageType.CurrentEventsAnswer, Gm3MessageType.IdentificationAnswer, Gm3MessageType.RegisteredDataAnswer, Gm3MessageType.RegisteredDataNextAnswer } },

                    { UDPStrategyPhase.ReceivingRegisteredData, new Gm3MessageType[] {  Gm3MessageType.IdentificationAnswer, Gm3MessageType.RegisteredDataNextAnswer } },
                    { UDPStrategyPhase.ReceivingRegisteredNextData, new Gm3MessageType[] {  Gm3MessageType.IdentificationAnswer, Gm3MessageType.RegisteredDataNextAnswer, Gm3MessageType.CurrentEventsAnswer } },

                    { UDPStrategyPhase.ClockSetting, new Gm3MessageType[] {Gm3MessageType.AuthorizationRequired, Gm3MessageType.ModificationAccepted, Gm3MessageType.AutorizationError, Gm3MessageType.ModificationRefused } },

                    { UDPStrategyPhase.DataRequest, new Gm3MessageType[] {Gm3MessageType.RegisteredDataNextAnswer, Gm3MessageType.RegisteredDataAnswer, Gm3MessageType.ModificationRefused } },

                    { UDPStrategyPhase.EventsRequest, new Gm3MessageType[] {Gm3MessageType.CurrentEventsAnswer, Gm3MessageType.ModificationRefused } },

                    { UDPStrategyPhase.Commands, new Gm3MessageType[] { Gm3MessageType.TransactionResponse, Gm3MessageType.ModificationAccepted, Gm3MessageType.AutorizationError, Gm3MessageType.ModificationRefused } },
                    { UDPStrategyPhase.CommandsOneByOne, new Gm3MessageType[] {  Gm3MessageType.TransactionResponse, Gm3MessageType.ModificationAccepted, Gm3MessageType.AutorizationError, Gm3MessageType.ModificationRefused } },

                    { UDPStrategyPhase.AskForDpTableStructure, new Gm3MessageType[] { Gm3MessageType.DpTableStructAnswer, Gm3MessageType.ModificationRefused } },
                    { UDPStrategyPhase.AskForZdTableStructure, new Gm3MessageType[] { Gm3MessageType.ZdTableStructAnswer, Gm3MessageType.ModificationRefused } }
                };
        }

        public override IStrategyResult CreateStrategyResult()
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            sr.InternalInfo = new Gm3ExtraInfo();
            sr.CNCID = anagrafica.IDTLT;
            return sr;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException();
        }

        //Usare i generici e metterlo nella strategia base
        public bool CheckPacket(Gm3MessageType receivedPacketType, UDPStrategyPhase phase)
        {
            Gm3MessageType[] allowedPacketTypes = null;
            if (!AllowedPackets.TryGetValue(phase, out allowedPacketTypes))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Unwaited packet: missing phase {phase} for packet {receivedPacketType}");
                return false;
            }
            if (!allowedPacketTypes.Contains(receivedPacketType))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Unwaited packet {receivedPacketType} for phase {phase}");
                return false;
            }
            return true;
        }

        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            if (receivedPacket != null)
            {
                if (!gm3Protocol.ProcessReceivedPacket(receivedPacket))
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't precess received packet {StringByteHelper.ByteArrayToString(receivedPacket)}");
                    //receivedPacket = null;
                    //Termino la sessione
                    phase = UDPStrategyPhase.EndSession;
                    return ExecuteStep(null, sr);
                }

                currHeaderInfo = gm3Protocol.GetReceivedHeaderInfo();
                LoggerManager.Info($"Header: {currHeaderInfo}");

                if (currHeaderInfo.plumDeviceType != PlumDeviceType.unknown)
                {
                    gm3DataManager.PlumDeviceType = currHeaderInfo.plumDeviceType;
                }

                currGm3Frames = ExtractGm3FramesFromPacket(receivedPacket);


                //Si scartano i pacchetti con CRC Gm3 errato
                currGm3Frames = ClearNotCorrect(currGm3Frames);

                receivedMessageTypes = currGm3Frames.Select(fr => GetGm3MessageType(fr)).ToArray();

                //Controllo che tutti i pacchetti siano accettabili nella fase corrente
                if (currHeaderInfo.HeaderType != Gm3HeaderType.NoHeader && !CheckGm3FramesMessageTypeOnPhase(currGm3Frames))
                {
                    //Termino la sessione
                    phase = UDPStrategyPhase.EndSession;
                    return ExecuteStep(null, sr);
                }
            }
            else
            {
                //currHeaderInfo = null;
                currGm3Frames = null;
            }

            switch (phase)
            {
                case UDPStrategyPhase.BeforePush:
                case UDPStrategyPhase.ReceivingDpTableStruct:
                case UDPStrategyPhase.ReceivingZdTableStruct:
                case UDPStrategyPhase.ReceivingCurrentValues:
                case UDPStrategyPhase.ReceivingCurrentEvents:
                case UDPStrategyPhase.ReceivingRegisteredData:
                case UDPStrategyPhase.ReceivingRegisteredNextData:
                    return ExecuteAsyncSteps(currGm3Frames, sr);

                case UDPStrategyPhase.IdentificationReceived:
                    return ExecuteIdentificationReceived(sr);

                case UDPStrategyPhase.WaitForHeaderOnly:
                    return ExecuteHeaderOnlyReceived(sr);

                case UDPStrategyPhase.ClockSetting:
                    return ExecuteClockSettings(currGm3Frames, sr);

                case UDPStrategyPhase.DataRequest:
                    return ExecuteDataRequest(currGm3Frames, sr);

                case UDPStrategyPhase.EventsRequest:
                    return ExecuteEventRequest(currGm3Frames, sr);

                case UDPStrategyPhase.Commands:
                    return ExecuteCommands(currGm3Frames, sr);

                case UDPStrategyPhase.CommandsOneByOne:
                    return ExecuteCommandsOneByOne(currGm3Frames, sr);

                case UDPStrategyPhase.AskForDpTableStructure:
                    return ExecuteRequestTableStructures(currGm3Frames, sr, Gm3MessageType.DpTableStructQuery);

                case UDPStrategyPhase.AskForZdTableStructure:
                    return ExecuteRequestTableStructures(currGm3Frames, sr, Gm3MessageType.ZdTableStructQuery);

                case UDPStrategyPhase.EndSession:
                    return ExecuteEndSession(sr);
            }

            return null;
        }

        protected List<byte[]> ClearNotCorrect(List<byte[]> currGm3Frames)
        {
            List<byte[]> CorrectFrame = new List<byte[]>();
            for (int i = 0; i < currGm3Frames.Count; i++)
            {
                if (gm3Protocol.CheckGm3Crc(currGm3Frames[i]))
                    CorrectFrame.Add(currGm3Frames[i]);
                else
                    LoggerManager.Warn($"ID {IDTLT} - Discarding Gm3 frame {i + 1}/{currGm3Frames.Count}: frame is not formally correct");
            }
            return CorrectFrame;
        }


        #region Metodi che richiamano metodi del protocollo

        //private HeaderInfo ParseHeader(byte[] receivedPacket)
        //{
        //    return gm3Protocol.ParseHeader(receivedPacket);
        //}

        /// <summary>
        /// estrae uno o più frame GM3 da un pacchetto completo ricevuto
        /// </summary>
        /// <param name="receivedPacket"></param>
        /// <returns>La lista di frame GM3 estratti</returns>
        protected List<byte[]> ExtractGm3FramesFromPacket(byte[] receivedPacket)
        {
            return gm3Protocol.ExtractGm3FramesFromPacket(receivedPacket);
        }

        /// <summary>
        /// Esegue il controllo sul CRC del frame GM3, chiamando il metodo del protocollo
        /// </summary>
        /// <param name="gm3Frame">Frame GM3</param>
        /// <returns>True se il CRC è corretto, false altrimenti</returns>
        private bool CheckGm3Crc(byte[] gm3Frame)
        {
            return gm3Protocol.CheckGm3Crc(gm3Frame);
        }

        /// <summary>
        /// Esegue il controllo sul CRC di più frames GM3, chiamando il metodo del protocollo
        /// </summary>
        /// <param name="gm3Frames">Frames GM3</param>
        /// <returns>True se il CRC di TUTTI i frames è corretto, false altrimenti</returns>
        private bool CheckGm3FramesCrc(List<byte[]> gm3Frames)
        {
            bool crcOk = true;
            for (int i = 0; i < gm3Frames.Count; i++)
            {
                if (!CheckGm3Crc(gm3Frames[i]))
                {
                    crcOk = false;
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Failed CRC check for GM3 frame {i + 1}/{gm3Frames.Count}. Discard entire packet.");
                }
            }
            return crcOk;
        }

        /// <summary>
        /// Controlla che il tipo dei messaggi ricevuti sia ammesso nella fase corrente della strategia
        /// </summary>
        /// <param name="gm3Frames"></param>
        /// <returns></returns>
        private bool CheckGm3FramesMessageTypeOnPhase(List<byte[]> gm3Frames)
        {
            bool messageAllowed = true;
            Gm3MessageType gm3MessageType = Gm3MessageType.Undefined;
            for (int i = 0; i < gm3Frames.Count; i++)
            {
                gm3MessageType = GetGm3MessageType(gm3Frames[i]);
                if (!CheckPacket(gm3MessageType, phase))
                {
                    messageAllowed = false;
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Unexpected message type {gm3MessageType} in phase {phase} for GM3 frame {i + 1}/{gm3Frames.Count}. Discard entire packet.");
                }
            }
            return messageAllowed;
        }

        #endregion Metodi che richiamano metodi del protocollo


        #region Metodi di esecuzione delle fasi

        /// <summary>
        /// Sulla base del tipo di frame, decide come gestire il pacchetto ricevuto durante la fase asincrona
        /// </summary>
        protected virtual PacketsContainer ExecuteAsyncSteps(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            //Il metodo che esegue questa fase non può essere chiamato autonomamente dalla strategia
            //senza che sia arrivato un pacchetto, pertanto currHeaderInfo e currGm3Frames non possono essere null;

            //Per adesso mi limito all'estrazione di qualsisi cosa arrivi
            ExtracFromGm3Frames(gm3Frames, sr);

            //Gestisco il cambiamento di fase
            //Per adesso nella fase BeforeConnection accetto solo il pacchetto DpTableStructAnswer
            //ed il CurrentValuesAnswer. Ma i primi due frames potrebbero essere incapsulati in un unico pacchetto
            //Perciò verifico. Le prime prove con gli apparati veri ci diranno esattamente cosa fare.
            if (receivedMessageTypes.Contains(Gm3MessageType.DpTableStructAnswer))
            {
                sr.Bookmark = BookMarks.Identification;
                phase = UDPStrategyPhase.ReceivingDpTableStruct;
            }

            if (receivedMessageTypes.Contains(Gm3MessageType.ZdTableStructAnswer))
                phase = UDPStrategyPhase.ReceivingZdTableStruct;

            //Se il meter è appena stato posato manda il pacchetti con le strutture delle tabelle DP e ZD,
            //ma se era già stato posato in precedenza il primo pacchetto è quello con i valori correnti
            //degli oggetti contenuti nella tabell DP
            if (receivedMessageTypes.Contains(Gm3MessageType.CurrentValuesAnswer))
            {
                sr.Bookmark = BookMarks.Identification;
                phase = UDPStrategyPhase.ReceivingCurrentValues;
            }

            if (receivedMessageTypes.Contains(Gm3MessageType.CurrentEventsAnswer))
                phase = UDPStrategyPhase.ReceivingCurrentEvents;

            if (receivedMessageTypes.Contains(Gm3MessageType.RegisteredDataAnswer))
                phase = UDPStrategyPhase.ReceivingRegisteredData;

            if (receivedMessageTypes.Contains(Gm3MessageType.RegisteredDataNextAnswer))
                phase = UDPStrategyPhase.ReceivingRegisteredNextData;

            if (receivedMessageTypes.Contains(Gm3MessageType.IdentificationAnswer))
                phase = UDPStrategyPhase.IdentificationReceived;


            //Se sono arrivato a questa fase allora ho terminato la parte asincrona della comunicazione
            //Spetta al SAC fare le richieste.
            if (phase == UDPStrategyPhase.IdentificationReceived)
                return ExecuteStep(null, sr);


            //In questa fase non devo rispondere niente
            return null;
        }

        /// <summary>
        /// Metodod che viene eseguito alla fine della fase asincrona. Estrae ed effettua lo store dei dati raccolti nella fase asincrona.
        /// </summary>
        private PacketsContainer ExecuteIdentificationReceived(IStrategyResult sr)
        {
            //Se non si conoscono le strutture delle tabelle, si chiedono
            if (!gm3DataManager.DpTableKnown)
            {
                phase = UDPStrategyPhase.AskForDpTableStructure;
                return ExecuteStep(null, sr);
            }
            else if (!gm3DataManager.ZdTableKnown)
            {
                phase = UDPStrategyPhase.AskForZdTableStructure;
                return ExecuteStep(null, sr);
            }

            //Qui devo lanciare la prima fase di richieste del SAC. 
            //Estraggo tutti i dati ricevuti nelle fasi precedenti

            //DP Table Values
            gm3DataManager.ExtractCurrentValues(sr);

            //Registered Data
            gm3DataManager.ExtractRegisteredData(sr);
            gm3DataManager.CollectMeasureDescriptors(sr, true, IsAddOnMeter());
            ClearRegisteredDataAndUpdateTM(sr);

            //Eseguiamo un setup delle informazioni che serviranno dopo per chiedere i dati storici
            PreliminaryDataRequest(sr);

            //Eventi (ZD Table values)
            ManageEvents(sr);

            //Nel caso di Ewebtel dopo aver estratto i dati ricevuti mi metto in ascolto del pacchetto vuoto.
            //Nel caso di Http over TCP mi metto in ascolto della GET
            //Devo quindi ritornare con null
            if (gm3Protocol.NeedAckForAsync)
            {
                phase = UDPStrategyPhase.WaitForHeaderOnly;
                return null;
            }
            //Negli altri casi, posso andare direttamente alla fase successiva,
            phase = UDPStrategyPhase.ClockSetting;
            LoggerManager.Debug($"ID {IDTLT} - No waiting for HeaderOnly or ACK needed for AsyncPhase. Continuing with phase: {phase}");
            return ExecuteStep(null, sr);
        }

        /// <summary>
        /// Costruisce ed invia un header vuoto (senza GM3) nel caso di EwebTel, salta direttamente alla prossima fase nel caso di HTTP
        /// </summary>
        private PacketsContainer ExecuteHeaderOnlyReceived(IStrategyResult sr)
        {
            //Nel caso di Http non devo inviare il pacchetto di ack.
            //Vado subito alla fase di SetClock
            //if (currHeaderInfo.HeaderType == Gm3HeaderType.Http)
            //{
            //    phase = UDPStrategyPhase.ClockSetting;
            //    return ExecuteStep(null, sr);
            //}

            DelaiedPacketsContainer retVal = new DelaiedPacketsContainer();

            //Nel caso di Ewebtel, devo inviare un pacchetto Di EwebTel vuoto.
            //Nel caso di HTTP over TCP devo mandare un HTTP 200 OK
            //Nel caso di HTTP over UDP non devo mandare nulla
            //nel caso di NoHeader, non devo mandare nulla
            byte[] buffer = gm3Protocol.BuildAsyncPhaseAckPacket();
            if (buffer != null)
            {
                LoggerManager.Debug($"ID {IDTLT} - Need ACK for AsyncPhase: {StringByteHelper.ByteArrayToString(buffer)}");
                retVal.AddBuffer(buffer);
            }

            //Dopo aver inviato il pacchetto vuoto, (o niente nel caso di Http)
            //non devo mettermi in attesa di una risposta da parte del meter, ma
            //devo di nuovo mandare io un pacchetto al meter. Per farlo devo 
            //cambiare fase ed entrare nella fase successiva che inizierà la
            //parte sincrona della chiamate.
            LoggerManager.Debug($"ID {IDTLT} - Continuing with phase: {UDPStrategyPhase.ClockSetting}");
            phase = UDPStrategyPhase.ClockSetting;
            PacketsContainer additional = ExecuteStep(null, sr);

            //Insieme al pacchetto vuoto invio i pacchetti della fase successiva. 
            //Aggiungo un ritardo di 1,5 secondi tra i pacchetti.
            if (additional != null)
            {
                for (int i = 0; i < additional.Count; i++)
                {
                    retVal.AddBuffer(additional.GetBuffer(i), 1500);
                }
            }

            return retVal;
        }

        /// <summary>
        /// Metodo che esegue le operazioni di set del clock
        /// </summary>
        private PacketsContainer ExecuteClockSettings(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            if (gm3Frames == null)
            {
                sr.Bookmark = BookMarks.Clock;
                //Sono al primo passaggio in questa fase: devo creare il pacchetto per modificare il clock
                //Tuttavia, il device potrebbe non inviare sempre la parte di DP table che contiene il clock e quindi,
                //a volte potremmo non avere le informazioni necessarie ad esaminare il clock
                if (!sr.MeterInfo.ClockDisplacement.HasValue)
                {
                    LoggerManager.Info($"ID {IDTLT} - Device didn't send DP table part which contains clock value. Skipping {phase} setting: not enough info");
                    //Passo alla fase di richiesta dei dati.
                    phase = UDPStrategyPhase.DataRequest;
                    return ExecuteStep(null, sr);
                }

                TimeSpan timeDiff = new TimeSpan(0, 0, (int)sr.MeterInfo.ClockDisplacement);
                bool conditioned = clockHandler.SetConditionedClock(timeDiff, NetLag, ClockHandler.AdjustPolicy.IfNeededLimited);

                //Se non devo fare il set del clock passo alla fase successiva di richiesta dati storici
                if (!(conditioned && clockHandler.SetClockRequired))
                {
                    phase = UDPStrategyPhase.DataRequest;
                    return ExecuteStep(null, sr);
                }

                //Devo creare il pacchetto di set clock
                DateTime ConvertedNow = gm3DataManager.TimeZoneHelper.ConvertLocalToDeviceTime(DateTime.Now);
                byte[] gm3Packet = gm3Protocol.BuildSetClockPacket(ConvertedNow);
                return new PacketsContainer(gm3Packet);
            }

            if (receivedMessageTypes.Contains(Gm3MessageType.AuthorizationRequired))
            {
                LoggerManager.Info($"ID {IDTLT} - Devices requires authentication for set clock");
                //Devo inviare il pacchetto con la password
                if ((string.IsNullOrEmpty(UserId)) || (string.IsNullOrEmpty(Password)))
                {
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - Missing user or password.");
                    //Passo alla fase di richiesta dei dati.
                    phase = UDPStrategyPhase.DataRequest;
                    return ExecuteStep(null, sr);
                }

                byte[] gm3Packet = gm3Protocol.BuildAuthRequiredPacket(UserId, Password);
                return new PacketsContainer(gm3Packet);
            }

            if ((receivedMessageTypes.Contains(Gm3MessageType.AutorizationError)) ||
                (receivedMessageTypes.Contains(Gm3MessageType.ModificationRefused)))
            {
                //C'è stato un errore nel setClock. Passo alla fase successiva
                LoggerManager.Error($"ID {anagrafica.IDTLT} Failure in clock settings.");

                //Si passa alla fase di richiesta dei dati.
                phase = UDPStrategyPhase.DataRequest;
                return ExecuteStep(null, sr);
            }

            if (receivedMessageTypes.Contains(Gm3MessageType.ModificationAccepted))
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Clock settings accepted.");
                //Set clock andato a buon fine
                //Si passa alla fase di richiesta dei dati.
                phase = UDPStrategyPhase.DataRequest;
                return ExecuteStep(null, sr);
            }

            return null;
        }

        /// <summary>
        /// Esegue la richiesta dei dati storici
        /// </summary>
        private PacketsContainer ExecuteDataRequest(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            //Ricavo la richiesta da fare: oggetto e giorno da richiedere. Eseguo questa operazione a prescindere.
            //Potrei ciclare in questa fase per più di una volta, a seconda degli scenari con cui si evelverà la comunicazione.
            Gm3ObjectId? RequiredObj;
            DateTime? FirstDay;
            (RequiredObj, FirstDay) = DataRequestHelper.GetFirstDayToAsk();

            if (RequiredObj == Gm3ObjectId.Tot1 || RequiredObj == Gm3ObjectId.Tot2)
                sr.Bookmark = BookMarks.Readings;

            if (RequiredObj == Gm3ObjectId.dV1 || RequiredObj == Gm3ObjectId.dV2)
                sr.Bookmark = BookMarks.Traces;

            //Primo caso: Passaggio iniziale di questa fase
            if (gm3Frames == null)
            {
                //Sono al primo passaggio in questa fase: devo creare il pacchetto per chiedere se ci sono gli storici,
                //Ma solo se ci sono dei giorni da richiedere

                //Se non devo chiedere storici passo alla fase successiva (per adesso chiudo)
                if (!FirstDay.HasValue || !RequiredObj.HasValue)
                {
                    LoggerManager.Info($"ID {IDTLT} - End of phase DataRequest. No more data to ask.");
                    phase = UDPStrategyPhase.EventsRequest;
                    return ExecuteStep(null, sr);
                }

                //Prima controllo nella 'cache' se ho già recuperato l'indice per un determinato Timestamp.
                //Se ho già l'indice, allora posso procedere direttamente alla creazione del pacchetto per la richiesta dei dati
                uint? CachedIndex = DataRequestHelper.HaveIndexFor(FirstDay.Value);
                if (CachedIndex.HasValue)
                {
                    LoggerManager.Debug($"ID {IDTLT} - Index for {RequiredObj} at {FirstDay} is arleady known: {CachedIndex}");
                    //Sulla base dell'oggetto che sto richiedendo, decido quanti campioni contigui chiedere                
                    byte RequiredSamples = GetHowManySamples(RequiredObj);

                    LoggerManager.Debug($"ID {IDTLT} - Asking {RequiredSamples} samples of object {RequiredObj} starting from SampleIndex {CachedIndex}");
                    byte[] RequestDataPacket = gm3Protocol.BuildRequestRegisteredDataPacket(RequiredObj.Value, CachedIndex.Value, RequiredSamples);
                    return new PacketsContainer(RequestDataPacket);
                }

                //Se invece l'indice non è ancora conosciuto per un determinato timestamp, allora
                //devo creare il pacchetto di LookForRegisteredData
                LoggerManager.Debug($"ID {IDTLT} - Searching SampleIndex for {RequiredObj} at {FirstDay}");
                byte[] LookForDataPacket = gm3Protocol.BuildLookForRegisteredDataPacket(FirstDay.Value);
                return new PacketsContainer(LookForDataPacket);
            }

            //Caso 2: il meter ha risposto alla richiesta di presenza dei dati
            if (receivedMessageTypes.Contains(Gm3MessageType.RegisteredDataAnswer) || receivedMessageTypes.Contains(Gm3MessageType.ModificationRefused))
            {
                //Devo estrarre l'indice della misura che intendo richiedere, per poterlo inserire nel pacchetto di richiesta dati
                uint? SampleIndex = GetSampleIndex(gm3Frames[0], FirstDay.Value);

                //Se il meter dice di non avere i dati disponibili, devo comunque aggiornare la TM per l'intervallo che avevo richiesto
                //I dati non sono disponibili: di certo non lo torneranno
                if (SampleIndex is null)
                {
                    OutType AssociatedOutType = GetAssociatedOutType(RequiredObj.Value);
                    LoggerManager.Warn($"ID {IDTLT} - Updating TM for {AssociatedOutType} at {FirstDay.Value.Date} without reading sample: IndexSample was not available on device");

                    //Devo segnalare che questo giorno è stato recuperato. Lo devo fare sia in Anagrafica che nell'Helper della strategia.
                    if (AssociatedOutType == OutType.Tot_Vb_pf)
                        AcquiredBilling(anagrafica, FirstDay.Value);
                    else
                        anagrafica.Parameters.MeasureAcquired(AssociatedOutType, FirstDay.Value);
                    DataRequestHelper.InsertRetrievedDay(RequiredObj.Value, FirstDay.Value);

                    //Dopo aver aggiornato la TM devo comunque restare in questa fase: avanzerò una eventuale seconda richiesta
                    return ExecuteStep(null, sr);
                }

                //Se invece l'indice è stato estratto, devo inviare il pacchetto con la richiesta dei dati.
                //Devo anche salvare l'indice nella 'cache' dedicata a alle coppie Timestamp-Indice
                DataRequestHelper.AddKnownSampleIndex(FirstDay.Value, SampleIndex.Value);

                //Sulla base dell'oggetto che sto richiedendo, decido quanti campioni contigui chiedere                
                byte RequiredSamples = GetHowManySamples(RequiredObj);

                LoggerManager.Debug($"ID {IDTLT} - Asking {RequiredSamples} samples of object {RequiredObj} starting from SampleIndex {SampleIndex}");
                byte[] RequestDataPacket = gm3Protocol.BuildRequestRegisteredDataPacket(RequiredObj.Value, SampleIndex.Value, RequiredSamples);
                return new PacketsContainer(RequestDataPacket);
            }

            //Caso 3: il meter ha risposto alla richiesta di invio dei dati
            if (receivedMessageTypes.Contains(Gm3MessageType.RegisteredDataNextAnswer))
            {
                //In questo caso si deve procedere all'estrazione dei dati.
                //Le liste delle ExtraInfo sono già state processate e svuotate al termine della fase sincrona della comunicazione.
                //Possiamo direttamente chiamare il metodo che esegue l'estrazione dei RegisteredData: il formato è identico.
                ExtracFromGm3Frames(gm3Frames, sr);

                //Contestualmente, si procede allo store dei dati estratti e al conseguente aggiornamento delle TM
                //(Con il nuovo meccanismo, forse, questi tre metodi si possono chiamare direttamente alla fine della fase: per andare
                //avanti nelle richieste utilizzo solamente l'Helper della strategia). Le TM verrebbero aggiornate definitivamente e tutte insieme 
                //al termine dello store dei dati
                gm3DataManager.ExtractRegisteredData(sr);
                gm3DataManager.CollectMeasureDescriptors(sr, false, IsAddOnMeter());
                ClearRegisteredDataAndUpdateTM(sr);

                //Che abbia estratto correttamente o meno (in teoria non succede) il dato, devo aggiornare l'Helper per la richiesta dei dati
                //perchè è su di lui che sto iterando per andare avanti nelle richieste.
                //Le TM sono aggiornate in base a quello che viene estratto dal meter
                DataRequestHelper.InsertRetrievedDay(RequiredObj.Value, FirstDay.Value);
                LoggerManager.Debug($"ID {IDTLT} - Registered Data for {RequiredObj.Value} at {FirstDay.Value} marked as acquired");

                //Ho estratto i dati
                //Di nuovo, devo restare in questa fase, perchè potrei avere bisogno di effettuare un'altra richiesta,
                //dunque si rientra in questa fase con un pacchetto nullo
                return ExecuteStep(null, sr);
            }

            return null;
        }

        /// <summary>
        /// Esegue la richiesta degli eventi
        /// </summary>
        private PacketsContainer ExecuteEventRequest(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Events;

            //Ricavo la richiesta da fare: primo codice evento da richiedere. Il codeve è già stato aggiornato se
            //il meter ha inviato la Zd Table con gli eventi in modo spontaneo
            uint LastKnownEvent = GetLastKnownEvent();
            const byte NUM_OF_EVENT_FOR_REQ = 1;

            //Primo caso: Passaggio iniziale di questa fase
            if (gm3Frames == null)
            {
                //Gli eventi vengono spediti singolarmente, perciò è importante limitare il numero di eventi richiesti in ogni comunicazione,
                //anche (e soprattutto) per limitare il numero di pacchetti scambiati
                if (PerformedEventRequest >= MAX_EVENT_REQUEST)
                {
                    //Posso passare alla prossima fase, per ora chiudo
                    LoggerManager.Info($"ID {IDTLT} - Max number of evet request ({MAX_EVENT_REQUEST}) was performed. End of phase EventRequest");
                    phase = UDPStrategyPhase.Commands;
                    return ExecuteStep(null, sr);
                }

                //Devo creare il pacchetto per chiedere se ci sono eventi,
                //a partire dall'ultimo conosciuto
                LoggerManager.Debug($"ID {IDTLT} - LastKnownEvent is {LastKnownEvent}. Asking for {NUM_OF_EVENT_FOR_REQ} events more.");

                //Devo creare il pacchetto di Richiesta eventi
                //Costruisco il pacchetto e incremento il contatore delle richieste
                PerformedEventRequest++;
                byte[] EventRequestPacket = gm3Protocol.BuildEventRequestPacket(LastKnownEvent + 1, NUM_OF_EVENT_FOR_REQ);
                return new PacketsContainer(EventRequestPacket);
            }

            //Caso 2: Il meter risponde con ModificationRefused
            if (receivedMessageTypes.Contains(Gm3MessageType.ModificationRefused))
            {
                //Molto probabilmente il meter risponde così se non ha eventi da mandare
                LoggerManager.Debug($"ID {IDTLT} - Negative response to EventRequest. Devices probably has no events at index {LastKnownEvent}");
                phase = UDPStrategyPhase.Commands;
                return ExecuteStep(null, sr);
            }

            //Caso 3: il meter ha risposto alla richiesta di invio degli eventi
            //In questo caso si deve procedere all'estrazione dei dati.
            //Devo svuotare la liste delle ExtraInfo contenente eventuali record della tabella Zd
            if (((Gm3ExtraInfo)sr.InternalInfo).ZdTableEventsList.Any())
                ((Gm3ExtraInfo)sr.InternalInfo).ZdTableEventsList.Clear();

            //Adeso si può chiamare il metodo che esegue l'estrazione dei valori della ZdTable: il formato è identico.
            ExtracFromGm3Frames(gm3Frames, sr);

            //Lascio che il DataManager li interpreti e ne effettui lo store, se non sono eventi conosciuti dal SAC
            int RetrievedEvents = gm3DataManager.StoreEvents(LastKnownEvent, sr);

            //Aggiorno i codeve, in ottica della successiva iterazione in questa fase
            Events.UpdateAnagrafica(sr.Events);

            //Controllo il numero di eventi ricavati:
            //Se sono meno di quelli richiesti, allora significa che non ha senso andare avanti nelle richieste
            if (RetrievedEvents < NUM_OF_EVENT_FOR_REQ)
            {
                //Posso passare alla prossima fase, per ora chiudo
                LoggerManager.Info($"ID {IDTLT} - {RetrievedEvents} events were obtained in response to a request for {NUM_OF_EVENT_FOR_REQ}. End of phase EventRequest");
                phase = UDPStrategyPhase.Commands;
                return ExecuteStep(null, sr);
            }

            //Se invece il meter ha risposto con lo stesso numero di eventi richiesti, allora farò una ulteriore iterazine in questa fase,
            //chiedendone altri.
            LoggerManager.Info($"ID {IDTLT} - {RetrievedEvents}/{NUM_OF_EVENT_FOR_REQ} events were obtained. Continuing phase EventRequest");
            return ExecuteStep(null, sr);
        }

        /// <summary>
        /// Esegue la richiesta della struttura di una delle due tabelle DP o ZD
        /// </summary>
        /// <param name="reqTableStruct">Tipo del messaggio da inviare (per richiedere DP o ZD)</param>
        private PacketsContainer ExecuteRequestTableStructures(List<byte[]> currGm3Frames, IStrategyResult sr, Gm3MessageType reqTableStruct)
        {
            string LogString = (reqTableStruct == Gm3MessageType.DpTableStructQuery) ? "DP" : "ZD";
            //Appena entrato nella fase: devo eseguire la richiesta partendo dall'indice [0]
            if (currGm3Frames == null)
            {
                LoggerManager.Debug($"ID {IDTLT} - Start asking {LogString} Table struct from index [0]");
                //Devo creare il pacchetto di richiesta della table struct
                byte[] gm3Packet = gm3Protocol.BuildRequestForTableStructPacket(0xFF, 0x0000, reqTableStruct);
                return new PacketsContainer(gm3Packet);
            }

            if (receivedMessageTypes.Contains(Gm3MessageType.DpTableStructAnswer) || receivedMessageTypes.Contains(Gm3MessageType.ZdTableStructAnswer))
            {
                //Estraggo la porzione di tabella che è arrivata
                ExtracFromGm3Frames(currGm3Frames, sr);

                //Devo creare il pacchetto di richiesta di ulteriori dati: una specie di ACK
                LoggerManager.Debug($"ID {IDTLT} - Asking for next block of {LogString} Table struct");
                byte[] gm3Packet = gm3Protocol.BuildRequestForIter();
                return new PacketsContainer(gm3Packet);
            }

            //Se mi arriva un errore e stavo chiedendo la DP, allora passo a chiedere la ZD, altrimenti termino
            if (phase == UDPStrategyPhase.AskForDpTableStructure)
                phase = UDPStrategyPhase.AskForZdTableStructure;
            else
            {
                LoggerManager.Info($"ID {IDTLT} - No response to next block of {LogString} Table struct. {LogString} completely acquired");
                LoggerManager.Info($"ID {IDTLT} - Early termination of strategy due to: table structure request");
                phase = UDPStrategyPhase.EndSession;
            }

            return ExecuteStep(null, sr);
        }

        /// <summary>
        /// Esegue i comandi raggruppando, quando possibile, il set di più parametri per ridurre il numero di transazioni
        /// </summary>
        private PacketsContainer ExecuteCommands(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            //Passaggio iniziale di questa fase
            if (gm3Frames == null)
            {
                sr.Bookmark = BookMarks.Commands;
                EncodeCommands(sr);
                return ExecuteAllCommandsInOnePacket(sr);
            }
            else
            {
                return ReceiveResponseToAllCommandsInOne(gm3Frames[0], sr);
            }
        }


        /// <summary>
        /// Esegue i comandi in modo singolo, uno per uno
        /// </summary>
        private PacketsContainer ExecuteCommandsOneByOne(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            //Passaggio iniziale di questa fase
            if (gm3Frames == null)
            {
                return ExecuteSingleCommand(sr);
            }
            else
            {
                return ReceiveResponseToSingleCommand(gm3Frames[0], sr);
            }
        }

        /// <summary>
        /// Esegue le operazioni necessarie alla chiusura della sessione
        /// </summary>
        private PacketsContainer ExecuteEndSession(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Logout;

            //Nel caso di Http non devo inviare nessun pacchetto di chiusura.
            //Passo direttamente alla fase Finished
            if (currHeaderInfo.HeaderType == Gm3HeaderType.Http)
            {
                phase = UDPStrategyPhase.Finished;
                sr.CommunicationResult = executeResult;
                return ExecuteStep(null, sr);
            }

            byte[] gm3Packet = gm3Protocol.BuildEndOfSessionPacket();
            phase = UDPStrategyPhase.Finished;
            sr.CommunicationResult = executeResult;
            return new PacketsContainer(gm3Packet);
        }

        #endregion Metodi di esecuzione delle fasi


        #region Metodi di aiuto alla esecuzione delle fasi

        private PacketsContainer ExecuteAllCommandsInOnePacket(IStrategyResult sr)
        {
            if ((Gm3CommandsToSend == null) || (Gm3CommandsToSend.Length == 0))
            {
                //Non ci sono comandi da inviare. Esco
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - No commands to send.");
                phase = UDPStrategyPhase.Finished;
                return ExecuteStep(null, sr);
            }

            if ((string.IsNullOrEmpty(UserId)) || (string.IsNullOrEmpty(Password)))
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Missing user or password.");
                //Chiudo la strategia.
                phase = UDPStrategyPhase.Finished;
                return null;
            }

            List<ParameterDescriptor> paramList = new List<ParameterDescriptor>();
            foreach (Gm3Command gm3cmd in Gm3CommandsToSend)
            {
                paramList.AddRange(gm3cmd.parameterDescriptors);
            }

            //I comandi presenti sono stati già codificati in una lista di ParameterDescriptor
            //prendo la lista,la divido in blocchi e creo una DataDescriptor per creare il pacchetto
            LoggerManager.Debug($"ID {IDTLT} - Trying to execute {Gm3CommandsToSend.Length} commands in one single transaction");
            BlockDescriptor[] blocks = ParametersSplitter.SplitParameters(paramList.ToArray());

            byte[] gm3Packet = gm3Protocol.BuildChangeParametersPacket(blocks, UserId, Password, 0);
            return new PacketsContainer(gm3Packet);
        }

        private PacketsContainer ReceiveResponseToAllCommandsInOne(byte[] gm3Frame, IStrategyResult sr)
        {
            if (receivedMessageTypes.Contains(Gm3MessageType.TransactionResponse))
            {
                TransactionResponse Response = ParseTransactionResponse(gm3Frame);

                if (Response.Status == TransactionStatus.ModificationAccepted)
                {
                    LoggerManager.Info($"ID {IDTLT} - Transaction n.{Response.ID} succeeded");
                    //La scrittura è andata a buon fine. Tutti i comandi sono in OK.
                    foreach (Gm3Command gm3cmd in Gm3CommandsToSend)
                    {
                        sr.CommandResults.Add(new MeterCommandResult
                        {
                            Ticket = gm3cmd.Ticket,
                            Esito = StatoComando.Ok,
                            DataExe = gm3DataManager.TimeZoneHelper.ConvertLocalToDeviceTime(DateTime.Now)
                        });
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {IDTLT} - Transaction n.{Response.ID} failed with code {Response.Status}. Strategy will try with single commands");
                    //Il comando globale è fallito. Invio i comandi uno ad uno.
                    phase = UDPStrategyPhase.CommandsOneByOne;
                    return ExecuteStep(null, sr);
                }

                //Dopo i comandi termino la chiamata
                phase = UDPStrategyPhase.EndSession;
                return ExecuteStep(null, sr);

            }

            //Qui in realtà non ci devo passare mai
            LoggerManager.Error($"ID {IDTLT} - Unexpected response in phase {phase}");
            phase = UDPStrategyPhase.Finished;
            return null;
        }



        private PacketsContainer ExecuteSingleCommand(IStrategyResult sr)
        {
            if ((Gm3CommandsToSend == null) || (Gm3CommandsToSend.Length == 0))
            {
                //Non ci sono comandi da inviare. Esco.
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - No commands to send.");
                phase = UDPStrategyPhase.Finished;
                return ExecuteStep(null, sr);
            }

            if (Gm3CommandsToSend.Length == 1)
            {
                //C'è un solo comando da inviare: se sono qui l'ho già provato nella fase precedente
                //in cui provo ad inviarli tutti insieme. Non ha senso riprovare, manderei lo stesso pacchetto
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Just one command to send. Already tried earlier in this communication");
                phase = UDPStrategyPhase.Finished;
                return ExecuteStep(null, sr);
            }

            if ((string.IsNullOrEmpty(UserId)) || (string.IsNullOrEmpty(Password)))
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Missing user or password.");
                phase = UDPStrategyPhase.Finished;
                return null;
            }


            //I comandi presenti sono stati già codificati in una lista di ParameterDescriptor
            //prendo la lista,la divido in blocchi e creo una DataDescriptor per creare il pacchetto
            LoggerManager.Debug($"ID {IDTLT} - Sending command with Ticket {Gm3CommandsToSend[currentCmd].Ticket}");
            BlockDescriptor[] blocks = ParametersSplitter.SplitParameters(Gm3CommandsToSend[currentCmd].parameterDescriptors.ToArray());


            byte[] gm3Packet = gm3Protocol.BuildChangeParametersPacket(blocks, UserId, Password, currentCmd + 1);
            return new PacketsContainer(gm3Packet);
        }

        private PacketsContainer ReceiveResponseToSingleCommand(byte[] gm3Frames, IStrategyResult sr)
        {
            if (receivedMessageTypes.Contains(Gm3MessageType.TransactionResponse))
            {
                TransactionResponse Response = ParseTransactionResponse(gm3Frames);

                if (Response.Status == TransactionStatus.ModificationAccepted)
                {
                    //La scrittura è andata a buon fine. Metto il comando (singolo) in ok
                    LoggerManager.Info($"ID {IDTLT} - Transaction n.{Response.ID} succeeded");
                    sr.CommandResults.Add(new MeterCommandResult
                    {
                        Ticket = Gm3CommandsToSend[currentCmd].Ticket,
                        Esito = StatoComando.Ok,
                        DataExe = gm3DataManager.TimeZoneHelper.ConvertLocalToDeviceTime(DateTime.Now)
                    });
                }
                else
                {
                    //Il comando (singolo) è fallito. Lo metto in Ko
                    LoggerManager.Warn($"ID {IDTLT} - Transaction n.{Response.ID} failed with code {Response.Status}");
                    sr.CommandResults.Add(new MeterCommandResult
                    {
                        Ticket = Gm3CommandsToSend[currentCmd].Ticket,
                        Esito = StatoComando.Ko,
                        DataExe = gm3DataManager.TimeZoneHelper.ConvertLocalToDeviceTime(DateTime.Now),
                        FailureRson = $"{Response.Status}"
                    });
                }

                //In ogni caso, si controlla quale comando stavamo gestendo
                if (currentCmd == Gm3CommandsToSend.Length - 1)
                {
                    //Ho appena processato la risposta all'ultimo comando. Esco.
                    LoggerManager.Info($"ID {IDTLT} - Last command processed. End of phase {phase}");
                    phase = UDPStrategyPhase.EndSession;
                    return ExecuteStep(null, sr);
                }

                //Aggiorno il contatore ed eseguio di nuovo la fase per processare il prossimo comando
                currentCmd++;
                return ExecuteStep(null, sr);
            }

            //Qui in realtà non ci devo passare mai
            LoggerManager.Error($"ID {IDTLT} - Unexpected response in phase {phase}");
            phase = UDPStrategyPhase.Finished;
            return null;
        }

        /// <summary>
        /// Svuota tutte le liste delle InternalInfo dove vengono 'appoggiati' i dati estratti.
        /// Trasforma i campioni istantanei dell'OFG in giornalieri
        /// Aggiorna le TM in memoria sulla base dei dati salvati nelle InnerResult
        /// </summary>
        /// <param name="sr"></param>
        private void ClearRegisteredDataAndUpdateTM(IStrategyResult sr)
        {
            //NOTA: Per comodità e per assunzione fatta, decidiamo di aggiornare le TM
            //con i valori Tot_Vb_g per i giornalieri e con Qb_h per le curve. Potrebbe succedere che 
            //in realtà salviamo curve di Qm1_h e campioni di Tot_Vm_g, ma siccome non sono oggetti distinti
            //sull'apparato (infatti il tipo lo ricaviamo dallo status del record) allora si è deciso
            //di uniformare la gestione delle TM con due soli OutType. Nella fase di estrazione del dato verrà
            //salvato il tipo giusto.

            //Prima svuoto tutte le ExtraInfo che contengono i RegisteredData ricevuti durante la fase asincrona.
            //Necessario svuotare le liste perchè usate in un secondo momento dalla fase sincrona, nel caso in cui richieda dei dati storici
            ((Gm3ExtraInfo)sr.InternalInfo).RegisteredSamplesGroups?.Clear();
            ((Gm3ExtraInfo)sr.InternalInfo).MeasureDescriptorsForDataRetention?.Clear();

            if (IsAddOnMeter())
                UpdateTraceMeasureForAddOn(sr);
            else
                UpdateTraceMeasureForSingleMeter(sr);
        }

        private void UpdateTraceMeasureForSingleMeter(IStrategyResultLite sr)
        {
            //Cambio tutte le MeterReading che coincidono con l'OFG in Giornalieri e aggiorno le TM relative a quel giorno
            for (int i = 0; i < sr.Readings.Count; i++)
            {
                if (sr.Readings[i].Timestamp.Hour == anagrafica.OFGC && (sr.Readings[i].Timestamp.Minute == 0))
                {
                    sr.Readings[i].PhysicalQuantity = MapOutTypeToDaily(sr.Readings[i].PhysicalQuantity);
                    if (sr.Readings[i].PhysicalQuantity == OutType.Tot_Vb_pf)
                        AcquiredBilling(anagrafica, sr.Readings[i].Timestamp);
                    else
                        anagrafica.Parameters.MeasureAcquired(sr.Readings[i].PhysicalQuantity, sr.Readings[i].Timestamp);
                }
            }

            //Qui si rimuovono tutte le letture che non sono giornaliere
            sr.Readings.RemoveAll(r => DeleteOutTypes.Contains(r.PhysicalQuantity));

            //Allo stesso modo, aggiorno la TM in base alle curve che sono state recuperate
            for (int i = 0; i < sr.Trace.Count; i++)
                anagrafica.Parameters.MeasureAcquired(sr.Trace[i].PhysicalQuantity, sr.Trace[i].ReferenceDate);
        }

        /// <summary>
        /// Esegue l'update delle TM in anagrafica e rimuove le reading che non sono giornaliere
        /// </summary>
        /// <param name="sr"></param>
        private void UpdateTraceMeasureForAddOn(IStrategyResult sr)
        {
            //Trasformo eventuali MeterReading della grandezza Tot_Vb (o Tot_Vm) all'ora di fine giorno in
            //Totalizzatori giornalieri e aggiorno la relativa TM (aggiornamento TM con Tot_Vb_g)
            //TODO: è un pò brutto avere tre cicli annidati, ma come fare se non così?
            foreach (var Entry in sr.InnerResultsAdapter)  //Prendo tutti gli IDTLT
            {
                foreach (var Entry2 in Entry.Value) //Ciclo sulle InnerResult (dovrebbero sempre essere una per ogni IDTLT, ma è comodo comunque usare il foreach)
                {
                    UpdateTraceMeasureForSingleMeter(Entry2.Value);
                    ////Cambio tutte le MeterReading che coincidono con l'OFG in Giornalieri e aggiorno le TM relative a quel giorno
                    //for (int i = 0; i < Entry2.Value.Readings.Count; i++)
                    //{
                    //    if (Entry2.Value.Readings[i].Timestamp.Hour == anagrafica.OFGC)
                    //    {
                    //        Entry2.Value.Readings[i].PhysicalQuantity = MapOutTypeToDaily(Entry2.Value.Readings[i].PhysicalQuantity);
                    //        if (Entry2.Value.Readings[i].PhysicalQuantity == OutType.Tot_Vb_pf)
                    //            AcquiredBilling(anagrafica, Entry2.Value.Readings[i].Timestamp);
                    //        else
                    //            anagrafica.Parameters.MeasureAcquired(OutType.Tot_Vb_g, Entry2.Value.Readings[i].Timestamp);
                    //    }
                    //    //Qui si eliminano tutte le letture che non sono giornaliere
                    //    //Entry2.Value.Readings.RemoveAll(r => DeleteOutTypes.Contains(r.PhysicalQuantity));
                    //}

                    ////Allo stesso modo, aggiorno la TM in base alle curve che sono state recuperate
                    ////(Aggiornamento TM con Qb_h per convenzione)
                    //for (int i = 0; i < Entry2.Value.Trace.Count; i++)
                    //    anagrafica.Parameters.MeasureAcquired(OutType.Qb_h, Entry2.Value.Trace[i].ReferenceDate);
                }
            }
        }

        /// <summary>
        /// Prende in ingresso un DateTime e verifica se non è più vecchio di un minuto rispetto a DateTime.Now
        /// </summary>
        /// <param name="ts"></param>
        /// <returns></returns>
        private bool IsInstantTimestamp(DateTime ts, DateTime communicationStartTime)
        {
            return ts >= communicationStartTime;
        }

        private void AcquiredBilling(StrategyRegistryEnhanced anagrafica, DateTime timestamp)
        {
            int LastDayInMonth = DateTime.DaysInMonth(timestamp.Year, timestamp.Month);
            DaysInterval MonthAcquired = new DaysInterval(timestamp, new DateTime(timestamp.Year, timestamp.Month, LastDayInMonth));
            anagrafica.Parameters.MeasureAcquired(OutType.Tot_Vb_pf, MonthAcquired);
        }

        private OutType MapOutTypeToDaily(OutType physicalQuantity)
        {
            switch (physicalQuantity)
            {
                case OutType.Tot_Vb_h:
                case OutType.Tot_Vb_g:
                    return OutType.Tot_Vb_g;
                case OutType.Tot_Vm_h:
                case OutType.Tot_Vm_g:
                    return OutType.Tot_Vm_g;
                case OutType.Tot_Vme_h:
                case OutType.Tot_Vme_g:
                    return OutType.Tot_Vme_g;
                //Il caso del totalizzatore dei dati di fine periodo non viene rimappato
                case OutType.Tot_Vb_pf:
                    return OutType.Tot_Vb_pf;
                default:
                    return OutType.None;
            }
        }

        /// <summary>
        /// Gestisce l'estrazione degli eventi
        /// </summary>
        /// <param name="sr"></param>
        private void ManageEvents(IStrategyResult sr)
        {
            uint LastKnownEvent = GetLastKnownEvent();
            int StoredEvents = gm3DataManager.StoreEvents(LastKnownEvent, sr);
            LoggerManager.Debug($"ID {IDTLT} - Stored {StoredEvents} events after async phase of comunication");
            Events.UpdateAnagrafica(sr.Events);
        }

        uint GetLastKnownEvent()
        {
            uint LastMetrological = Events.GetLastKnown(LogSource.metrological);
            uint LastExtra = Events.GetLastKnown(LogSource.communication);
            return Math.Max(LastMetrological, LastExtra);
        }

        private void ExtracFromGm3Frames(List<byte[]> gm3Frames, IStrategyResult sr)
        {
            foreach (byte[] gm3Frame in gm3Frames)
                gm3DataManager.EstraiDati(gm3Frame, sr);
        }

        #region Richieste dati storici

        private void PreliminaryDataRequest(IStrategyResult sr)
        {
            //Inizializzo il dizionario
            DataRequestHelper = new Gm3HelperForDataRequest(anagrafica.OFGC);

            (DateTime dtBeginCollection, DateTime dtEndCollection) = ComputeBlockRequestDates(DataHelper.Period.Day);

            //Si gestiscono separatamente i casi dell'AddOn e del meter singolo, perchè nel caso dell'Add-On,
            //si devono fare delle ipotesi di base 
            if (IsAddOnMeter())
                PreliminaryDataRequestForAddOn(sr, dtBeginCollection, dtEndCollection);
            else
                PreliminaryDataRequestForSingleMeter(dtBeginCollection, dtEndCollection);

            return;
        }

        private void PreliminaryDataRequestForSingleMeter(DateTime dtBeginCollection, DateTime dtEndCollection)
        {
            LoggerManager.Info($"ID {IDTLT} - Setting up info for reading hystorical data");
            foreach (KeyValuePair<OutType, DaysIntervalsCollection> item in anagrafica.Parameters.MeasuresRange)
            {
                DaysIntervalsCollection DailyMissingDays = anagrafica.Parameters.GetMissings(item.Key, dtBeginCollection, dtEndCollection);
                Gm3ObjectId Obj = Gm3HelperForDataRequest.GetObjectForOutType(item.Key);

                if (Gm3HelperForDataRequest.IsHourlyObject(Obj))
                    DailyMissingDays.RemoveSingleDay(DateTime.Now.Date);

                //Posso adesso popolare il dizionario
                if (DailyMissingDays.CountDays > 0)
                {
                    if (Obj != Gm3ObjectId.Undefined)
                        DataRequestHelper.AddMissingValues(Obj, DailyMissingDays);
                    else
                        LoggerManager.Warn($"ID {IDTLT} - Unknown Gm3ObjectId to ask for TM OutType {item.Key}");
                }
                else
                    LoggerManager.Info($"ID {IDTLT} - No missing days to ask for {item.Key}");
            }
        }

        private void PreliminaryDataRequestForAddOn(IStrategyResult sr, DateTime dtBeginCollection, DateTime dtEndCollection)
        {
            string Sn1 = ((Gm3ExtraInfo)sr.InternalInfo).SerialNumber1;
            string Sn2 = ((Gm3ExtraInfo)sr.InternalInfo).SerialNumber2;

            LoggerManager.Info($"ID {IDTLT} - Setting up info for reading hystorical data for associated devices {Sn1} {Sn2}");

            //IPOTESI FORTE: Se il meter ha due dispositivi, le TM sono a comune e sono sempre correttamente allineate.
            //Inoltre, si usano soltanto 2 grandezze. Se sono misurate o meno, ce lo dirà l'apparato inviandoci i dati.
            //Verrano salvate poi direttamente con il tipo stabilito dall'apparato
            DaysIntervalsCollection DailyMissingDays = anagrafica.Parameters.GetMissings(OutType.Tot_Vb_g, dtBeginCollection, dtEndCollection);
            DaysIntervalsCollection HourlyMissingDays = anagrafica.Parameters.GetMissings(OutType.Qb_h, dtBeginCollection, dtEndCollection);
            DaysIntervalsCollection DailyMissingDays2 = anagrafica.Parameters.GetMissings(OutType.Tot_Vb_g, dtBeginCollection, dtEndCollection);
            DaysIntervalsCollection HourlyMissingDays2 = anagrafica.Parameters.GetMissings(OutType.Qb_h, dtBeginCollection, dtEndCollection);

            DaysIntervalsCollection PeriodMissingDays = anagrafica.Parameters.GetMissings(OutType.Tot_Vb_pf, dtBeginCollection, dtEndCollection);
            DaysIntervalsCollection PeriodMissingDays2 = anagrafica.Parameters.GetMissings(OutType.Tot_Vb_pf, dtBeginCollection, dtEndCollection);


            //Rimuovo oggi da tutti gli intervalli orari. Non si deve mai chiedere il giorno attuale nelle curve: la curva inizia oggi
            //ma finirà domani. La chiederemo eventualmente la prossima comunicazione.
            //Invece, per i giornalieri: se ho preso il totalizzatore di oggi dalle spontanee, allora non sarà presente nei missing days,
            //perchè le TM sono state già aggiornate. Se invece la misura di oggi è da chiedere, lo si può fare, perchè è stata già
            //registrata dal misuratore
            HourlyMissingDays.RemoveSingleDay(DateTime.Now.Date);
            HourlyMissingDays2.RemoveSingleDay(DateTime.Now.Date);

            //Posso adesso popolare il dizionario
            //Se c'è il Serial Number 1, allora aggiungo gli oggetti GM3 per avanzare richieste al riguardo... così anche per gli altri casi
            if (!string.IsNullOrEmpty(Sn1) && DailyMissingDays.CountDays > 0)
                DataRequestHelper.AddMissingValues(Gm3ObjectId.Tot1, DailyMissingDays);

            if (!string.IsNullOrEmpty(Sn1) && HourlyMissingDays.CountDays > 0)
                DataRequestHelper.AddMissingValues(Gm3ObjectId.dV1, HourlyMissingDays);

            if (!string.IsNullOrEmpty(Sn2) && DailyMissingDays2.CountDays > 0)
                DataRequestHelper.AddMissingValues(Gm3ObjectId.Tot2, DailyMissingDays2);

            if (!string.IsNullOrEmpty(Sn2) && HourlyMissingDays2.CountDays > 0)
                DataRequestHelper.AddMissingValues(Gm3ObjectId.dV2, HourlyMissingDays2);

            if (!string.IsNullOrEmpty(Sn1) && PeriodMissingDays.CountDays > 0)
                DataRequestHelper.AddMissingValues(Gm3ObjectId.TotBilling1, PeriodMissingDays);

            if (!string.IsNullOrEmpty(Sn2) && PeriodMissingDays2.CountDays > 0)
                DataRequestHelper.AddMissingValues(Gm3ObjectId.TotBilling2, PeriodMissingDays2);
        }

        private OutType GetAssociatedOutType(Gm3ObjectId obj)
        {
            switch (obj)
            {
                case Gm3ObjectId.Tot1:
                case Gm3ObjectId.Tot2:
                case Gm3ObjectId.Tot_Vb:
                    return OutType.Tot_Vb_g;
                case Gm3ObjectId.Tot_Vm:
                    return OutType.Tot_Vm_g;
                case Gm3ObjectId.Tot_Vme:
                    return OutType.Tot_Vme_g;
                case Gm3ObjectId.dV1:
                case Gm3ObjectId.dV2:
                case Gm3ObjectId.Qb:
                    return OutType.Qb_h;
                case Gm3ObjectId.Qm:
                    return OutType.Qm_1h;
                case Gm3ObjectId.T:
                    return OutType.T_h;
                case Gm3ObjectId.P1:
                    return OutType.P_h;
                case Gm3ObjectId.TotBilling1:
                case Gm3ObjectId.TotBilling2:
                    return OutType.Tot_Vb_pf;
                default:
                    return OutType.None;
            }
        }

        private byte GetHowManySamples(Gm3ObjectId? requestedObj)
        {
            switch (requestedObj)
            {
                case Gm3ObjectId.Tot1:
                case Gm3ObjectId.Tot2:
                case Gm3ObjectId.TotBilling1:
                case Gm3ObjectId.TotBilling2:
                case Gm3ObjectId.Tot_Vb:
                case Gm3ObjectId.Tot_Vm:
                case Gm3ObjectId.Tot_Vme:
                case Gm3ObjectId.Tot_Vbe:
                    return 1;
                case Gm3ObjectId.dV1:
                case Gm3ObjectId.dV2:
                case Gm3ObjectId.Qb:
                case Gm3ObjectId.Qm:
                case Gm3ObjectId.T:
                case Gm3ObjectId.P1:
                    return 24;//Oppure di più: dipende se siamo nei giorni di cambio ora. Oppure sono 23....
                default:
                    return 0;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gm3Frame"></param>
        /// <param name="timestamp"></param>
        /// <returns>L'indice estratto, oppure null se l'indice non è disponibile nel device o c'è un errore nell'estrazione</returns>
        private uint? GetSampleIndex(byte[] gm3Frame, DateTime timestamp)
        {
            int Index = 7;

            //Se risponde con 0x7F, allora il dato non è disponibile
            if (gm3Frame[Index] == (byte)Gm3MessageType.ModificationRefused)
            {
                LoggerManager.Error($"ID {IDTLT} - Cannot extract index of the required data for {timestamp}: Sample not avaiable");
                return null;
            }

            //Altrimenti c'è la data del campione disponibile (su 5 byte) e l'indice del campione nell'apparato (su 4 byte)
            Index++;

            try
            {
                DateTime SampleDateTime = GetSampleDateTime(gm3Frame, ref Index);
                if (SampleDateTime == timestamp)
                {
                    uint SampleIndex = BitConverter.ToUInt32(gm3Frame, Index);
                    return SampleIndex;
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                LoggerManager.Error($"ID {IDTLT} - Cannot extract index of the required data for {timestamp}: {e}");
                return null;
            }
        }

        private (DateTime dtBeginCollection, DateTime dtEndCollection) ComputeBlockRequestDates(DataHelper.Period period)
        {
            DateTime todayConventional = DateTime.Now;
            //todayConventional = gm3DataManager.BaseTime.ConventionalNow.Date;

            //Begin Time
            DateTime dtBeginCollection = todayConventional.AddDays(-70);              //Questo è legato alle TraceMeasures che vanno indietro nel DB per 72 giorni
            if (dtBeginCollection < anagrafica.DTI.Date)
            {
                dtBeginCollection = anagrafica.DTI.Date;                //In questo caso il primo giorno da chiedere è quello della DTI. TRASCURO L'ORA DI ATTIVAZIONE!
            }
            //End Time
            DateTime dtEndCollection = todayConventional;
            if (period < DataHelper.Period.Day && DateTime.Now.Hour < anagrafica.OFGC)
            {
                dtEndCollection -= TimeSpan.FromDays(1);                //Oggi non è completo e non devo chiedere i dati di un giorno non ancora completato
            }
            return (dtBeginCollection, dtEndCollection);
        }

        /// <summary>
        /// Estrae un DateTime dai byte del frame GM3. Index avanza di 5
        /// </summary>
        /// <param name="gm3Frame">Frame GM3</param>
        /// <param name="index">Indice del byte da cui partire nel frame</param>
        /// <returns>Il DateTime del Sample, DateTime.MinValue se la data non è corretta</returns>
        private DateTime GetSampleDateTime(byte[] gm3Frame, ref int index)
        {
            int Year, Month, Day, Hour, Minute;
            try
            {
                Minute = gm3Frame[index++];
                Hour = gm3Frame[index++];
                Day = gm3Frame[index++];
                Month = gm3Frame[index++];
                Year = gm3Frame[index++];
                Year += 2000;

                return new DateTime(Year, Month, Day, Hour, Minute, 0);
            }
            catch (Exception e)
            {
                LoggerManager.Error($"Error creating Event Timestamp: {e}");
                return DateTime.MinValue;
            }
        }


        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.Qb_h:
                    return 1;
                case OutType.T_h:
                    return 2;
                case OutType.P_h:
                    return 3;
                case OutType.Tot_Vb_pf:
                    return 4;
                case OutType.Tot_Vm_g:
                    return 5;
                case OutType.Tot_Vme_g:
                    return 6;
                default:
                    return -1;
            }
        }


        #endregion Richieste dati storici

        #endregion Metodi di aiuto alla esecuzione delle fasi


        /// <summary>
        /// Stabilisce se una sessione è conclusa
        /// </summary>
        /// <returns>True se la fase è 'Finished', false altrimenti</returns>
        public override bool HasComeToEnd()
        {
            return phase == UDPStrategyPhase.Finished;
        }

        public override void PostProcess(IStrategyResult sr)
        {
            //Gestione dei comandi: vengono spostati nelle liste corrette. La remove session si preoccupa di eliminarli da Redis
            availableCommands?.SetResult(sr.CommandResults);

            //Check delle anagrafiche dei meter associati
            List<string> AssociatedPDRs = sr.InnerResultsAdapter.Keys.ToList();

            IPdrInfoSource pdrInfoSource = SacApplication.Current.GetLimitedPdrInfoSource();

            foreach (string PDR in AssociatedPDRs)
            {
                IdentifyData Temp = new IdentifyData(PDR);
                if (!pdrInfoSource.GetRegistryByIDTLT(Temp, out StrategyRegistryEnhanced _))
                {
                    sr.InnerResultsAdapter.Remove(PDR);
                    LoggerManager.Warn($"ID {IDTLT} - Removing InnerResult for associated PDR:{PDR}. Device is unknown.");
                }
            }
        }

        /// <summary>
        /// Inizializza la fase della strategia
        /// </summary>
        public override void ReadyToStart()
        {
            phase = UDPStrategyPhase.BeforePush;
        }

        public override void SessionTimeoutExpired(IStrategyResult sr)
        {
            //throw new System.NotImplementedException();
        }

        public override void Terminate()
        {
            throw new NotImplementedException();
        }


        #region Comandi

        private void EncodeCommands(IStrategyResult sr)
        {
            if (availableCommands?.News is null)
                return;

            if (!CmdManager.SetDpTableIndexFromDevType(gm3DataManager.PlumDeviceType))
            {
                LoggerManager.Error($"ID {IDTLT} - DP Table Indexer is not known: cannot encode commands for this type of device");
                return;
            }

            //Imposto il flag che specifica se si tratta di un addOn o meno: serve per alcuni comandi
            CmdManager.IsAddOn = IsAddOnMeter();

            List<Gm3Command> tmp = new List<Gm3Command>();
            foreach (StrategyCommand cmd in availableCommands.News)
            {
                List<Gm3Command> Encoded = CmdManager.Encode(cmd);
                //Serve ad evitare una eccezione nel caso in cui la Encode abbia ritornato null
                if (!Encoded.IsNullOrEmpty())
                {
                    foreach (Gm3Command c in Encoded)
                        c.Ticket = cmd.Ticket;
                    tmp.AddRange(Encoded);
                }
                else
                {
                    LoggerManager.Warn($"ID {IDTLT} - Command {cmd.Ticket} not encoded. Setting it directly to {StatoComando.Ko}. {CmdManager.ErrorMessage}");
                    sr.CommandResults.Add(new MeterCommandResult()
                    {
                        Ticket = cmd.Ticket,
                        FailureRson = CmdManager.ErrorMessage,
                        DataExe = gm3DataManager.TimeZoneHelper.ConvertLocalToDeviceTime(DateTime.Now),
                        Esito = StatoComando.Ko
                    });
                }
            }
            Gm3CommandsToSend = tmp.ToArray();
        }


        #region Gestione delle risposte dei comandi

        private TransactionResponse ParseTransactionResponse(byte[] gm3Frame)
        {
            ushort TransactionID = BitConverter.ToUInt16(gm3Frame, 8);
            byte Esito = gm3Frame[10];

            return new TransactionResponse { ID = TransactionID, Status = (TransactionStatus)Esito };
        }

        private struct TransactionResponse
        {
            public ushort ID;
            public TransactionStatus Status;
        }

        private enum TransactionStatus
        {
            ModificationAccepted = 0xE5,
            AuthorizationError = 0x7D,
            ModificationFailed = 0x7F,
        }

        #endregion Gestione delle risposte dei comandi


        #endregion Comandi
    }

    public class Gm3ClockHandler : ClockHandler
    {
        public bool SetClockRequired { get; private set; } = false;
        public Gm3ClockHandler(Gm3Strategy gm3Strategy) : base(gm3Strategy)
        {
        }

        public override bool ReadClockSyncroInfo(out TimeSpan TimeDifference, out TimeSpan NetLag, out ClockValue cv)
        {
            throw new NotImplementedException();
        }

        protected override bool SetClock(TimeSpan NetLag, TimeSpan tsDifference)
        {
            //Alzo un flag nel ClockHamdler che indicherà alla strategia
            //se deve mandare la richiesta di set clock o no
            SetClockRequired = true;
            return true;
        }
    }

    public class Gm3CommandsFromMDM : CommandsFromMDM<Gm3Command>
    {
        private readonly StrategyRegistryEnhanced anagrafica;

        private PlumDeviceType DeviceType { get; set; }

        public DpTableIndex TableIndexer { get; private set; }

        /// <summary>
        /// Definisce se il meter è un AddOn o meno. Serve pe rl'implementazione differente di alcuni comandi
        /// </summary>
        public bool IsAddOn { get; internal set; }

        public Gm3CommandsFromMDM(StrategyRegistryEnhanced anagrafica)
        {
            this.anagrafica = anagrafica;
        }

        public bool SetDpTableIndexFromDevType(PlumDeviceType plumDeviceType)
        {
            switch (plumDeviceType)
            {
                case PlumDeviceType.MacR6_IoT:
                    TableIndexer = new MacR6IoTDpTableIndex();
                    break;

                case PlumDeviceType.MacR6_Z0:
                    TableIndexer = new MacR6IoTDpTableIndex();
                    break;

                case PlumDeviceType.MacBat5:
                case PlumDeviceType.MacBat5_3653:
                    TableIndexer = new MacBat5_3653_DpTableIndex();
                    break;

                default:
                    TableIndexer = null;
                    return false;
            }
            return true;
        }

        //************************************************************************

        protected override List<Gm3Command> Encode(MdmCommand CommandCode, string value)
        {
            //Si setta di default il messaggio di errore. Viene cambiato in casi specifici o in
            //occasione di una eccezione nel parsing
            ErrorMessage = $"Command '{CommandCode}' is not used by this type of device";

            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.RIFTEL10:
                        if (!CommonCommandsDecoder.CheckRiftel(anagrafica.IDTLT, sValues))
                            return null;

                        RiftelParameters riftelParams = CommonCommandsDecoder.GetRiftelParams(anagrafica.IDTLT, CommandCode, sValues);
                        return Command_RifTel10(riftelParams);

                    case MdmCommand.GPRSAPN:    //string APN; string USN; string PWD
                        if (!CommonCommandsDecoder.CheckRiftel(anagrafica.IDTLT, sValues))
                            return null;

                        return CommandAPN(sValues);

                    case MdmCommand.OFG:    //si chiama il base, con l'override del metodo
                        return base.Encode(CommandCode, value);

                    case MdmCommand.AUTOCONNECT:
                        //return CommandGm3ScheduleSingleCommands(value);
                        if (CanSetSchedule())
                            return CommandGm3Schedule(value);
                        else
                        {
                            ErrorMessage = $"Cannot set schedule on Device Type {DeviceType} (COST = {anagrafica.COST})";
                            return null;
                        }

                    case MdmCommand.PDR:
                        if (sValues.Length != 1)
                            return null;
                        return CommandPDR(sValues[0]);

                    case MdmCommand.ASSOCIATED_PDR:
                        if (sValues.Length != 2)
                            return null;
                        if (IsAddOn)
                            return CommandAssociatedPDR(sValues[0], sValues[1]);
                        else
                        {
                            ErrorMessage = $"Command {MdmCommand.ASSOCIATED_PDR} not available for NON ADD-ON devices";
                            return null;
                        }

                    default:
                        return null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex.Message}";
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - {ErrorMessage}");
                return null;
            }
        }

        private bool CanSetSchedule()
        {
            switch (DeviceType)
            {
                case PlumDeviceType.MacBat5:
                case PlumDeviceType.MacBat5_3653:
                    return false;
                default:
                    return true;
            }
        }

        private List<Gm3Command> CommandAssociatedPDR(string serialNumber1, string serialNumber2)
        {
            /*
                Value del comando: "NEW_PDR_001;NEW_PDR_002" -> Set di entrambi i numeri seriali dei meter associati all'add-on
                Value del comando: "NEW_PDR_001;" -> Set del primo numero seriale
                Value del comando: ";NEW_PDR_002" -> Set del secondo numero seriale
             */

            if (string.IsNullOrEmpty(serialNumber1) && string.IsNullOrEmpty(serialNumber2))
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - New Serial Number are both empty. Cannot execute command");
                return null;
            }

            List<Gm3Command> RetVal = new List<Gm3Command>();
            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { }
            };

            if (!string.IsNullOrEmpty(serialNumber1))
            {
                //Devo settarlo: prelevo indice, codifico in stringa e lo aggiungo ai parametri
                //L'Array.Copy è necessario perchè si deve aggiungere uno 00 in fondo alla stringa, secondo protocollo GM3
                ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.SerialNumber1);
                byte[] SerialNumber1Arr = StringByteHelper.EncodeUTF8WithTerminator(serialNumber1, 0x00);
                ParameterDescriptor Param = new ParameterDescriptor(Index, SerialNumber1Arr);
                Command.parameterDescriptors.Add(Param);
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Setting SerialNumber of GasMeter 1 to {serialNumber1}");
            }

            if (!string.IsNullOrEmpty(serialNumber2))
            {
                //Devo settarlo: prelevo indice, codifico in stringa e lo aggiungo ai parametri
                //Nota: in alcuni dispositivi potrebbe non essere presente il secondo seriale, quindi si effettua prima un controllo
                //sull'indice ricavato
                ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.SerialNumber2);
                if (Index >= 0)
                {
                    //L'Array.Copy è necessario perchè si deve aggiungere uno 00 in fondo alla stringa, secondo protocollo GM3
                    byte[] SerialNumber2Arr = StringByteHelper.EncodeUTF8WithTerminator(serialNumber2, 0x00);
                    ParameterDescriptor Param2 = new ParameterDescriptor(Index, SerialNumber2Arr);
                    Command.parameterDescriptors.Add(Param2);
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Setting SerialNumber of GasMeter 2 to {serialNumber2}");
                }
                else
                    LoggerManager.Error($"ID {anagrafica.IDTLT} - This add-on device not support the second associated Gas Meter");
            }

            RetVal.Add(Command);
            return RetVal;
        }

        private List<Gm3Command> CommandPDR(string newPDR)
        {
            List<Gm3Command> RetVal = new List<Gm3Command>();

            ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.PDR);

            //Si deve decidere come trasformare il PDR
            //Per EwebTel vale come convenzione: il meter ci manda un esadecimale (0xEA670B3C), noi lo swappiamo e trasformiamo in decimale (1007380458)
            //Di conseguenza, qui dovremo fare l'opposto, trasformando da stringa a decimale

            if (!UInt32.TryParse(newPDR, out UInt32 DecimalPDR))
            {
                throw new ArgumentException($"Specified PDR {newPDR} is not correct for the device");
            }

            ParameterDescriptor Param = new ParameterDescriptor(Index, BitConverter.GetBytes(DecimalPDR));
            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { Param }
            };

            RetVal.Add(Command);
            return RetVal;
        }


        private List<Gm3Command> CommandGm3Schedule(string value)
        {
            /*
                SCHEDULE WILDCARD
                    Report Day(Week):
                        - 0x7F tutti i giorni della settimana
                    Report Day(Month):
                        - 0xFFFFFFFF tutti i giorni della settimana

                HOUR BITMASK IN GM3:
                    Le ore in cui il dispositivo deve chiamare, sono delle maschere a bit:
                    la maschera 0x00014500 - 0b00000000 00000001 01000101 00000000 indica che il meter chiama alle ore 8,10,14,16
            */
            uint[] HourBitMask = new uint[24]
            {
                0b00000000000000000000000000000001, //00
                0b00000000000000000000000000000010, //01
                0b00000000000000000000000000000100, //02
                0b00000000000000000000000000001000, //03
                0b00000000000000000000000000010000, //04
                0b00000000000000000000000000100000, //05
                0b00000000000000000000000001000000, //06
                0b00000000000000000000000010000000, //07
                0b00000000000000000000000100000000, //08
                0b00000000000000000000001000000000, //09
                0b00000000000000000000010000000000, //10
                0b00000000000000000000100000000000, //11
                0b00000000000000000001000000000000, //12
                0b00000000000000000010000000000000, //13
                0b00000000000000000100000000000000, //14
                0b00000000000000001000000000000000, //15
                0b00000000000000010000000000000000, //16
                0b00000000000000100000000000000000, //17
                0b00000000000001000000000000000000, //18
                0b00000000000010000000000000000000, //19
                0b00000000000100000000000000000000, //20
                0b00000000001000000000000000000000, //21
                0b00000000010000000000000000000000, //22
                0b00000000100000000000000000000000, //23
            };

            CallingWindow[] Windows = CommonCommandsDecoder.ExtractCallingWindowArray(value);

            byte DayInWeek = Windows[0].start_weekDay;
            if (DayInWeek == 0xFF)
                DayInWeek = 0x7F;   //la wildcard per Gm3 sembra essere questa

            uint DayInMonth = Windows[0].start_day;
            if (DayInMonth == 0xFF)
                DayInMonth = 0xFFFFFFFF; //la wildcard per Gm3 sembra essere questa

            byte Minutes = Windows[0].start_minute;
            uint ReportHoursBits = 0;
            foreach (CallingWindow Cw in Windows)
                ReportHoursBits |= HourBitMask[Cw.start_hour];

            List<Gm3Command> RetVal = new List<Gm3Command>();
            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { }
            };

            //Prelevo i vari indici: ore della giornata
            ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportHour);
            ParameterDescriptor Param = new ParameterDescriptor(Index, BitConverter.GetBytes(ReportHoursBits));
            Command.parameterDescriptors.Add(Param);

            //Giorno della settimana
            Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportDayWeek);
            if (Index >= 0)
            {
                ParameterDescriptor Param2 = new ParameterDescriptor(Index, new byte[] { DayInWeek });
                Command.parameterDescriptors.Add(Param2);
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Cannot set ReportDayWeek for this device. Object is not present in the DP Table");
            }

            //TODO: In attesa di conoscele le wildflag di questo protocollo
            //DEBUG: PER ADESSO NON SI SCRIVE QUESTO PARAMETRO
            //Giorno del mese
            ////Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportDayMonth);
            ////ParameterDescriptor Param3 = new ParameterDescriptor(Index, BitConverter.GetBytes(DayInMonth));
            ////Command.parameterDescriptors.Add(Param3);

            //Minuti dopo l'ora 
            Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportDelay);
            ParameterDescriptor Param4 = new ParameterDescriptor(Index, new byte[] { Minutes });
            Command.parameterDescriptors.Add(Param4);

            LoggerManager.Info($"ID {anagrafica.IDTLT} - Setting {Windows.Length} new window for call with HoursBitMask:0b{Convert.ToString(ReportHoursBits, 2)}, MinutesPastHours:{Minutes}, DayOfWeek:0x{DayInWeek:X2}, DayOfMonth:0x{DayInMonth:X4}");

            //Ritorno la lista di comandi
            RetVal.Add(Command);
            return RetVal;
        }


        private List<Gm3Command> CommandGm3ScheduleSingleCommands(string value)
        {
            /*
                SCHEDULE WILDCARD
                    Report Day(Week):
                        - 0x7F tutti i giorni della settimana
                    Report Day(Month):
                        - 0xFFFFFFFF tutti i giorni della settimana

                HOUR BITMASK IN GM3:
                    Le ore in cui il dispositivo deve chiamare, sono delle maschere a bit:
                    la maschera 0x00014500 - 0b00000000 00000001 01000101 00000000 indica che il meter chiama alle ore 8,10,14,16
            */
            uint[] HourBitMask = new uint[24]
            {
            0b00000000000000000000000000000000, //00
            0b00000000000000000000000000000001, //01
            0b00000000000000000000000000000010, //02
            0b00000000000000000000000000000100, //03
            0b00000000000000000000000000001000, //04
            0b00000000000000000000000000010000, //05
            0b00000000000000000000000000100000, //06
            0b00000000000000000000000001000000, //07
            0b00000000000000000000000010000000, //08
            0b00000000000000000000000100000000, //
            0b00000000000000000000001000000000, //10
            0b00000000000000000000010000000000,
            0b00000000000000000000100000000000, //12
            0b00000000000000000001000000000000,
            0b00000000000000000010000000000000, //14
            0b00000000000000000100000000000000,
            0b00000000000000001000000000000000, //16
            0b00000000000000010000000000000000,
            0b00000000000000100000000000000000, //18
            0b00000000000001000000000000000000,
            0b00000000000010000000000000000000, //20
            0b00000000000100000000000000000000,
            0b00000000001000000000000000000000, //22
            0b00000000010000000000000000000000, //23
            };

            CallingWindow[] Windows = CommonCommandsDecoder.ExtractCallingWindowArray(value);

            byte DayInWeek = Windows[0].start_weekDay;
            if (DayInWeek == 0xFF)
                DayInWeek = 0x7F;   //la wildcard per Gm3 sembra essere questa

            uint DayInMonth = Windows[0].start_day;
            if (DayInMonth == 0xFF)
                DayInMonth = 0xFFFFFFFF; //la wildcard per Gm3 sembra essere questa

            byte Minutes = Windows[0].start_minute;
            uint ReportHoursBits = 0;
            foreach (CallingWindow Cw in Windows)
                ReportHoursBits |= HourBitMask[Cw.start_hour];

            List<Gm3Command> RetVal = new List<Gm3Command>();
            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { }
            };

            //Prelevo i vari indici: ore della giornata
            ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportHour);
            ParameterDescriptor Param = new ParameterDescriptor(Index, BitConverter.GetBytes(ReportHoursBits));
            Command.parameterDescriptors.Add(Param);
            RetVal.Add(Command);

            //Giorno della settimana
            Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportDayWeek);
            if (Index >= 0)
            {
                ParameterDescriptor Param2 = new ParameterDescriptor(Index, new byte[] { DayInWeek });
                //Command.parameterDescriptors.Add(Param2);
                Gm3Command Command2 = new Gm3Command();
                Command2.parameterDescriptors = new List<ParameterDescriptor>() { Param2 };
                RetVal.Add(Command2);
            }
            else
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Cannot set ReportDayWeek for this device. Object is not present in the DP Table");
            }

            //Giorno del mese
            Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportDayMonth);
            ParameterDescriptor Param3 = new ParameterDescriptor(Index, BitConverter.GetBytes(DayInMonth));
            //Command.parameterDescriptors.Add(Param3);
            Gm3Command Command3 = new Gm3Command();
            Command3.parameterDescriptors = new List<ParameterDescriptor>() { Param3 };
            RetVal.Add(Command3);

            //Minuti dopo l'ora 
            Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ReportDelay);
            ParameterDescriptor Param4 = new ParameterDescriptor(Index, new byte[] { Minutes });
            //Command.parameterDescriptors.Add(Param4);
            Gm3Command Command4 = new Gm3Command();
            Command4.parameterDescriptors = new List<ParameterDescriptor>() { Param4 };
            RetVal.Add(Command4);

            LoggerManager.Info($"ID {anagrafica.IDTLT} - Setting {Windows.Length} new window for call with HoursBitMask:0b{Convert.ToString(ReportHoursBits, 2)}, MinutesPastHours:{Minutes}, DayOfWeek:0x{DayInWeek:X2}, DayOfMonth:0x{DayInMonth:X4}");

            //Ritorno la lista di comandi
            //RetVal.Add(Command);
            return RetVal;
        }

        protected override List<Gm3Command> Command_OFG(byte oraFineGiornoGas)
        {
            List<Gm3Command> RetVal = new List<Gm3Command>();

            ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.OFG);
            ParameterDescriptor Param = new ParameterDescriptor(Index, new byte[] { oraFineGiornoGas });
            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { Param }
            };

            RetVal.Add(Command);
            return RetVal;
        }

        private List<Gm3Command> CommandAPN(string[] sValues)
        {
            //"Key": "GPRSAPN",
            //"Value": "nbiot.tids.tim.it;username;password"

            if (string.IsNullOrEmpty(sValues[0]))
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Missing APN value for command");
                return null;
            }

            //Da pagina 12 del MacR6-Iot UserManual: Parameter can contain 40 characters
            if (sValues[0].Length > 40)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - APN length is more than limit for device (40)");
                return null;
            }

            List<Gm3Command> RetVal = new List<Gm3Command>();

            //Codifica dell'APN come stringa (con terminatore 0x00)
            byte[] NewApnToSet = StringByteHelper.EncodeUTF8WithTerminator(sValues[0], 0x00);
            ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.Apn);
            ParameterDescriptor Param = new ParameterDescriptor(Index, NewApnToSet);

            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { Param }
            };

            //Se l'username non è vuoto, oppure non è nella DP Table (alcuni dispositivi non lo hanno) avviso che non verrà settato: non sappiamo in quale riga della DP table metterlo
            ushort IndexU = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ApnUserName);
            if (!string.IsNullOrEmpty(sValues[1]) || IndexU < 0)
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Username = '{sValues[1]}' will not be set. Unknown DP Table entry for the username.");
            else
            {
                //Codifica dello username come stringa (con terminatore 0x00)
                byte[] NewApnUser = StringByteHelper.EncodeUTF8WithTerminator(sValues[1], 0x00);
                ParameterDescriptor ParamUser = new ParameterDescriptor(IndexU, NewApnUser);
                Command.parameterDescriptors.Add(ParamUser);
            }

            //Se la password è vuota, oppure non è nella DP Table (alcuni dispositivi non lo hanno) avviso che non verrà settata: non sappiamo in quale riga della DP table metterlo
            ushort IndexP = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.ApnPassword);
            if (!string.IsNullOrEmpty(sValues[2]) || IndexU < 0)
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Password = '{sValues[1]}' will not be set. Unknown DP Table entry for the password.");
            else
            {
                //Codifica della password come stringa (con terminatore 0x00)
                byte[] NewPswdToSet = StringByteHelper.EncodeUTF8WithTerminator(sValues[2], 0x00);
                ParameterDescriptor ParamPswd = new ParameterDescriptor(IndexP, NewPswdToSet);
                Command.parameterDescriptors.Add(ParamPswd);
            }

            RetVal.Add(Command);
            return RetVal;
        }

        protected List<Gm3Command> Command_RifTel10(RiftelParameters riftelParams)
        {
            List<Gm3Command> RetVal = new List<Gm3Command>();

            byte[] NewValueToSet = StringByteHelper.EncodeUTF8WithTerminator($"{riftelParams.ipAddress}:{riftelParams.port}", 0x00);
            ushort Index = (ushort)TableIndexer.GetTableIndexFor(Gm3ObjectId.SacReference);
            ParameterDescriptor Param = new ParameterDescriptor(Index, NewValueToSet);

            Gm3Command Command = new Gm3Command()
            {
                parameterDescriptors = new List<ParameterDescriptor> { Param }
            };
            RetVal.Add(Command);
            return RetVal;
        }
    }


    public class Gm3Command : BaseCommandFromMDM
    {
        public Guid Ticket { get; set; }
        public StatoComando Esito { get; set; } = StatoComando.Waiting;

        //Elenco dei parametri da modificare 
        public List<ParameterDescriptor> parameterDescriptors { get; set; }
    }






    #region Helper per richieste dei dati storici

    /// <summary>
    /// Classe per facilitare il processo di richiesta di dati storici ai dispositivi PLUM
    /// </summary>
    public class Gm3HelperForDataRequest
    {
        private readonly int OFG;
        private Dictionary<Gm3ObjectId, DaysIntervalsCollection> HelperForDataRequest;

        /// <summary>
        /// Funziona da cache per le coppie Data/Indice all'interno del dispositivo. Per evitare di chiedere più volte l'indice per la stassa data.
        /// </summary>
        private Dictionary<DateTime, uint> CacheForIndex;

        public Gm3HelperForDataRequest(int ofg = 6)
        {
            HelperForDataRequest = new Dictionary<Gm3ObjectId, DaysIntervalsCollection>();
            CacheForIndex = new Dictionary<DateTime, uint>();
            OFG = ofg;
        }

        /// <summary>
        /// Aggiunge un intervallo di giorni all'elenco, associandolo al tipo di dato per il quale mancano dati.
        /// </summary>
        /// <param name="obj">Oggeto del quale mancano i dati</param>
        /// <param name="missingIntervals">Intervalli dei giorni mancanti</param>
        internal void AddMissingValues(Gm3ObjectId obj, DaysIntervalsCollection missingIntervals)
        {
            HelperForDataRequest.Add(obj, missingIntervals);
        }

        /// <summary>
        /// Calcola il primo giorno mancante e il tipo di dato da chiedere
        /// </summary>
        /// <returns>Una tupla contenente Oggetto da chiedere, Data da chiedere, aggiornata all'OFG</returns>
        internal (Gm3ObjectId?, DateTime?) GetFirstDayToAsk()
        {
            foreach (KeyValuePair<Gm3ObjectId, DaysIntervalsCollection> item in HelperForDataRequest)
            {
                //prendo il primo intervallo di giorni mancanti: gestiremo un intervallo alla volta
                DaysInterval FirstInterval = item.Value.GetFirstInterval();
                if (FirstInterval == null)
                    continue;
                DateTime FirstDay = FirstInterval.Start.AddHours(OFG);

                //Se si tratta di un oggetto per le curve, allora aggiungo 1h. Supponiamo che oggi sia il giorno 20 e debba chiedere 
                //La curva del 19. Chiederò quindi 24 campioni a partire dal 19 alle ore 07:00:00
                if (IsHourlyObject(item.Key))
                    FirstDay = FirstDay.AddHours(1);

                //Se invece è un dato di fatturazione, prendo l'estremo destro dell'intervallo e lo riporto al primo giorno del mese,
                //all'ora di fine giorno
                if (IsBillingObject(item.Key))
                    FirstDay = new DateTime(FirstInterval.End.Year, FirstInterval.End.Month, 1, OFG, 0, 0);

                return (item.Key, FirstDay);
            }

            //Se non ho fatto return, significa che non ci sono giorni da chiedere
            return (null, null);
        }

        /// <summary>
        /// Definisce se un oggetto GM3 rappresenta un oggetto relativo ai dati di fatturazione
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static bool IsBillingObject(Gm3ObjectId obj)
        {
            switch (obj)
            {
                case Gm3ObjectId.TotBilling1:
                case Gm3ObjectId.TotBilling2:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Definisce se un oggetto GM3 rappresenta un oggetto 'orario', ovvero campionato ad ogni ora.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static bool IsHourlyObject(Gm3ObjectId obj)
        {
            switch (obj)
            {
                case Gm3ObjectId.dV1:
                case Gm3ObjectId.dV2:
                case Gm3ObjectId.Qb:
                case Gm3ObjectId.Qm:
                case Gm3ObjectId.P1:
                case Gm3ObjectId.P2:
                case Gm3ObjectId.T:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Marca come già richiesto un determinato timestamp
        /// </summary>
        /// <param name="requestedObj">Oggetto per il quale è stato recuperato il giorno</param>
        /// <param name="retrievedDay">Giorno recuperato</param>
        internal void InsertRetrievedDay(Gm3ObjectId requestedObj, DateTime retrievedDay)
        {
            if (requestedObj == Gm3ObjectId.TotBilling1 || requestedObj == Gm3ObjectId.TotBilling2)
            {
                //Se sto inserendo nell'helper una misura di un billing, dopo svuoto tutto l'intervallo. 
                //In teoria una richiesta basta per tutto il mese. La TM verrà aggiornata di conseguenza
                HelperForDataRequest[requestedObj] = new DaysIntervalsCollection();
            }
            //Per gli altri oggetti rimuovo dalle richieste da fare un giorno soltanto
            HelperForDataRequest[requestedObj].RemoveSingleDay(retrievedDay.Date);
        }

        /// <summary>
        /// Aggiunge un SampleIndex all'elenco di quelli già conosciuti
        /// </summary>
        /// <param name="timestamp">Timestamp di riferimento</param>
        /// <param name="sampleIndex">Indice da aggiungere</param>
        internal void AddKnownSampleIndex(DateTime timestamp, uint sampleIndex)
        {
            CacheForIndex.Add(timestamp, sampleIndex);
        }

        /// <summary>
        /// Determina se il Sampleindex per un determinato Timestamp è già conosciuto o meno
        /// </summary>
        /// <param name="timestamp">timestamp di cui recuperare l'indice</param>
        /// <returns>L'indice se è già conosciuto, null altrimenti</returns>
        internal uint? HaveIndexFor(DateTime timestamp)
        {
            if (CacheForIndex.TryGetValue(timestamp, out uint SampleIndex))
                return SampleIndex;
            else
                return null;
        }

        /// <summary>
        /// Ricava l'oggetto GM3 da chiedere in base all'OutType specificato
        /// </summary>
        /// <param name="oType"></param>
        /// <returns></returns>
        internal static Gm3ObjectId GetObjectForOutType(OutType oType)
        {
            switch (oType)
            {
                case OutType.Qm_1h:
                    return Gm3ObjectId.Qm;
                case OutType.Qb_h:
                    return Gm3ObjectId.Qb;
                case OutType.Tot_Vm_g:
                    return Gm3ObjectId.Tot_Vm;
                case OutType.Tot_Vb_g:
                    return Gm3ObjectId.Tot_Vb;
                case OutType.Tot_Vme_g:
                    return Gm3ObjectId.Tot_Vme;
                case OutType.P_h:
                    return Gm3ObjectId.P1;
                case OutType.T_h:
                    return Gm3ObjectId.T;
                case OutType.Tot_Vb_pf:
                    return Gm3ObjectId.TotBilling1;
                default:
                    return Gm3ObjectId.Undefined;
            }
        }
    }

    #endregion Helper per richieste dei dati storici

}
