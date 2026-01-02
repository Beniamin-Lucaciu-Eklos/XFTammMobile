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
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspm1StrategyTnv : DlmsUnitsStrategyTnv, IPacketDecode
    {
        protected SecurityMaterial sm;

        private DlmsUniTspm1DataManagerTnv CustomDataManager { get { return (DlmsUniTspm1DataManagerTnv)BaseDataMan; } }

        protected double limit;

        protected TerranovaDlmsDecoder DlmsDecoder;

        public DlmsUniTspm1StrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica, null)
        {
            BaseDataMan = new DlmsUniTspm1DataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

            uint FrameCounter = (uint)(anagrafica.Parameters.parameters.FCON ?? 1);   //Per il Decoding non dovrebbe servire ma importante per eventuali richieste di comandi
            byte[] managementKey = StringByteHelper.StringToByteArray(anagrafica.Profile.KEY_MANAGEMENT);

            //Nel multipunto non c'è una Execute in cui viene scelto il tipo di associazione quindi la predisposizione del SecMat deve avvenire qui, nel costruttore
            //Con la gestione del wrapper, il security material non è più l'oggetto che decodifica i pacchetti, ma lo fa il decoder.
            //Per questo deve essere creato il decoder in seguito al setup del security material
            sm = BuildSecurityMaterial(managementKey, FrameCounter, anagrafica.IDTLT);
            DlmsDecoderParameters Params = CreateDlmsPreEstablishedDecoderParameters(anagrafica);
            DlmsDecoder = DlmsDecoderCreator.CreateDecoder(Params);

            GestoreClock.LimitToSkipSetClock.Upper = TimeSpan.FromHours(4); //Per GdM < G10 vedi UNI-TS 11291-6D-Ver7
            limit = 900;
            /* per limitare la response della CF15
             * 1 byte id CF + 1 byte lunghezza array + N bytes per ogni elemento dell'array
             * ogni elemento dell'array contiene 
             * 4 byte unix time + 1 byte ID event + 2 byte Counter + 2 byte User (minimo: È VARIABILE!!) + 4 byte TotVb + 2 byte Diagnostic = 15 bytes
             * 
             * 15 elementi => 15 * 15 + 2 = 227 bytes   (CON user -> 10 * 19 + 2 = 192)
             * 16 elementi => 16 * 15 + 2 = 242 bytes   (CON user -> 13 * 19 + 2 = 247)
             * 17 elementi => 17 * 15 + 2 = 257 bytes   (CON user -> 15 * 19 + 2 = 287)
             * quindi per rientrare in 240 bytes (limite wmbus 270 bytes) richiedo 
             * Per sicurezza limito a...
             * 10 ELEMENTI PER VOLTA
             */
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 10;
        }

        #region Metodi che usano il decoder

        //Questo è il metodo per creare i parametri del decoder
        protected DlmsDecoderParameters CreateDlmsPreEstablishedDecoderParameters(StrategyRegistryEnhanced anagrafica)
        {
            DlmsDecoderParameters parameters = new DlmsDecoderParameters();
            parameters.decoderType = DecoderType.Standard;
            parameters.securityLevel = SecurityLevel.HighLevelSecurity;
            parameters.dlmsChannelParameters = new DlmsChannelParameters();
            parameters.dlmsChannelParameters.nuance = Tsm.Dlms.DlmsNuance.None;
            parameters.dlmsChannelParameters.securityMaterial = sm;
            parameters.TimeSelectorForItron = false;

            parameters.sendLocalSystemTitle = DlmsProtocolTnv.CheckIfSendLocalSystemTitle(anagrafica);

            return parameters;
        }

        public virtual DlmsReceivedData DecodeReceivedPacket(byte[] receivedPacket)
        {
            DlmsReceivedData dlmsReceivedData = DlmsDecoder.DecodeReceivedPacket(receivedPacket, IDTLT);
            //if (dlmsReceivedData != null)
            //    LoggerManager.Debug(dlmsReceivedData.ToString());
            return dlmsReceivedData;
        }

        #endregion Metodi che usano il decoder

        protected virtual SecurityMaterial BuildSecurityMaterial(byte[] managementKey, uint FrameCounter, string IDTLT)
        {
            return DlmsBaseProtocolTnv.BuildSecurityMaterial(managementKey, managementKey, FrameCounter, GetSacSysT, DlmsBaseProtocolTnv.GetSysT(IDTLT));
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException("Execute not available for " + anagrafica.IDTLT);
        }

        //Metodo richiesto da IPacketDecode
        public string Id { get { return anagrafica.IDTLT; } }
        public string KPDR { get { return anagrafica.KPDR; } }

        /// <summary>
        /// Verifica disponibilità strumeti di decifrazione
        /// </summary>
        protected virtual bool IsSecurityMaterialAvailable { get { return (sm != null); } }

        #region Requests

        /// <summary>
        /// Generazione di eventuali richiesta a seguito dei dati ricevuti
        /// </summary>
        /// <param name="Risultati">Dati ricevuti</param>
        /// <returns>Lista di richieste da inoltrare al dispositivo</returns>
        /// <remarks>Interfaccia IPacketDecode</remarks>
        public virtual List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive)
        {
            List<PreProtected_BaseRequest> Requests = new List<PreProtected_BaseRequest>();
            //Qui possono essere aggiunte le richieste di comandi da inoltrare al WritingService per l'inserimento nei DB di competenza

            //Gestione orologio: verifica solo l'ultima CF
            if (!DaysLimitationActive || !CalendarHelper.IsNearMonthBegin(DateTime.Today, 3, 5))
                Requests.AddRange(RequestsForShiftTime(Risultati));

            //Gestione Eventi: 
            Requests.AddRange(RequestsForMetrologicalEvents(Risultati, DaysLimitationActive && CalendarHelper.IsNearMonthBegin(DateTime.Today, 0, 6)));

            //Gestione DBase:

            //Gestione Snapshot: verificare CODEVE4 con l'ultima CFxx
            if (!FlagCF20SkipActive) //Chi ha il modulo per la 269 ha altri meccanismi per il recupero delle misure di fine mese
                Requests.AddRange(RequestsForSnapshot(Risultati));

            //Gestione Image Transfer:
            Requests.AddRange(RequestsForImageBlocks(Risultati));

            //Gestione lettura dati periodici (Vale solo per gli NBIOT, i 169 hanno un motorino nel SACService che controlla lo stato del PPUDP) 
            //Requests.AddRange(RequestsForPeriodicData(Risultati));


            return Requests;
        }

        #region Periodiche

        //public List<PreProtected_BaseRequest> RequestsForPeriodicData(IEnumerable<StrategyResult> srList)
        //{
        //    if (anagrafica.MCI == InboundCommunicationMode.NBIoT)
        //        return BuildRequestsForPeriodicData(srList);
        //    return new List<PreProtected_BaseRequest>(0);
        //}

        //protected List<PreProtected_BaseRequest> BuildRequestsForPeriodicData(IEnumerable<StrategyResult> srList)
        //{
        //    List<PreProtected_BaseRequest> result = new List<PreProtected_BaseRequest>();
        //    PeriodicUpdate periods = GetAskDataPeriods();
        //    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Periodic data to read: {periods}");

        //    if (periods.HasFlag(PeriodicUpdate.Informations))
        //    {
        //        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building command request for periodic Data (information)");
        //        result.AddRange(PacketsForMeterInformation());
        //        if (srList?.Any() == true)
        //            srList.First().ComunicInfo.informations = ComInfo.PeriodicDataRead.Done;   //per aggiornare la DTUPD sul DB
        //    }
        //
        //    if (periods.HasFlag(PeriodicUpdate.Parameters))
        //    {
        //        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building command request for periodic Parameters (configuration)");
        //        result.AddRange(PacketsForMeterConfigurationParameters(true));
        //        if (srList?.Any() == true)
        //            srList.First().ComunicInfo.parameters = ComInfo.PeriodicDataRead.Done;   //per aggiornare la DTUPP sul DB
        //    }
        //    return result;
        //}

        //protected List<PreProtected_BaseRequest> PacketsForMeterInformation()     //Override di questo metodo per personalizzare le periodiche
        //{
        //    List<PreProtected_BaseRequest> result = new List<PreProtected_BaseRequest>();
        //    result.Add(DataRequestsForMeterInformation("GsmDiagnostic"));
        //    result.Add(DataRequestsForMeterInformation("BatteryResidual"));
        //    return result;
        //}

        //private PreProtected_BaseRequest DataRequestsForMeterInformation(string param)
        //{
        //    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building request for param '{param}'");
        //    PreProtected_DataRequest dataRequest = new PreProtected_DataRequest()
        //    {
        //        IDTLT = anagrafica.IDTLT,
        //        TipoComando = TipoComando.Unsolicited,
        //        Ticket = Guid.NewGuid(),
        //        SubCommand = false,
        //        request = param
        //    };
        //    return dataRequest;
        //}

        //protected List<PreProtected_BaseRequest> PacketsForMeterConfigurationParameters(bool opzionale)     //Override di questo metodo per personalizzare le periodiche
        //{
        //    List<PreProtected_BaseRequest> result = new List<PreProtected_BaseRequest>();
        //    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building request for CF3");  //per verificare la versione firmware
        //    result.Add(new PreProtected_Get_CF()
        //    {
        //        IDTLT = anagrafica.IDTLT,
        //        TipoComando = TipoComando.Unsolicited,
        //        Ticket = Guid.NewGuid(),
        //        SubCommand = false,
        //        CfId = 3,
        //        IsOptional = opzionale
        //    });
        //    return result;
        //}

        #endregion

        public static double? TimeOffsetToSet(string idtlt, IEnumerable<IStrategyResult> Risultati, TimeSetConstraint clock, double limit)
        {
            IStrategyResult lastCF = Risultati.LastOrDefault(t => t.MeterInfo != null && t.MeterInfo.ClockDisplacement.HasValue);
            if (lastCF == null)
            {
                LoggerManager.Debug($"ID {idtlt} - PUSH from meter doesn't contain timestamp");
                return null;
            }

            if ((DateTime.Now - lastCF.CommunicationStartTime).Duration() > TimeSpan.FromDays(15))
            {
                LoggerManager.Info($"ID {idtlt} - GW timestamp not correct: {lastCF.CommunicationStartTime}");
                return null;
            }

            TimeSpan timeSpan = TimeSpan.FromSeconds(lastCF.MeterInfo.ClockDisplacement.Value);

            TimeSetConstraint.ClockSync SyncCheck = clock.CheckClock(timeSpan);
            if (SyncCheck == TimeSetConstraint.ClockSync.OutOfRange)
            {
                LoggerManager.Warn($"ID {idtlt} - Device clock is out of sync for {timeSpan}");
                if (!lastCF.DiagnosticInformation.Contains(MeterDiag.Disallineamento_clock))
                    lastCF.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
            }
            if (SyncCheck != TimeSetConstraint.ClockSync.Required)
                return null;

            double deltaSeconds = -lastCF.MeterInfo.ClockDisplacement.Value;
            LoggerManager.Debug($"ID {idtlt} - Clock is out of sync for {deltaSeconds} sec");
            //double limit = 900;
            if (Math.Abs(deltaSeconds) > limit)
            {
                deltaSeconds = limit * Math.Sign(deltaSeconds);
                LoggerManager.Debug($"ID {idtlt} - Shift time limited to {deltaSeconds} sec");
            }
            return deltaSeconds;
        }

        protected List<PreProtected_BaseRequest> RequestsForShiftTime(IEnumerable<IStrategyResult> Risultati)
        {
            double? deltaSeconds = TimeOffsetToSet(anagrafica.IDTLT, Risultati, GestoreClock.LimitToSkipSetClock, limit);
            List<PreProtected_BaseRequest> Result = new List<PreProtected_BaseRequest>();
            if (deltaSeconds.HasValue)
            {
                if (DeviceEnabledForShiftClockAdjust(deltaSeconds.Value))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building command request for SHIFT TIME: {deltaSeconds}s ({(int)(deltaSeconds / 60)}'{Math.Abs(deltaSeconds.Value % 60):00}\")");
                    PreProtected_ShiftTime SetClockPacket = new PreProtected_ShiftTime() { TipoComando = TipoComando.Unsolicited, IDTLT = anagrafica.IDTLT, ShiftDateTime = (short)deltaSeconds };
                    Result.Add(SetClockPacket);
                }
                else
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Device not enabled to receive a shift adjust of {deltaSeconds}s");
            }
            return Result;
        }

        protected virtual bool DeviceEnabledForShiftClockAdjust(double deltaSeconds)
        {
            return true;
        }

        protected List<PreProtected_BaseRequest> RequestsForMetrologicalEvents(IEnumerable<IStrategyResult> Risultati, bool LimitationActive)
        {
            // cerco l'ultima CF17 con metrologicalEventCounter diversa dall'ultima memorizzata
            IStrategyResult lastCF = Risultati.LastOrDefault(t => t.InternalInfo != null && t.InternalInfo.wNumberOfEventsInQueue != 0); //Ipotizzo che Risultati sia ordinato per timestamp crescente
            if (lastCF == null)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Last Metrological Events counter is unknown, skipping request");
                return new List<PreProtected_BaseRequest>();
            }

            uint lastKnown = codeves.GetLastKnown(LogSource.metrological);
            int tolerance = LimitationActive ? 1 : 0;
            PreProtected_Get_CF15 cf15 = SetupEventRequest(lastCF.InternalInfo.wNumberOfEventsInQueue, lastKnown, tolerance);
            if (cf15 == null)
                return new List<PreProtected_BaseRequest>();

            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Set command request for Metrological Events: {cf15.FromSelectiveAccess}-{cf15.ToSelectiveAccess}");
            return new List<PreProtected_BaseRequest> { cf15 };
        }

        // Testato con il Tool di Metersit, con questi indici vengono letti correttamente tutti gli eventi presenti nel misuratore
        // A causa della massima grandezza di una PDU non si possono chiedere più di 6 eventi alla volta
        protected virtual PreProtected_Get_CF15 SetupEventRequest(uint LastPresentEventInQueue, uint LastKnownEvent, int tolerance)
        {
            //ATTENZIONE: perdiamo il 'giro contatore'
            if (LastPresentEventInQueue > LastKnownEvent)
            {
                string logmsg = $"ID {anagrafica.IDTLT} - Missing events from {LastKnownEvent + 1} to {LastPresentEventInQueue}:";
                uint delta = LastPresentEventInQueue - LastKnownEvent;
                //Se non ci sono almeno 'tolerance' eventi da leggere non procedo con la lettura
                if (delta > tolerance)
                {
                    // Nota: nel selective access gli indici sono compresi quindi se chiedo gli eventi con indice da 2 a 7 ottengo 2,3,4,5,6,7 
                    uint Last = delta > 6 ? LastKnownEvent + 6 : LastPresentEventInQueue;
                    LoggerManager.Debug($"{logmsg} building request from {LastKnownEvent + 1} to {Last}");
                    return new PreProtected_Get_CF15()
                    {
                        TipoComando = TipoComando.Unsolicited,
                        FromSelectiveAccess = (UInt16)(LastKnownEvent + 1),
                        ToSelectiveAccess = (UInt16)Last,
                        IDTLT = anagrafica.IDTLT
                    };
                }
                LoggerManager.Debug($"{logmsg}: skipping request for tolerance of {tolerance}");
            }
            return null;
        }

        private List<PreProtected_BaseRequest> RequestsForSnapshot(IEnumerable<IStrategyResult> Risultati)
        {
            List<PreProtected_BaseRequest> Requests = new List<PreProtected_BaseRequest>();
            //Result con informazioni con la data più recente
            IEnumerable<IStrategyResult> cf_with_snapshot = Risultati.Where(t => t.InternalInfo != null && t.InternalInfo.wSnapshot.HasValue);
            if (cf_with_snapshot.Any())
            {
                IStrategyResult last_cf_with_snap = cf_with_snapshot.Aggregate((curMax, x) => x.CommunicationStartTime > curMax.CommunicationStartTime ? x : curMax);

                uint last_known_snapshot_id = codeves.GetLastKnown(LogSource.communication); // LastLoadedEvent[3];
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Ultimo Snapshot già acquisito o appena ricevuto={last_known_snapshot_id}, ultimo snapshot segnalato dal meter={last_cf_with_snap.InternalInfo.wSnapshot.Value}");

                if (RequestRequiredFor(last_known_snapshot_id, last_cf_with_snap.InternalInfo.wSnapshot.Value))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building command request for Snapshot: {last_cf_with_snap.InternalInfo.wSnapshot.Value}");
                    Requests.Add(new PreProtected_Get_CF() { IDTLT = anagrafica.IDTLT, CfId = CF_For_Billing, TipoComando = TipoComando.Unsolicited }); //TODO Simone Verificare il tipo comando
                }
            }
            return Requests;
        }

        protected virtual bool DeviceEnabledForBilling()
        {
            return true;
        }

        bool RequestRequiredFor(uint last_known, uint last_available)
        {
            if (last_known != last_available && DeviceEnabledForBilling())
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - CF{CF_For_Billing} required for snapshot collection");
                return true;
            }
            return false;
        }

        private List<PreProtected_BaseRequest> RequestsForImageBlocks(IEnumerable<IStrategyResult> Risultati)
        {
            List<PreProtected_BaseRequest> Requests = new List<PreProtected_BaseRequest>();

            IEnumerable<IStrategyResult> srbroadcast = Risultati.Where(t => t.InternalInfo.BroadcastTicket != Guid.Empty);
            if (!srbroadcast.Any())
                return Requests;
            string sTkt = srbroadcast.First().InternalInfo.BroadcastTicket.ToString(); //Un solo aggiornamento alla volta!!
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Requesting broadcast command for {sTkt}");
            //Basta sia presente una comunicazione che dice che ha finito per dichiarare completato il tasferimento
            if (srbroadcast.Any(t => t.InternalInfo.MissingImageBlocks != null && t.InternalInfo.MissingImageBlocks.Length == 0 && t.InternalInfo.ImageTransferCompleted))
            {
                //Richiesta CF3 per verificare l'eventuale VF aggiornata
                Requests.Add(new PreProtected_Get_CF()
                {
                    IDTLT = anagrafica.IDTLT,
                    CfId = 3,
                    TipoComando = TipoComando.Unsolicited,
                    SubCommand = false,
                    //SubCommandSpecified = true,
                    Ticket = Guid.NewGuid()
                });
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building command request image transfer conclusion: CF3");
            }
            else  //Altrimenti si prosegue
            {
                int[] missing_blocks = null;
                if (srbroadcast.Any(t => t.InternalInfo.MissingImageBlocks != null))
                {
                    //Solo un risultato dovrebbe avere l'elenco di BLOCCHI mancanti, ma prevedo il caso anomalo e procedo alla fusione (con distinct) delle varie liste riportate
                    missing_blocks = srbroadcast.Where(t => t.InternalInfo.MissingImageBlocks != null).SelectMany(t => t.InternalInfo.MissingImageBlocks).Distinct().ToArray();
                }

                if (missing_blocks != null && missing_blocks.Length > 0 && anagrafica.MCI != InboundCommunicationMode.NBIoT)
                {
                    PreProtected_FWImageBlock x = new PreProtected_FWImageBlock();
                    //È compito del WEBService individuare il FW e prendere i pezzi rilevanti
                    x.IDTLT = anagrafica.IDTLT;
                    x.TipoComando = TipoComando.Broadcast;
                    x.MissingBlocks = missing_blocks;
                    x.SubCommand = true;
                    //x.SubCommandSpecified = true;
                    x.Ticket = new Guid(sTkt);
                    Requests.Add(x);
                }

                if (anagrafica.MCI != InboundCommunicationMode.NBIoT)
                    //Preparazione comando di richiesta CF13 per il MP
                    Requests.Add(new PreProtected_Get_CF()
                    {
                        IDTLT = anagrafica.IDTLT,
                        CfId = 13,
                        TipoComando = TipoComando.Broadcast,
                        SubCommand = true,
                        //SubCommandSpecified = true,
                        Ticket = new Guid(sTkt)
                    });
                else
                    //Preparazione comando di richiesta CF22 per il NB-IoT
                    Requests.Add(new PreProtected_Get_CF22()
                    {
                        IDTLT = anagrafica.IDTLT,
                        CfId = 22,
                        TipoComando = TipoComando.Broadcast,
                        SubCommand = true,
                        //SubCommandSpecified = true,
                        Ticket = new Guid(sTkt),
                        Missings = missing_blocks   //Nel caso dell'NB-IoT vengono comunicati anche i blochi da trasmettere in 'Broadcast': (null->Tutti)
                    });
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Building command request for image transfer");
            return Requests;
        }

        /// <summary>
        /// Versione base che dovrebbe andare bene per quasi tutti gli NB-IoT. Da verificare caso per caso
        /// </summary>
        /// <returns></returns>
        protected override bool BuildPacketsFor_DataRequest_GsmDiagnostic()
        {
            List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>
            {
                (DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2),
                (DlmsObjectId.LTE_MONITORING, DlmsAttributeId.AttrMinus3)
            };
            return PreprotectedForMultipleRequest(Requests) == MeterCommunicationResult.OK_OK;
        }

        #endregion

        //Interfaccia IPacketDecode
        public void PostProcessResults(List<IStrategyResult> Risultati)
        {
            //Required by IPacketDecode
        }

        public virtual IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceTypeForCost);
            try
            {
                sr.IDTLT = anagrafica.IDTLT;
                sr.CommunicationStartTime = sr.CommunicationEndTime = (BaseDataMan as DlmsDataManagerTnv).BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp);
                if (dataMessage.Payload != null)
                {
                    sr.MeterInfo.RxBytes = dataMessage.Payload.Length;  //Introdotto con NB-IoT, utile? Attenzione, i comandi KO o TO non hanno payload
                    sr.MeterInfo.RxPackets = 1;
                    sr.MeterInfo.CallingAddress = dataMessage.InfoIP?.SenderIP.ToString();
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception working with data: {ex}");
                return null;
            }
            try
            {
                DlmsReceivedData RecvData = null;
                if (!IsSecurityMaterialAvailable)
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Missing keys");
                    sr.CommunicationResult = MeterCommunicationResult.KO_SecurityMissing;
                    return sr;
                }
                else if (dataMessage.Payload == null || dataMessage.Payload.Length == 0)
                {
                    //Se non è una risposta con errore è un pacchetto non valido
                    if (!(dataMessage is CommandResponseMessage cmr && cmr.ResponseStatus != StatoComando.Ok))
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Received empty payload");
                        sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                        //anche se il command response è malformato il CMD deve essere messso KO, l'estrazione deve proseguire
                    }
                }
                else if (dataMessage is CommandResponseMessage cmr && cmr.ResponseStatus != StatoComando.Ok)
                {
                    //Se è una risposta con errore il payload non ha significato
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Answer to command is [{cmr.ResponseStatus}] (delivery failure)");
                }
                else
                {
                    /*
                     * In NB-IoT l'header è di tipo TCP quindi lungo 8 byte mentre in WMBus è di tipo SHORT quindi lungo 2 byte
                     * Nel caso del WMBus il primo byte sarà sempre != 0 perché indica il profilo con cui stiamo
                     * spedendo il pacchetto mentre in TCP sarà sempre == 0
                     * Il valore del primo byte può quindi essere usato come discriminate dei due tipi di intestazione
                     * Nel caso si sia ricevuta una ExceptioResponse abbiamo un Payload simile a 0001000100100003D80101
                     * C'è il TCP header, non è cifrata e manca il SystemTitle quindi ci dobbiamo fidare dell'informazione sulla IDTLT che arriva
                     * dal NMRT. Del resto lui ha assegnato tale idtlt in base all'IP di provenienza del messaggio quindi è credibile
                    */
                    byte[] Packet = dataMessage.Payload.Skip(dataMessage.Payload[0] == 0 ? 8 : 2).ToArray();
                    //Se il pacchetto è una GlobalCiphered il SysT potrebbe essere presente (come in NB-IoT)
                    if (Packet.Length > 1 && Packet[0] == 0xDB && Packet[1] != 0x00)
                    {
                        sm.remoteSystemTitle = Packet.Skip(2).Take(Packet[1]).ToArray();
                    }

                    RecvData = DecodeReceivedPacket(Packet);
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Received data: {RecvData}");

                    if (RecvData == null)
                    {
                        LoggerManager.Error($"ID {anagrafica.IDTLT} - Error decoding crypted push received at {dataMessage.UtcTimestamp}(UTC)");
                        RecvData = RetryDecode(Packet);  //Proviamo a riprocessare la trama fallita (introdotta per AEM_169)
                    }
                }

                CustomDataManager.ExtractDeviceMessage(sr, dataMessage, RecvData);
                //Qui è già stata fatta la RedingdsAggregation per cui una rimozione deve avvenire anche nella SR e non solo nel MeasuresContainer
                InsertTmOrRemoveMeasures(sr); //vedi anche Bookmark #124
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception working with push: {ex}");
                sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            }
            return sr;
        }

        protected virtual DlmsReceivedData RetryDecode(byte[] Packet)
        {
            return null;
        }
    }
}
