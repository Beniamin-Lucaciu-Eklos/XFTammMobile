using DBEnum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Data
{
    public enum MdmDeviceDataDestinationType
    {
        [DBValue("D")]
        MDMM,

        [DBValue("W")]
        MDMW,

        [DBValue("2")]
        MDM2
    }
}
