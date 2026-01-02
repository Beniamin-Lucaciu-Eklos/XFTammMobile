using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings.Logging
{
    public class MiniDLLogRecordValueItem
    {
        public MiniDLLogParametersValues Parameter { get; private set; }
        public MiniDLLoggingTypes LoggingType { get; private set; }
        public LogValueType ValueType { get; private set; }

        public object Value { get; set; }
        public object MeanValue { get; set; }
        public object MaximumValue { get; set; }
        public object MinimumValue { get; set; }
        public object StandardDeviation { get; set; }

        public MiniDLLogRecordValueItem(MiniDLLogParametersValues parameter, MiniDLLoggingTypes loggingType, LogValueType valueType)
        {
            Parameter = parameter;
            LoggingType = loggingType;
            ValueType = valueType;
        }
    }
}
