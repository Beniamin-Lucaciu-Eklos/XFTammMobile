using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.Tamm.Abstractions.Devices;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmDeviceDiagnosticServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        DeviceRawDataV1 CreateDeviceRawData(DeviceRawDataV1 dto, MdmExternalSoftware source, DateTime? receivingDate, MdmDataSourceKind dataSourceKind);
    }
}
