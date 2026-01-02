using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalDeviceCommunicationSessionStatisticsRawDataV1 Create(InternalDeviceCommunicationSessionStatisticsRawDataV1 dto);

        int MarkNewItems(long marker, int maxItems);
        void ImportItemsForProcessing(long marker);
        void DeleteProcessedItems(long marker);
        void UnmarkItems(List<long> markers);
        void UnmarkForCleanup(long marker);

        int MarkDeviceCommunicationsForStatistics(long marker, uint dailyDeviceCommunicationStatisticsThreshold, int maxItems);
        void ImportDailyDeviceCommunicationStatisticItems(long marker);
        void DeleteProcessedDailyDeviceCommunicationStatisticItems(long marker);
        void UnmarkDailyDeviceCommunicationStatisticForCleanup(long marker);

        void CreateExpectedDailyDeviceCommunications(List<InternalDeviceExpectedCommunicationSessionStatisticsV1> expectedCommunications);
        void DeleteExpectedDailyDeviceCommunicationsGreaterOrEqualThanDay(string warehouseDeviceId, DateTime day);
    }
}
