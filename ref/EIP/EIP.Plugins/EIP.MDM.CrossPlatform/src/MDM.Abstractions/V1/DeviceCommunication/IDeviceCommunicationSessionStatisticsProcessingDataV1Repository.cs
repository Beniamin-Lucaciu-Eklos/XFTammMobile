using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication
{
    public interface IDeviceCommunicationSessionStatisticsProcessingDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        int MarkItemsForReporting(long marker, int maxItems);

        void InsertIntoReportingTable(long marker);

        void Unmark(long marker);

        int MarkForAlarmsProcessing(long marker, int maxItems);

        int ChangeStatusAndLog(long marker, MdmDeviceCommunicationStatus currentStatus, MdmDeviceCommunicationStatus newStatus, bool onlyUnrecognizedDevices = false, bool clearPtag = true);

        int DeleteProcessedItems(long marker, MdmDeviceCommunicationStatus status);

        int HistoryCleanup(uint thresholdDays, int maxItems);
        void InsertIntoProcessingForAlarms(long marker, Dictionary<string, List<MdmServiceKind>> enabledServicesByIdn);
    }
}
