using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SACObjects.Communications.Tps;
using SharedDataStore;
using SharedDataStore.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4StrategyTnv : DlmsUnitsStrategyTnv
    {
        public DlmsUniTsPxxDataManagerTnv ThisDataManager => (DlmsUniTsPxxDataManagerTnv)BaseDataMan;

        protected ModuleManagementTnv HourlyLoadProfiles;
        protected PrepaidCheckerTnv prepaidChecker;

        public DlmsUniTspp4StrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            dlmsBaseDataManagerTnv.BaseTime.OFG = TimeSpan.FromHours(anagrafica.OFGC);
            base.GetDlmsFullObjectForActualDevice = DlmsObjectInfo_UNITS.GetDlmsFullObject;
            //base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            base.MaxNumberOfMessagesPerDownloadSession = 500; //estendo per download firmware (rif. Hera)
            base.IsGetWithListSupported = false;
            //base.ConfigurationRequired = true;
            PresetContext.NegotiatedMaxPduSize = 1024;   //Simone//Come determinare il valore migliore?
            this.ManSecLvl = ManagementSecurityLevel.Pre_established;
            GestoreClock = new ClockHandlerUnixTnv(this);
            //Di base i profili orari sono richiesti se la SLA ha il bit 0 settato
            //Concettualmente andrebbe controllata la classe (CLA) ma c'è molta 'sporcizia' in quei campi
            //Per capire se implementa il profilo orario ci si basa sulla CF ricevuta. Se il meter è GPRS
            //(tipo TEXNOPARK) ricaviamo l'informazione dal costruttore.
            HourlyLoadProfiles = new ModuleManagementTnv()
            {
                IsImplemented = (anagrafica.CODSLA & 0x01) != 0, //Lasciata per test ma in produzione la CODSLA sarà sempre 0 
                IsModuleActive = ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOCURVECONSUMIORARI),
                ActivationDate = ModulesCache.Date(anagrafica.DISCO, ModulesCache.MODULOCURVECONSUMIORARI)
            };
        }

        protected string PrepaidPin => (anagrafica.Profile.PPPASS?.Length >= 4) ? anagrafica.Profile.PPPASS.Substring(0, 4) : new string(IDTLT.Reverse().Take(4).ToArray());


        //Lista di OBIS contenenti nell'Attrib 2 la VF del dispositivo
        protected override DlmsObjectId[] VfObjects => new DlmsObjectId[] { DlmsObjectId.FirmwareVersionNonMetrological, DlmsObjectId.Firmware_version };


        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceTypeForCost);

            prepaidChecker = new PrepaidCheckerTnv(anagrafica, this, ThisDataManager);

            PrepareStartingInfo(communicationMode, sr);

            if (!DecryptAndParseReceivedDatagram(sr))
            {
                //Un errore nella gestione del datagramma ricevuto interrompe la strategia. Il CommunicationResult è
                //stato impostato in DecryptAndParseReceivedDatagram
                dlmsProtocolTnv.ClearSecurityInfo();
                return sr;
            }

            try
            {
                sr.Bookmark = BookMarks.Login;
                if ((sr.CommunicationResult = AssociateForManagement()) != MeterCommunicationResult.OK_OK)
                    return sr;
                //----------------------------------------------------
                bool someDataCollected;

                someDataCollected = SetupRequired() ? ExecuteFirstSetup(sr) : ExecuteStandardStrategy(sr);

                if (executeResult == MeterCommunicationResult.OK_OK)
                    someDataCollected |= SendCommands(sr, SpecificCommandHandler);
                else
                    LoggerManager.Debug($"ID {sr.IDTLT} - Command not sent for previous errors");

                if (executeResult != MeterCommunicationResult.OK_OK)
                {
                    sr.CommunicationResult = executeResult;
                }

                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK)
                {
                    if (!someDataCollected)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - No new data acquired");
                        sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                    }
                    else if (!string.IsNullOrEmpty(sr.CurrentDeviceConfiguration.PDR) && sr.CurrentDeviceConfiguration.PDR != anagrafica.USERCODE.ReplaceNonAsciiWith("-"))
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - Detected PDR ({sr.CurrentDeviceConfiguration.PDR}) is different from expected");
                        sr.CommunicationResult = MeterCommunicationResult.OK_WarningUserCode;
                    }
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (StrategyInterruptionException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica} - Exception: {ex.Message}", ex);
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Strategy terminated for {executeResult}");
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }

        protected virtual bool ReadClock(IStrategyResult sr, out TimeSpan ClockOffset, out TimeSpan NetLag)
        {
            //Attenzione! Il clockvalue è considerato sempre in UTC

            // Se clockValue non è nullo vuol dire che l'ho estratto da una push (caso di device UNITS), però deve essere anche diverso da MinValue
            if ((sr.InternalInfo.clockValue != null) && (sr.InternalInfo.clockValue.When != null) && sr.InternalInfo.clockValue.When != DateTime.MinValue)
            {
                NetLag = TimeSpan.Zero;
                ClockOffset = TimeSpan.FromTicks((sr.InternalInfo.clockValue.When - DateTime.UtcNow).Ticks);
                return true;
            }

            //Misuro il tempo tra la richiesta e la risposta per avere una stima del tempo impiegato a raggiungere il dispositivo
            //Meglio non usare System.Diagnostics.Stopwatch perché sulle macchine virtuali ha dei problemi
            //Vedi http://stackoverflow.com/questions/1008345/system-diagnostics-stopwatch-returns-negative-numbers-in-elapsed-properties
            DateTime UtcTimeOfSend = DateTime.UtcNow;
            if (LoadValueWithDataAccessErrorHandle(sr, GetCFToRead(prepaidChecker.IsPrepaidEnabled()), DlmsAttributeId.Attr2))
            {
                DateTime UtcTimeOfReceive = DateTime.UtcNow;
                NetLag = TimeSpan.FromTicks((UtcTimeOfReceive - UtcTimeOfSend).Ticks / 2);
                if (NetLag > TimeSpan.FromSeconds(10))   //se il ritardo è troppo lungo è sicuramente dovuto a qualche problema di rete
                    NetLag = TimeSpan.Zero;              //meglio trascurarne gli effetti
                DateTime UtcTimeOfSync = UtcTimeOfReceive - NetLag;
                ClockOffset = sr.InternalInfo.clockValue.When - UtcTimeOfSync; //Vale solo se il meter riporta un tempo UTC (come previsto da UNI/TS)
                return true;
            }
            ClockOffset = TimeSpan.Zero;
            NetLag = TimeSpan.Zero;
            return false;
        }

        protected virtual bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            if (!RequiredInfoAvailable(sr))
                return false;

            TimeSpan ClockOffset;
            TimeSpan NetLag;

            sr.Bookmark = BookMarks.Readings;
            if (ReadClock(sr, out ClockOffset, out NetLag))
            {
                TraceMeasuresUpdate();
                sr.MeterInfo.ClockDisplacement = ClockOffset.TotalSeconds;

                sr.Bookmark = BookMarks.Clock;
                if (!GestoreClock.SetConditionedClock(ClockOffset, NetLag, ClockHandler.AdjustPolicy.IfNeededLimited))
                    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
            }
            else
            {
                if (executeResult == MeterCommunicationResult.OK_OK)
                {
                    //Caso di messaggio ricevuto correttamente ma che non siamo riusciti ad interpretare
                    //quindi lo prendo per un errore di chiave e interrompo la comunicazione
                    executeResult = MeterCommunicationResult.KO_SecurityError;
                }
                //In ogni caso se non sono riuscito nella ReadClock è opportuno terminare la strategia
                throw new StrategyInterruptionException("failed to read data");

            }

            ////Anche se non fosse stata letta alcuna misura vale la pena provare altre azioni che magari non sono riuscite l'ultima volta
            ////Ma ho il dubbio che abbia senso. Dal punto di vista pratico se non ho letto la CF la connessione non è buona.

            //Verifica eventuali azioni da intraprendere per il Prepagato
            if (prepaidChecker.IsPrepaidEnabled())
                sr.InternalInfo.wNumberOfEventsInQueue += prepaidChecker.CheckPrepaidConditions(sr); //Dovrebbe essere apparso l'evento di cambio stato valvola. Cosa succede se non c'è? Si crea un evento di MISS e salta il conto degli eventi!

            bool someDataCollected = true;

            if (executeResult == MeterCommunicationResult.OK_OK && SnapshotReadRequired(sr))
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Reading snapshot data");
                someDataCollected |= LoadSnapshot(sr);
            }
            else
                LoggerManager.Debug($"ID {sr.IDTLT} - No snapshot to read or early termination for previous errors");

            if (executeResult == MeterCommunicationResult.OK_OK && DBaseReadRequired)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Reading historical data");
                someDataCollected |= AskDbases(sr);
            }
            else
                LoggerManager.Debug($"ID {sr.IDTLT} - No historical data to read or early termination for previous errors");

            if (executeResult == MeterCommunicationResult.OK_OK && MetrologicalEventReadRequired)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Reading new events");
                someDataCollected |= CheckMetrologicalEvents(sr, sr.InternalInfo.wNumberOfEventsInQueue);
            }
            else
                LoggerManager.Debug($"ID {sr.IDTLT} - No metrological events to read or early termination for previous errors");

            //Aggiorno il contatore degli eventi non metro (se letto)
            //Spero che qualcuno poi lo salvi in anagrafica (CODEVE1) ma in fondo, per il GPRS, non è necessario
            if (sr.InternalInfo.wNumberOfStandardEventsInQueue.HasValue)
                codeves.SetLastKnown(LogSource.standard, sr.InternalInfo.wNumberOfStandardEventsInQueue.Value);

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - Early termination for previous errors");
                return someDataCollected;
            }

            AskForPeriodicData(sr, ref someDataCollected);
            return someDataCollected;
        }

        //protected void RefreshRemoteManagmentFC()
        //{
        //    LoggerManager.Info($"ID {IDTLT} - Refreshing Remote FC");
        //    dlmsProtocolTnv.PresetPublicAssociation(anagrafica.IDTLT);
        //    UInt32? counter = FrameCounterReadRemote();
        //    dlmsProtocolTnv.PresetManagementAssociation(anagrafica, counter, GetDeviceSysT, GetSacSysT, PresetContext);
        //}

        protected virtual void TraceMeasuresUpdate()
        {
            TraceMeasuresUpdate(OutType.Tot_Vb_g);
            TraceMeasuresUpdate(OutType.Tot_Vme_g);
            if (HourlyLoadProfiles.IsAuthorized)
                TraceMeasuresUpdateSubDay(OutType.Qb_h, TimeSpan.FromHours(1));
        }

        protected virtual bool SnapshotReadRequired(IStrategyResult sr)
        {
            //Potrebbe essere inserita una Opzione in cui selezionare la coda usata per gli Snapshot
            uint last_read = codeves.GetLastKnown(LogSource.communication);
            IEnumerable<MeterEvent> snapshot_events = sr.Events.Where(t => t.SourceQueue == (int)LogSource.communication);
            uint just_read = snapshot_events.Any() ? snapshot_events.Max(t => t.ProgressivoEvento) : 0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Snapshots: last read is #{last_read}, just read is #{just_read}, available is #{sr.InternalInfo.wSnapshot}");
            return (sr.InternalInfo.wSnapshot > Math.Max(last_read, just_read));
        }

        protected virtual bool LoadSnapshot(IStrategyResult sr)
        {
            return LoadValue(sr, GetCFToReadSnapshot(), DlmsAttributeId.Attr2);
        }

        protected virtual DlmsObjectId GetCFToRead(bool PrepaidMode)
        {
            if (dlmsProtocolTnv.IsUNITSPP)
                return PrepaidMode ? DlmsObjectId.CompactFrame49 : DlmsObjectId.CompactFrame48;
            else
                return PrepaidMode ? DlmsObjectId.CompactFrame18 : DlmsObjectId.CompactFrame17;
        }

        protected virtual DlmsObjectId GetCFToReadSnapshot()
        {
            if (dlmsProtocolTnv.IsUNITSPP)
                return DlmsObjectId.CompactFrame49;
            else
                return DlmsObjectId.CompactFrame20;
        }

        #region Prepagato

        public UInt16 CheckValveOpen(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            UInt16 EventsForValveOpen = 0;
            //Simone//Abilito l'apertura della valvola solo se sono riuscito a leggerne lo stato .... meglio abilitare in ogni caso? (vd. anche chiusura)
            if (sr.CurrentDeviceConfiguration != null &&
                sr.CurrentDeviceConfiguration.ValveStatus != null &&
                sr.CurrentDeviceConfiguration.ValveStatus.controlState.HasValue &&
                sr.CurrentDeviceConfiguration.ValveStatus.controlState.Value == ControlState.Disconnected)
            {
                LoggerManager.Debug($"Id {anagrafica.IDTLT} - Connecting Device");
                MeterCommandResult mcr = PerformValveReconnection(sr, balance, vacationMode);
                if (mcr.Esito == StatoComando.Ok)
                {
                    OnValveOpened();
                    EventsForValveOpen = 1;
                }
                else
                    LoggerManager.Error($"Id {anagrafica.IDTLT} - Error opening valve!");
                sr.CommandResults.Add(mcr);
            }
            return EventsForValveOpen;
        }

        protected MeterCommandResult PerformValveReconnection(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            MeterCommandResult mcr = PreBuildUnsolicitedCommandResultPrepay(false, balance, vacationMode);
            PreProtected_DisconnectControl ppdc = new PreProtected_DisconnectControl
            {
                IDTLT = anagrafica.IDTLT,
                Operation = "AR",
                ActivationDate = mcr.DataExe.AddDays(-1),
                ClosingWithSnapshot = false,
                OpenValidityTime = 0xFFFF,     //Circa 7.5 anni di validità
                Password = PrepaidPin
            };
            List<DlmsRequestData> code = SpecificCommandHandler.CommandDisconnectControl(ppdc);

            mcr.Esito = code[0].PerformRequest(IDTLT, this);

            return mcr;
        }

        protected void OnValveOpened()
        {
            //Placeholder in caso in futuro ci siano azioni da eseguire in questo caso
        }

        public UInt16 CheckValveClose(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            UInt16 EventsForValveClose = 0;
            //Simone//Chiudo la valvola solo se sono riuscito a leggerne lo stato .... meglio chiudere in ogni caso? (vd. anche apertura)
            if (sr.CurrentDeviceConfiguration != null &&
                sr.CurrentDeviceConfiguration.ValveStatus != null &&
                sr.CurrentDeviceConfiguration.ValveStatus.controlState.HasValue)
            {   //Informazioni valvola Disponibili
                if (sr.CurrentDeviceConfiguration.ValveStatus.controlState.Value == ControlState.Disconnected)
                {
                    ValveAlreadyClose(sr, balance, vacationMode);  //Il FIORENTINI non può restare in questa condizioni altrimenti non si può aprire la valvola con il PIN
                }
                else if (sr.CurrentDeviceConfiguration.ValveStatus.controlState.Value == ControlState.Connected)
                {
                    LoggerManager.Debug($"Id {anagrafica.IDTLT} - Closing valve");

                    MeterCommandResult mcr = PerformValveDisconnection(sr, balance, vacationMode);
                    if (mcr.Esito == StatoComando.Ok)
                    {
                        OnValveClosed(sr);
                        EventsForValveClose = 2;
                    }
                    else
                        LoggerManager.Error($"Id {anagrafica.IDTLT} - Error closing valve!");
                    sr.CommandResults.Add(mcr);
                }
            }
            return EventsForValveClose;
        }

        protected MeterCommandResult PreBuildUnsolicitedCommandResultPrepay(bool disconnection, double? balance, bool? vacationMode)
        {
            return PreBuildUnsolicitedCommandResult(disconnection ? "DISCONNECT_FOR_PREPAYMENT" : "CONNECT_FOR_PREPAYMENT", $"{balance};{vacationMode}");
        }

        private MeterCommandResult PreBuildUnsolicitedCommandResult(string cmdk, string args)
        {
            return new MeterCommandResult
            {
                DataExe = ThisDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow),
                Ticket = Guid.NewGuid(),
                //FC = dlmsProtocolTnv.GetLocalFrameCounter() ?? 0; //Il frame counter va usato solo se non si vuole alterare la CMD

                //Nel caso di comando di chiusura valvola per prepagamento si deve mandare all'MDM un comando dedicato, 
                //diverso dall'AUTOCONNECT. Questo nuovo comando serve solo all'MDM per poterlo visualizzare sul portale.
                //Non è quindi necessario inserire un nuovo valore nell'enumerativo dei comandi del SAC.
                //Gli argomenti del nuovo comando devono essere il balance ed il vacationMode.
                UnsolicitedNotify = new unsolicited_notify_command
                {
                    CMDK = cmdk, //Nel SAC serve un valore nell'enumerato dei comandi?
                    ARGS = args
                }
            };
        }

        protected virtual MeterCommandResult PerformValveDisconnection(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            MeterCommandResult mcr = PreBuildUnsolicitedCommandResultPrepay(true, balance, vacationMode);
            //Chiusura con snapshot tramite CF9
            PreProtected_DisconnectControl ppdc = new PreProtected_DisconnectControl
            {
                IDTLT = anagrafica.IDTLT,
                Operation = "CC",
                ActivationDate = mcr.DataExe,
                ClosingWithSnapshot = true,
                OpenValidityTime = 0,
                Password = PrepaidPin
            };
            List<DlmsRequestData> code = SpecificCommandHandler.CommandDisconnectControl(ppdc);   //Attenzione, con il Prepagato potrebbe creare possibilità di frode

            mcr.Esito = code[0].PerformRequest(IDTLT, this);
            return mcr;
        }

        protected virtual void OnValveClosed(IStrategyResult sr)
        {
            ////Segnalazione valvola Chiusa: non c'è bisogno di verificare l'esitenza dell'oggetto perché altrimenti non sarei qui
            //Lettura CF20
            if (!LoadValue(sr, DlmsObjectId.CompactFrame20, DlmsAttributeId.Attr2))
                LoggerManager.Warn($"Id {anagrafica.IDTLT} - Error loading CF20 for Disconnection Snapshot");
        }

        protected virtual void ValveAlreadyClose(IStrategyResult sr, double? balance, bool? vacationMode)
        {
            //Do nothing if not a FIORENTINI
        }

        #endregion

        #region Configuration

        //Modalità UNI/TS
        const byte MODOUNITS_NONCONFIGURATO = 3;
        const byte COMMUTAZIONE_DA_NONCONFIGURATO_A_NORMALE = 1;
        const byte CHIUSURA_ESPLICITA_DELLA_CONNESSIONE_PP4 = 22;

        protected bool SetupRequired()
        {
            return (ConfigurationRequired && ParametersNeverRead && DeviceNotConfigured);
        }
        protected bool ParametersNeverRead
        {
            get
            {
                return anagrafica.DTUPP.Date < anagrafica.DTI.Date;
            }
        }
        protected virtual bool DeviceNotConfigured
        {
            get
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Check configuration status");
                object obj;
                //Lettura stato corrente UNI/TS per probabile inizializzazione
                if (!AskValue(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, out obj))
                {
                    if (executeResult == MeterCommunicationResult.NOK_MalformedPacket
                        || executeResult == MeterCommunicationResult.NOK_HostDisconnected
                        || executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                        executeResult = MeterCommunicationResult.NOK_SecurityError;  //Per dare evidenza di chiavi sbagliate (i FIORENTINI rispondono con 'ServiceNotAllowed/Other reason') o FC non allineabile
                    throw new InvalidOperationException($"ID {anagrafica.IDTLT} - Impossible to retrieve the value configuration status");
                }
                byte byteStato = (byte)obj;
                return (byteStato == MODOUNITS_NONCONFIGURATO);
            }
        }

        protected bool ExecuteFirstSetup(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Configuration;
            if (FirstSetup(sr))
            {
                //E se tutto è andato bene procedo ad invocare il passaggio in modalità NORMALE
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - changing MODE from NONCONFIGURATO to NORMALE");
                DataParametersBuilder paramBuilder = new DataParametersBuilder();
                SetParameterForGlobalscript(paramBuilder, COMMUTAZIONE_DA_NONCONFIGURATO_A_NORMALE);
                MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, paramBuilder.Lista); //STATO NON CONFIGURATO => NORMALE
            }
            else
            {
                throw new InvalidOperationException($"ID {anagrafica.IDTLT} - Changing MODE impossible for setup error(s)");
            }
            //Lettura extra dei parametri del meter
            bool bResultFilled = false;
            AskForMeterInformation(sr, ref bResultFilled);
            AskForMeterConfigurationParameters(sr, ref bResultFilled);
            sr.ComunicInfo.informations = sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.First;
            return bResultFilled;
        }

        protected virtual void SetParameterForGlobalscript(DataParametersBuilder paramBuilder, byte parameter)
        {
            paramBuilder.AddLongUnsigned(parameter);
        }

        protected bool FirstSetup(IStrategyResult sr)
        {
            LoggerManager.Info($"ID {anagrafica.IDTLT} - First Configuration Setup");
            object obj;
            //Primo set dell'orologio
            GestoreClock.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeeded, true);
            //Gestione automatica ora legale
            if (!AskValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr8, out obj))
            {
                //executeResult = MeterCommunicationResult.NOK_MalformedPacket; è già assegnato nella AskObjectValue
                return false;
            }
            bool DST = (bool)obj;
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Automatic DST is {(DST ? "ON" : "OFF")}");
            bool ConfigurationSuccess = true;
            if (!DST)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Enabling automatic DST with EC standard");
                ConfigurationSuccess &= (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr5, new byte[] { 0xFF, 0xFF, 0x03, 0xFE, 0x07, 0x02, 0x00, 0x00, 0x00, 0x78, 0x80 }) == DlmsResult.Success);
                ConfigurationSuccess &= (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr6, new byte[] { 0xFF, 0xFF, 0x0A, 0xFE, 0x07, 0x03, 0x00, 0x00, 0x00, 0x3C, 0x00 }) == DlmsResult.Success);
                ConfigurationSuccess &= (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr7, 60) == DlmsResult.Success);
                ConfigurationSuccess &= (SendValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr8, true) == DlmsResult.Success);
                //Skip del SET del TMZ in attesa della gestione degli orari più approfondita §§
            }
            //Parametri del SAC? Se ha chiamato vanno bene
            //Fasce di Tariffazione?
            return ConfigurationSuccess;
        }
        #endregion

        #region FW DWLD

        protected override uint GetImageBlockSize()
        {
            return AskImageBlockSize();
        }

        #endregion


        #region UNITS PP 

        /// <summary>
        /// Se è UNITSPP tenta di decifrare e parsare il messaggio ricevuto, in genere una CF, e ritorna in sr.CommunicationResult l'esito dell'operazione.
        /// </summary>
        /// <param name="sr"></param>
        /// <returns></returns>
        protected bool DecryptAndParseReceivedDatagram(IStrategyResult sr)
        {
            //Estrazione delle informazioni dalla push ricevuta per i device UNITSPP
            if (dlmsProtocolTnv.IsUNITSPP)
                return ExtractCFFromDatagram(sr);
            return true; //Se non è UNITS non serve estrarre la CF, quindi ritorno true per proseguire con la strategia
        }

        /// <summary>
        /// Tenta di decifrare e parsare il messaggio ricevuto, in genere una CF, e ritorna in sr.CommunicationResult l'esito dell'operazione.
        /// </summary>
        /// <param name="sr"></param>
        /// <returns>
        /// </returns>
        public bool ExtractCFFromDatagram(IStrategyResult sr)
        {
            try
            {
                if (dlmsProtocolTnv.Datagram == null)
                {
                    LoggerManager.Error($"ID {sr.IDTLT} - Datagram is null, cannot extract Compact Frame");
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    return false;
                }
                    
                //Per poter estrarre la push cifrata devo costruire il Security Material, il frame counter in questa fase non serve e lo fisso a 1
                //NOTA: perchè non a 0???
                dlmsProtocolTnv.SetupSecurityMaterial(anagrafica.Profile, 1, GetSacSysT, GetDeviceSysT);
               
                //Essendo una push, non si fa una associazione e di conseguenza non si crea un decoder nella fase dei associazione, che viene skippata.
                //Di conseguenza, qui si deve creare un decoder con le chiavi prese dall'anagrafica. Per questo è necessario farlo dopo che 
                //è avvenuta l'identificazione del dispostivo.

                dlmsProtocolTnv.CreatePreEstablishedDlmsDecoder(anagrafica);

                //Estrazione della CF
                if (!dlmsProtocolTnv.ExtractFromDatagram(out object oResult))
                {
                    //Errore del Wrapper durante l'estrazione della CF, teoricamente potrebbe essere anche un errore di
                    //pacchetto malformato ma statisticamente è molto probabile sia un problema d chiavi sbagliate
                    //quindi scegliamo di segnalare questo errore
                    LoggerManager.Error($"ID {sr.IDTLT} - Error extracting Compact Frame from Datagram");
                    sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                    return false;
                }

                

                object oResultCorrect = ThisDataManager.DataNotificationResolver(oResult);
                //oResultCorrect non può essere null, altrimenti il metodo ExtractFromDatagram non avrebbe restituito true

                //Da qui in avanti, se si presenta un errore, non può essere un errore di sicurezza.
                try
                {
                    byte CFNumber = (oResultCorrect as byte[])[0];
                    if (!FindObjectID(CFNumber, out DlmsObjectId CFObjectID))
                    {
                        LoggerManager.Error($"ID {sr.IDTLT} - Compact Frame {CFNumber} not implemented yet");
                        sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
                        return false;
                    }

                    if (!ThisDataManager.StoreObject(sr, CFObjectID, DlmsAttributeId.Attr2, oResultCorrect))
                    {
                        LoggerManager.Error($"ID {sr.IDTLT} - Error storing Compact Frame {CFObjectID}");
                        sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                        return false;
                    }


                    //_Protocol.traficMeter.Rx.Increment(_Protocol.Datagram.Length); <-- Spostato in fase di ricezione del datagram dallo stream (i messaggi da meter sconosciuti non arrivano qui)
                    //Il codice sotto permette di proseguire con la normale strategia in quanto siamo sicuri che 
                    //anagrafica.Profiles[0].FCON non è mai null e quindi non viene chiesto al device con la pubblica (se arrivano le CF 47,48 ecc)            
                    if (sr.CurrentDeviceConfiguration is GasMeterConfiguration gConfig && gConfig.FCON.HasValue)
                    {
                        anagrafica.Parameters.parameters.FCON = gConfig.FCON;
                    }
                    else if (sr.CurrentDeviceConfiguration is WaterMeterConfiguration wConfig && wConfig.FCON.HasValue)
                    {
                        anagrafica.Parameters.parameters.FCON = wConfig.FCON;
                    }
                    else if (CFObjectID == DlmsObjectId.CompactFrame47 ||
                        CFObjectID == DlmsObjectId.CompactFrame48 ||
                        CFObjectID == DlmsObjectId.CompactFrame49 ||
                        CFObjectID == DlmsObjectId.CompactFrame51)
                    {
                        //Per queste CF il FC dovrebbe essere presente, aggiungere altre se necessario
                        LoggerManager.Warn($"ID {sr.IDTLT} - Frame Counter not present in CF");
                    }

                    return MeasureTraceUpdateByCF(CFObjectID);
                }
                catch (Exception ex)
                {
                    sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                    LoggerManager.Error($"Id {sr.IDTLT} - Exception: " + ex.Message);
                    return false;
                }
            }
            catch (SlimCryptoLib2.CryptographicDecodeException ex)
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_SecurityError;
                LoggerManager.Warn($"ID {sr.IDTLT} - Cryptographic exception: " + ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                sr.CommunicationResult = MeterCommunicationResult.KO_MalformedPacket;
                LoggerManager.Warn($"Id {sr.IDTLT} - Exception: " + ex.Message);
                return false;
            }
        }

        protected virtual bool MeasureTraceUpdateByCF(DlmsObjectId CFObjectID)
        {
            return true;
        }

        protected virtual bool FindObjectID(byte CF_Number, out DlmsObjectId CFObjectID)
        {
            switch (CF_Number)
            {
                //Attenzione!! Quando si aggiunge una compact frame con il profilo orario occorre settare anche
                //il flag HourlyLoadProfiles.isImplemented per permettere ai domestici di gestire il profilo orario
                //se il modulo è abilitato
                case 01:
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame01;
                    return true;
                case 02:
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame02;
                    return true;
                case 03: //La CF3 è quella del FIORENTINI_SSM_ICON_NBIOT. Non può arrivare una push con la CF3 "classica" dell'UNITS 
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame03;
                    return true;
                case 04: //La CF4 del FIORENTINI_SSM_ICON_NBIOT. 
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame04;
                    return true;
                case 05: //La CF5 del FIORENTINI_SSM_ICON_NBIOT. 
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame05;
                    return true;
                case 06: //La CF6 del FIORENTINI_SSM_ICON_NBIOT. 
                    CFObjectID = DlmsObjectId.CompactFrame06;
                    return true;
                case 10: //La CF10 è quella del EDMI_NBioT. 
                    CFObjectID = DlmsObjectId.CompactFrame10;
                    return true;
                case 11: //La CF11 è quella del EDMI_NBioT. 
                    CFObjectID = DlmsObjectId.CompactFrame11;
                    return true;
                case 17:
                    CFObjectID = DlmsObjectId.CompactFrame17;
                    return true;
                case 18:
                    CFObjectID = DlmsObjectId.CompactFrame18;
                    return true;
                case 19:
                    CFObjectID = DlmsObjectId.CompactFrame19;
                    return true;
                case 20:
                    CFObjectID = DlmsObjectId.CompactFrame20;
                    return true;
                case 25:
                    CFObjectID = DlmsObjectId.CompactFrame25;
                    return true;
                case 47:
                    CFObjectID = DlmsObjectId.CompactFrame47;
                    return true;
                case 48:
                    CFObjectID = DlmsObjectId.CompactFrame48;
                    return true;
                case 49:
                    CFObjectID = DlmsObjectId.CompactFrame49;
                    return true;
                case 51:
                    CFObjectID = DlmsObjectId.CompactFrame51;
                    return true;
                case 61:
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame61;
                    return true;
                case 62:
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame62;
                    return true;
                case 63:
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame63;
                    return true;
                case 64:
                    HourlyLoadProfiles.IsImplemented = true;
                    CFObjectID = DlmsObjectId.CompactFrame64;
                    return true;
                case 65:
                    CFObjectID = DlmsObjectId.CompactFrame65;
                    return true;
                case 73:
                    CFObjectID = DlmsObjectId.CompactFrame73;
                    return true;
                case 74:
                    CFObjectID = DlmsObjectId.CompactFrame74;
                    return true;
                case 97:
                    HourlyLoadProfiles.IsImplemented = true; //Per gli industriali il flag è settato di default
                    CFObjectID = DlmsObjectId.CompactFrame97;
                    return true;
                case 100:
                    CFObjectID = DlmsObjectId.CompactFrame100;
                    return true;
                case 101:
                    CFObjectID = DlmsObjectId.CompactFrame101;
                    return true;
                default:
                    CFObjectID = DlmsObjectId.CompactFrame01;//Occorre comunque assegnarne una, scelgo la 01
                    return false;
            }
        }

        public override void End()
        {
            if (dlmsProtocolTnv.IsUNITSPP)
            {
                //Chiusura esplicita tramite script 22 per comunicare al meter che la Push è stata ricevuta correttamente 
                //dal SAC (altrimenti il meter fa i retry)
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit end connection");
                DataParametersBuilder paramBuilder = new DataParametersBuilder();
                SetParameterForGlobalscript(paramBuilder, CHIUSURA_ESPLICITA_DELLA_CONNESSIONE_PP4);
                DlmsReceivedData ReceivedData = MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, paramBuilder.Lista);
                if (ReceivedData.DlmsResult != DlmsResult.Success)
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Explicit end connection failed with result {ReceivedData.DlmsResult}");
                }
                dlmsProtocolTnv.EndSession(false);
            }
            else
                base.End();
        }



        #endregion 
    }

    public class PrepaidCheckerTnv
    {
        private StrategyRegistryEnhanced anagrafica;
        private DlmsUniTspp4StrategyTnv strategy;
        private DlmsUniTsPxxDataManagerTnv dataManager;

        public PrepaidCheckerTnv(StrategyRegistryEnhanced anagrafica, DlmsUniTspp4StrategyTnv strategy, DlmsUniTsPxxDataManagerTnv dataManager)
        {
            this.anagrafica = anagrafica;
            this.strategy = strategy;
            this.dataManager = dataManager;
            //this.sr = sr;
        }

        public bool IsPrepaidEnabled()
        {
            if (!PrePaidGlobalInfo.IsPrepaidGloballyEnabled)
                return false;

            if (string.IsNullOrEmpty(anagrafica.Parameters.parameters.PPM))
            {
                LoggerManager.Info($"Id {anagrafica.IDTLT} - Meter prepayment DISABLED");
                return false;
            }

            if (TpsManagerContainer.IsPrepaid(anagrafica.Parameters.parameters.PPM))
            {
                LoggerManager.Info($"Id {anagrafica.IDTLT} - Meter prepayment ENABLED");
                return true;
            }

            LoggerManager.Info($"Id {anagrafica.IDTLT} - Meter prepayment DISABLED");
            return false;
        }

        public UInt16 CheckPrepaidConditions(IStrategyResult sr)
        {
            TpsManager tpsManager = TpsManagerContainer.GetTpsManager(anagrafica.Parameters.parameters.PPM);
            //Questo metodo viene chiamato sempre dopo aver verificato che il meter sia effettivamente un prepagato
            //pertanto se non si trova un tpsManager è sicuramente un errore
            if (tpsManager == null)
            {
                LoggerManager.Warn($"Id {anagrafica.IDTLT} - Can't find Prepayment system with PPM \"{anagrafica.Parameters.parameters.PPM}\"");
                return 0;
            }

            switch (tpsManager.TpsManagerType)
            {
                case TpsManagerType.Terranova:
                    return CheckPrepaidConditionsForTerranova(tpsManager as TerranovaTpsManager, sr);

                case TpsManagerType.C4T:
                    return CheckPrepaidConditionsForC4T(tpsManager as CloudForThingsTpsManager, sr);
            }
            return 0;
        }

        private UInt16 CheckPrepaidConditionsForTerranova(TerranovaTpsManager tnvTpsManager, IStrategyResult sr)
        {
            //Per chiamare la Webapi di Terranova ho bisogno dei seguenti valori:
            //* Idtlt
            //* Totalizzatore, 
            //* Timestamp del totalizzatore

            //Recupero il totalizzatore ed il suo timestamp
            MeasureDescriptor md = dataManager.GetLastReading(new List<OutType>() { OutType.Tot_Vb_g, OutType.Tot_Vb });

            //Chiamo la Webapi specifica di Terranova
            double? balance = tnvTpsManager.GetNewBalance(anagrafica.IDTLT, md.Valore, md.Timestamp_R);

            //Strategia da seguire
            //* Se balance è negativo => controllo lo stato valvola. Se è aperta la chiudo.
            //* Se è in vacation mode => controllo lo stato valvola. Se è aperta la chiudo.
            //* Se il balance è positivo, e non è in vacation mode controllo lo stato valvola, se è chiusa la apro. 

            //Cosa devo fare se la Webapi non è disponibile e non arriva il balance?
            //Non devo fare niente e lascio le cose come stanno.
            if (!balance.HasValue)
            {
                LoggerManager.Warn($"Id {anagrafica.IDTLT} - Missing balance");
                return 0;
            }

            UInt16 EventsIntroduced;
            bool closeCondition = (balance.Value <= 0);
            if (closeCondition)
            {
                LoggerManager.Debug($"Id {anagrafica.IDTLT} - Disabled user");
                EventsIntroduced = strategy.CheckValveClose(sr, balance, false);
            }
            else
            {
                LoggerManager.Debug($"Id {anagrafica.IDTLT} - Enabled user");
                EventsIntroduced = strategy.CheckValveOpen(sr, balance, false);
            }
            return EventsIntroduced;
        }

        private UInt16 CheckPrepaidConditionsForC4T(CloudForThingsTpsManager c4tTpsManager, IStrategyResult sr)
        {
            //Per chiamare la Webapi di C4T ho bisogno dei seguenti valori:
            //* Idtlt
            //* Totalizzatore, 
            //* Timestamp del totalizzatore
            //* Stato attuale della valvola

            //Recupero il totalizzatore ed il suo timestamp
            MeasureDescriptor md = dataManager.GetLastReading(new List<OutType>() { OutType.Tot_Vb_g, OutType.Tot_Vb });

            ValveStatus? vs = sr.CurrentDeviceConfiguration?.ValveStatus.valveStatus;
            if (vs == null)
            {
                //Non dovrebbe mai capitare negli RSE perchè ho letto lo stato della valvola nella CF18
                //Per adesso esco con errore. Se si presenta il problema dovrò aggiungere una richiesta per leggere lo 
                //stato della valvola
                LoggerManager.Warn($"Id {anagrafica.IDTLT} - Missing valve status, can't call C4T Prepayment");
                return 0;
            }

            //Chiamo la Webapi specifica di C4T
            DateTime utcTimeStamp = dataManager.BaseTime.ConvertDeviceToUTC(md.Timestamp_R);
            (double? Balance, bool? VacationMode) webapiResult = c4tTpsManager.GetNewBalance(anagrafica.IDTLT, md.Valore, utcTimeStamp, vs.Value);
            //(double? Balance, bool? VacationMode) webapiResult = c4tTpsManager.GetNewBalanceFake(anagrafica.IDTLT, md.Valore, utcTimeStamp, vs.Value);

            //Strategia da seguire
            //* Se balance è negativo => controllo lo stato valvola. Se è aperta la chiudo.
            //* Se è in vacation mode => controllo lo stato valvola. Se è aperta la chiudo.
            //* Se il balance è positivo, e non è in vacation mode controllo lo stato valvola, se è chiusa la apro. 

            //Cosa devo fare se la Webapi non è disponibile e non arriva il balance (e/o il VacationMode)?
            //Non devo fare niente e lascio le cose come stanno.
            //N.B. Anche nel caso in cui il meter non sia censito come prepagato su C4T ottengo balance = null
            //e VacationMode = null quindi esco senza fare niente.
            if ((!webapiResult.Balance.HasValue) || (!webapiResult.VacationMode.HasValue))
            {
                LoggerManager.Warn($"Id {anagrafica.IDTLT} - Missing balance or vacation mode");
                return 0;
            }

            UInt16 EventsIntroduced;
            bool closeCondition = ((webapiResult.Balance.Value <= 0) || (webapiResult.VacationMode.Value));
            if (closeCondition)
            {
                LoggerManager.Debug($"Id {anagrafica.IDTLT} - Disabled user");
                EventsIntroduced = strategy.CheckValveClose(sr, webapiResult.Balance, webapiResult.VacationMode);
            }
            else
            {
                LoggerManager.Debug($"Id {anagrafica.IDTLT} - Enabled user");
                EventsIntroduced = strategy.CheckValveOpen(sr, webapiResult.Balance, webapiResult.VacationMode);
            }
            return EventsIntroduced;
        }
    }
}
