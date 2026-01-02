using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4SiconiaNbiotStrategy : Dlms_UNITSpp4_Meteritalia_Strategy  
    {
        public DlmsUnitsPP4SiconiaNbiotStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            ConfigurationRequired = false;
            PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = true;
            CF_For_Billing = 49;
            IsGetWithListSupported = false;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 6;
            SetProtocolBehaviourForNbiotDevice();
            GestoreClock = new ClockHandlerUnixShift(this);
        }

        #region FrameCounter

        //Override necessario per contrastare l'override ereditato da DlmsUniTspp4MeteritaliaStrategyTnv che 
        //fa eseguire l'associazione pubblica. Così facendo si risparmiano 3 pacchetti per ogni comunicazione.

        //[Lorenzo]Nota: sarebbe interessante capire se, piuttosto che aggiungere un nuovo override, non abbia più senso
        //cambiare la derivazione. Tuttavia la classe dalla quale deriva attualmente è particolarmente grossa,
        //quindi è più facile fare così, anche se forse meno corretto
        protected override uint? FrameCounterReadLocal()
        {
            return (uint?)anagrafica.Parameters.parameters.FCON;
        }

        #endregion FrameCounter


        #region periodiche
        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica veloce (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr3));
            //EntitiesToRead.Add((DlmsObjectId.AntiFraudTotalizer, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.SynchronizationRegister, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.EventCounter, DlmsAttributeId.Attr2));
        }

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntityToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
            //Rispetto al vecchio ho aggiunto PDR e OFG
        }
        #endregion

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTsSiconiaNbiotCommandsFromMdm(this);
            }
        }


        /*In attesa di File imagine per integrazione Aggiornamento Firmware.*/

        public override void End()
        {
            _Protocol.EndSession(false);
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class UniTsSiconiaNbiotCommandsFromMdm : UniTs12CommandsFromMdm  // Clyde CS
        {
            public UniTsSiconiaNbiotCommandsFromMdm(DlmsBaseStrategy strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
            { }

            protected override byte GetTransport_service(UNITSType type)
            {
                return 0xFF;
            }

            protected override void NullifyAuthenticationCredentials(DataParametersBuilder data)
            {
                data.OpenStructure();
                data.AddOctetString(string.Empty);
                data.AddOctetString(string.Empty);
                data.CloseStructure();
            }

        }
    }
}
