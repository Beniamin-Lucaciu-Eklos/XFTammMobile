using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Meters;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeters
{
    public interface ISupplyPointMeterV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        SupplyPointMeterV1 Load(MdmServiceKind service, string id);
        InternalSupplyPointMeterV1 LoadForInternal(MdmServiceKind service, string companyId, string supplyPointCode, string meterSerialNumber);
        List<SupplyPointMeterV1> Search(SupplyPointMeterV1Constraints constraints, SupplyPointMeterV1Filters filters, TrnSearchSettingsV1 settings);
        List<SupplyPointMeterV1> Search(MdmServiceKind service, MeterV1 dto, TrnDateTimeFilter existenceDate);
        List<InternalSupplyPointMeterV1> SearchForInternal(TrnStringFilter deviceId, TrnStringFilter supplyPointId, TrnStringFilter supplyPointCode, TrnSearchSettingsV1 settings);
        SupplyPointMeterV1 Create(MdmServiceKind service, SupplyPointMeterV1 dto);
        SupplyPointMeterV1 Update(MdmServiceKind service, SupplyPointMeterV1 dto);
        int Delete(MdmServiceKind service, string id);

        int CreateMissingRowsFromMasterTableToTammExtendedTable(int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies);
        MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> MarkNewItems(long marker, int maxItems, int processLinesOlderInHour, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies);
        MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> MarkNewItemsBySupplyPoint(long marker, int maxItems, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies);
        MarkedData<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> MarkChangedItemsBySupplyPoint(long marker, int maxItems, int updateTresholdInHours, Dictionary<string, List<MdmServiceKind>> managedMasterfilesOfAllCompanies);

        int UpdateForDataChange(List<InternalCoreTablesExtension<InternalSupplyPointMeterForTammSynchronizationV1>> items, string updateDate);
        void Unmark(long marker);
        void UnmarkForCleanup(long marker);
        void UnmarkSupplyPointForMMU(long marker, string updateDate);
        void UnmarkForCleanupForMMU(long marker);
    }
}
