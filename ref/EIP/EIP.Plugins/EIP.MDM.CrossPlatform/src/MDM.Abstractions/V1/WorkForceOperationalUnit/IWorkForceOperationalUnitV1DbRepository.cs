using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit
{
    public interface IWorkForceOperationalUnitV1DbRepository : IMdmRepository<IMdmUnitOfWork>
    {
        int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItemsPerIteration, Dictionary<string, List<string>> enabledTriggersForCompanies);

        MarkedData<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> MarkNewItems(long marker, int maxItemsPerIteration, int updateThresholdInHours, IEnumerable<string> companyIdsWithEnabledTriggers);

        int UpdateForDataChange(List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> items);

        void UnmarkForCleanup(long marker);

        void Unmark(long marker);

        int Delete(List<InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>> deletedItems, long marker);

        List<WorkForceOperationalUnitV1> Search(WorkForceOperationalUnitV1Constraints constraints, WorkForceOperationalUnitV1Filters filters, TrnSearchSettingsV1 settings);
    }
}
