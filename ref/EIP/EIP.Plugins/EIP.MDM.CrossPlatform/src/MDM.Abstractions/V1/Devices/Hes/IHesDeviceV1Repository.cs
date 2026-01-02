using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Hes
{
    public interface IHesDeviceV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        HesDeviceSaveOutcomeV1 CreateDevice(HesDeviceMainInfoV1 deviceInfo);
        HesDeviceSaveOutcomeV1 UpdateDeviceInfo(HesDeviceUpdateInfoV1 deviceInfo);
        HesProtocolCodesUpdateOutcomeV1 SaveHesProtocolCodes(string disco, IEnumerable<string> protocolCodes);
        HesDeviceDeleteOutcomeV1 DeleteDevice(string RemoteReadingId, bool forceDeletion=false);
    }
}
