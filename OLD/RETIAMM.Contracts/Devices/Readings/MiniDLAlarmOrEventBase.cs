using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices.Readings
{
    public abstract class MiniDLAlarmOrEventBase
    {
        public DateTime TimeStamp { get; set; }

        public ushort ID { get; set; }

        public MiniDLAlarmOrEventTypes Type { get; set; }

        public MiniDLLogParametersValues ParametersValues { get; set; }

        public AlarmStatus Status { get; set; }

        public MiniDLAlarmOrEventAnalogInputValues AnalogInputAlarmOrEventType { get; set; }

        public CurrentDiagnosticsFlags DiagnosticsFlags { get; set; }

        public MiniDLStartEndCalibrationOperations StartEndCalibrationOperations { get; set; }

        public MiniDLCommunicationEvents CommunicationEvents { get; set; }

        public MiniDLBatteryTypes BatteryType { get; set; }

        public MiniDLConfigurationDataChangeEvents ConfigurationDataChanges { get; set; }

        public MiniDLResetHistoricalDataEvents ResetHistoricalDataEvents { get; set; }

        public MiniDLBatteryChangeEvents BatteryChangeEvents { get; set; }

        public object Value { get; set; }

        public LogValueType ValueType { get; set; }

        public object PreviousValue { get; set; }
    }
}