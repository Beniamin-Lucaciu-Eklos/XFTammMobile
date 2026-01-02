using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Comm.Modbus.Types.FIO
{
    interface IModbusFIOCommandResultEvaluator
    {
        void CheckResult();
    }
}
