using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit
{
    public interface IWorkForceOperationalUnitV1Service : IMdmService<IMdmUnitOfWork>
    {
        Task SynchronizeFromMasterTableToTammExtendedTableAsync(int maxItemsPerIteration, int maxIterations, Dictionary<string, List<string>> enabledTriggersForCompanies, CancellationToken cancellationToken);

        Task CheckDataChangeForTriggerCreationAsync(int maxItemsPerIteration, int maxIterations, Dictionary<string, List<string>> enabledTriggersForCompanies, int updateThresholdInHours, CancellationToken cancellationToken);

        TrnDataOutcome<TrnDtoCollection> SearchForApi(WorkForceOperationalUnitV1Constraints constraints, WorkForceOperationalUnitV1Filters filters, TrnSearchSettingsV1 settings);

        List<WorkForceOperationalUnitV1> Search(WorkForceOperationalUnitV1Constraints constraints, WorkForceOperationalUnitV1Filters filters, TrnSearchSettingsV1 settings);

    }
}
