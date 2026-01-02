using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Dlms.Types.Readings.Janz
{
    public enum DLMSJanzEventSubGroup
    {
        Standard = 10,
        PowerContract = 11,
        Firmware = 12,
        Synchronization = 13,
        Configuration = 14,
        DisconnectControl = 20,
        PowerFailures = 31,
        QualityOfService = 32,
        Fraud = 40,
        DemandManagement = 50,
        Common = 60,
    }
}