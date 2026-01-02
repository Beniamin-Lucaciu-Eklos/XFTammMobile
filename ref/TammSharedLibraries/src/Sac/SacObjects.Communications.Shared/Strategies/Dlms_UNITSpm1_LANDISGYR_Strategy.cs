using System;
using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpm1_LANDISGYR_Strategy : Dlms_UNITSpm1_Strategy
    {
        public Dlms_UNITSpm1_LANDISGYR_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica)
            : base(protocol, anagrafica)
        {
            //BaseDataMan = new Dlms_UNITSpm1_LANDISGYR_DataManager(TimeZoneHelper.OFG_STANDARD_GAS, (TimeZoneHelper.Zone)anagrafica.TMZ);
            BaseDataMan = new Dlms_UNITSpm1_LANDISGYR_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);
        }
    }
}
