using DBEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace TammMobile.Core.Devices
{
    public enum DeviceAssociationKind
    {
        [DBValue("Public")]
        Public,
        [DBValue("InstallerMaintainer")]
        InstallerMaintainer,
        [DBValue("InstallerMaintainerForFirmwareUpdate")]
        InstallerMaintainerForFirmwareUpdate,
        [DBValue("Management")]
        Management,
        [DBValue("ManagementLls")]
        ManagementLls,
        [DBValue("ManagementForFirmwareUpdate")]
        ManagementForFirmwareUpdate,
        [DBValue("Broadcasting")]
        Broadcasting,
    }
}