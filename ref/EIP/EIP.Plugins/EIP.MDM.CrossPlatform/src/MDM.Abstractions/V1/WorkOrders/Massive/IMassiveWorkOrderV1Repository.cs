using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.Tamm.Mappers.Erp.V1.EIP.MDM;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    public interface IMassiveWorkOrderV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalMassiveWorkOrderV1 Load(string id);
        InternalMassiveWorkOrderExtendedV1 LoadForExtended(string id);
        List<InternalMassiveWorkOrderV1> Search(InternalMassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        List<InternalMassiveWorkOrderExtendedV1> SearchForExtended(MassiveWorkOrderV1Filters filters, TrnSearchSettingsV1 settings);
        InternalMassiveWorkOrderV1 Create(InternalMassiveWorkOrderV1 dto);
        int ComputeAndUpdateStatistics(string id);
        List<InternalMassiveWorkOrderV1> MarkInProgressItems(string marker, DateTime creationThreshold, TrnSearchSettingsV1 settings);
        int UnmarkForCleanup(string cleanupTag);
        int Unmark(List<string> markers);

        int UpdateStatusInfo(string id, MdmMassiveWorkOrderStatus status, DateTime? endDate, string operatorDescription);
        Dictionary<string, AutomaticMassiveWorkOrderElectricSettingsV1Extended> GetAutomaticMassiveWorkOrderConfigurations();
        #region Automatic Massive workOrder
        List<InternalMassiveWorkOrderExtendedV1> SearchForAutomaticMassiveWorkOrder(string companyID, string camIdMarker);
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_InputAsync(string companyId, List<string> massiveWorkOrdersIds, DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, CancellationToken cancellationToken);
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_ProductionAsync(string companyId, List<string> massiveWorkOrdersIds, DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, CancellationToken cancellationToken);
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterNotExistingInMassiveWorkOrder_Output_ExchangeAsync(string companyId, List<string> massiveWorkOrdersIds, DateTime currentDateTime, bool addSupplyPointGroupInfo, int maxItemsPerIteration, CancellationToken cancellationToken);
        
        Task<List<SupplyPointMeterByReadingSignDataV1>> GetSupplyPointMeterWithWorkOrdersFailedFromAutomaticMassiveWorkOrderAsync(string companyId, List<string> massiveWorkOrdersIds, DateTime refDate, int maxItemsPerIteration, CancellationToken cancellationToken);
        List<InternalStatisticsMassiveWorkOrderV1> GetStatisticsForAutomaticMassiveWorkOrder(string companyId, DateTime date, OperationSign operationSign, int maxItems);
        AutomaticMassiveWorkOrderElectricSettingsV1Extended GetCompanyAutomaticMassiveWorkOrderConfigurations(string companyId);
        #endregion
    }
}
