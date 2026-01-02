using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLLogRecordValueItem
    {
        public MiniDLLogParametersValue Parameter { get; private set; }
        public MiniDLLoggingType LoggingType { get; private set; }
        public LogValueType ValueType { get; private set; }

        public object Value { get; set; }
        public object MeanValue { get; set; }
        public object MaximumValue { get; set; }
        public object MinimumValue { get; set; }
        public object StandardDeviation { get; set; }

        public MiniDLLogRecordValueItem(MiniDLLogParametersValue parameter, MiniDLLoggingType loggingType, LogValueType valueType)
        {
            Parameter = parameter;
            LoggingType = loggingType;
            ValueType = valueType;
        }
    }
}
