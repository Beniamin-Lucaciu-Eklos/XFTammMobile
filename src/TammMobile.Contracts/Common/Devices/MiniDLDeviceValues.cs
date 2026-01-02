using System;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class MiniDLDeviceValues : IMiniDLDeviceValues
    {
        public MiniDLDeviceValues(IDeviceData parent)
        {
            Initialize(parent);
        }

        private void Initialize(IDeviceData parent)
        {
            PlantCode = parent.AddDeviceValue<int>("MiniDLPlantCode");

            RetryStrategy = parent.AddDeviceValue<ushort>("MiniDLRetryStrategy");

            FirmwareVersionH = parent.AddDeviceValue<string>("MiniDLFirmwareVersionH");
            FirmwareVersionHAsBytes = parent.AddDeviceValue<byte[]>("MiniDLFirmwareVersionHAsBytes");
            FirmwareVersionL = parent.AddDeviceValue<string>("MiniDLFirmwareVersionL");
            FirmwareVersionLAsBytes = parent.AddDeviceValue<byte[]>("MiniDLFirmwareVersionLAsBytes");

            Sensor1Type = parent.AddDeviceValue<ushort>("MiniDLSensor1Type");
            Sensor1CurrentValue = parent.AddDeviceValue<float>("MiniDLSensor1CurrentValue");
            Sensor1UpperThreshold = parent.AddDeviceValue<float>("MiniDLSensor1UpperThreshold");
            Sensor1LowerThreshold = parent.AddDeviceValue<float>("MiniDLSensor1LowerThreshold");
            AlarmSensor1 = parent.AddDeviceValue<bool>("MiniDLAlarmSensor1");
            Sensor1AlarmThresholds = parent.AddDeviceValue<MiniDLAlarmThresholds>("MiniDLSensor1AlarmThresholds");

            Sensor2Type = parent.AddDeviceValue<ushort>("MiniDLSensor2Type");
            Sensor2CurrentValue = parent.AddDeviceValue<float>("MiniDLSensor2CurrentValue");
            Sensor2UpperThreshold = parent.AddDeviceValue<float>("MiniDLSensor2UpperThreshold");
            Sensor2LowerThreshold = parent.AddDeviceValue<float>("MiniDLSensor2LowerThreshold");
            AlarmSensor2 = parent.AddDeviceValue<bool>("MiniDLAlarmSensor2");
            Sensor2AlarmThresholds = parent.AddDeviceValue<MiniDLAlarmThresholds>("MiniDLSensor2AlarmThresholds");

            Sensor1AlarmStatus = parent.AddDeviceValue<bool>("MiniDLSensor1AlarmStatus");
            Sensor2AlarmStatus = parent.AddDeviceValue<bool>("MiniDLSensor2AlarmStatus");

            DigitalInput1Value = parent.AddDeviceValue<bool>("MiniDLDigitalInput1Value");
            DigitalInput2Value = parent.AddDeviceValue<bool>("MiniDLDigitalInput2Value");

            DigitalInputsAlarmsAndEventsSettings = parent.AddDeviceValue<MiniDLDigitalInputsAlarmsAndEventsSettings>("MiniDLDigitalInputsAlarm");

            AddressTypeSet1 = parent.AddDeviceValue<MiniDLAddressType>("MiniDLAddressTypeSet1");
            AddressTypeSet2 = parent.AddDeviceValue<MiniDLAddressType>("MiniDLAddressTypeSet2");
            AddressTypeSet3 = parent.AddDeviceValue<MiniDLAddressType>("MiniDLAddressTypeSet3");
            AddressTypeSet4 = parent.AddDeviceValue<MiniDLAddressType>("MiniDLAddressTypeSet4");
            AddressSet1 = parent.AddDeviceValue<string>("MiniDLAddressSet1");
            AddressSet2 = parent.AddDeviceValue<string>("MiniDLAddressSet2");
            AddressSet3 = parent.AddDeviceValue<string>("MiniDLAddressSet3");
            AddressSet4 = parent.AddDeviceValue<string>("MiniDLAddressSet4");

            LogStatus = parent.AddDeviceValue<ushort>("MiniDLLogStatus");

            Slave3LoggingSettings = parent.AddDeviceValue<MiniDLSlaveLoggingSettings>("MiniDLSlave3LoggingSettings");
            Slave4LoggingSettings = parent.AddDeviceValue<MiniDLSlaveLoggingSettings>("MiniDLSlave4LoggingSettings");
            Slave5LoggingSettings = parent.AddDeviceValue<MiniDLSlaveLoggingSettings>("MiniDLSlave5LoggingSettings");

            LogsSlave3 = parent.AddDeviceValue<MiniDLDownloadedLogRecords>("MiniDLLogsSlave3");
            LogsSlave4 = parent.AddDeviceValue<MiniDLDownloadedLogRecords>("MiniDLLogsSlave4");
            LogsSlave5 = parent.AddDeviceValue<MiniDLDownloadedLogRecords>("MiniDLLogsSlave5");

            AlarmsDatabase = parent.AddDeviceValue<MiniDLAlarms>("MiniDLAlarmsDatabase");
            EventsDatabase = parent.AddDeviceValue<MiniDLEvents>("MiniDLEventsDatabase");

            DigitalOutput1Settings = new MiniDLDigitalOutputSettings(parent);
            DigitalOutput2Settings = new MiniDLDigitalOutputSettings(parent);

            AnalysisData = new MiniDLAnalysisData();

            FlowComputer = new MiniDLFlowComputer();

            IsImmediateClockAlignmentNeeded = parent.AddDeviceValue<bool>("IsImmediateClockAlignmentNeeded");

            PeriodicStrategyDelayBetweenCallsMinutes = parent.AddDeviceValue<ushort>("PeriodicStrategyDelayBetweenCallsMinutes");
            PeriodicStrategyDelayBetweenCallRetriesSeconds = parent.AddDeviceValue<ushort>("PeriodicStrategyDelayBetweenCallRetriesSeconds");
            PeriodicStrategyNumberOfCallRetries = parent.AddDeviceValue<ushort>("PeriodicStrategyNumberOfCallRetries");

            CalibrationSensor = parent.AddDeviceValue<MiniDLSensor>("CalibrationSensor");
            CalibrationValue = parent.AddDeviceValue<float>("CalibrationValue");

            PressureUnit = parent.AddDeviceValue<UnitMeasure>("PressureUnit");
        }

        public IDeviceValue<int> PlantCode { get; protected set; }

        public IDeviceValue<ushort> RetryStrategy { get; protected set; }

        public IDeviceValue<string> FirmwareVersionH { get; protected set; }
        public IDeviceValue<byte[]> FirmwareVersionHAsBytes { get; protected set; }
        public IDeviceValue<string> FirmwareVersionL { get; protected set; }
        public IDeviceValue<byte[]> FirmwareVersionLAsBytes { get; protected set; }

        public IDeviceValue<ushort> Sensor1Type { get; protected set; }
        public IDeviceValue<float> Sensor1CurrentValue { get; protected set; }
        public IDeviceValue<float> Sensor1UpperThreshold { get; protected set; }
        public IDeviceValue<float> Sensor1LowerThreshold { get; protected set; }
        public IDeviceValue<bool> AlarmSensor1 { get; protected set; }
        public IDeviceValue<MiniDLAlarmThresholds> Sensor1AlarmThresholds { get; protected set; }

        public IDeviceValue<ushort> Sensor2Type { get; protected set; }
        public IDeviceValue<float> Sensor2CurrentValue { get; protected set; }
        public IDeviceValue<float> Sensor2UpperThreshold { get; protected set; }
        public IDeviceValue<float> Sensor2LowerThreshold { get; protected set; }
        public IDeviceValue<bool> AlarmSensor2 { get; protected set; }
        public IDeviceValue<MiniDLAlarmThresholds> Sensor2AlarmThresholds { get; protected set; }

        public IDeviceValue<bool> Sensor1AlarmStatus { get; protected set; }
        public IDeviceValue<bool> Sensor2AlarmStatus { get; protected set; }

        public IDeviceValue<bool> DigitalInput1Value { get; protected set; }
        public IDeviceValue<bool> DigitalInput2Value { get; protected set; }

        public IDeviceValue<MiniDLDigitalInputsAlarmsAndEventsSettings> DigitalInputsAlarmsAndEventsSettings { get; protected set; }

        public IDeviceValue<MiniDLAddressType> AddressTypeSet1 { get; protected set; }
        public IDeviceValue<MiniDLAddressType> AddressTypeSet2 { get; protected set; }
        public IDeviceValue<MiniDLAddressType> AddressTypeSet3 { get; protected set; }
        public IDeviceValue<MiniDLAddressType> AddressTypeSet4 { get; protected set; }
        public IDeviceValue<string> AddressSet1 { get; protected set; }
        public IDeviceValue<string> AddressSet2 { get; protected set; }
        public IDeviceValue<string> AddressSet3 { get; protected set; }
        public IDeviceValue<string> AddressSet4 { get; protected set; }

        public IDeviceValue<ushort> LogStatus { get; protected set; }

        public IDeviceValue<MiniDLSlaveLoggingSettings> Slave3LoggingSettings { get; protected set; }
        public IDeviceValue<MiniDLSlaveLoggingSettings> Slave4LoggingSettings { get; protected set; }
        public IDeviceValue<MiniDLSlaveLoggingSettings> Slave5LoggingSettings { get; protected set; }

        public IDeviceValue<MiniDLSlaveLoggingSettings> SlaveLoggingSettingsEnsured(Core.Devices.ModbusSlave slave)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> loggingSettings = null;
            switch (slave)
            {
                case ModbusSlave.Slave3:
                    loggingSettings = Slave3LoggingSettings;
                    break;

                case ModbusSlave.Slave4:
                    loggingSettings = Slave4LoggingSettings;
                    break;

                case ModbusSlave.Slave5:
                    loggingSettings = Slave5LoggingSettings;
                    break;

                default:
                    throw new ArgumentException("Invalid Slave");
            }

            if (loggingSettings.Value == null)
                loggingSettings.SetValue(new MiniDLSlaveLoggingSettings(slave));

            return loggingSettings;
        }

        public IDeviceValue<MiniDLDownloadedLogRecords> LogsSlave3 { get; protected set; }
        public IDeviceValue<MiniDLDownloadedLogRecords> LogsSlave4 { get; protected set; }
        public IDeviceValue<MiniDLDownloadedLogRecords> LogsSlave5 { get; protected set; }

        public IDeviceValue<MiniDLAlarms> AlarmsDatabase { get; protected set; }
        public IDeviceValue<MiniDLEvents> EventsDatabase { get; protected set; }

        public IMiniDLDigitalOutputSettings DigitalOutput1Settings { get; protected set; }
        public IMiniDLDigitalOutputSettings DigitalOutput2Settings { get; protected set; }

        public IMiniDLAnalysisData AnalysisData { get; protected set; }

        public IMiniDLFlowComputer FlowComputer { get; protected set; }

        public IDeviceValue<bool> IsImmediateClockAlignmentNeeded { get; protected set; }

        public IDeviceValue<ushort> PeriodicStrategyDelayBetweenCallsMinutes { get; protected set; }
        public IDeviceValue<ushort> PeriodicStrategyDelayBetweenCallRetriesSeconds { get; protected set; }
        public IDeviceValue<ushort> PeriodicStrategyNumberOfCallRetries { get; protected set; }

        public IDeviceValue<MiniDLSensor> CalibrationSensor { get; protected set; }
        public IDeviceValue<float> CalibrationValue { get; protected set; }

        public IDeviceValue<UnitMeasure> PressureUnit { get; protected set; }
    }
}
