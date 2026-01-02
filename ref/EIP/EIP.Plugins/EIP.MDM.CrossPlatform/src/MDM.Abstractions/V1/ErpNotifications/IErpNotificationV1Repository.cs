using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    public interface IErpNotificationV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<InternalErpNotificationV1> MarkForProcessing(List<string> companyIdItemsEnabledForRetiEnergia, string marker, TrnStringArrayFilter notificationType, TrnSearchSettingsV1 settings);
        List<InternalErpNotificationV1> MarkForNotification(List<string> companyIdItemsEnabledForRetiEnergia, string marker, TrnStringArrayFilter notificationType, TrnSearchSettingsV1 settings);
        int Unmark(List<string> markers);
        int CreateMissingRowsForRetiEnergiaCommissioning(List<string> companyIdItemsEnabledForRetiEnergia);
        int CreateMissingRowsForRetiEnergia2GEnabling(List<string> companyIdItemsEnabledForRetiEnergia);
        int CreateMissingRowsForRetiEnergiaWorkOrdersPerformance(List<string> companyIdItemsEnabledForRetiEnergia);
        int BulkUpdateForProcessedItems(List<InternalProcessedErpNotificationV1> processedErpNotifications);
        int BulkUpdateForSentItems(List<InternalSentErpNotificationV1> sentErpNotifications);
        ErpNotificationMainInfoV1 Create(ErpNotificationRequestV1 dto);
        int UnmarkForCleanup(string cleanupMarker, TrnStringArrayFilter code);
    }
}
