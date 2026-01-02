using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceEvents
{
    public interface IDeviceEventRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalDeviceEventRawDataV1 Create(InternalDeviceEventRawDataV1 item);
        InternalTammMobileDeviceEventRawDataV1 CreateTammMobile(InternalTammMobileDeviceEventRawDataV1 item);
        List<InternalDeviceEventRawDataV1> CreateForDataSet(List<InternalDeviceEventRawDataV1> items);
        List<InternalTammMobileDeviceEventRawDataV1> CreateForTammMobileDataset(List<InternalTammMobileDeviceEventRawDataV1> items);
        int MarkItems(long marker, int maxItems);
        void ProcessItems(long marker);
        void DeleteItems(long marker);
        void UnmarkForCleanup(long marker);

        int UnmarkRejectedForCleanup(long cleanupMarker);
        int MarkForImportMobileRejectedEvents(long marker, int maxItems);
        int TryImportMobileRejectedEvents(long marker, int maxItems);
        int UpdateVerificationDateAndUnmark(long marker);
    }
}
