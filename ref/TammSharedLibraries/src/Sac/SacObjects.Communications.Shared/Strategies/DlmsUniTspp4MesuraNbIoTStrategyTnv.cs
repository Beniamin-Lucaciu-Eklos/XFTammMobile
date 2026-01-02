using PersistentStore;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4MesuraNbIoTStrategyTnv : DlmsUniTspp4MesuraStrategyTnv  // Clyde CS
    {
        public DlmsUniTspp4MesuraNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            CF_For_Billing = 49;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 5;
            SetProtocolBehaviourForNbiotDevice();
            GestoreClock = new ClockHandlerUnixShiftTnv(this);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
        }

        #region periodiche

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica.
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            //Commentato richiesta LTE  e ECL In attesa di riscontro da Cavagna. (il meter risponde con Object Unavailable)
            //EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.LTE_MONITORING, DlmsAttributeId.AttrMinus3));
        }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2));
        }

        #endregion

        public override void End()
        {
            dlmsProtocolTnv.EndSession(false);
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsMesuraNbIoTCommandsFromMdmTnv(this);
            }
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsMesuraNbIoTCommandsFromMdmTnv : UniTs12CommandsFromMdmTnv  // Clyde CS
    {
        public UniTsMesuraNbIoTCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy, true, false, UNITSType.UDP_NBIOT)
        { }

        protected override byte GetTransport_service(UNITSType type)
        {
            return 0xFF;
        }
    }
}
