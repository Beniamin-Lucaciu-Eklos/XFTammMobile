using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SmsCplRxStrategy : CtrV8SmsBaseRxStrategy
    {                
        public CtrV8SmsCplRxStrategy(CtrV8SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            TimeZoneHelper.Zone deviceZoneCode = remoteZoneCode;
            BaseDataMan = new CtrV8CplDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            return Execute(communicationMode, new CtrFunctions[] { CtrFunctions.IDENTIF_V8, CtrFunctions.VOLUNTARY_V8 }, CtrFunctions.IDENTIF_V8);
        }
    }
}
