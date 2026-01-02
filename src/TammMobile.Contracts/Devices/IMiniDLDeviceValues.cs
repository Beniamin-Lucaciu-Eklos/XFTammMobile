//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using TammMobile.Core;
//using TammMobile.Core.Devices;

//namespace TammMobile.Contracts.Devices
//{
//    public interface IMiniDLDeviceValues
//    {
//        IDeviceValue<int> PlantCode { get; }

//        IDeviceValue<ushort> RetryStrategy { get; }

//        IDeviceValue<string> FirmwareVersionH { get; }
//        IDeviceValue<byte[]> FirmwareVersionHAsBytes { get; }
//        IDeviceValue<string> FirmwareVersionL { get; }
//        IDeviceValue<byte[]> FirmwareVersionLAsBytes { get; }

//        IDeviceValue<bool> Sensor1AlarmStatus { get; }
//        IDeviceValue<bool> Sensor2AlarmStatus { get; }

//        IDeviceValue<ushort> Sensor1Type { get; }
//        IDeviceValue<float> Sensor1CurrentValue { get; }
//        IDeviceValue<float> Sensor1UpperThreshold { get; }
//        IDeviceValue<float> Sensor1LowerThreshold { get; }

//        IDeviceValue<ushort> Sensor2Type { get; }
//        IDeviceValue<float> Sensor2CurrentValue { get; }
//        IDeviceValue<float> Sensor2UpperThreshold { get; }
//        IDeviceValue<float> Sensor2LowerThreshold { get; }

//        IDeviceValue<MiniDLAlarmThresholds> Sensor1AlarmThresholds { get; }
//        IDeviceValue<MiniDLAlarmThresholds> Sensor2AlarmThresholds { get; }

//        IDeviceValue<bool> DigitalInput1Value { get; }
//        IDeviceValue<bool> DigitalInput2Value { get; }

//        IDeviceValue<MiniDLDigitalInputsAlarmsAndEventsSettings> DigitalInputsAlarmsAndEventsSettings { get; }

//        IDeviceValue<MiniDLAddressType> AddressTypeSet1 { get; }
//        IDeviceValue<MiniDLAddressType> AddressTypeSet2 { get; }
//        IDeviceValue<MiniDLAddressType> AddressTypeSet3 { get; }
//        IDeviceValue<MiniDLAddressType> AddressTypeSet4 { get; }
//        IDeviceValue<string> AddressSet1 { get; }
//        IDeviceValue<string> AddressSet2 { get; }
//        IDeviceValue<string> AddressSet3 { get; }
//        IDeviceValue<string> AddressSet4 { get; }

//        IDeviceValue<ushort> LogStatus { get; }

//        IDeviceValue<MiniDLSlaveLoggingSettings> Slave3LoggingSettings { get; }
//        IDeviceValue<MiniDLSlaveLoggingSettings> Slave4LoggingSettings { get; }
//        IDeviceValue<MiniDLSlaveLoggingSettings> Slave5LoggingSettings { get; }

//        IDeviceValue<MiniDLSlaveLoggingSettings> SlaveLoggingSettingsEnsured(ModbusSlave slave);

//        IDeviceValue<MiniDLDownloadedLogRecords> LogsSlave3 { get; }
//        IDeviceValue<MiniDLDownloadedLogRecords> LogsSlave4 { get; }
//        IDeviceValue<MiniDLDownloadedLogRecords> LogsSlave5 { get; }

//        IDeviceValue<MiniDLAlarms> AlarmsDatabase { get; }
//        IDeviceValue<MiniDLEvents> EventsDatabase { get; }

//        IMiniDLDigitalOutputSettings DigitalOutput1Settings { get; }
//        IMiniDLDigitalOutputSettings DigitalOutput2Settings { get; }

//        IMiniDLAnalysisData AnalysisData { get; }

//        IMiniDLFlowComputer FlowComputer { get; }

//        IDeviceValue<bool> IsImmediateClockAlignmentNeeded { get; }

//        IDeviceValue<ushort> PeriodicStrategyDelayBetweenCallsMinutes { get; }
//        IDeviceValue<ushort> PeriodicStrategyDelayBetweenCallRetriesSeconds { get; }
//        IDeviceValue<ushort> PeriodicStrategyNumberOfCallRetries { get; }

//        IDeviceValue<MiniDLSensor> CalibrationSensor { get; }
//        IDeviceValue<float> CalibrationValue { get; }

//        IDeviceValue<UnitMeasure> PressureUnit { get; }
//    }
//}
