using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public interface IUnknownReadingExportV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        int MarkForSendToMdm2(long marker, int maxItems);
        List<InternalUnknownReadingExportedV1> GetMarkedItemsForMdm2(long marker);
        void FinalizeExportedItemsToMdm2(long marker, Dictionary<long, InternalUnknownReadingExportedSentToMDM2V1> readingsSentToMdm2);
        int UnknownHistoricalReadingsExported(uint thresholdDays, int maxItems);
    }
}