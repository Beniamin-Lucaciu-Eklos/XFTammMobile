using Terranova.CrossPlatform.Core.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware.Hes
{
    public interface IFirmwareV1HesRepository : ITrnRepository<IMdmUnitOfWork>
    {
        bool AlignFirmware(InternalDeviceFirmwareV1 firmware);
    }
}
