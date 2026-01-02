using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1
{
    public partial class MdmTelemanagementServices : IMdmTelemanagementServices
    {
        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(int maxItemsPerIteration)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatQueues(maxItemsPerIteration);
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(int maxItemsPerIteration)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildSingleSendStrategyWorkOrderCommandsForEnelTwoBeatWS(maxItemsPerIteration);
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(int maxItemsPerIteration)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildSingleSendStrategyWorkForceOrderCommandsForEnelTwoBeat(maxItemsPerIteration);
        }

        public List<QueueCommandV1> MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(int maxItemsPerIteration)
        {
            return _svcWorkOrderV1.Value.MarkAndBuildGroupedSendStrategyWorkOrderCommandsForEnelTwoBeat(maxItemsPerIteration);
        }

        public List<QueueCommandV1> BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(List<InternalCommandHesV1> commands, CommandTargetTechnology commandTargetTechnology)
        {
            return _svcCommandV1.Value.BuildQueueCommandsForEnelTwoBeatSingleSendStrategy(commands, commandTargetTechnology);
        }

        public List<QueueCommandV1> MarkAndBuildSingleSendStrategyStandAloneCommandsForEnelTwoBeat(int maxItemsPerIteration, CommandTargetTechnology commandTargetTechnology)
        {
            return _svcCommandV1.Value.MarkAndBuildSingleSendStrategyCommandsForEnelTwoBeat(maxItemsPerIteration, commandTargetTechnology);
        }
    }
}
