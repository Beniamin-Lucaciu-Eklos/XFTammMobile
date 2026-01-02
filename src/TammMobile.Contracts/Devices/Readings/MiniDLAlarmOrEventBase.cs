using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;

namespace TammMobile.Contracts.Devices.Readings
{
    public abstract class MiniDLAlarmOrEventBase
    {
        public DateTime TimeStamp { get; set; }

        public ushort ID { get; set; }

        public MiniDLAlarmOrEventKind Type { get; set; }

        public MiniDLLogParametersValue ParametersValues { get; set; }

        public AlarmStatus Status { get; set; }

        public MiniDLAlarmOrEventAnalogInputValues AnalogInputAlarmOrEventType { get; set; }

        public CurrentDiagnosticsFlags DiagnosticsFlags { get; set; }

        public MiniDLStartEndCalibrationOperation StartEndCalibrationOperations { get; set; }

        public MiniDLCommunicationEvent CommunicationEvents { get; set; }

        public MiniDLBatteryType BatteryType { get; set; }

        public MiniDLConfigurationDataChangeEvent ConfigurationDataChanges { get; set; }

        public MiniDLResetHistoricalDataEvent ResetHistoricalDataEvents { get; set; }

        public MiniDLBatteryChangeEvent BatteryChangeEvents { get; set; }

        public object Value { get; set; }

        public LogValueType ValueType { get; set; }

        public object PreviousValue { get; set; }
    }
}