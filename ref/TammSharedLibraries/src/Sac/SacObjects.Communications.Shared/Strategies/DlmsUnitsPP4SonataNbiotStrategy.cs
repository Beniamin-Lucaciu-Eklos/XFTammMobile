using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUnitsPP4SonataNbiotStrategy : DlmsUnits12Strategy  // Clyde CS
    {
        public DlmsUnitsPP4SonataNbiotStrategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 5;
            BaseDataMan = new DlmsUnitsPP4SonataDataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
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
