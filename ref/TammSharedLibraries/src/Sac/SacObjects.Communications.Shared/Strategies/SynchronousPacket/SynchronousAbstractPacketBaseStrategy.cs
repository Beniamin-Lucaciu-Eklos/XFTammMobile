using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.Strategies.SynchronousPacket
{
    public abstract class SynchronousAbstractPacketBaseStrategy : BaseStrategy, IPacketEncode, IPacketDecode //La IPacketEncode non mi pare che serva a nulla (x ora)
    {
        protected DeviceConfiguration.tExtension DeviceType { get; set; }
        protected SynchronousAbstractPacketBaseStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            //Non ho trovato modo per imporre a tempo di compilazione che protocol sia derivato da BaseProtocol e implementi la IInitialMessage
            //Quindi eseguo un test a runtime ... meglio niente?
            bool IsPushCollectable = protocol is IInitialMessage;
            if (!IsPushCollectable)
                throw new ArgumentException("Protocold doesn't implements IInitialMessage", "protocol");
            if (BaseDataMan == null)
                BaseDataMan = SetupDataManager();
        }

        protected abstract Packet_DataManager SetupDataManager();

        #region IPacketDecode 

        public string Id { get { return anagrafica.IDTLT; } }
        public string KPDR { get { return anagrafica.KPDR; } }

        public virtual IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            if (dataMessage is CommandResponseMessage message)
                return DecodeSingleCommand(message);
            else
                return DecodeSinglePush(dataMessage);
        }

        public void PostProcessResults(List<IStrategyResult> Risultati)
        {
            //Required by IPacketDecode
        }

        public virtual List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive)
        {
            LoggerManager.Debug($"ID {Id} - No commands generation for {anagrafica.COST} devices");
            return new List<PreProtected_BaseRequest>();
        }

        //public virtual void UpdateTraceMeasureDTM(StrategyResult sr) è implementata nella BaseStrategy

        #endregion

        #region IPacketEncode

        public virtual int BuildPreProtectedManagementCommand(PreProtected_BaseRequest mcr)
        {
            return -1;  //Da provare che non provochi problemi o rallentamenti in caso di mancanza dei comandi verso i device
        }

        #endregion

        protected virtual IStrategyResult DecodeSingleCommand(CommandResponseMessage message)
        {
            LoggerManager.Error($"ID {Id} - Command Response not implemented yet");
            return null;
        }

        private IStrategyResult DecodeSinglePush(PushMessage dataMessage)
        {
            IStrategyResult sr = BuildStandardStrategyResult(dataMessage);
            if (sr == null)
                return null;

            if (!PacketValidityCheckPassed(dataMessage))
            {
                LoggerManager.Warn($"Id {Id} - Packet formal validity check failed");
                sr.CommunicationResult = MeterCommunicationResult.NOK_MalformedPacket;
                return sr;
            }

            sr.CommunicationResult = DecryptPayload(dataMessage);
            if (sr.CommunicationResult != MeterCommunicationResult.OK_OK)
                return sr;

            try
            {
                BaseDataMan.EstraiDati(dataMessage, sr);
                SetupMeterReadings(sr);
                InsertTmOrRemoveMeasures(sr);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Id} - Error decoding push: {ex.Message}", ex);
                sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            }
            return sr;
        }

        /// <summary>
        /// Validazione formale del pacchetto ricevuto
        /// </summary>
        /// <returns></returns>
        protected virtual bool PacketValidityCheckPassed(PushMessage push)
        {
            return true;
        }

        protected virtual void SetupMeterReadings(IStrategyResult sr)
        {
            LoggerManager.Debug($"ID {Id} - No readings to setup");
        }

        protected virtual MeterCommunicationResult DecryptPayload(PushMessage dataMessage)
        {
            return MeterCommunicationResult.OK_OK;
        }

        protected IStrategyResult BuildStandardStrategyResult(PushMessage dataMessage)
        {
            if (dataMessage is null)
            {
                throw new ArgumentNullException(nameof(dataMessage));
            }
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceType);


            sr.MeterInfo.RxBytes = dataMessage.Payload?.Length ?? 0;
            sr.MeterInfo.RxPackets = 1;

            //Nota: Siccome nella specifica della nostra interfaccia è specificato il formato (EN13757-3:2011 §5.11)
            //mi aspetto che sia così e quindi faccio l'estrazione di conseguenza. Se il dato è raccolto dal nostro MQTTService
            //occorre che lì sia convertito in questo formato
            if (dataMessage.Info169 != null)
                sr.MeterInfo.RadioSignal1 = Abstractions.SharedHelpers.RadioLevel.ConvertRSSI(dataMessage.Info169.RSSI);

            try
            {
                sr.IDTLT = Id;
                sr.CommunicationStartTime = sr.CommunicationEndTime = (BaseDataMan as Packet_DataManager).BaseTime.ConvertUTCToRemoteTime(dataMessage.UtcTimestamp);
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {Id} - Error decoding data: {ex.Message}", ex);
                return null;
            }
            return sr;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            PushMessage tmp = new PushMessage()
            {
                Payload = (baseProtocol as IInitialMessage)?.Datagram,
                UtcTimestamp = DateTime.Now.ToUniversalTime()
            };
            return DecodeSinglePayload(tmp);
        }

        public override void Terminate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Strategy Stop");
        }

        /// <summary>
        /// Inserisce le misure nelle tracemeasure, se già presenti le rimuove dalla StrategyResult
        /// </summary>
        /// <param name="sr"></param>
        protected override void InsertTmOrRemoveMeasures(IStrategyResult sr)
        {
            MeasureGroup MisureAggregate = new MeasureGroup(OutType.Tot_Vm_g, new List<OutType>() {
                OutType.Tot_Vm_g,
                OutType.Tot_Vme_g,
                OutType.Tot_Vm_pf,
                OutType.Qm_max_g,
                OutType.T,
            });

            // OutType.Qm è con il proprio timestamp e quindi è come se fosse un istantaneo e non può essere compreso tra le misure aggregate       

            InsertTmOrRemoveMeasures(sr, MisureAggregate);
            if (sr.Trace?.Count > 0)
                InsertTmOrRemoveTrace(sr, OutType.Qm_1h);
        }

        //La offline della BaseStrategy invoca la  PostProcess del datamanager che non dovrebbe far nulla
        //public override void OffLineExecute(StrategyResult sr)
        //{
        //}
    }
}
