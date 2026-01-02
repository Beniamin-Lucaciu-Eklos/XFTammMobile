using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies.Packets
{
    public abstract class AbstractPacketBaseStrategy : IPacketEncode, IPacketDecode
    {
        private readonly DeviceConfiguration.tExtension _deviceType;
        public StrategyRegistryEnhanced _anagrafica;
        protected MeasureStorageDataManager _dataManager;   //Diventerà BaseDataManager
        protected SecurityHelper _securityHelper;           //La strategia lo dovrà popolare in caso di comuncazione cifrata

        //Il protocol serve solo per il meccanismo di creazione dei comandi
        protected BaseProtocol _protocol;

        protected AbstractPacketBaseStrategy(StrategyRegistryEnhanced anagrafica, DeviceConfiguration.tExtension DeviceType, BaseProtocol Protocol = null)
        {
            this._deviceType = DeviceType;
            this._anagrafica = anagrafica;
            if (_dataManager == null)
                _dataManager = SetupDataManager(anagrafica.IDTLT); //ModulesCache.IsAuthorized(anagrafica.DISCO, "R-HMS15")
            _protocol = Protocol;
        }

        protected abstract MeasureStorageDataManager SetupDataManager(string idtlt); //, bool totalizerTraceActive

        #region IPacketDecode 

        public string Id { get { return _anagrafica.IDTLT; } }
        public string KPDR { get { return _anagrafica.KPDR; } }

        /// <summary>
        /// Decodifica di push o risposta al comando
        /// </summary>
        /// <param name="dataMessage">Push ricevuta</param>
        /// <returns>StrategyResult contenente le misure ricevute</returns>
        public IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            IStrategyResult sr = BuildStandardStrategyResult(dataMessage);
            if (sr == null)
                return null;

            dataMessage.Payload = TrimMessage(dataMessage.Payload);

            if (!PacketValidityCheckPassed(dataMessage))
            {
                LoggerManager.Warn($"Id {_anagrafica.IDTLT} - Packet formal validity check failed");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                return sr;
            }

            if (sr.CurrentDeviceConfiguration is SharedDataStore.Configurations.WaterMeterConfiguration wmc) //Potrei (dovrei) fare lo stesso per tutti i tipi che usano il FC ma per ora si usa solo acqua
            {
                _anagrafica.Parameters.parameters.FCON = wmc.FCON = ExtractFC(dataMessage);
            }

            if (_securityHelper != null)
            {
                sr.CommunicationResult = _securityHelper.DecryptPayload(dataMessage);
                if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                    return sr;
            }
            //DateTime adesso = _dataManager.BaseTime.ConventionalNow;
            //Attenzione: nella DecodeCommand mi aspetto solo un ACK/NACK, qualora contenesse dati da inserire in sr alcune delle chiamate fatte in DecodePushPayload andrebbero duplicate o spostate in una parte comune
            if (dataMessage is CommandResponseMessage message)
                DecodeCommandPayload(sr, message);
            else
                DecodePushPayload(sr, dataMessage);
            return sr;
        }

        /// <summary>
        /// Popola i campi TM della StrategyResult con gli intervalli di giorni in anagrafica che sono i più aggiornati. 
        /// Inoltre aggiorna la DTM cache (utilizzata solo nel ReceivingService)
        /// </summary>
        public TMR BuildUpdatedTm()
        {
            return TraceMeasureUpdater.UpdateTraceMeasureDTM(_anagrafica, GrandezzaPerTraceMeasure);
        }

        public void PostProcessResults(List<IStrategyResult> Risultati)
        { }

        public virtual List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive)
        {
            LoggerManager.Debug($"ID {_anagrafica.IDTLT} - No commands generation for {_anagrafica.COST} devices");
            return new List<PreProtected_BaseRequest>(0);
        }

        #endregion

        #region Metodi interni di implementazione dell'IPacketDecode

        /// <summary>
        /// Costruzione comune del contenitore per i risultati
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        private IStrategyResult BuildStandardStrategyResult(PushMessage dataMessage)
        {
            if (dataMessage is null)
            {
                throw new ArgumentNullException(nameof(dataMessage));
            }

            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(_deviceType);
            try
            {
                //Le seguenti righe rano state spostate nel chiamante perché in alcune strategie si operano dei tagli preventivi
                //però ho il sospetto che la dimensione da riportare sia effettivamente quella pre-taglio
                //quindi le reinserisco qui lasciando possibilità di correzione successiva
                sr.MeterInfo.RxBytes = dataMessage.Payload?.Length ?? 0;
                sr.MeterInfo.RxPackets = 1;

                //Nota: Siccome nella specifica della nostra interfaccia è specificato il formato (EN13757-3:2011 §5.11)
                //mi aspetto che sia così e quindi faccio l'estrazione di conseguenza. Se il dato è raccolto dal nostro MQTTService
                //occorre che lì sia convertito in questo formato
                if (dataMessage.Info169 != null)
                sr.MeterInfo.RadioSignal1 = Abstractions.SharedHelpers.RadioLevel.ConvertRSSI(dataMessage.Info169.RSSI);

                sr.IDTLT = _anagrafica.IDTLT;
                //sr.CommunicationStartTime = sr.CommunicationEndTime = _dataManager.BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp); //Ora di ricezione
                sr.CommunicationStartTime = sr.CommunicationEndTime = _dataManager.BaseTime.RemoteNow;                                          //Ora di processazione
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {_anagrafica.IDTLT} - Error decoding data: {ex.Message}", ex);
                return null;
            }
            return sr;
        }

        protected virtual byte[] TrimMessage(byte[] message)
        {
            int SkipHeadByte = GetByteToSkip(message[0]);
            return (SkipHeadByte > 0) ?
                message.Skip(SkipHeadByte).ToArray() :
                message;
        }

        protected virtual int GetByteToSkip(byte firstByteMsg)
        {
            return 0;
        }

        /// <summary>
        /// Validazione formale del pacchetto ricevuto
        /// </summary>
        /// <returns></returns>
        protected virtual bool PacketValidityCheckPassed(PushMessage push)
        {
            return push.Payload?.Length > 0;
        }

        protected virtual int? ExtractFC(PushMessage dataMessage)
        {
            return null;
        }

        private void DecodeCommandPayload(IStrategyResult sr, CommandResponseMessage message)
        {
            if (sr is null)
                return;   //o lancio eccezione?

            MeterCommandResult mcr = new MeterCommandResult
            {
                Ticket = message.Tkt,
                FC = message.FC,
                LastCMDD = message.LastOfTkt,
                DataExe = _dataManager.BaseTime.ConvertUTCToRemoteTime(message.UtcTimestamp),
                Esito = message.ResponseStatus
            };

            // se la conversione ha avuto esito negativo, inserisco una data più "plausibile", i.e. quella attuale
            if (mcr.DataExe == DateTime.MinValue)
                mcr.DataExe = _dataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

            if (message.ResponseStatus != StatoComando.Ok)
                mcr.FailureRson = (message.Payload?.Length > 0) ? Encoding.ASCII.GetString(message.Payload) : "Unknown error";
            else if (message.Payload?.Length > 0)
            {
                mcr.Esito = GetCommandResult(sr, message.Payload);
            }
            else
            {
                LoggerManager.Error($"ID {_anagrafica.IDTLT} - empty payload received");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
            }
            sr.CommandResults.Add(mcr);
            LoggerManager.Info($"ID - {_anagrafica.IDTLT}: Received command response: IDTLT {message.IDTLT} - TKT {message.Tkt} - Result {message.ResponseStatus}");
        }

        private void DecodePushPayload(IStrategyResult sr, PushMessage dataMessage)
        {
            if (sr is null)
                return;   //o lancio eccezione?
            try
            {
                EstractDataManagerData(dataMessage, sr);
                _dataManager.FinalizeResult(sr, _anagrafica.DTI);
                InsertTmOrRemoveMeasures(sr); //Simone§ potrebbe essere opportuno spostare questa verifica in fase di StoreMeasure
                Cleanup(sr);    //Potrebbe essere inutile: inserita per gli override di Digicom(TLOG) e di Menowatt
                sr.DiagnosticInformation = sr.DiagnosticInformation.Distinct().ToList(); //Rimozione dei duplicati nella MeterDiag
                //UpdateTraceMeasureDTM(sr);  È corretto farlo qui? O è meglio che se ne occupi chi usa la Decode?
                //Potrebbe valere la pena di invocare qui un metodo di post process (off-line execute?)  ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {_anagrafica.IDTLT} - Error decoding push: {ex.Message}", ex);
                sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            }
        }

        /// <summary>
        /// Interpreta la risposta ottenuta per stabilire l'esito del comando
        /// </summary>
        /// <param name="payload"></param>
        /// <param name="sr">Strategia dove appoggiare eventuali dati ottenuti con il comando, l'esito dello stesso deve essere ritornato e non inserito qui</param>
        /// <returns>Esito del comando</returns>
        protected virtual StatoComando GetCommandResult(IStrategyResult sr, byte[] payload)
        {
            LoggerManager.Error($"ID {_anagrafica.IDTLT} - Command Response not implemented yet");
            return StatoComando.Timeout;    //Non è un vero TimeOut ma preferisco ritornare un esito ambiguo perché in effetti non lo conosco
        }

        //Questo metodo virtuale serve solo per la strana estrazione da parte dell'MBus, quando quella sarà semplificata potrò rimuovere questo virtuale
        protected virtual void EstractDataManagerData(PushMessage dataMessage, IStrategyResult sr)
        {
            _dataManager.EstraiDati(dataMessage, sr);
        }

        /// <summary>
        /// Eventuale rimozione delle informazioni già note
        /// </summary>
        /// <param name="sr">Oggetto da ripulire</param>
        protected virtual void Cleanup(IStrategyResult sr)
        {
            //Se non è attivo l'apposito modulo, le curve di Tot_Vm_h vengono rimosse
            if (!ModulesCache.IsAuthorized(_anagrafica.DISCO, ModulesCache.MODULOCURVETOTALIZZATORIORARI))
                sr.Trace.RemoveAll(t => t.PhysicalQuantity == OutType.Tot_Vm_h);

            _dataManager.ClearMeasuresContainer();
        }

        protected abstract int GrandezzaPerTraceMeasure(OutType Grandezza);

        /// <summary>
        /// Inserisce le misure nelle tracemeasure, se già presenti le rimuove dalla StrategyResult
        /// </summary>
        /// <param name="sr"></param>
        protected virtual void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            CheckTmForReadings(sr.Readings, GetReadingsFamilies());
            if (sr.Trace?.Count > 0)
            {
                CheckTmForTraces(sr.Trace, GetTracesFamilies());
            }
        }

        private void CheckTmForReadings(List<MeterReading> readings, params IEnumerable<OutType>[] sisterEntities)
        {
            foreach (IEnumerable<OutType> Collection in sisterEntities)
            {
                TraceMeasureUpdater.InsertTmOrRemoveReadings(Id, readings, Collection.ToArray(), _anagrafica.Parameters);
            }
        }
        private void CheckTmForTraces(List<MeterTrace> traces, params IEnumerable<OutType>[] sisterEntities)
        {
            foreach (IEnumerable<OutType> Collection in sisterEntities)
            {
                TraceMeasureUpdater.InsertTmOrRemoveTrace(Id, traces, Collection.ToArray(), _anagrafica.Parameters);
            }
        }

        protected virtual IEnumerable<OutType>[] GetTracesFamilies()
        {
            OutType[] Family_1 = new OutType[] { OutType.Qm_1h };
            OutType[] Family_2 = new OutType[] { OutType.Tot_Vm_h };
            return new OutType[][] { Family_1, Family_2 };
        }

        protected virtual IEnumerable<OutType>[] GetReadingsFamilies()
        {
            OutType[] Family_1 = new OutType[] {
                OutType.Tot_Vm_g,
                OutType.Tot_Vme_g,
                OutType.Tot_Vm_pf,
                OutType.Qm_max_g,
                OutType.T,
                OutType.T_max,
                OutType.T_min
            };
            return new OutType[][] { Family_1 };
        }

        #endregion

        #region IPacketEncode

        //Potrebbe diventare virtuale 'rientrante' come l'encoder dei comandi
        //oppure posso definire qui tutti i preprotetti e lasciare agli override di BuildPacketsFor il lavoro sporco 
        public int BuildPreProtectedManagementCommand(PreProtected_BaseRequest mcr)
        {
            try
            {
                int Result = UpdateStrategyRegistryFrameCounter(); //Non so perché venisse calcolato qui anziche dopo, forse c'è il rischio che venga modificato?
                bool retVal = false;
                if (mcr is PreProtected_DisconnectControl ppdc)
                {
                    retVal = BuildPacketsFor_DisconnectControl(ppdc);
                }
                else if (mcr is PreProtected_ShiftTime ppst)
                {
                    retVal = BuildPacketsFor_ShiftTime(ppst);
                }
                //Menowatt -----------------------------------------------------------------------------------------------
                //else if (mcr is PreProtected_MPX_SetState ppts)
                //{
                //    retVal = BuildPacketsFor_SetState(ppts);
                //}
                //else if (mcr is PreProtected_MPX_SetSunriseSunset ppss)
                //{
                //    retVal = BuildPacketsFor_SunriseSunset(ppss);
                //}
                //else if (mcr is PreProtected_MPX_SetPowerProfile pppp)
                //{
                //    retVal = BuildPacketsFor_PowerProfile(pppp);
                //}
                else if (mcr is PreProtected_RadioChannel pprc)
                {
                    retVal = BuildPacketsFor_Channel(pprc);
                }
                //else if (mcr is PreProtected_MPX_SetAudioProfile ppap)
                //{
                //    retVal = BuildPacketsFor_AudioProfile(ppap);
                //}
                //else if (mcr is PreProtected_MPX_SetAudioParams pppa)
                //{
                //    retVal = BuildPacketsFor_AudioParams(pppa);
                //}
                //Siconia EF4 --------------------------------------------------------------------------------------------
                else if (mcr is PreProtected_ResetDiagnostic pprd)
                {
                    retVal = BuildPacketsFor_ResetDiagnostic(pprd);
                }

                //--------------------------------------------------------------------------------------------------------


                return retVal ? Result : -1;
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex.Message);
                return -1;
            }
        }

        #endregion

        #region Metodi interni di implementazione dell'IPacketEncode

        protected virtual int UpdateStrategyRegistryFrameCounter()
        {
            return 0;
        }

        protected virtual bool BuildPacketsFor_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
            return false;
        }
        protected virtual bool BuildPacketsFor_ShiftTime(PreProtected_ShiftTime mcr)
        {
            LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
            return false;
        }

        //protected virtual bool BuildPacketsFor_SetState(PreProtected_MPX_SetState mcr)
        //{
        //    LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
        //    return false;
        //}

        //protected virtual bool BuildPacketsFor_SunriseSunset(PreProtected_MPX_SetSunriseSunset mcr)
        //{
        //    LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
        //    return false;
        //}

        //protected virtual bool BuildPacketsFor_PowerProfile(PreProtected_MPX_SetPowerProfile mcr)
        //{
        //    LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
        //    return false;
        //}

        protected virtual bool BuildPacketsFor_Channel(PreProtected_RadioChannel mcr)
        {
            LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
            return false;
        }

        //protected virtual bool BuildPacketsFor_AudioProfile(PreProtected_MPX_SetAudioProfile mcr)
        //{
        //    LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
        //    return false;
        //}

        //protected virtual bool BuildPacketsFor_AudioParams(PreProtected_MPX_SetAudioParams mcr)
        //{
        //    LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
        //    return false;
        //}

        protected virtual bool BuildPacketsFor_ResetDiagnostic(PreProtected_ResetDiagnostic mcr)
        {
            LoggerManager.Warn($"ID {mcr.IDTLT} - {mcr.GetType()} command not Impemented for this meter");
            return false;
        }

        #endregion

        public void UpdateDtmOnRedis()
        {
            //Required by IPacketDecode
        }

    }
}
