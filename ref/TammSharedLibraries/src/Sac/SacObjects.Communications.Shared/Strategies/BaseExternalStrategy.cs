using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.Strategies
{
    public abstract class BaseExternalStrategy : BaseStrategy, IPacketDecode
    {
        public BaseExternalStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandscontainer)
            : base(protocol, anagrafica, commandscontainer)
        { }

        //Required by IPacketDecode: used in RT communication
        //Usually there is no need to change the code in this method
        public IStrategyResult DecodeSinglePayload(PushMessage dataMessage)
        {
            //Set required values
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            try
            {
                sr.IDTLT = anagrafica.IDTLT;
                sr.InternalInfo = new ExtraInfo();
                sr.InternalInfo.KPDR = anagrafica.KPDR;                                    //Required for CTV management
                sr.CommunicationStartTime = dataMessage.UtcTimestamp.ToLocalTime();       //SAC connection timestamp
                sr.CommMode = CommunicationMode.Asynchronous;
                if (dataMessage.Payload != null)
                {
                    sr.MeterInfo.RxBytes = dataMessage.Payload.Length;
                    sr.MeterInfo.RxPackets = 1;
                }
            }
            catch (Exception)
            {
                return null;
            }
            //Fill with received measures
            DecodeSinglePayload(sr, dataMessage);
            return sr;
        }

        protected abstract void DecodeSinglePayload(IStrategyResult sr, PushMessage dataMessage);

        public abstract List<PreProtected_BaseRequest> GenerateRequests(IEnumerable<IStrategyResult> Risultati, bool DaysLimitationActive, bool FlagCF20SkipActive);
        public abstract void PostProcessResults(List<IStrategyResult> Risultati);

        //Metodo richiesto da IPacketDecode
        public string Id { get { return anagrafica.IDTLT; } }
        public string KPDR { get { return anagrafica.KPDR; } }

    }

    public abstract class BaseExternalPacketStrategy : BaseExternalStrategy, IPacketEncode
    {
        public BaseExternalPacketStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandscontainer)
            : base(protocol, anagrafica, commandscontainer)
        { }

        #region Dummy methods for the Receiving Service (TCP)

        /// <summary>
        /// Main method with the right sequence of requests to collect all the information.
        /// </summary>
        /// <param name="communicationMode">Type of communication</param>
        /// <returns>Results container</returns>
        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Special operation executed at the end of the communication
        /// </summary>
        public override void End()
        {
            //Insert here special optional commands to send at the end of the communication
            //...

            return;
        }

        /// <summary>
        /// Special operation executed to force a disconnection. Usually unused. Called in other task to terminate an ongoing communication (method Execute)
        /// </summary>
        public override void Terminate()
        {
            //Insert here special optional commands to terminate the communication
            //...
            return;
        }

        #endregion

        public abstract int BuildPreProtectedManagementCommand(PreProtected_BaseRequest mcr); //IPacketEncode
    }
}