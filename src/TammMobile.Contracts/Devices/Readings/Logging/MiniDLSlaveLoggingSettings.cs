using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLSlaveLoggingSettings
    {
        public MiniDLSlaveLoggingSettings(ModbusSlave slave)
        {
            Slave = slave;
            Parameters = new MiniDLLoggingParameters();
        }

        public ModbusSlave Slave { get; private set; }

        public bool IsActive { get; set; }

        public ushort Rate { get; set; }

        public MiniDLLoggingType Type { get; set; }

        public MiniDLLoggingStrategy Strategy { get; set; }

        public MiniDLLoggingParameters Parameters { get; private set; }

        public ushort MaxNumberOfRecords { get; set; }
    }
}