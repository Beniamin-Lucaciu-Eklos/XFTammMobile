using System.Threading.Tasks;
using System.Threading;
using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;

namespace Terranova.EIP.Plugin.MDM.Tests.BL.Services.Mocks
{
    public class CommandV1ServiceWithFakeEipAuthToken : CommandV1Service
    {
        public CommandV1ServiceWithFakeEipAuthToken(ICommandV1Repository repoCommands, ICommandRawDataV1Repository repoBufferedCommands, ITammMobileWorkOrderV1Repository tammMobileRepository, ISwSettingV1Repository repoSwSettings, IReadingV1Repository repoReadings, IEnelTwoBeatCommandV1Repository repoEnelTwoBeatXml, IStandardHesIntegrationCommandV1Repository repoStandardHesIntegrationXml, ITerranovaWorkForceV1Repository repoTerranovaWorkForce) : base(repoCommands, repoBufferedCommands, tammMobileRepository, repoSwSettings, repoReadings, repoEnelTwoBeatXml, repoStandardHesIntegrationXml,repoTerranovaWorkForce)
        {
        }

        public override async Task NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(int maxItemsPerIteration, int maxIterations, CancellationToken cancellationToken)
        {
            Func<string, string> GetCompleteLogMessage = (message) => { return $"{nameof(NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async)}: {message}"; };

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("START Scheduler Instance"));

            maxItemsPerIteration = ApplyDefaultMaxItemsPerIterationIfNeeded(maxItemsPerIteration);

            maxIterations = ApplyDefaultMaxIterationsIfNeeded(maxIterations);

            Func<string> getEipAuthToken = () => "fakeToken";

            await NotifyStandAloneCommandsOutcomeToTerranovaWorkForceAsync(maxItemsPerIteration, maxIterations, cancellationToken, getEipAuthToken)
                    .ConfigureAwait(false);

            UnitOfWork.Logger.WriteDebug(GetCompleteLogMessage("END Scheduler Instance"));
        }
    }
}
