using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace SACObjects.Communications.Strategies
{
    public class KamstrupMulticalNbIoTStrategy : KamstrupNbiotBaseStrategy
    {
        public KamstrupMulticalNbIoTStrategy(KAMPProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
        : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new PacketKamstrupMulticalDataManager((TimeZoneHelper.Zone)anagrafica.TMZ, TimeSpan.FromHours(anagrafica.OFGC));
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            switch (Grandezza)
            {
                case OutType.EHeat:
                    return 0;
                case OutType.Tot_Vm:
                    return 1;
                default:
                    return -1;
            }
        }

        protected override ModuleMode Modulo => ModuleMode.ModuloC1;

        protected override byte[] RebuildDataMessage(byte[] buffer)
        {
            byte[] result = base.RebuildDataMessage(buffer);
            return result.Take(result.Length - 2).ToArray(); // Remove final Crc.
        }
    }
}
