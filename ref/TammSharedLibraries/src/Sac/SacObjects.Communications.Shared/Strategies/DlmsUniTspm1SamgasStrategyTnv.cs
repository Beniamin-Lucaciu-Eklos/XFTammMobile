using System;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspm1SamgasStrategyTnv : DlmsUniTspm1FiorentiniSsmStrategyTnv
    {
        public DlmsUniTspm1SamgasStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica) : base(protocol, anagrafica)
        {
            BaseDataMan = new DlmsUniTspm1SamgasDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ, DeviceFirmwareVersion);
        }

        // i nuovi Fiorentini sono a norma quindi non è invertito il significato del B6
        protected override UInt16 UpdatePGVbit(UInt16 x)
        {
            return (UInt16)(x ^ 0x40);
        }
    }
}
