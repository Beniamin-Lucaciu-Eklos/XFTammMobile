using SharedDataStore;
using System.Collections.Generic;

namespace SACObjects.Communications.Listeners
{
    //TODO [SAC_SHARED] to be registered
    public interface IDirectiveManager
    {
        List<StrategyCommand> GetCommands(string idtlt);

        bool DirectiveExecute(List<StrategyCommand> c, string path);

        void CommandExecuted(StrategyCommand executedCommand);

        void Run();

        void Terminate();
    }
}