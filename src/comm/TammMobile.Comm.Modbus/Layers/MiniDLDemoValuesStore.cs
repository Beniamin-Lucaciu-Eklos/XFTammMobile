using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.MiniDL.Layers
{
    public class MiniDLDemoValuesStore : DemoValuesStore
    {
        private static readonly Lazy<MiniDLDemoValuesStore> _instance = new Lazy<MiniDLDemoValuesStore>(() => new MiniDLDemoValuesStore());

        public static MiniDLDemoValuesStore Instance { get { return _instance.Value; } }

        private MiniDLDemoValuesStore()
        {
            Initialize();
        }

        private void Initialize()
        {
            Values.SACCommunicationEnabled.SetValue(true);

            Values.QB.SetValue(13.4);
            Values.QM.SetValue(202);
            Values.VM.SetValue(24.5d);
            Values.VE.SetValue(52.23d);
            Values.VB.SetValue(83.03d);
            Values.VME.SetValue(1.6d);

            Values.MiniDL.Sensor1Type.SetValue(10);
            Values.MiniDL.Sensor1CurrentValue.SetValue(23.430f);

            Values.MiniDL.Sensor2Type.SetValue(13);
            Values.MiniDL.Sensor2CurrentValue.SetValue(123.31f);

            Values.DaylightSavingsEnabled.SetValue(false);
            Values.StartOfConventionalGasDay.SetValue(new TimeSpan(5, 30, 0));
            Values.SimPin.SetValue("1234");
            Values.ICCID.SetValue("66666615008");
            Values.Apn.SetValue("ibox.tim.it");
            Values.Username.SetValue("User name 1");
            Values.Password.SetValue("Password 1");
            Values.MiniDL.PlantCode.SetValue(15008);

            //UnitMeasure resticted to Pressure DBTag
            Values.MiniDL.PressureUnit.SetValue(UnitMeasure.PressureHPa);
            Values.MiniDL.IsImmediateClockAlignmentNeeded.SetValue(true);

            Values.AwakeningTime1.SetValue(new TimeSpan(15, 9, 0));
            Values.MiniDL.RetryStrategy.SetValue(0);

            Values.MiniDL.CalibrationValue.SetValue(10);

            Values.MiniDL.Sensor1UpperThreshold.SetValue(1);
            Values.MiniDL.Sensor1LowerThreshold.SetValue(2);
            Values.MiniDL.Sensor2UpperThreshold.SetValue(3);
            Values.MiniDL.Sensor2LowerThreshold.SetValue(6);

            Values.MiniDL.Sensor1AlarmThresholds.SetValue(new MiniDLAlarmThresholds());
            Values.MiniDL.Sensor2AlarmThresholds.SetValue(new MiniDLAlarmThresholds());

            var slave3LoggingSettings = new MiniDLSlaveLoggingSettings(ModbusSlave.Slave3)
            {
                Rate = 30,
                Strategy = MiniDLLoggingStrategy.Circular,
                Type = MiniDLLoggingType.MeanValue,
                MaxNumberOfRecords = 32000,
            };

            var minidlLoggingParametersForSlave3 = new MiniDLLoggingParameters
            {
                Parameter1 = MiniDLLogParametersValue.G1,
                Parameter2 = MiniDLLogParametersValue.G2,
                Parameter3 = MiniDLLogParametersValue.Diagn,
                Parameter4 = MiniDLLogParametersValue.TFSmaxG1,
                Parameter5 = MiniDLLogParametersValue.TFSminG1,
                Parameter6 = MiniDLLogParametersValue.TFSmaxG2,
                Parameter7 = MiniDLLogParametersValue.TFSminG2,
                Parameter8 = MiniDLLogParametersValue.Vb,
                Parameter9 = MiniDLLogParametersValue.Vm,
                Parameter10 = MiniDLLogParametersValue.Vme,
            };

            slave3LoggingSettings.Parameters.AssignFrom(minidlLoggingParametersForSlave3);
            Values.MiniDL.Slave3LoggingSettings.SetValue(slave3LoggingSettings);

            var slave4LoggingSettings = new MiniDLSlaveLoggingSettings(ModbusSlave.Slave4)
            {
                Rate = 43,
                Strategy = MiniDLLoggingStrategy.StopWhenFull,
                Type = MiniDLLoggingType.MeanValue,
                MaxNumberOfRecords = 100,
            };

            var minidlLoggingParametersForSlave4 = new MiniDLLoggingParameters
            {
                Parameter1 = MiniDLLogParametersValue.Diagn,
                Parameter2 = MiniDLLogParametersValue.G1,
                Parameter3 = MiniDLLogParametersValue.G2,
                Parameter4 = MiniDLLogParametersValue.TFSmaxG1,
                Parameter5 = MiniDLLogParametersValue.TFSmaxG2,
                Parameter6 = MiniDLLogParametersValue.TFSminG1,
                Parameter7 = MiniDLLogParametersValue.TFSminG2,
                Parameter8 = MiniDLLogParametersValue.Vb,
                Parameter9 = MiniDLLogParametersValue.Vm,
                Parameter10 = MiniDLLogParametersValue.Vme,
            };
            slave4LoggingSettings.Parameters.AssignFrom(minidlLoggingParametersForSlave4);
            Values.MiniDL.Slave4LoggingSettings.SetValue(slave4LoggingSettings);

            var slave5LoggingSettings = new MiniDLSlaveLoggingSettings(ModbusSlave.Slave5)
            {
                Rate = 90,
                Strategy = MiniDLLoggingStrategy.Circular,
                Type = MiniDLLoggingType.Statistical,
                MaxNumberOfRecords = 2000,
            };
            var minidlLoggingParametersForSlave5 = new MiniDLLoggingParameters
            {
                Parameter1 = MiniDLLogParametersValue.Undefined,
                Parameter2 = MiniDLLogParametersValue.Vb,
                Parameter3 = MiniDLLogParametersValue.Undefined,
                Parameter4 = MiniDLLogParametersValue.Vb,
                Parameter5 = MiniDLLogParametersValue.Vb,
                Parameter6 = MiniDLLogParametersValue.Undefined,
                Parameter7 = MiniDLLogParametersValue.Vm,
                Parameter8 = MiniDLLogParametersValue.Undefined,
                Parameter9 = MiniDLLogParametersValue.Vm,
                Parameter10 = MiniDLLogParametersValue.Vme,
            };
            slave5LoggingSettings.Parameters.AssignFrom(minidlLoggingParametersForSlave5);
            Values.MiniDL.Slave5LoggingSettings.SetValue(slave5LoggingSettings);

            Values.IsLogSlave3ToBeDownloaded.SetValue(true);
            Values.IsLogSlave4ToBeDownloaded.SetValue(true);
            Values.IsLogSlave5ToBeDownloaded.SetValue(true);
            Values.IsAlarmsDatabaseToBeDownloaded.SetValue(true);
            Values.IsEventsDatabaseToBeDownloaded.SetValue(true);
            AssignDataReadings(Values);

            CurrentDiagnosticsFlags digitalOutput1DiagnosticsFlags = new CurrentDiagnosticsFlags();
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput1Status, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput2Status, false);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, false);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor1, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor2, false);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.RTCError, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmLogged, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.CommunicationError, true);
            digitalOutput1DiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ConversionError, true);


            var dgAlarmsEvents = new MiniDLDigitalInputsAlarmsAndEventsSettings();
            dgAlarmsEvents.DigitalInput1AlarmTypes = MiniDLDigitalInputAlarmType.Alarm;
            dgAlarmsEvents.Duration = 20;
            dgAlarmsEvents.DigitalInput1RaisesAlarms = true;
            dgAlarmsEvents.DigitalInput1RaisesEvents = true;
            dgAlarmsEvents.DigitalInput2RaisesEvents = true;
            dgAlarmsEvents.DigitalInput2RaisesAlarms = true;
            dgAlarmsEvents.DigitalInput2AlarmTypes = MiniDLDigitalInputAlarmType.Event;
            Values.MiniDL.DigitalInputsAlarmsAndEventsSettings.SetValue(dgAlarmsEvents);

            Values.MiniDL.DigitalOutput1Settings.Mode.SetValue(MiniDLDigitalOutputMode.PulseRepetition);
            Values.MiniDL.DigitalOutput2Settings.Mode.SetValue(MiniDLDigitalOutputMode.Diagnostics);
            Values.MiniDL.DigitalOutput1Settings.CommandLength.SetValue(10);
            Values.MiniDL.DigitalOutput2Settings.CommandLength.SetValue(20);
            Values.MiniDL.DigitalOutput1Settings.CommandPeriod.SetValue(2);
            Values.MiniDL.DigitalOutput2Settings.CommandPeriod.SetValue(1);
            Values.MiniDL.DigitalOutput1Settings.CommandState.SetValue(MiniDLDigitalOutputCommandState.Closed);
            Values.MiniDL.DigitalOutput2Settings.CommandState.SetValue(MiniDLDigitalOutputCommandState.Open);
            Values.MiniDL.DigitalOutput1Settings.VolumeIdentifier.SetValue(MiniDLDigitalOutputVolumeIdentifier.NotConfigured);
            Values.MiniDL.DigitalOutput2Settings.VolumeIdentifier.SetValue(MiniDLDigitalOutputVolumeIdentifier.Vb);
            Values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.SetValue(digitalOutput1DiagnosticsFlags);
            Values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.SetValue(new CurrentDiagnosticsFlags());
            Values.MiniDL.DigitalOutput1Settings.Prescaler.SetValue(MiniDLDigitalOutputPrescaler.Prescaler001);
            Values.MiniDL.DigitalOutput2Settings.Prescaler.SetValue(MiniDLDigitalOutputPrescaler.Prescaler1);

            Values.MiniDL.AnalysisData.CO.SetValue(1);
            Values.MiniDL.AnalysisData.CO2.SetValue(2);
            Values.MiniDL.AnalysisData.H2.SetValue(4);
            Values.MiniDL.AnalysisData.TS.SetValue(11);
            Values.MiniDL.AnalysisData.PS.SetValue(0);
            Values.MiniDL.AnalysisData.THS.SetValue(2);
            Values.MiniDL.AnalysisData.TGR.SetValue(4);
            Values.MiniDL.AnalysisData.PGR.SetValue(5);
            Values.MiniDL.AnalysisData.N2.SetValue(0);
            Values.MiniDL.AnalysisData.HV.SetValue(120);
            Values.MiniDL.AnalysisData.PD.SetValue(103);
            Values.MiniDL.AnalysisData.GRGR.SetValue(140);
            Values.MiniDL.AnalysisData.RHOS.SetValue(0.6F);
            Values.MiniDL.AnalysisData.ZSP.SetValue(105);
            Values.MiniDL.AnalysisData.ZFormula.SetValue(MiniDLCompressibilityFormula.ISO122133);
            Values.MiniDL.AnalysisData.TD.SetValue(150);
            Values.MiniDL.AnalysisData.TH.SetValue(150);

            Values.MiniDL.FlowComputer.VolumesVMSet.SetValue(24453);
            Values.MiniDL.FlowComputer.VolumesClearVBNeeded.SetValue(true);
            Values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.SetValue(false);

            Values.SimTelephoneNumber.SetValue("0880124805");

            Values.MiniDL.AddressTypeSet1.SetValue(MiniDLAddressType.TCP);
            Values.MiniDL.AddressSet1.SetValue("192.168.1.1:7000");
            Values.MiniDL.AddressTypeSet2.SetValue(MiniDLAddressType.SMS);
            Values.MiniDL.AddressSet2.SetValue("112312132");

            Values.MiniDL.AddressTypeSet3.SetValue(MiniDLAddressType.TCP);
            Values.MiniDL.AddressSet3.SetValue("192.166.5.4:6000");
            Values.MiniDL.AddressTypeSet4.SetValue(MiniDLAddressType.SMS);
            Values.MiniDL.AddressSet4.SetValue("235345345");

            Values.MiniDL.CalibrationSensor.SetValue(MiniDLSensor.Sensor2);
            Values.MiniDL.PeriodicStrategyNumberOfCallRetries.SetValue(7);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.SetValue(12);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.SetValue(1200);
            Values.PulseWeightVM.SetValue(34.243f);
        }

        private void AssignDataReadings(ITMDeviceData device)
        {
            MiniDLLogRecord meanRecord = new MiniDLLogRecord();
            meanRecord.TimeStamp = DateTime.Now;
            meanRecord.Values.Add(MiniDLLogParametersValue.G1, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G1, MiniDLLoggingType.MeanValue, LogValueType.Float)
            {
                Value = 0.2D
            });
            meanRecord.Values.Add(MiniDLLogParametersValue.G2, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G2, MiniDLLoggingType.MeanValue, LogValueType.Float)
            {
                Value = 0.4D
            });
            meanRecord.Values.Add(MiniDLLogParametersValue.TFSmaxG2, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G2, MiniDLLoggingType.MeanValue, LogValueType.Float)
            {
                Value = 10D
            });
            MiniDLLogRecord meanRecord2 = new MiniDLLogRecord();
            meanRecord2.TimeStamp = DateTime.Now;
            meanRecord2.Values.Add(MiniDLLogParametersValue.G1, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G1, MiniDLLoggingType.MeanValue, LogValueType.Float)
            {
                Value = 0.2D
            });
            meanRecord2.Values.Add(MiniDLLogParametersValue.G2, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G2, MiniDLLoggingType.MeanValue, LogValueType.Float)
            {
                Value = 0.4D
            });
            meanRecord2.Values.Add(MiniDLLogParametersValue.TFSmaxG2, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G2, MiniDLLoggingType.MeanValue, LogValueType.Float)
            {
                Value = 10D
            });

            MiniDLLogRecord statisticalRecord = new MiniDLLogRecord();
            statisticalRecord.TimeStamp = DateTime.Now;
            statisticalRecord.Values.Add(MiniDLLogParametersValue.G1, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G1, MiniDLLoggingType.Statistical, LogValueType.Float)
            {
                MeanValue = 0.2D,
                MaximumValue = 0.4D,
                MinimumValue = 0D,
                StandardDeviation = 0.2D
            });
            statisticalRecord.Values.Add(MiniDLLogParametersValue.G2, new MiniDLLogRecordValueItem(MiniDLLogParametersValue.G2, MiniDLLoggingType.Statistical, LogValueType.Float)
            {
                MeanValue = 0.4D,
                MaximumValue = 0.6D,
                MinimumValue = 2D,
                StandardDeviation = 0.4D
            });

            var emptyLogRecords = new List<MiniDLLogRecord>();

            device.MiniDL.LogsSlave3.Value = new MiniDLDownloadedLogRecords(DateTime.Now.AddMinutes(30));
            if (device.IsLogSlave3ToBeDownloaded.Value)
            {
                device.MiniDL.LogsSlave3.Value.Records.Add(meanRecord);
                device.MiniDL.LogsSlave3.Value.Records.Add(meanRecord2);
            }
            else
                device.MiniDL.LogsSlave3.Value.Records = emptyLogRecords;

            device.MiniDL.LogsSlave4.Value = new MiniDLDownloadedLogRecords(DateTime.Now.AddMinutes(60));
            if (device.IsLogSlave4ToBeDownloaded.Value)
                device.MiniDL.LogsSlave4.Value.Records.Add(meanRecord);
            else
                device.MiniDL.LogsSlave4.Value.Records = emptyLogRecords;

            device.MiniDL.LogsSlave5.Value = new MiniDLDownloadedLogRecords(DateTime.Now.AddMinutes(90));
            if (device.IsLogSlave5ToBeDownloaded.Value)
                device.MiniDL.LogsSlave5.Value.Records.Add(statisticalRecord);
            else
                device.MiniDL.LogsSlave5.Value.Records = emptyLogRecords;

            CurrentDiagnosticsFlags alarmsDiagnosticsFlags = new CurrentDiagnosticsFlags();
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput1Status, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.DigitalInput2Status, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.BatteryLevelCritical, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.GeneralAlarm, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor1, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmSensor2, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.RTCError, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.AlarmLogged, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.CommunicationError, true);
            alarmsDiagnosticsFlags.SetFlag(CurrentDiagnosticsValue.ConversionError, true);

            List<MiniDLAlarm> alarms = new List<MiniDLAlarm>
            {
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(1),
                    ID = 1,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventKind.Analogue,
                    ParametersValues = MiniDLLogParametersValue.G1,
                    AnalogInputAlarmOrEventType = MiniDLAlarmOrEventAnalogInputValues.AAlarmThresholdHigh,
                    ValueType= LogValueType.Float,
                    Value =1234.56D
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(2),
                    ID = 2,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventKind.Counter,
                    ParametersValues = MiniDLLogParametersValue.Vm,
                    AnalogInputAlarmOrEventType = MiniDLAlarmOrEventAnalogInputValues.FlsFaultThresholdHigh,
                    ValueType= LogValueType.Int,
                    Value = 123456
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(3),
                    ID = 3,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.Digital,
                    ValueType= LogValueType.Diagnostics,
                    Value = alarmsDiagnosticsFlags,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(4),
                    ID = 4,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.ConfigurationChange,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(5),
                    ID = 5,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventKind.StartEndCalibration,
                    StartEndCalibrationOperations= MiniDLStartEndCalibrationOperation.Abandon,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(6),
                    ID = 6,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventKind.NormalOperatingStatusON,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(7),
                    ID = 7,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventKind.RTCError,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(8),
                    ID = 8,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventKind.CommunicationEvent,
                    CommunicationEvents = MiniDLCommunicationEvent.OutgoingCallsTerminatedWithoutEOC
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(9),
                    ID = 9,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.HWReset,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(10),
                    ID = 10,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventKind.AnalogueError,
                    ParametersValues = MiniDLLogParametersValue.G2,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(11),
                    ID = 11,
                    Status = AlarmStatus.Return,
                    Type = MiniDLAlarmOrEventKind.LowBattery,
                    BatteryType = MiniDLBatteryType.Modem,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(12),
                    ID = 12,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventKind.GeneralAlarm,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(13),
                    ID = 13,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.EvtRegErase,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(14),
                    ID = 14,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.SetDateTime,
                    ValueType = LogValueType.DateTime,
                    Value = DateTime.Now,
                    PreviousValue = new DateTime(2000, 1, 30),
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(15),
                    ID = 15,
                    Status = AlarmStatus.Rise,
                    Type = MiniDLAlarmOrEventKind.ConfigurationDataModified,
                    ConfigurationDataChanges = MiniDLConfigurationDataChangeEvent.GRGR,
                    Value = 123456,
                    PreviousValue = 456,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(16),
                    ID = 16,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.MaintenanceStatus,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(17),
                    ID = 17,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.NewFWReceived,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(18),
                    ID = 18,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.NewFWActivated,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(19),
                    ID = 19,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.PowerOff,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(20),
                    ID = 20,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.ProgKeyActivation,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(21),
                    ID = 21,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.Reset,
                    ResetHistoricalDataEvents = MiniDLResetHistoricalDataEvent.LogID2,
                },
                new MiniDLAlarm {
                    TimeStamp = DateTime.Now.AddMinutes(22),
                    ID = 22,
                    Status = AlarmStatus.RiseOnly,
                    Type = MiniDLAlarmOrEventKind.BatterySubstitution,
                    BatteryChangeEvents = MiniDLBatteryChangeEvent.Modem2Batteries,
                },
            };
            if (!device.IsAlarmsDatabaseToBeDownloaded.Value)
                alarms = new List<MiniDLAlarm>();
            device.MiniDL.AlarmsDatabase.Value = new MiniDLAlarms(DateTime.Now, alarms);

            List<MiniDLEvent> events = new List<MiniDLEvent>
            {
                new MiniDLEvent {
                    TimeStamp = DateTime.Now,
                    ID = 1,
                    Type = MiniDLAlarmOrEventKind.Analogue,
                    Status = AlarmStatus.Return,
                    Value = 3,
                    AnalogInputAlarmOrEventType = MiniDLAlarmOrEventAnalogInputValues.BAlarmThresholdLow,
                    BatteryChangeEvents = MiniDLBatteryChangeEvent.Cpu,
                    BatteryType = MiniDLBatteryType.Modem,
                    CommunicationEvents= MiniDLCommunicationEvent.GsmNetworkSignalLow,
                    ConfigurationDataChanges = MiniDLConfigurationDataChangeEvent.H2,
                    ParametersValues = MiniDLLogParametersValue.Undefined,
                    ResetHistoricalDataEvents = MiniDLResetHistoricalDataEvent.LogID2,
                    StartEndCalibrationOperations = MiniDLStartEndCalibrationOperation.Save,
                    ValueType = LogValueType.Diagnostics,
                    PreviousValue = 10
                },
                new MiniDLEvent {
                   TimeStamp = DateTime.Now.AddDays(1),
                    ID = 2,
                    Type = MiniDLAlarmOrEventKind.AnalogueError,
                    Status = AlarmStatus.Rise,
                    AnalogInputAlarmOrEventType = (int)MiniDLAlarmOrEventAnalogInputValues.FliFaultThresholdLow,
                    BatteryChangeEvents = MiniDLBatteryChangeEvent.Modem1Battery,
                    BatteryType = MiniDLBatteryType.Modem,
                    CommunicationEvents= MiniDLCommunicationEvent.RegistrationFailed,
                    ConfigurationDataChanges = MiniDLConfigurationDataChangeEvent.H2,
                    ParametersValues = MiniDLLogParametersValue.TFSmaxG2,
                    ResetHistoricalDataEvents = MiniDLResetHistoricalDataEvent.LogID3,
                    StartEndCalibrationOperations = MiniDLStartEndCalibrationOperation.Save,
                    ValueType = LogValueType.Diagnostics,
                    Value = new CurrentDiagnosticsFlags(),
                    PreviousValue = new CurrentDiagnosticsFlags()},
            };
            if (!device.IsEventsDatabaseToBeDownloaded.Value)
                events = new List<MiniDLEvent>();

            device.MiniDL.EventsDatabase.Value = new MiniDLEvents(DateTime.Now, events);
        }

        public override void AcknowledgeReading(ITMDeviceData valuesForReading)
        {
            Values.Model.AssignFrom(valuesForReading.Model);

            valuesForReading.SACCommunicationEnabled.AssignFrom(Values.SACCommunicationEnabled);

            valuesForReading.QB.AssignFrom(Values.QB);
            valuesForReading.QM.AssignFrom(Values.QM);
            valuesForReading.VM.AssignFrom(Values.VM);
            valuesForReading.VE.AssignFrom(Values.VE);
            valuesForReading.VB.AssignFrom(Values.VB);
            valuesForReading.VME.AssignFrom(Values.VME);

            valuesForReading.MiniDL.Sensor1Type.AssignFrom(Values.MiniDL.Sensor1Type);
            valuesForReading.MiniDL.Sensor1CurrentValue.AssignFrom(Values.MiniDL.Sensor1CurrentValue);

            valuesForReading.MiniDL.Sensor2Type.AssignFrom(Values.MiniDL.Sensor2Type);
            valuesForReading.MiniDL.Sensor2CurrentValue.AssignFrom(Values.MiniDL.Sensor2CurrentValue);

            valuesForReading.DaylightSavingsEnabled.AssignFrom(Values.DaylightSavingsEnabled);
            valuesForReading.StartOfConventionalGasDay.AssignFrom(Values.StartOfConventionalGasDay);
            valuesForReading.ICCID.AssignFrom(Values.ICCID);
            valuesForReading.SimPin.AssignFrom(Values.SimPin);
            valuesForReading.Apn.AssignFrom(Values.Apn);
            valuesForReading.Username.AssignFrom(Values.Username);
            valuesForReading.Password.AssignFrom(Values.Password);
            valuesForReading.MiniDL.PlantCode.AssignFrom(Values.MiniDL.PlantCode);
            valuesForReading.MiniDL.IsImmediateClockAlignmentNeeded.AssignFrom(Values.MiniDL.IsImmediateClockAlignmentNeeded);
            valuesForReading.MiniDL.PressureUnit.AssignFrom(Values.MiniDL.PressureUnit);

            valuesForReading.AwakeningTime1.AssignFrom(Values.AwakeningTime1);
            valuesForReading.MiniDL.RetryStrategy.AssignFrom(Values.MiniDL.RetryStrategy);

            valuesForReading.MiniDL.CalibrationValue.AssignFrom(Values.MiniDL.CalibrationValue);

            valuesForReading.MiniDL.Sensor1UpperThreshold.AssignFrom(Values.MiniDL.Sensor1UpperThreshold);
            valuesForReading.MiniDL.Sensor1LowerThreshold.AssignFrom(Values.MiniDL.Sensor1LowerThreshold);
            valuesForReading.MiniDL.Sensor2UpperThreshold.AssignFrom(Values.MiniDL.Sensor2UpperThreshold);
            valuesForReading.MiniDL.Sensor2LowerThreshold.AssignFrom(Values.MiniDL.Sensor2LowerThreshold);

            valuesForReading.MiniDL.Sensor1AlarmThresholds.AssignFrom(Values.MiniDL.Sensor1AlarmThresholds);
            valuesForReading.MiniDL.Sensor2AlarmThresholds.AssignFrom(Values.MiniDL.Sensor2AlarmThresholds);

            valuesForReading.MiniDL.Slave3LoggingSettings.AssignFrom(Values.MiniDL.Slave3LoggingSettings);
            valuesForReading.MiniDL.Slave4LoggingSettings.AssignFrom(Values.MiniDL.Slave4LoggingSettings);
            valuesForReading.MiniDL.Slave5LoggingSettings.AssignFrom(Values.MiniDL.Slave5LoggingSettings);

            valuesForReading.IsLogSlave3ToBeDownloaded.AssignFrom(Values.IsLogSlave3ToBeDownloaded);
            valuesForReading.IsLogSlave4ToBeDownloaded.AssignFrom(Values.IsLogSlave4ToBeDownloaded);
            valuesForReading.IsLogSlave5ToBeDownloaded.AssignFrom(Values.IsLogSlave5ToBeDownloaded);
            valuesForReading.IsAlarmsDatabaseToBeDownloaded.AssignFrom(Values.IsAlarmsDatabaseToBeDownloaded);
            valuesForReading.IsEventsDatabaseToBeDownloaded.AssignFrom(Values.IsEventsDatabaseToBeDownloaded);
            AssignDataReadings(valuesForReading);

            valuesForReading.MiniDL.DigitalInputsAlarmsAndEventsSettings.AssignFrom(Values.MiniDL.DigitalInputsAlarmsAndEventsSettings);

            valuesForReading.MiniDL.DigitalOutput1Settings.Mode.AssignFrom(Values.MiniDL.DigitalOutput1Settings.Mode);
            valuesForReading.MiniDL.DigitalOutput2Settings.Mode.AssignFrom(Values.MiniDL.DigitalOutput2Settings.Mode);
            valuesForReading.MiniDL.DigitalOutput1Settings.CommandLength.AssignFrom(Values.MiniDL.DigitalOutput1Settings.CommandLength);
            valuesForReading.MiniDL.DigitalOutput2Settings.CommandLength.AssignFrom(Values.MiniDL.DigitalOutput2Settings.CommandLength);
            valuesForReading.MiniDL.DigitalOutput1Settings.CommandState.AssignFrom(Values.MiniDL.DigitalOutput1Settings.CommandState);
            valuesForReading.MiniDL.DigitalOutput2Settings.CommandState.AssignFrom(Values.MiniDL.DigitalOutput2Settings.CommandState);
            valuesForReading.MiniDL.DigitalOutput1Settings.CommandPeriod.AssignFrom(Values.MiniDL.DigitalOutput1Settings.CommandPeriod);
            valuesForReading.MiniDL.DigitalOutput2Settings.CommandPeriod.AssignFrom(Values.MiniDL.DigitalOutput2Settings.CommandPeriod);
            valuesForReading.MiniDL.DigitalOutput1Settings.VolumeIdentifier.AssignFrom(Values.MiniDL.DigitalOutput1Settings.VolumeIdentifier);
            valuesForReading.MiniDL.DigitalOutput2Settings.VolumeIdentifier.AssignFrom(Values.MiniDL.DigitalOutput2Settings.VolumeIdentifier);
            valuesForReading.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.AssignFrom(Values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags);
            valuesForReading.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.AssignFrom(Values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags);
            valuesForReading.MiniDL.DigitalOutput1Settings.Prescaler.AssignFrom(Values.MiniDL.DigitalOutput1Settings.Prescaler);
            valuesForReading.MiniDL.DigitalOutput2Settings.Prescaler.AssignFrom(Values.MiniDL.DigitalOutput2Settings.Prescaler);

            valuesForReading.MiniDL.AnalysisData.CO.AssignFrom(Values.MiniDL.AnalysisData.CO);
            valuesForReading.MiniDL.AnalysisData.CO2.AssignFrom(Values.MiniDL.AnalysisData.CO2);
            valuesForReading.MiniDL.AnalysisData.H2.AssignFrom(Values.MiniDL.AnalysisData.H2);
            valuesForReading.MiniDL.AnalysisData.TS.AssignFrom(Values.MiniDL.AnalysisData.TS);
            valuesForReading.MiniDL.AnalysisData.PS.AssignFrom(Values.MiniDL.AnalysisData.PS);
            valuesForReading.MiniDL.AnalysisData.THS.AssignFrom(Values.MiniDL.AnalysisData.THS);
            valuesForReading.MiniDL.AnalysisData.TGR.AssignFrom(Values.MiniDL.AnalysisData.TGR);
            valuesForReading.MiniDL.AnalysisData.PGR.AssignFrom(Values.MiniDL.AnalysisData.PGR);
            valuesForReading.MiniDL.AnalysisData.N2.AssignFrom(Values.MiniDL.AnalysisData.N2);
            valuesForReading.MiniDL.AnalysisData.HV.AssignFrom(Values.MiniDL.AnalysisData.HV);
            valuesForReading.MiniDL.AnalysisData.PD.AssignFrom(Values.MiniDL.AnalysisData.PD);
            valuesForReading.MiniDL.AnalysisData.GRGR.AssignFrom(Values.MiniDL.AnalysisData.GRGR);
            valuesForReading.MiniDL.AnalysisData.RHOS.AssignFrom(Values.MiniDL.AnalysisData.RHOS);
            valuesForReading.MiniDL.AnalysisData.ZSP.AssignFrom(Values.MiniDL.AnalysisData.ZSP);
            valuesForReading.MiniDL.AnalysisData.ZFormula.AssignFrom(Values.MiniDL.AnalysisData.ZFormula);
            valuesForReading.MiniDL.AnalysisData.TD.AssignFrom(Values.MiniDL.AnalysisData.TD);
            valuesForReading.MiniDL.AnalysisData.TH.AssignFrom(Values.MiniDL.AnalysisData.TH);

            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.AssignFrom(Values.MiniDL.FlowComputer.VolumesVMSet);
            valuesForReading.MiniDL.FlowComputer.VolumesClearVBNeeded.AssignFrom(Values.MiniDL.FlowComputer.VolumesClearVBNeeded);
            valuesForReading.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.AssignFrom(Values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded);

            valuesForReading.SimTelephoneNumber.AssignFrom(Values.SimTelephoneNumber);

            valuesForReading.MiniDL.AddressTypeSet1.AssignFrom(Values.MiniDL.AddressTypeSet1);
            valuesForReading.MiniDL.AddressSet1.AssignFrom(Values.MiniDL.AddressSet1);
            valuesForReading.MiniDL.AddressTypeSet2.AssignFrom(Values.MiniDL.AddressTypeSet2);
            valuesForReading.MiniDL.AddressSet2.AssignFrom(Values.MiniDL.AddressSet2);

            valuesForReading.MiniDL.AddressTypeSet3.AssignFrom(Values.MiniDL.AddressTypeSet3);
            valuesForReading.MiniDL.AddressSet3.AssignFrom(Values.MiniDL.AddressSet3);
            valuesForReading.MiniDL.AddressTypeSet4.AssignFrom(Values.MiniDL.AddressTypeSet4);
            valuesForReading.MiniDL.AddressSet4.AssignFrom(Values.MiniDL.AddressSet4);

            valuesForReading.MiniDL.CalibrationSensor.AssignFrom(Values.MiniDL.CalibrationSensor);
            valuesForReading.MiniDL.PeriodicStrategyNumberOfCallRetries.AssignFrom(Values.MiniDL.PeriodicStrategyNumberOfCallRetries);
            valuesForReading.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.AssignFrom(Values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes);
            valuesForReading.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.AssignFrom(Values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds);
            valuesForReading.PulseWeightVM.AssignFrom(Values.PulseWeightVM);
        }

        public override void AcknowledgeWriting(ITMDeviceData valuesForWriting)
        {
            Values.SACCommunicationEnabled.AssignFrom(valuesForWriting.SACCommunicationEnabled);

            Values.QB.AssignFrom(valuesForWriting.QB);
            Values.QM.AssignFrom(valuesForWriting.QM);
            Values.VM.AssignFrom(valuesForWriting.VM);
            Values.VE.AssignFrom(valuesForWriting.VE);
            Values.VB.AssignFrom(valuesForWriting.VB);
            Values.VME.AssignFrom(valuesForWriting.VME);

            Values.MiniDL.Sensor1Type.AssignFrom(valuesForWriting.MiniDL.Sensor1Type);
            Values.MiniDL.Sensor1CurrentValue.AssignFrom(valuesForWriting.MiniDL.Sensor1CurrentValue);

            Values.MiniDL.Sensor2Type.AssignFrom(valuesForWriting.MiniDL.Sensor2Type);
            Values.MiniDL.Sensor2CurrentValue.AssignFrom(valuesForWriting.MiniDL.Sensor2CurrentValue);

            Values.DaylightSavingsEnabled.AssignFrom(valuesForWriting.DaylightSavingsEnabled);
            Values.StartOfConventionalGasDay.AssignFrom(valuesForWriting.StartOfConventionalGasDay);
            Values.ICCID.AssignFrom(valuesForWriting.ICCID);
            Values.SimPin.AssignFrom(valuesForWriting.SimPin);
            Values.Apn.AssignFrom(valuesForWriting.Apn);
            Values.Username.AssignFrom(valuesForWriting.Username);
            Values.Password.AssignFrom(valuesForWriting.Password);
            Values.MiniDL.PlantCode.AssignFrom(valuesForWriting.MiniDL.PlantCode);
            Values.MiniDL.IsImmediateClockAlignmentNeeded.AssignFrom(valuesForWriting.MiniDL.IsImmediateClockAlignmentNeeded);
            Values.MiniDL.PressureUnit.AssignFrom(valuesForWriting.MiniDL.PressureUnit);

            Values.AwakeningTime1.AssignFrom(valuesForWriting.AwakeningTime1);
            Values.MiniDL.RetryStrategy.AssignFrom(valuesForWriting.MiniDL.RetryStrategy);

            Values.MiniDL.CalibrationValue.AssignFrom(valuesForWriting.MiniDL.CalibrationValue);

            Values.MiniDL.Sensor1UpperThreshold.AssignFrom(valuesForWriting.MiniDL.Sensor1UpperThreshold);
            Values.MiniDL.Sensor1LowerThreshold.AssignFrom(valuesForWriting.MiniDL.Sensor1LowerThreshold);
            Values.MiniDL.Sensor2UpperThreshold.AssignFrom(valuesForWriting.MiniDL.Sensor2UpperThreshold);
            Values.MiniDL.Sensor2LowerThreshold.AssignFrom(valuesForWriting.MiniDL.Sensor2LowerThreshold);

            Values.MiniDL.Sensor1AlarmThresholds.AssignFrom(valuesForWriting.MiniDL.Sensor1AlarmThresholds);
            Values.MiniDL.Sensor2AlarmThresholds.AssignFrom(valuesForWriting.MiniDL.Sensor2AlarmThresholds);

            Values.MiniDL.Slave3LoggingSettings.AssignFrom(valuesForWriting.MiniDL.Slave3LoggingSettings);
            Values.MiniDL.Slave4LoggingSettings.AssignFrom(valuesForWriting.MiniDL.Slave4LoggingSettings);
            Values.MiniDL.Slave5LoggingSettings.AssignFrom(valuesForWriting.MiniDL.Slave5LoggingSettings);

            Values.IsLogSlave3ToBeDownloaded.AssignFrom(valuesForWriting.IsLogSlave3ToBeDownloaded);
            Values.IsLogSlave4ToBeDownloaded.AssignFrom(valuesForWriting.IsLogSlave4ToBeDownloaded);
            Values.IsLogSlave5ToBeDownloaded.AssignFrom(valuesForWriting.IsLogSlave5ToBeDownloaded);
            Values.IsAlarmsDatabaseToBeDownloaded.AssignFrom(valuesForWriting.IsAlarmsDatabaseToBeDownloaded);
            Values.IsEventsDatabaseToBeDownloaded.AssignFrom(valuesForWriting.IsEventsDatabaseToBeDownloaded);
            AssignDataReadings(valuesForWriting);

            Values.MiniDL.DigitalInputsAlarmsAndEventsSettings.AssignFrom(valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings);

            Values.MiniDL.DigitalOutput1Settings.Mode.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.Mode);
            Values.MiniDL.DigitalOutput2Settings.Mode.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.Mode);
            Values.MiniDL.DigitalOutput1Settings.CommandLength.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.CommandLength);
            Values.MiniDL.DigitalOutput2Settings.CommandLength.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.CommandLength);
            Values.MiniDL.DigitalOutput1Settings.CommandState.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.CommandState);
            Values.MiniDL.DigitalOutput2Settings.CommandState.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.CommandState);
            Values.MiniDL.DigitalOutput1Settings.CommandPeriod.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.CommandPeriod);
            Values.MiniDL.DigitalOutput2Settings.CommandPeriod.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.CommandPeriod);
            Values.MiniDL.DigitalOutput1Settings.VolumeIdentifier.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.VolumeIdentifier);
            Values.MiniDL.DigitalOutput2Settings.VolumeIdentifier.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.VolumeIdentifier);
            Values.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.DiagnosticsFlags);
            Values.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.DiagnosticsFlags);
            Values.MiniDL.DigitalOutput1Settings.Prescaler.AssignFrom(valuesForWriting.MiniDL.DigitalOutput1Settings.Prescaler);
            Values.MiniDL.DigitalOutput2Settings.Prescaler.AssignFrom(valuesForWriting.MiniDL.DigitalOutput2Settings.Prescaler);

            Values.MiniDL.AnalysisData.CO.AssignFrom(valuesForWriting.MiniDL.AnalysisData.CO);
            Values.MiniDL.AnalysisData.CO2.AssignFrom(valuesForWriting.MiniDL.AnalysisData.CO2);
            Values.MiniDL.AnalysisData.H2.AssignFrom(valuesForWriting.MiniDL.AnalysisData.H2);
            Values.MiniDL.AnalysisData.TS.AssignFrom(valuesForWriting.MiniDL.AnalysisData.TS);
            Values.MiniDL.AnalysisData.PS.AssignFrom(valuesForWriting.MiniDL.AnalysisData.PS);
            Values.MiniDL.AnalysisData.THS.AssignFrom(valuesForWriting.MiniDL.AnalysisData.THS);
            Values.MiniDL.AnalysisData.TGR.AssignFrom(valuesForWriting.MiniDL.AnalysisData.TGR);
            Values.MiniDL.AnalysisData.PGR.AssignFrom(valuesForWriting.MiniDL.AnalysisData.PGR);
            Values.MiniDL.AnalysisData.N2.AssignFrom(valuesForWriting.MiniDL.AnalysisData.N2);
            Values.MiniDL.AnalysisData.HV.AssignFrom(valuesForWriting.MiniDL.AnalysisData.HV);
            Values.MiniDL.AnalysisData.PD.AssignFrom(valuesForWriting.MiniDL.AnalysisData.PD);
            Values.MiniDL.AnalysisData.GRGR.AssignFrom(valuesForWriting.MiniDL.AnalysisData.GRGR);
            Values.MiniDL.AnalysisData.RHOS.AssignFrom(valuesForWriting.MiniDL.AnalysisData.RHOS);
            Values.MiniDL.AnalysisData.ZSP.AssignFrom(valuesForWriting.MiniDL.AnalysisData.ZSP);
            Values.MiniDL.AnalysisData.ZFormula.AssignFrom(valuesForWriting.MiniDL.AnalysisData.ZFormula);
            Values.MiniDL.AnalysisData.TD.AssignFrom(valuesForWriting.MiniDL.AnalysisData.TD);
            Values.MiniDL.AnalysisData.TH.AssignFrom(valuesForWriting.MiniDL.AnalysisData.TH);

            Values.MiniDL.FlowComputer.VolumesVMSet.AssignFrom(valuesForWriting.MiniDL.FlowComputer.VolumesVMSet);
            Values.MiniDL.FlowComputer.VolumesClearVBNeeded.AssignFrom(valuesForWriting.MiniDL.FlowComputer.VolumesClearVBNeeded);
            Values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.AssignFrom(valuesForWriting.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded);

            Values.SimTelephoneNumber.AssignFrom(valuesForWriting.SimTelephoneNumber);

            Values.MiniDL.AddressTypeSet1.AssignFrom(valuesForWriting.MiniDL.AddressTypeSet1);
            Values.MiniDL.AddressSet1.AssignFrom(valuesForWriting.MiniDL.AddressSet1);
            Values.MiniDL.AddressTypeSet2.AssignFrom(valuesForWriting.MiniDL.AddressTypeSet2);
            Values.MiniDL.AddressSet2.AssignFrom(valuesForWriting.MiniDL.AddressSet2);

            Values.MiniDL.AddressTypeSet3.AssignFrom(valuesForWriting.MiniDL.AddressTypeSet3);
            Values.MiniDL.AddressSet3.AssignFrom(valuesForWriting.MiniDL.AddressSet3);
            Values.MiniDL.AddressTypeSet4.AssignFrom(valuesForWriting.MiniDL.AddressTypeSet4);
            Values.MiniDL.AddressSet4.AssignFrom(valuesForWriting.MiniDL.AddressSet4);

            Values.MiniDL.CalibrationSensor.AssignFrom(valuesForWriting.MiniDL.CalibrationSensor);
            Values.MiniDL.PeriodicStrategyNumberOfCallRetries.AssignFrom(valuesForWriting.MiniDL.PeriodicStrategyNumberOfCallRetries);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.AssignFrom(valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes);
            Values.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.AssignFrom(valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds);
            Values.PulseWeightVM.AssignFrom(valuesForWriting.PulseWeightVM);
        }
    }
}
