using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;

namespace SACObjects.Communications.Strategies
{
    public class KamstrupFlowIQNbiotStrategy : KamstrupNbiotBaseStrategy
    {
        public KamstrupFlowIQNbiotStrategy(KAMPProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new PacketKamstrupFlowIQDataManager((TimeZoneHelper.Zone)anagrafica.TMZ, TimeSpan.FromHours(anagrafica.OFGC));
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.Qm_max_g:
                    return 0;
                default:
                    return -1;
            }
        }

        protected override ModuleMode Modulo => ModuleMode.ModuloC;

    }
}
