using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Modbus.Types.FIO.FIO2
{
    public enum ModbusFIO2CommandValue
    {
        LastCommandExecuted = 0,
        LastCommandUnknown = 1,
        LastCommandNACK = 2,
        EndOfCommunication = 8,
    }
}
