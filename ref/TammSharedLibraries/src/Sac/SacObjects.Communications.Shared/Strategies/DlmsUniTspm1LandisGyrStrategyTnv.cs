using System;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspm1LandisGyrStrategyTnv : DlmsUniTspm1StrategyTnv
    {
        public DlmsUniTspm1LandisGyrStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            BaseDataMan = new DlmsUniTspm1LandisGyrDataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);
        }
    }
}
