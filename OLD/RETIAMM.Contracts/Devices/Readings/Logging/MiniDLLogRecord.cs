using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLLogRecord
    {
        public MiniDLLogRecord()
        {
            Values = new Dictionary<MiniDLLogParametersValues, MiniDLLogRecordValueItem>();
        }

        public DateTime TimeStamp { get; set; }

        public Dictionary<MiniDLLogParametersValues, MiniDLLogRecordValueItem> Values { get; private set; }
    }
}