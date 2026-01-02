using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.Hourly
{
    public interface IUnknownHourlyLoadProfileExportV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        int MarkForSendToMdm2(long marker, int maxItems);
        List<InternalUnknownHourlyLoadProfileExportedV1> GetMarkedItemsForMdm2(long marker);
        void FinalizeExportedItemsToMdm2(long marker, Dictionary<long, InternalUnknownHourlyLoadProfileExportedSentToMDM2V1> hourlyLoadProfilesSentToMdm2);
        int UnknownHistoricalHourlyLoadProfilesExportedCleanup(uint thresholdDays, int maxItems);
    }
}
