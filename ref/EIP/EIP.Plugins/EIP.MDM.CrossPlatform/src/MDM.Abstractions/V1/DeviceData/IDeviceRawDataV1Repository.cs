using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData
{
    public interface IDeviceRawDataV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalDeviceRawDataV1 Create(InternalDeviceRawDataV1 dto);

        int MarkNewItems(string marker, int maxItems);
        void ImportRunningItems(string marker);
        void DeleteProcessedItems(string marker);
        //void UnmarkItems(MdmDeviceDataStorageKind typeStore, List<string> markers);
        void UnmarkForCleanup(string marker);

        string GetCustomCodePrefix();
    }
}