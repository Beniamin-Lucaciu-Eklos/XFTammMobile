//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using TammMobile.Core;
//using TammMobile.Core.Devices;

//namespace TammMobile.Comm.Ctr
//{
//    public class CtrDemoValuesStore : DemoValuesStore
//    {
//        private static readonly Lazy<CtrDemoValuesStore> _instance = new Lazy<CtrDemoValuesStore>(() => new CtrDemoValuesStore());

//        public static CtrDemoValuesStore Instance { get { return _instance.Value; } }

//        private CtrDemoValuesStore()
//        {
//            Initialize();
//        }

//        private void Initialize()
//        {
//            string samplePdrFromMDM = "00000000000111";
//            Values.MeteringPointID.SetValue(samplePdrFromMDM);
//            Values.Disco.SetValue("9996");
//            Values.StartOfConventionalGasDay.SetValue(new TimeSpan(8, 00, 00));
//            Values.SimPin.Value = "98765";
//            Values.Apn.SetValue("apn");
//            Values.Username.SetValue("user");
//            Values.Password.SetValue("pass");
//            Values.AwakeningTime1.SetValue(new TimeSpan(3, 0, 0));
//            Values.SimTelephoneNumber.SetValue("33344556677");
//            Values.SimTelephoneNumber2.SetValue("994455667788");
//            Values.Client1.SetValue(new RemoteClient("+523987456"));
//            Values.Client2.SetValue(new RemoteClient("5.1.1.1", "5254"));
//            Values.DaylightSavingsEnabled.SetValue(true);
//            Values.Status.SetValue(TMDeviceStatus.Normal);

//            Values.SACCommunicationEnabled.SetValue(true);

//            Values.TimeZone.SetValue(KnownTimeZoneValue.GMTStandardTime);

//            Values.FirmwareImagePathFileName.SetValue(@"C:\TEMP\Terranova\FW05_VER.1.0.45_G25M_CHK83BF.BIN");
//            Values.FirmwareVersion.SetValue("1.56");

//            BatteryChangeSettings permissions = new BatteryChangeSettings();
//            permissions.Add(TMDeviceBattery.M1, new BatteryInfo(true));
//            permissions.Add(TMDeviceBattery.M2, new BatteryInfo(true));
//            permissions.Add(TMDeviceBattery.M3, new BatteryInfo(true));
//            permissions.Add(TMDeviceBattery.M4, new BatteryInfo(true));
//            permissions.Add(TMDeviceBattery.First, new BatteryInfo(true));
//            permissions.Add(TMDeviceBattery.Second, new BatteryInfo(true));
//            permissions.OperationDurationTotalMinutes = 20;
//            Values.BatteryChangeSettings.SetValue(permissions);

//            /*
//            Activity.Device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags());

//            if (toggleSampleValues)
//            {
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage, true);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter, true);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, true);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MisalignedClock, true);
//            }
//            else
//            {
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.OverOrReverseFlow, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MemoryError, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.TamperingDetected, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ValveError, false);

//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MisalignedClock, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ConverterAlarm, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.TempOutOfRange, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.PressureOutOfRange, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.FlowOutOfRange, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ValveErrorClosing, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ValveErrorOpening, false);
//            }          
         
//           Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_G);
//            //Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_R);
//            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_S);
//            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DBG_A);
//            */

//            Values.VM.SetValue(10);
//            Values.VB.SetValue(399);
//            Values.VME.SetValue(0);

//            Values.IsDiagnosticsToBeReset.SetValue(true);
//            Values.IsMetrologicalLogToBeReset.SetValue(true);
//            Values.IsEventLogToBeReset.SetValue(false);
//            Values.IsNotEnrolledListToBeReset.SetValue(false);
//            Values.IsEnrolledListToBeReset.SetValue(false);
//            Values.IsWhiteListToBeReset.SetValue(false);

//            Values.PulseWeightVM.SetValue(20.20f);
//            Values.AssociatedMeterSize.SetValue(Calibro.G2500);
//            Values.CO2CTR.SetValue(9000);
//            Values.H2CTR.SetValue(100);
//            Values.PCSCTR.SetValue(0);
//            Values.DGasCTR.SetValue(1);
//        }

//        public override void AcknowledgeReading(ITMDeviceData valuesForReading)
//        {
//            Values.Model.Acquire(valuesForReading.Model);

//            valuesForReading.MeteringPointID.Acquire(Values.MeteringPointID);
//            valuesForReading.Disco.Acquire(Values.Disco);
//            valuesForReading.StartOfConventionalGasDay.Acquire(Values.StartOfConventionalGasDay);
//            valuesForReading.SimPin.Acquire(Values.SimPin);
//            valuesForReading.Apn.Acquire(Values.Apn);
//            valuesForReading.Username.Acquire(Values.Username);
//            valuesForReading.Password.Acquire(Values.Password);
//            valuesForReading.AwakeningTime1.Acquire(Values.AwakeningTime1);
//            valuesForReading.SimTelephoneNumber.Acquire(Values.SimTelephoneNumber);
//            valuesForReading.SimTelephoneNumber2.Acquire(Values.SimTelephoneNumber2);
//            valuesForReading.Client1.Acquire(Values.Client1);
//            valuesForReading.Client2.Acquire(Values.Client2);
//            valuesForReading.DaylightSavingsEnabled.Acquire(Values.DaylightSavingsEnabled);
//            valuesForReading.Status.Acquire(Values.Status);

//            valuesForReading.SACCommunicationEnabled.Acquire(Values.SACCommunicationEnabled);

//            valuesForReading.TimeZone.Acquire(Values.TimeZone);

//            valuesForReading.FirmwareImagePathFileName.Acquire(Values.FirmwareImagePathFileName);
//            valuesForReading.FirmwareVersion.Acquire(Values.FirmwareVersion);

//            valuesForReading.BatteryChangeSettings.Acquire(Values.BatteryChangeSettings);

//            valuesForReading.VM.Acquire(Values.VM);
//            valuesForReading.VB.Acquire(Values.VB);
//            valuesForReading.VME.Acquire(Values.VME);

//            valuesForReading.IsDiagnosticsToBeReset.SetValue(Values.IsDiagnosticsToBeReset.Value);
//            valuesForReading.IsMetrologicalLogToBeReset.SetValue(Values.IsMetrologicalLogToBeReset.Value);
//            valuesForReading.IsEventLogToBeReset.SetValue(Values.IsEventLogToBeReset.Value);
//            valuesForReading.IsNotEnrolledListToBeReset.SetValue(Values.IsNotEnrolledListToBeReset.Value);
//            valuesForReading.IsEnrolledListToBeReset.SetValue(Values.IsEnrolledListToBeReset.Value);
//            valuesForReading.IsWhiteListToBeReset.SetValue(Values.IsWhiteListToBeReset.Value);

//            valuesForReading.PulseWeightVM.SetValue(Values.PulseWeightVM.Value, Values.PulseWeightVM.ValueException);
//            valuesForReading.AssociatedMeterSize.SetValue(Values.AssociatedMeterSize.Value, Values.AssociatedMeterSize.ValueException);
//            valuesForReading.CO2CTR.SetValue(Values.CO2CTR.Value, Values.CO2CTR.ValueException);
//            valuesForReading.H2CTR.SetValue(Values.H2CTR.Value, Values.H2CTR.ValueException);
//            valuesForReading.PCSCTR.SetValue(Values.PCSCTR.Value, Values.PCSCTR.ValueException);
//            valuesForReading.DGasCTR.SetValue(Values.DGasCTR.Value, Values.DGasCTR.ValueException);
//        }

//        public void AcknowledgeReadingHistoricalData(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
//        {
//            Values.IsMetrologicalLogToBeDownloaded.SetValue(valuesForWriting.IsMetrologicalLogToBeDownloaded.Value);
//            Values.IsEventLogToBeDownloaded.SetValue(valuesForWriting.IsEventLogToBeDownloaded.Value);
//            Values.IsDailyLoadProfileToBeDownloaded.SetValue(valuesForWriting.IsDailyLoadProfileToBeDownloaded.Value);
//            Values.IsTraceHourPressureToBeDownloaded.SetValue(valuesForWriting.IsTraceHourPressureToBeDownloaded.Value);
//            Values.IsTraceHourTempToBeDownloaded.SetValue(valuesForWriting.IsTraceHourTempToBeDownloaded.Value);
//            Values.IsTraceHourNonConvertedFlowToBeDownloaded.SetValue(valuesForWriting.IsTraceHourNonConvertedFlowToBeDownloaded.Value);
//            Values.IsTraceHourConvertedFlowToBeDownloaded.SetValue(valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value);

//            if (Values.IsMetrologicalLogToBeDownloaded.Value)
//            {
//                var ctrMetrologicalEvents = new CtrDownloadedMeterEvents(DateTime.Now, new List<MeterEvent>
//                {
//                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-1).AddMinutes(1).AddSeconds(23), HexEvento = "30"},
//                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-4).AddMinutes(3).AddSeconds(15), HexEvento = "31" },
//                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-6).AddMinutes(5).AddSeconds(3), HexEvento = "32"},
//                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-7).AddMinutes(7).AddSeconds(41), HexEvento = "34"},
//                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-8).AddMinutes(9).AddSeconds(37), HexEvento = "80" },
//                    new MeterEvent { DataEvento= DateTime.Now.AddDays(-2).AddMinutes(11).AddSeconds(54), HexEvento = "81"},
//                });

//                Values.CtrMetrologicalEvents.SetValue(ctrMetrologicalEvents);
//            }
//            else
//                Values.CtrMetrologicalEvents.SetValue(new CtrDownloadedMeterEvents(DateTime.Today, new List<MeterEvent>()));

//            valuesForReading.CtrMetrologicalEvents.SetValue(Values.CtrMetrologicalEvents.Value);

//            var emptyDownloadMeterTrace = new DownloadedMeterTrace(DateTime.Now, new List<MeterTrace>());

//            if (Values.IsTraceHourPressureToBeDownloaded.Value)
//            {
//                DownloadedMeterTrace phMeterTrace = new DownloadedMeterTrace(DateTime.Now, new List<MeterTrace>
//                {
//                    new MeterTrace { DataRif = DateTime.Now.AddDays(5), UnitMeasure = UnitMeasure.SMc },
//                    new MeterTrace() { DataRif = DateTime.Now.AddDays(2), Valori = new double[3] { 5,3,7 } , UnitMeasure = UnitMeasure.SMc},
//                    new MeterTrace() { DataRif = DateTime.Now.AddDays(3), UnitMeasure = UnitMeasure.SMc},
//                    new MeterTrace() { DataRif = DateTime.Now.AddDays(4), UnitMeasure = UnitMeasure.SMc},
//                    new MeterTrace() { DataRif = DateTime.Now.AddDays(1), UnitMeasure = UnitMeasure.SMc},
//                });

//                Values.TracePH.SetValue(phMeterTrace);
//            }
//            else
//                Values.TracePH.SetValue(emptyDownloadMeterTrace);

//            valuesForReading.TracePH.SetValue(Values.TracePH.Value);

//            if (Values.IsTraceHourTempToBeDownloaded.Value)
//            {
//                DownloadedMeterTrace thMeterTrace = new DownloadedMeterTrace(DateTime.Now.AddDays(10), new List<MeterTrace>
//                {
//                    new MeterTrace(){ DataRif = DateTime.Now.AddDays(2),Valori = new double[3] { 11,20,8 }, UnitMeasure = UnitMeasure.SMc },
//                    new MeterTrace(){ DataRif = DateTime.Now.AddDays(4), Valori = new double[3] { 5,3,7 } , UnitMeasure = UnitMeasure.SMc},
//                    new MeterTrace() { DataRif = DateTime.Now.AddDays(5), UnitMeasure = UnitMeasure.SMc},
//                    new MeterTrace(){DataRif = DateTime.Now.AddDays(7), Valori = new double[5] { 5,2,3,5,2 }, UnitMeasure = UnitMeasure.SMc },
//                });

//                Values.TraceTH.SetValue(thMeterTrace);
//            }
//            else
//                Values.TraceTH.SetValue(emptyDownloadMeterTrace);

//            valuesForReading.TraceTH.SetValue(Values.TraceTH.Value);

//            if (Values.IsTraceHourNonConvertedFlowToBeDownloaded.Value)
//                Values.TraceQmH.SetValue(new DownloadedMeterTrace(DateTime.Now.AddDays(2), new List<MeterTrace> { new MeterTrace() }));
//            else
//                Values.TraceQmH.SetValue(emptyDownloadMeterTrace);

//            valuesForReading.TraceQmH.SetValue(Values.TraceQmH.Value);

//            if (Values.IsTraceHourConvertedFlowToBeDownloaded.Value)
//            {
//                Values.TraceQbH.SetValue(new DownloadedMeterTrace(DateTime.Now.AddDays(-2), new List<MeterTrace>
//                {
//                    new MeterTrace { DataRif = DateTime.Now.AddDays(1), Valori = new double[5] { 15,13,07,10,25 } , UnitMeasure = UnitMeasure.SMc},
//                    new MeterTrace { DataRif = DateTime.Now.AddDays(2), Valori = new double[5] { 1,2,3,8,9 } , UnitMeasure = UnitMeasure.SMc}
//                }));
//            }
//            else
//                Values.TraceQbH.SetValue(emptyDownloadMeterTrace);

//            valuesForReading.TraceQbH.SetValue(Values.TraceQbH.Value);
//        }

//        public override void AcknowledgeWriting(ITMDeviceData valuesForWriting)
//        {
//            Values.MeteringPointID.Acquire(valuesForWriting.MeteringPointID);
//            Values.Disco.Acquire(valuesForWriting.Disco);
//            Values.StartOfConventionalGasDay.Acquire(valuesForWriting.StartOfConventionalGasDay);
//            Values.SimPin.Acquire(valuesForWriting.SimPin);
//            Values.Apn.Acquire(valuesForWriting.Apn);
//            Values.Username.Acquire(valuesForWriting.Username);
//            Values.Password.Acquire(valuesForWriting.Password);
//            Values.AwakeningTime1.Acquire(valuesForWriting.AwakeningTime1);
//            Values.SimTelephoneNumber.Acquire(valuesForWriting.SimTelephoneNumber);
//            Values.SimTelephoneNumber2.Acquire(valuesForWriting.SimTelephoneNumber2);
//            Values.Client1.Acquire(valuesForWriting.Client1);
//            Values.Client2.Acquire(valuesForWriting.Client2);
//            Values.DaylightSavingsEnabled.Acquire(valuesForWriting.DaylightSavingsEnabled);
//            Values.Status.Acquire(valuesForWriting.Status);

//            Values.SACCommunicationEnabled.Acquire(valuesForWriting.SACCommunicationEnabled);

//            Values.TimeZone.Acquire(valuesForWriting.TimeZone);

//            Values.FirmwareImagePathFileName.Acquire(valuesForWriting.FirmwareImagePathFileName);
//            Values.FirmwareVersion.Acquire(valuesForWriting.FirmwareVersion);

//            Values.BatteryChangeSettings.Acquire(valuesForWriting.BatteryChangeSettings);

//            Values.VM.Acquire(valuesForWriting.VM);
//            Values.VB.Acquire(valuesForWriting.VB);
//            Values.VME.Acquire(valuesForWriting.VME);

//            Values.IsDiagnosticsToBeReset.SetValue(valuesForWriting.IsDiagnosticsToBeReset.Value);
//            Values.IsMetrologicalLogToBeReset.SetValue(valuesForWriting.IsMetrologicalLogToBeReset.Value);
//            Values.IsEventLogToBeReset.SetValue(valuesForWriting.IsEventLogToBeReset.Value);
//            Values.IsNotEnrolledListToBeReset.SetValue(valuesForWriting.IsNotEnrolledListToBeReset.Value);
//            Values.IsEnrolledListToBeReset.SetValue(valuesForWriting.IsEnrolledListToBeReset.Value);
//            Values.IsWhiteListToBeReset.SetValue(valuesForWriting.IsWhiteListToBeReset.Value);

//            Values.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
//            Values.AssociatedMeterSize.SetValue(valuesForWriting.AssociatedMeterSize.Value, valuesForWriting.AssociatedMeterSize.ValueException);
//            Values.CO2CTR.SetValue(valuesForWriting.CO2CTR.Value, valuesForWriting.CO2CTR.ValueException);
//            Values.H2CTR.SetValue(valuesForWriting.H2CTR.Value, valuesForWriting.H2CTR.ValueException);
//            Values.PCSCTR.SetValue(valuesForWriting.PCSCTR.Value, valuesForWriting.PCSCTR.ValueException);
//            Values.DGasCTR.SetValue(valuesForWriting.DGasCTR.Value, valuesForWriting.DGasCTR.ValueException);
//        }
//    }
//}
