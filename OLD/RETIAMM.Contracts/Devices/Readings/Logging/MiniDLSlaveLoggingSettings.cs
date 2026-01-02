using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLSlaveLoggingSettings
    {
        public MiniDLSlaveLoggingSettings(ModbusSlaves slave)
        {
            Slave = slave;
            Parameters = new MiniDLLoggingParameters();
        }

        public ModbusSlaves Slave { get; private set; }

        public bool IsActive { get; set; }

        public ushort Rate { get; set; }

        public MiniDLLoggingTypes Type { get; set; }

        public MiniDLLoggingStrategies Strategy { get; set; }

        public MiniDLLoggingParameters Parameters { get; private set; }

        public ushort MaxNumberOfRecords { get; set; }
    }
}