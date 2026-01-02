using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour
{
    public interface IQuarterHourLoadProfileRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalQuarterHourLoadProfileRawDataV1 Create(InternalQuarterHourLoadProfileRawDataV1 dto);
        List<InternalQuarterHourLoadProfileRawDataV1> CreateForDataSet(List<InternalQuarterHourLoadProfileRawDataV1> items);

        int MarkNewItems(long marker, int maxItems);
        void InsertIntoProcessingTable(long marker);
        void DeleteProcessedItems(long marker);
        void UnmarkForCleanup(long marker);
    }
}
