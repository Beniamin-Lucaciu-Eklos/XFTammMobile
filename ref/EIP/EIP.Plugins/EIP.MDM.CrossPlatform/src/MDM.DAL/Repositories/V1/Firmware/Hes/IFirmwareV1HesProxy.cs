using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Firmware.Hes
{
    public interface IFirmwareV1HesProxy : IDisposable
    {
        bool AlignFirmware(InternalDeviceFirmwareV1 firmware);
    }
}
