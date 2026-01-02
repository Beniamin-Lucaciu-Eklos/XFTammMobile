using SACObjects.Communications.Protocols;
using SharedDataStore;

namespace SACObjects.Communications.Strategies
{
    public class NotSupportedStrategy : BaseStrategy
    {
        public NotSupportedStrategy(BaseProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandscontainer)
            : base(protocol, anagrafica, commandscontainer) { }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = Abstractions.SacApplication.Current.CreateStrategyResult();
            sr.CommunicationResult = MeterCommunicationResult.KO_InternalError;
            return sr;
        }
        public override void Terminate()
        {
        }
    }
}
