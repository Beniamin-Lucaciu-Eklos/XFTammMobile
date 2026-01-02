using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Reports;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware
{
    public interface IDeviceFirmwareV1UnitOfWork : IReportV1UnitOfWork<ITrnConstraints, DeviceFirmwareInfoV1Filters>
    {
        IDeviceFirmwareV1Service DeviceFirmwareV1Service { get; }
        IUserFileV1Service UserFileV1Service { get; }
    }
}
