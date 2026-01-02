using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public interface IUnknownDeviceEventExportV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        int MarkForSendToMdm2(long marker, int maxItems);
        List<InternalUnknownDeviceEventExportedV1> GetMarkedItemsForMdm2(long marker);
        void FinalizeExportedItemsToMdm2(long marker, Dictionary<long, InternalUnknownDeviceEventExportedSentToMDM2V1> deviceEventsSentToMdm2);
        int UnknownHistoricalDeviceEventsExportedCleanup(uint thresholdDays, int maxItems);
    }
}
