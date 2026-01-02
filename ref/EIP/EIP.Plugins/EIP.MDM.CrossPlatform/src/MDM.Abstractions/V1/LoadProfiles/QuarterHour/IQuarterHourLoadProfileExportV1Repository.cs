using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    public interface IQuarterHourLoadProfileExportV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        int MarkForSendToMcdm(long marker, int maxItems);
        int MarkForSendToMdmm(long marker, int maxItems);
        List<InternalQuarterHourLoadProfileV1> GetMarkedItems(long marker);
        List<InternalQuarterHourLoadProfileV1> GetMarkedItemsForMdmm(long marker);
        void FinalizeExportedItemsToMdmm(long marker);
        int SendToMcdm(long marker, List<KeyValuePair<string, MdmLoadProfileValidityRawData>> companyValidityConfiguration);
    }
}