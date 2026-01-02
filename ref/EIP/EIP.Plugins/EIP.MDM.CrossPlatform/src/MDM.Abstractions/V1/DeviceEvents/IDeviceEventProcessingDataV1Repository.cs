using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public interface IDeviceEventProcessingDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalDeviceEventProcessingDataV1 Create(InternalDeviceEventProcessingDataV1 item);
        List<InternalDeviceEventProcessingDataV1> CreateForDataSet(List<InternalDeviceEventProcessingDataV1> items);
        int MarkItems(long marker, int maxItems, MdmDeviceEventProcessingStatus status);
        MarkedData<InternalDeviceEventToIncludeInAlarmProcessingV1> MarkItemsForAlarmProcessing(long marker, int maxItems, MdmDeviceEventProcessingStatus status);
        int ChangeStatus(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus);
        int DeleteProcessedAndLog(long marker, MdmDeviceEventProcessingStatus currentStatus, MdmDeviceEventProcessingStatus newStatus);
        void InsertIntoReportingTable(long marker);
        void Unmark(long marker);
        void UnmarkForCleanup(long marker);
        int ImportEventsForAlarmProcessing(long marker, IEnumerable<InternalDeviceEventToIncludeInAlarmProcessingV1> eventsToImport);
        int HistoryCleanup(uint thresholdDays, int maxItems);
    }
}
