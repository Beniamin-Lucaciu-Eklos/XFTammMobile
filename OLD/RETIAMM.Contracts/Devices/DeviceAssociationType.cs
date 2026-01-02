using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public enum DeviceAssociationType
    {
        [DBValue("Public")]
        Public,
        [DBValue("InstallerMaintainer")]
        InstallerMaintainer,
        [DBValue("Management")]
        Management,
        [DBValue("FirmwareUpdate")]
        FirmwareUpdate,
    }
}
