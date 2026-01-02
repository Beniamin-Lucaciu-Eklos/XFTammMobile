using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SiconiaNbIoTStrategyTnv : DlmsUniTspp4MeteritaliaStrategyTnv  
    {
        public DlmsUniTspp4SiconiaNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            ConfigurationRequired = false;
            PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = true;
            CF_For_Billing = 49;
            IsGetWithListSupported = false;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 6;
            SetProtocolBehaviourForNbiotDevice();
            GestoreClock = new ClockHandlerUnixShiftTnv(this);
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


        #region Periodiche
        protected override void HandleMeteritaliaBehavior()
        {
            //Non serve, è una cosa specifica del MeterItalia da cui deriva 
        }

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
        }

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica lenta (ogni PUPP giorni)
        /// </summary>
        /// <param name="EntityToRead"></param>
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
        }

        #endregion Periodiche


        #region Eventi

        //Simile a quella base, solo che se si ottiene un errore 'OtherReason' si continuano a chiedere gli altri blocchi. 
        //Per farlo, si ritorna una lista vuota. Questo perchè si è scoperto che se il SICONIA_NBIOT non ha gli eventi,
        //invece che mandare un array vuoto, manda un 'Otherreason'
        protected override List<MeterEvent> ReadEventsBlock(DlmsObjectId logProfileId, DlmsObjectId CounterId, object fromEventCode, object toEventCode)
        {
            DlmsReceivedData DlmsData = AskValue(logProfileId, CounterId, fromEventCode, toEventCode);

            if (DlmsData == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - No correct answer to event request");
                return null;
            }
            if (DlmsData.DlmsResult == DlmsResult.OtherReason)
            {
                //Si ritorna lista vuota
                return new List<MeterEvent>();
            }
            if (DlmsData.ArrayElements < 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received answer for Event request is NOT an array!");
                return null;
            }
            if (DlmsData.ArrayElements == 0)
            {
                //è arrrivato un array vuoto, improbabile visto il motivo dell'override
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Zero events found");
                return new List<MeterEvent>();
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Received {DlmsData.ArrayElements} event(s)");
            List<MeterEvent> ListMeterEvent = dlmsBaseDataManagerTnv.EventLogsImmediateExtract(logProfileId, DlmsData, anagrafica.IDTLT);
            return ListMeterEvent;
        }

        #endregion Eventi


        /*In attesa di File imagine per integrazione Aggiornamento Firmware.*/

        public override void End()
        {
            dlmsProtocolTnv.EndSession(false);
        }


        #region Comandi

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsSiconiaNbIoTCommandsFromMdmTnv(this);
            }
        }

        public class UniTsSiconiaNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv  
        {
            public UniTsSiconiaNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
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

        #endregion Comandi
    }
}