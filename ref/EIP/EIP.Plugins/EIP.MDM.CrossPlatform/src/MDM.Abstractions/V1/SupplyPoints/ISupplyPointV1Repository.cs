using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints
{
    public interface ISupplyPointV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointV1 Load(MdmServiceKind service, string id);
        SupplyPointMainInfoV1 LoadByCode(string supplyPointCode);
        SupplyPointExtendedV1 LoadForExtended(MdmServiceKind service, string id);
        List<SupplyPointV1> Search(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings);
        List<SupplyPointExtendedV1> SearchForExtended(SupplyPointV1Constraints constraints, SupplyPointV1Filters filters, TrnSearchSettingsV1 settings);
        List<SupplyPointMainInfoV1> Search(string code, string mastercode, TrnSearchSettingsV1 settings);
        SupplyPointV1 Create(MdmServiceKind service, SupplyPointV1 dto);
        SupplyPointV1 Update(MdmServiceKind service, SupplyPointV1 dto);
        int Delete(MdmServiceKind service, string id);
        int DeleteForDataSet(MdmServiceKind service, List<string> idItems);
        SupplyPointReducedV1 LoadByCode(MdmServiceKind service, string supplyPointCode);

        int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, SupplyPointMasterfilesManagementSettingsV1> settingsByCompanies);
        MarkedData<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int updateTresholdInHours);
        int UpdateForDataChange(List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> items);
        int Delete(List<InternalCoreTablesExtension<InternalSupplyPointForTammSynchronizationV1>> items, long marker);
        void Unmark(long marker);
        void UnmarkForCleanup(long marker);
    }
}
