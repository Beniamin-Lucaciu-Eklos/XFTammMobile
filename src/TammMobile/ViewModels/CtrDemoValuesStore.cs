//#if DEBUG_TEST_FEATURES
//using Bogus;
//using System;
//using TammMobile.Core;
//using TammMobile.Core.Devices;
//using TammMobile.Core.Devices;

//namespace TammMobile.ViewModels
//{
//    public static class CtrDemoValuesStore
//    {
//        public static void SetupAllValues(ITMDevice device)
//        {
//            //TMBL [MOCK]
//            var faker = new Faker();

//            device.Clear().Model.Acquire(new SamgasFiorentiniHMDeviceModel());
//            device.SerialNumber.SetValue(null, new TammMissingDeviceValueException());
//            device.SupplyPointCode.SetValue(faker.Random.Replace("##########"));
//            device.Disco.SetValue(faker.Random.Replace("####"));

//            device.StartOfConventionalGasDay.SetValue(new TimeSpan(8, 00, 00));
//            device.SimPin.SetValue(faker.Random.Replace("#####"));
//            device.Apn.SetValue(faker.Random.Replace("???? ####"));
//            device.Username.SetValue(faker.Internet.UserName());
//            device.Password.SetValue(faker.Internet.Password());
//            device.AwakeningTime1.SetValue(new TimeSpan(3, 0, 0));
//            device.SimTelephoneNumber.SetValue(faker.Phone.PhoneNumber("########"));
//            device.SimTelephoneNumber2.SetValue(faker.Phone.PhoneNumber("########"));
//            device.Client1.SetValue(new RemoteClient(faker.Phone.PhoneNumber("########")));
//            device.Client2.SetValue(new RemoteClient(faker.Internet.Ip(), faker.Internet.Port().ToString()));
//            device.DaylightSavingsEnabled.SetValue(faker.Random.Bool());
//            device.Status.SetValue(faker.PickRandom<DeviceStatus>());

//            device.SACCommunicationEnabled.SetValue(faker.Random.Bool());

//            device.TimeZone.SetValue(faker.PickRandom<KnownTimeZoneValue>().OrNull(faker));

//            device.FirmwareImagePathFileName.SetValue(faker.System.FilePath());
//            device.FirmwareVersion.SetValue($"{faker.System.Version().MajorRevision} {faker.System.Version().MinorRevision}");

//            BatteryChangeSettings permissions = new BatteryChangeSettings();
//            permissions.Add(DeviceBattery.M1, new BatteryInfo(true));
//            permissions.Add(DeviceBattery.M2, new BatteryInfo(true));
//            permissions.Add(DeviceBattery.M3, new BatteryInfo(true));
//            permissions.Add(DeviceBattery.M4, new BatteryInfo(true));
//            permissions.Add(DeviceBattery.First, new BatteryInfo(true));
//            permissions.Add(DeviceBattery.Second, new BatteryInfo(true));
//            permissions.OperationDurationTotalMinutes = (ushort)faker.Random.Number(0, 50);
//            device.BatteryChangeSettings.SetValue(permissions);

//            /*
//            Activity.Device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags());

//            if (toggleSampleValues)
//            {
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.PowerMainPowerOutage, true);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.NoConnectionWithConverter, true);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, true);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MisalignedClock, true);
//            }
//            else
//            {
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogComplete, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MetrologicalEventLogEqualOrMoreThan90Percent, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MeasurementAlgorithmInError, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.OverOrReverseFlow, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MemoryError, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.TamperingDetected, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ValveError, false);

//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.PowerMainPowerOutage, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.NoConnectionWithConverter, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.MisalignedClock, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ConverterAlarm, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.TempOutOfRange, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.PressureOutOfRange, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.FlowOutOfRange, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ValveErrorClosing, false);
//                Activity.Device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValues.ValveErrorOpening, false);
//            }          

//           Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DBG_G);
//            //Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DBG_R);
//            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DBG_S);
//            Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DBG_A);
//            */

//            device.VM.UnitMeasure = UnitMeasure.Mc;
//            device.VM.SetValue(10);
//            device.VB.UnitMeasure = UnitMeasure.SMc;
//            device.VB.SetValue(399);
//            device.VME.SetValue(0);
//            device.VE.UnitMeasure = UnitMeasure.SMc;

//            device.QB.UnitMeasure = UnitMeasure.Mc;
//            device.QM.UnitMeasure = UnitMeasure.Mc;

//            device.IsDiagnosticsToBeReset.SetValue(true);
//            device.IsMetrologicalEventToBeReset.SetValue(true);
//            device.IsNonMetrologicalEventToBeReset.SetValue(false);
//            device.IsNotEnrolledListToBeReset.SetValue(false);
//            device.IsEnrolledListToBeReset.SetValue(false);
//            device.IsWhiteListToBeReset.SetValue(false);

//            device.PulseWeightVM.SetValue(20.20f);
//            device.AssociatedMeterSize.SetValue(Calibro.G2500);
//            device.CO2CTR.SetValue(9000);
//            device.H2CTR.SetValue(100);
//            device.PCSCTR.SetValue(0);
//            device.DGasCTR.SetValue(1);

//            /*
//            device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags());

//            if (toggleSampleValues)
//            {
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage, true);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter, true);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, true);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MisalignedClock, true);
//            }
//            else
//            {
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.OverOrReverseFlow, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MemoryError, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.TamperingDetected, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ValveError, false);

//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.MisalignedClock, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ConverterAlarm, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.TempOutOfRange, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.PressureOutOfRange, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.FlowOutOfRange, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ValveErrorClosing, false);
//                device.CurrentDiagnostics.Value.SetFlag(CurrentDiagnosticsValue.ValveErrorOpening, false);
//            }           
//            */
//        }
//    }
//}
//#endif