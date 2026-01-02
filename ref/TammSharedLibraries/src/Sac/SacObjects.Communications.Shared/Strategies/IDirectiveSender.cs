using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PersistentStore;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public interface IDirectiveSender
    {
        void ExecuteDirectives(StrategyRegistryEnhanced dirStrategyRegistry, ModemRequestMode requestMode);

        void ExecuteCommands(/*StrategyRegistry cmdStrategyRegistry, ModemRequestMode requestMode*/);

        void CommunicateFeedBack(bool sent, byte[] smsData);
    }
}
