using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4SonataNbIoTStrategyTnv : DlmsUniTs12StrategyTnv  // Clyde CS
    {
        public DlmsUniTspp4SonataNbIoTStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 5;
            BaseDataMan = new DlmsUniTspp4SonataDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan.EventsInfoMapper = EventInfoMapper;
        }

        protected override bool DBaseReadRequired
        {
            get { return false; }
        }

        protected override bool SnapshotReadRequired(IStrategyResult sr)
        {
            return false;
        }

        //PERIODICHE - Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.VF_SONATA, DlmsAttributeId.Attr2));
        }
    }
}
