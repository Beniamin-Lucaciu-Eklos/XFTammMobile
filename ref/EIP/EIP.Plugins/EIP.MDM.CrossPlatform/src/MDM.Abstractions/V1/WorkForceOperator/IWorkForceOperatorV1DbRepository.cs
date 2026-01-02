using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator
{
    public interface IWorkForceOperatorV1DbRepository : IMdmRepository<IMdmUnitOfWork>
    {
        int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItemsPerIteration, Dictionary<string, List<string>> enabledTriggersForCompanies);

        void UnmarkForCleanup(long marker);

        MarkedData<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateThresholdInHours, IEnumerable<string> companyIdsWithEnabledTriggers);

        int UpdateForDataChange(List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> items);

        int Delete(List<InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>> items, long marker);

        void Unmark(long marker);

        List<WorkForceOperatorV1> Search(WorkForceOperatorV1Constraints constraints, WorkForceOperatorV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
