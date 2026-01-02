using SharedDataStore;
using SACObjects.Communications.Protocols;
using System;

namespace SACObjects.Communications.Strategies
{
    public class CtrV8SmsIgsTxStrategy : CtrV8SmsBaseTxStrategy
    {
        public CtrV8SmsIgsTxStrategy(CtrV8SmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
        }

        protected override DateTime TableTraceDateLimit(DateTime when)
        {
            //PERCHE' si usa ieri invece di when?
            return DateTime.Now - TimeSpan.FromDays(1);
        }

        protected override DateTime BuildDataRifPerBackupQueriesForTableTraceC(DateTime when)
        {
            return when;
        }
    }
}
