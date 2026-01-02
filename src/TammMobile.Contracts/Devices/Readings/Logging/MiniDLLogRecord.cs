using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLLogRecord
    {
        public MiniDLLogRecord()
        {
            Values = new Dictionary<MiniDLLogParametersValue, MiniDLLogRecordValueItem>();
        }

        public DateTime TimeStamp { get; set; }

        public Dictionary<MiniDLLogParametersValue, MiniDLLogRecordValueItem> Values { get; private set; }
    }
}