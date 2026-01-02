using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings
{
    public interface IReadingRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalReadingRawDataV1 Create(InternalReadingRawDataV1 dto);
        InternalTammMobileReadingRawDataV1 CreateTammMobile(InternalTammMobileReadingRawDataV1 dto);
        int MarkNewItems(long marker, int maxItems);
        List<InternalReadingRawDataV1> CreateForDataSet(List<InternalReadingRawDataV1> items);
        List<InternalTammMobileReadingRawDataV1> CreateForTammMobileDataSet(List<InternalTammMobileReadingRawDataV1> items);
        void ProcessItems(long marker);        
        void DeleteProcessedItems(long marker);
        void UnmarkForCleanup(long marker);

        List<InternalReadingRawDataV1> MapInternalReadingRawDataV1(WorkOrderReadingElectricContentV1 woContent, ITrnContext context);
        List<ReadingData> BuildReadingData(List<InternalReadingRawDataV1> readings, string supplyPointCode, ITrnContext context, string deviceSerialNumber = null);

        int UnmarkRejectedForCleanup(long cleanupMarker);
        int MarkForImportMobileRejectedData(long marker, int maxItems);
        int TryImportMobileRejectedData(long marker, int maxItems);
        int UpdateVerificationDateAndUnmark(long marker);
    }
}
