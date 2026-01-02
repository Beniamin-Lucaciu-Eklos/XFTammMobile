using System;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Values.Energy;
using TammMobile.Core.UIHelpers;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Xamarin.Forms;

namespace TammMobile.ViewModels.Devices
{
    public class DiagnosticGMEMeterViewModel : DeviceActivityBaseViewModel
    {
        public DiagnosticGMEMeterViewModel(ITrnNavigationService navigationService, IDeviceCommunicator deviceCommunicator)
            : base(navigationService, deviceCommunicator, null)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Model = new DeviceModelDefaultBehavior(new TMDeviceValue<string>(nameof(Model)));
            SerialNumber = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(SerialNumber)));
            MeteringPointId = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(MeteringPointId)));
            Disco = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(Disco)));

            FirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(FirmwareVersion)));
            MetrologicalFirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(MetrologicalFirmwareVersion)));
            NonMetrologicalFirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(NonMetrologicalFirmwareVersion)));

            LocalTime = new DeviceLocalTimeBehavior(new TMDeviceValue<DateTime?>(nameof(LocalTime)));
            DaylightSavingsEnabled = new DeviceDefaultBehavior(new TMDeviceValue<bool>(nameof(DaylightSavingsEnabled)));
            TimeZone = new DeviceDefaultBehavior(new TMDeviceValue<KnownTimeZoneValue?>(nameof(TimeZone)));

            VB = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(VB)));
            VE = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(VE)));
            ActiveEnergyImport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ActiveEnergyImport)));
            ActiveEnergyExport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ActiveEnergyExport)));
            ReactiveEnergyQI = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ReactiveEnergyQI)));
            ReactiveEnergyQII = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ReactiveEnergyQII)));
            ReactiveEnergyQIII = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ReactiveEnergyQIII)));
            ReactiveEnergyQIV = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ReactiveEnergyQIV)));
            EnergyApparentImport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyApparentImport)));
            EnergyApparentExport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyApparentExport)));
            EnergyReactiveImport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyReactiveImport)));
            EnergyReactiveExport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyReactiveExport)));
            EnergyReactiveInd = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyReactiveInd)));
            EnergyReactiveCap = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyReactiveCap)));
            EnergyActiveImportL1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyActiveImportL1)));
            EnergyActiveImportL2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyActiveImportL2)));
            EnergyActiveImportL3 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyActiveImportL3)));
            EnergyActiveExportL1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyActiveExportL1)));
            EnergyActiveExportL2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyActiveExportL2)));
            EnergyActiveExportL3 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(EnergyActiveExportL3)));
            MaxDemandActivePowerImport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(MaxDemandActivePowerImport)));
            MaxDemandActivePowerExport = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(MaxDemandActivePowerExport)));

            StartOfConventionalGasDay = new DeviceDefaultBehavior(new TMDeviceValue<TimeSpan?>(nameof(StartOfConventionalGasDay)));

            AverageHourConvertedFlow = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourConvertedFlow)));
            AverageHourNotConvertedFlow = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourNotConvertedFlow)));
            CurrentPressure = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(CurrentPressure)));
            AverageHourPressure = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourPressure)));
            CurrentTemp = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(CurrentTemp)));
            AverageHourTemp = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourTemp)));

            ValveOutputState = new ValveOutputStateBehavior(new TMDeviceValue<bool>(nameof(ValveOutputState)));
            ValveControlState = new ValveControlStateBehavior(new TMDeviceValue<ValveControlStateValue?>(nameof(ValveControlState)));

            ValveClosedDueToCommunicationAbsenceForFewDays = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToCommunicationAbsenceForFewDays)));
            ValveClosedDueToFewTamperingAttempts = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToFewTamperingAttempts)));
            ValveClosedDueToBatteryLevelBelowDefinedValue = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToBatteryLevelBelowDefinedValue)));
            ValveClosedDueToUnauthorizedBatteryChange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToUnauthorizedBatteryChange)));
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToBatteryChangeTimeExceededMaximumLimit)));
            ValveClosedDueToMeasuringSystemFault = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToMeasuringSystemFault)));
            ValveClosedDueToRemoteOrLocalCommand = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToRemoteOrLocalCommand)));

            Battery0RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(Battery0RemainingUseTime)));
            Battery1RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(Battery1RemainingUseTime)));
            BatteryM1RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(BatteryM1RemainingUseTime)));
            BatteryM4RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(BatteryM4RemainingUseTime)));

            PP3CellInfo = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(PP3CellInfo)));
            SACCommunicationEnabled = new SACCommunicationEnabledBehavior(new TMDeviceValue<bool>(nameof(SACCommunicationEnabled)));
            PM1RFMode = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PM1RFMode)));
            PM1IsOrfano = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(PM1IsOrfano)));
            //ModemStatus = null;

            PM1TransmittingERPower = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(PM1TransmittingERPower)));
            DeviceStatus = new DeviceStatusBehavior(new TMDeviceValue<DeviceStatus>(nameof(DeviceStatus)));

            MetrologicalEventLogBookEntriesInUse = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(MetrologicalEventLogBookEntriesInUse)));
            EventLogBookEntriesInUse = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(EventLogBookEntriesInUse)));
            StandardEventLogBookEntriesInUse = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(StandardEventLogBookEntriesInUse)));

            PP4ModemStatus = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PP4ModemStatus)));
            NetworkStatusCommunicationSession = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(NetworkStatusCommunicationSession)));
            NetworkStatusConnectionState = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(NetworkStatusConnectionState)));
            NetworkStatusOrphanState = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(NetworkStatusOrphanState)));
            NetworkStatusStrategy = new DeviceDefaultBehavior(new TMDeviceValue<UniTSPP4NetworkStrategy?>(nameof(NetworkStatusStrategy)));

            LteEcl = new DeviceDefaultBehavior(new TMDeviceValue<int?>(nameof(LteEcl)));
            LteRSRP = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(LteRSRP)));
            LteRSRQ = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(LteRSRQ)));

            EnergyPhaseVoltage = new EnergyPhaseViewModel("EnergyPhaseVoltage", Device.VoltageL1, Device.VoltageL2, Device.VoltageL3, UnitMeasure.V);
            EnergyPhaseCurrent = new EnergyPhaseViewModel("EnergyPhaseCurrent", Device.CurrentL1, Device.CurrentL2, Device.CurrentL3, UnitMeasure.A);
            EnergyPhaseAngle = new EnergyPhaseViewModel("EnergyPhaseAngle", Device.PhaseAngleL1, Device.PhaseAngleL2, Device.PhaseAngleL3, UnitMeasure.Deg);
            EnergyPhaseAngleL3L1 = new EnergyPhaseViewModel("EnergyPhaseAngle", Device.PhaseAngleL3L1, Device.PhaseAngleL3L2, Device.PhaseAngleL2L1, UnitMeasure.Deg);
            EnergyPhaseAngleL3L1.DefaultTextForL1 = "EnergyL3L1PhaseAngle".GetClientResource();
            EnergyPhaseAngleL3L1.DefaultTextForL2 = "EnergyL3L2PhaseAngle".GetClientResource();
            EnergyPhaseAngleL3L1.DefaultTextForL3 = "EnergyL2L1PhaseAngle".GetClientResource();

            EnergyPhaseCycleFromPhaseAngle = new DeviceDefaultBehavior(new TMDeviceValue<EnergyPhases>(nameof(EnergyPhaseCycleFromPhaseAngle)));
            EnergyPhaseCycleFromPhaseAngleL3L1 = new DeviceDefaultBehavior(new TMDeviceValue<EnergyPhasesL3L1_L3L2_L2L1>(nameof(EnergyPhaseCycleFromPhaseAngleL3L1)));

            ClockSynchronizationFailed = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ClockSynchronizationFailed)));
            MetrologicalEventLogComplete = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MetrologicalEventLogComplete)));
            MetrologicalEventLogEqualOrMoreThan90Percent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MetrologicalEventLogEqualOrMoreThan90Percent)));
            MeasurementAlgorithmInError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MeasurementAlgorithmInError)));
            GenericFailureOrSevereSoftwareError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GenericFailureOrSevereSoftwareError)));
            OverOrReverseFlow = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(OverOrReverseFlow)));
            MemoryError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MemoryError)));
            BatteryLevelLessThan10Percent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(BatteryLevelLessThan10Percent)));
            BatteryLevelCritical = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(BatteryLevelCritical)));
            TamperingDetected = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(TamperingDetected)));
            ValveError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveError)));
            NoConnectionWithConverter = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(NoConnectionWithConverter)));
            MisalignedClock = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MisalignedClock)));
            GeneralAlarm = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GeneralAlarm)));
            PowerMainPowerOutage = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(PowerMainPowerOutage)));
            ConverterAlarm = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ConverterAlarm)));
            TempOutOfRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(TempOutOfRange)));
            PressureOutOfRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(PressureOutOfRange)));
            FlowOutOfRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(FlowOutOfRange)));
            ValveErrorClosing = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveErrorClosing)));
            ValveErrorOpening = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveErrorOpening)));

            NoCurrentDiagnosticsIssues = new CurrentDiagnosticsIssuePresenceBehavior(new TMDeviceValue<bool>(nameof(NoCurrentDiagnosticsIssues)));
        }

        public bool IsIntegrationMode => UnitOfWork.Context.Application.IsAppToApp;

        public Task OnBindAsync() => BindAsync();

        //TMBL !Nav Device Bind Main GME
        protected override async Task BindAsync()
        {
            UnitOfWork.Logger.WriteTrace(nameof(BindAsync), TMLogTags.Binding);

            await base.BindAsync();

            if (Device.Model.IsDefined)
            {
                string modelName = UnitOfWork.Resources.GetConstantResource(Device.Model.Kind);

                Model.Description = Device.Model.IsDefined ? modelName : null;
                Model.Property.SetValue(modelName, Device.SerialNumber.ValueException, true);
            }
            else
            {
                Model.Description = null;
                Model.Property.SetValue(null);
            }

            Model.Update();

            SerialNumber.Description = Device.SerialNumber.Value;
            SerialNumber.Property.Acquire(Device.SerialNumber);
            SerialNumber.Property.IsExpected = !IsIntegrationMode || WorkOrder.Organizer.IDTLL == null || Device.SerialNumber.Value == WorkOrder.Organizer.IDTLL;
            SerialNumber.Update();

            MeteringPointId.Property.Acquire(Device.MeteringPointId);
            MeteringPointId.Property.IsExpected = !IsIntegrationMode || WorkOrder.Organizer.MeteringPointId.Value == null || Device.MeteringPointId.Value == WorkOrder.Organizer.MeteringPointId.Value;
            MeteringPointId.Description = Device.MeteringPointId.Value;
            MeteringPointId.Update();

            Disco.Property.Acquire(Device.Disco);
            Disco.Property.IsExpected = !IsIntegrationMode
                                || WorkOrder.Organizer.Disco.Value.IsNullOrEmpty()
                                || Device.Disco.Value == WorkOrder.Organizer.Disco.Value;
            Disco.Description = Device.Disco.Value;
            Disco.Update();

            FirmwareVersion.Property.Acquire(Device.FirmwareVersion);
            FirmwareVersion.Description = Device.FirmwareVersion.Value;
            FirmwareVersion.Update();

            MetrologicalFirmwareVersion.Property.Acquire(Device.MetrologicalFirmwareVersion);
            MetrologicalFirmwareVersion.Description = Device.MetrologicalFirmwareVersion.Value;
            MetrologicalFirmwareVersion.Update();

            NonMetrologicalFirmwareVersion.Property.Acquire(Device.NonMetrologicalFirmwareVersion);
            NonMetrologicalFirmwareVersion.Description = Device.NonMetrologicalFirmwareVersion.Value;
            NonMetrologicalFirmwareVersion.Update();

            DaylightSavingsEnabled.Property.Acquire(Device.DaylightSavingsEnabled);
            DaylightSavingsEnabled.Property.IsExpected = !IsIntegrationMode || Activity == null
                                                || Activity.DB.AutoDst.Value == null
                                                || Device.DaylightSavingsEnabled.Value == (Activity.DB.AutoDst.Value == AutoDSTValue.Automatica);

            DaylightSavingsEnabled.Description = Device.DaylightSavingsEnabled.IsValid ? (Device.DaylightSavingsEnabled.Value ? "MessageEnabled".GetClientResource() : "MessageDisabled".GetClientResource()) : null;
            DaylightSavingsEnabled.Update();

            LocalTime.Property.SetValue(Device.LocalTime.IsValid ? Device.LocalTime.Value : (DateTime?)null, Device.LocalTime.ValueException, Device.LocalTime.IsExpected);
            LocalTime.Property.IsExpected = (DateTime.Now - Device.LocalTime.Value).TotalMinutes < Constants.MaxDeviceDateTimeDeviationMinutes;
            LocalTime.Description = LocalTime.Property.Value?.AsFormattedDateTimeString("dd/MM/yyyy HH:mm");
            LocalTime.Update();

            var timeZones = ItemsSourceHelper.UITimezones();
            var tzone = timeZones.FirstOrDefault(x => x.Value == Device.TimeZone.Value);
            var dvTzone = TimeZone.Property as TMDeviceValue<KnownTimeZoneValue?>;
            dvTzone.SetValue(Device.TimeZone.IsValid && tzone != null ? tzone.Value : null, Device.TimeZone.ValueException);
            TimeZone.Property.IsExpected = !IsIntegrationMode || Activity == null || Activity.DB.TimeZone.Value == null || Device.TimeZone.Value == Activity.DB.TimeZone.Value;
            TimeZone.Description = tzone != null ? tzone.Description : null;
            TimeZone.Update();

            DeviceStatus.Property.Acquire(Device.Status);
            DeviceStatus.Update();

            var dvMetrologicalEventLogBookEntriesInUse = MetrologicalEventLogBookEntriesInUse.Property as IValueInfo<string>;
            dvMetrologicalEventLogBookEntriesInUse.SetValue(Device.MetrologicalEventLogBookEntriesInUse.Value.ToString(), Device.MetrologicalEventLogBookEntriesInUse.ValueException);
            MetrologicalEventLogBookEntriesInUse.Description = Device.MetrologicalEventLogBookEntriesInUse.IsValid ? Device.MetrologicalEventLogBookEntriesInUse.Value.ToString() : null;
            MetrologicalEventLogBookEntriesInUse.Update();

            var dvEventLogBookEntriesInUse = EventLogBookEntriesInUse.Property as IValueInfo<string>;
            dvEventLogBookEntriesInUse.SetValue(Device.EventLogBookEntriesInUse.Value.ToString(), Device.EventLogBookEntriesInUse.ValueException);
            EventLogBookEntriesInUse.Description = Device.EventLogBookEntriesInUse.IsValid ? Device.EventLogBookEntriesInUse.Value.ToString() : null;
            EventLogBookEntriesInUse.Update();

            var dvStandardEventLogBookEntriesInUse = StandardEventLogBookEntriesInUse.Property as IValueInfo<string>;
            dvStandardEventLogBookEntriesInUse.SetValue(Device.StandardEventLogEntriesInUse.Value.ToString(), Device.StandardEventLogEntriesInUse.ValueException);
            StandardEventLogBookEntriesInUse.Description = Device.StandardEventLogEntriesInUse.IsValid ? Device.StandardEventLogEntriesInUse.Value.ToString() : null;
            StandardEventLogBookEntriesInUse.Update();

            VB.Property.Acquire(Device.VB);
            VB.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.VB, "VBWithUnitMeasureMask");
            VB.Description = Device.VB.IsValid ? Device.VB.Value.FormatAsUIVolume() : null;
            VB.Update();

            VE.Property.Acquire(Device.VE);
            VE.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.VE, "VEWithUnitMeasureMask");
            VE.Description = Device.VE.IsValid ? Device.VE.Value.FormatAsUIVolume() : null;
            VE.Update();

            ActiveEnergyImport.Property.Acquire(Device.ActiveEnergyImport);
            ActiveEnergyImport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ActiveEnergyImport, "ActiveEnergyImportWithUnitMeasureMask");
            ActiveEnergyImport.Description = Device.ActiveEnergyImport.IsValid ? Device.ActiveEnergyImport.Value.FormatAsUIEnergy() : null;
            ActiveEnergyImport.Update();

            ActiveEnergyExport.Property.Acquire(Device.ActiveEnergyExport);
            ActiveEnergyExport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ActiveEnergyExport, "ActiveEnergyExportWithUnitMeasureMask");
            ActiveEnergyExport.Description = Device.ActiveEnergyExport.IsValid ? Device.ActiveEnergyExport.Value.FormatAsUIEnergy() : null;
            ActiveEnergyExport.Update();

            ReactiveEnergyQI.Property.Acquire(Device.ReactiveEnergyQI);
            ReactiveEnergyQI.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ReactiveEnergyQI, "ReactiveEnergyQIWithUnitMeasureMask");
            ReactiveEnergyQI.Description = Device.ReactiveEnergyQI.IsValid ? Device.ReactiveEnergyQI.Value.FormatAsUIEnergy() : null;
            ReactiveEnergyQI.Update();

            ReactiveEnergyQII.Property.Acquire(Device.ReactiveEnergyQII);
            ReactiveEnergyQII.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ReactiveEnergyQII, "ReactiveEnergyQIIWithUnitMeasureMask");
            ReactiveEnergyQII.Description = Device.ReactiveEnergyQII.IsValid ? Device.ReactiveEnergyQII.Value.FormatAsUIEnergy() : null;
            ReactiveEnergyQII.Update();

            ReactiveEnergyQIII.Property.Acquire(Device.ReactiveEnergyQIII);
            ReactiveEnergyQIII.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ReactiveEnergyQIII, "ReactiveEnergyQIIIWithUnitMeasureMask");
            ReactiveEnergyQIII.Description = Device.ReactiveEnergyQIII.IsValid ? Device.ReactiveEnergyQIII.Value.FormatAsUIEnergy() : null;
            ReactiveEnergyQIII.Update();

            ReactiveEnergyQIV.Property.Acquire(Device.ReactiveEnergyQIV);
            ReactiveEnergyQIV.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ReactiveEnergyQIV, "ReactiveEnergyQIVWithUnitMeasureMask");
            ReactiveEnergyQIV.Description = Device.ReactiveEnergyQIV.IsValid ? Device.ReactiveEnergyQIV.Value.FormatAsUIEnergy() : null;
            ReactiveEnergyQIV.Update();

            EnergyApparentImport.Property.Acquire(Device.EnergyApparentImport);
            EnergyApparentImport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyApparentImport, "EnergyApparentImpWithUnitMeasureMask");
            EnergyApparentImport.Description = Device.EnergyApparentImport.IsValid ? Device.EnergyApparentImport.Value.FormatAsUIEnergy() : null;
            EnergyApparentImport.Update();

            EnergyApparentExport.Property.Acquire(Device.EnergyApparentExport);
            EnergyApparentExport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyApparentExport, "EnergyApparentExpWithUnitMeasureMask");
            EnergyApparentExport.Description = Device.EnergyApparentExport.IsValid ? Device.EnergyApparentExport.Value.FormatAsUIEnergy() : null;
            EnergyApparentExport.Update();

            EnergyReactiveImport.Property.Acquire(Device.EnergyReactiveImport);
            EnergyReactiveImport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyReactiveImport, "EnergyReactiveImpWithUnitMeasureMask");
            EnergyReactiveImport.Description = Device.EnergyReactiveImport.IsValid ? Device.EnergyReactiveImport.Value.FormatAsUIEnergy() : null;
            EnergyReactiveImport.Update();

            EnergyReactiveExport.Property.Acquire(Device.EnergyReactiveExport);
            EnergyReactiveExport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyReactiveExport, "EnergyReactiveExpWithUnitMeasureMask");
            EnergyReactiveExport.Description = Device.EnergyReactiveExport.IsValid ? Device.EnergyReactiveExport.Value.FormatAsUIEnergy() : null;
            EnergyReactiveExport.Update();

            EnergyReactiveInd.Property.Acquire(Device.EnergyReactiveInd);
            EnergyReactiveInd.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyReactiveInd, "EnergyReactiveIndWithUnitMeasureMask");
            EnergyReactiveInd.Description = Device.EnergyReactiveInd.IsValid ? Device.EnergyReactiveInd.Value.FormatAsUIEnergy() : null;
            EnergyReactiveInd.Update();

            EnergyReactiveCap.Property.Acquire(Device.EnergyReactiveCap);
            EnergyReactiveCap.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyReactiveCap, "EnergyReactiveCapWithUnitMeasureMask");
            EnergyReactiveCap.Description = Device.EnergyReactiveCap.IsValid ? Device.EnergyReactiveCap.Value.FormatAsUIEnergy() : null;
            EnergyReactiveCap.Update();

            EnergyActiveImportL1.Property.Acquire(Device.EnergyActiveImportL1);
            EnergyActiveImportL1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyActiveImportL1, "EnergyActiveImpL1WithUnitMeasureMask");
            EnergyActiveImportL1.Description = Device.EnergyActiveImportL1.IsValid ? Device.EnergyActiveImportL1.Value.FormatAsUIEnergy() : null;
            EnergyActiveImportL1.Update();

            EnergyActiveImportL2.Property.Acquire(Device.EnergyActiveImportL2);
            EnergyActiveImportL2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyActiveImportL2, "EnergyActiveImpL2WithUnitMeasureMask");
            EnergyActiveImportL2.Description = Device.EnergyActiveImportL2.IsValid ? Device.EnergyActiveImportL2.Value.FormatAsUIEnergy() : null;
            EnergyActiveImportL2.Update();

            EnergyActiveImportL3.Property.Acquire(Device.EnergyActiveImportL3);
            EnergyActiveImportL3.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyActiveImportL3, "EnergyActiveImpL3WithUnitMeasureMask");
            EnergyActiveImportL3.Description = Device.EnergyActiveImportL3.IsValid ? Device.EnergyActiveImportL3.Value.FormatAsUIEnergy() : null;
            EnergyActiveImportL3.Update();

            EnergyActiveExportL1.Property.Acquire(Device.EnergyActiveExportL1);
            EnergyActiveExportL1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyActiveExportL1, "EnergyActiveExpL1WithUnitMeasureMask");
            EnergyActiveExportL1.Description = Device.EnergyActiveExportL1.IsValid ? Device.EnergyActiveExportL1.Value.FormatAsUIEnergy() : null;
            EnergyActiveExportL1.Update();

            EnergyActiveExportL2.Property.Acquire(Device.EnergyActiveExportL2);
            EnergyActiveExportL2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyActiveExportL2, "EnergyActiveExpL2WithUnitMeasureMask");
            EnergyActiveExportL2.Description = Device.EnergyActiveExportL2.IsValid ? Device.EnergyActiveExportL2.Value.FormatAsUIEnergy() : null;
            EnergyActiveExportL2.Update();

            EnergyActiveExportL3.Property.Acquire(Device.EnergyActiveExportL3);
            EnergyActiveExportL3.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.EnergyActiveExportL3, "EnergyActiveExpL3WithUnitMeasureMask");
            EnergyActiveExportL3.Description = Device.EnergyActiveExportL3.IsValid ? Device.EnergyActiveExportL3.Value.FormatAsUIEnergy() : null;
            EnergyActiveExportL3.Update();

            MaxDemandActivePowerImport.Property.Acquire(Device.MaximumDemandActivePowerImport);
            MaxDemandActivePowerImport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.MaximumDemandActivePowerImport, "MaxDemandActivePowerImportWithUnitMeasureMask");
            MaxDemandActivePowerImport.Description = Device.MaximumDemandActivePowerImport.IsValid ? Device.MaximumDemandActivePowerImport.Value.FormatAsUIEnergy() : null;
            MaxDemandActivePowerImport.Update();

            MaxDemandActivePowerExport.Property.Acquire(Device.MaximumDemandActivePowerExport);
            MaxDemandActivePowerExport.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.MaximumDemandActivePowerExport, "MaxDemandActivePowerExportWithUnitMeasureMask");
            MaxDemandActivePowerExport.Description = Device.MaximumDemandActivePowerExport.IsValid ? Device.MaximumDemandActivePowerExport.Value.FormatAsUIEnergy() : null;
            MaxDemandActivePowerExport.Update();


            StartOfConventionalGasDay.Property.Acquire(Device.StartOfConventionalGasDay);
            StartOfConventionalGasDay.Property.IsExpected = !IsIntegrationMode || Activity == null
                                                        || Activity.DB.StartOfConventionalGasDay.Value == null
                                                        || Device.StartOfConventionalGasDay.IsValid
                                                        || Device.StartOfConventionalGasDay.Value.TryPackTimeHHmm() == Activity.DB.StartOfConventionalGasDay.Value.TryPackTimeHHmm();
            StartOfConventionalGasDay.Description = Device.StartOfConventionalGasDay.IsValid ? Device.StartOfConventionalGasDay.Value.FormatAsUITime() : null;
            StartOfConventionalGasDay.Update();

            AverageHourConvertedFlow.Property.Acquire(Device.AverageHourConvertedFlow);
            AverageHourConvertedFlow.Description = Device.AverageHourConvertedFlow.IsValid ? Device.AverageHourConvertedFlow.Value.FormatAsUINumeric() : null;
            AverageHourConvertedFlow.Update();

            AverageHourNotConvertedFlow.Property.Acquire(Device.AverageHourNotConvertedFlow);
            AverageHourNotConvertedFlow.Description = Device.AverageHourNotConvertedFlow.IsValid ? Device.AverageHourNotConvertedFlow.Value.FormatAsUINumeric() : null;
            AverageHourNotConvertedFlow.Update();

            AverageHourPressure.Property.Acquire(Device.AverageHourPressure);
            AverageHourPressure.Description = Device.AverageHourPressure.IsValid ? Device.AverageHourPressure.Value.FormatAsUINumeric() : null;
            AverageHourPressure.Update();

            AverageHourTemp.Property.Acquire(Device.AverageHourTemp);
            AverageHourTemp.Description = Device.AverageHourTemp.IsValid ? Device.AverageHourTemp.Value.FormatAsUINumeric() : null;
            AverageHourTemp.Update();

            //QB.GetValuesFrom(device.QB, true);
            //QB.Description = device.QB.IsValid ? device.QB.Value.FormatAsUINumeric() : null;

            //QM.GetValuesFrom(device.QM, true);
            //QM.Description = device.QM.IsValid ? device.QM.Value.FormatAsUINumeric() : null;

            CurrentPressure.Property.Acquire(Device.CurrentPressure);
            CurrentPressure.Description = Device.CurrentPressure.IsValid ? Device.CurrentPressure.Value.FormatAsUINumeric() : null;
            CurrentPressure.Update();

            CurrentTemp.Property.Acquire(Device.CurrentTemp);
            CurrentTemp.Description = Device.CurrentTemp.IsValid ? Device.CurrentTemp.Value.FormatAsUINumeric() : null;
            CurrentTemp.Update();

            ValveOutputState.Property.SetValue(Device.ValveOutputState.Value, Device.ValveOutputState.ValueException);
            ValveOutputState.Description = Device.ValveOutputState.IsValid
                ? TammMobile.Resources.Comm.ResourcesHelper.GetValveOutputStateDescription(Device.ValveOutputState.Value) : null;
            ValveOutputState.Update();

            ValveControlState.Property.SetValue(Device.ValveControlState.Value);
            ValveControlState.Description = Device.ValveControlState.IsValid && Device.ValveControlState.Value != null
                ? TammMobile.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(Device.ValveControlState.Value.Value) : null;
            ValveControlState.Update();

            bool isValveClosed = Device.ValveOutputState.IsValid ? !Device.ValveOutputState.Value : true;

            ValveClosedDueToCommunicationAbsenceForFewDays.Property.SetValue(Device.ValveClosedDueToCommunicationAbsenceForFewDays.Value && isValveClosed);
            ValveClosedDueToCommunicationAbsenceForFewDays.Description = "ValveClosedDueToCommunicationAbsenceForFewDays".GetClientResource();
            ValveClosedDueToCommunicationAbsenceForFewDays.Update();

            ValveClosedDueToFewTamperingAttempts.Property.SetValue(Device.ValveClosedDueToFewTamperingAttempts.Value && isValveClosed);
            ValveClosedDueToFewTamperingAttempts.Description = "ValveClosedDueToFewTamperingAttempts".GetClientResource();
            ValveClosedDueToFewTamperingAttempts.Update();

            ValveClosedDueToBatteryLevelBelowDefinedValue.Property.SetValue(Device.ValveClosedDueToBatteryLevelBelowDefinedValue.Value && isValveClosed);
            ValveClosedDueToBatteryLevelBelowDefinedValue.Description = "ValveClosedDueToBatteryLevelBelowDefinedValue".GetClientResource();
            ValveClosedDueToBatteryLevelBelowDefinedValue.Update();

            ValveClosedDueToUnauthorizedBatteryChange.Property.SetValue(Device.ValveClosedDueToUnauthorizedBatteryChange.Value && isValveClosed);
            ValveClosedDueToUnauthorizedBatteryChange.Description = "ValveClosedDueToUnauthorizedBatteryChange".GetClientResource();
            ValveClosedDueToUnauthorizedBatteryChange.Update();

            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Property.SetValue(Device.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value && isValveClosed);
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Description = "ValveClosedDueToBatteryChangeTimeExceededMaximumLimit".GetClientResource();
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Update();

            ValveClosedDueToMeasuringSystemFault.Property.SetValue(Device.ValveClosedDueToMeasuringSystemFault.Value && isValveClosed);
            ValveClosedDueToMeasuringSystemFault.Description = "ValveClosedDueToMeasuringSystemFault".GetClientResource();
            ValveClosedDueToMeasuringSystemFault.Update();

            ValveClosedDueToRemoteOrLocalCommand.Property.SetValue(Device.ValveClosedDueToRemoteOrLocalCommand.Value && isValveClosed);
            ValveClosedDueToRemoteOrLocalCommand.Description = "ValveClosedDueToRemoteOrLocalCommand".GetClientResource();
            ValveClosedDueToRemoteOrLocalCommand.Update();

            var dvBattery0 = Battery0RemainingUseTime.Property as IValueInfo<long?>;
            dvBattery0.SetValue(Device.Battery0.IsValid ? Device.Battery0.Value.RemainingUseTime.Content : (long?)null, Device.Battery0.ValueException);
            Battery0RemainingUseTime.Description = dvBattery0.Value.SecondsToYearsAndMonthsAndHours();
            Battery0RemainingUseTime.Update();

            var dvBattery1 = Battery1RemainingUseTime.Property as IValueInfo<long?>;
            dvBattery1.SetValue(Device.Battery1.IsValid ? Device.Battery1.Value.RemainingUseTime.Content : (long?)null, Device.Battery1.ValueException);
            Battery1RemainingUseTime.Description = dvBattery1.Value.SecondsToYearsAndMonthsAndHours();
            Battery1RemainingUseTime.Update();

            var dvBatteryM1 = BatteryM1RemainingUseTime.Property as IValueInfo<long?>;
            dvBatteryM1.SetValue(Device.BatteryM1.IsValid ? Device.BatteryM1.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM1.ValueException);
            BatteryM1RemainingUseTime.Description = dvBatteryM1.Value.SecondsToYearsAndMonthsAndHours();
            BatteryM1RemainingUseTime.Update();

            var dvBatteryM4 = BatteryM4RemainingUseTime.Property as IValueInfo<long?>;
            dvBatteryM4.SetValue(Device.BatteryM4.IsValid ? Device.BatteryM4.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM4.ValueException);
            BatteryM4RemainingUseTime.Description = dvBatteryM4.Value.SecondsToYearsAndMonthsAndHours();
            BatteryM4RemainingUseTime.Update();
            //BatteryM2RemainingUseTime.Property.SetValue(Device.BatteryM2.IsValid ? Device.BatteryM2.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM2.ValueException);
            //BatteryM3RemainingUseTime.Property.SetValue(Device.BatteryM3.IsValid ? Device.BatteryM3.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM3.ValueException);

            SACCommunicationEnabled.Property.SetValue(Device.SACCommunicationEnabled.Value, Device.SACCommunicationEnabled.ValueException, Device.SACCommunicationEnabled.IsExpected);
            SACCommunicationEnabled.Update();

            PP3CellInfo.Property.Acquire(Device.PP3CellInfo);
            PP3CellInfo.Description = Device.PP3CellInfo.Value;
            PP3CellInfo.Update();

            PM1RFMode.Property.SetValue(Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ?? false, Device.PM1NetworkStatus.ValueException);
            PM1RFMode.Description = Device.PM1NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1RFModeDescription(Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ?? false)
                                                : null;
            PM1RFMode.Update();

            PM1IsOrfano.Property.SetValue(Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.Orfano) ?? false, Device.PM1NetworkStatus.ValueException);
            PM1IsOrfano.Description = Device.PM1NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1IsOrfanoDescription(Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.Orfano) ?? false)
                                                : null;
            PM1IsOrfano.Update();

            //ModemStatus.SetValue(Device.ModemStatus.Value == Contracts.Devices.ModemStatus.On, Device.ModemStatus.ValueException);
            //ModemStatus.Description = Device.ModemStatus.IsValid
            //                                    ? CommResources.GetModemStatusDescription(Device.ModemStatus.Value)
            //                                    : null;

            var dvPM1TransmittingERPower = PM1TransmittingERPower.Property as IValueInfo<string>;
            dvPM1TransmittingERPower.SetValue(Device.PM1TransmittingERPower.IsValid ? Device.PM1TransmittingERPower.Value.ToString() : null, Device.PM1TransmittingERPower.ValueException);
            PM1TransmittingERPower.Description = dvPM1TransmittingERPower.Value;
            PM1TransmittingERPower.Update();

            if (Device.CurrentDiagnostics.Value == null)
                Device.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), Device.CurrentDiagnostics.ValueException);

            ValueExceptionBase exDiagnostics = WorkOrder.Device.CurrentDiagnostics.ValueException;

            ClockSynchronizationFailed.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed) ?? false, exDiagnostics);
            ClockSynchronizationFailed.Description = "ClockSynchronizationFailed".GetClientResource();
            ClockSynchronizationFailed.Update();

            MetrologicalEventLogComplete.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete) ?? false, exDiagnostics);
            MetrologicalEventLogComplete.Description = "MetrologicalEventLogComplete".GetClientResource();
            MetrologicalEventLogComplete.Update();

            MetrologicalEventLogEqualOrMoreThan90Percent.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent) ?? false, exDiagnostics);
            MetrologicalEventLogEqualOrMoreThan90Percent.Description = "MetrologicalEventLogEqualOrMoreThan90Percent".GetClientResource();
            MetrologicalEventLogEqualOrMoreThan90Percent.Update();

            MeasurementAlgorithmInError.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError), exDiagnostics);
            MeasurementAlgorithmInError.Description = "MeasurementAlgorithmInError".GetClientResource();
            MeasurementAlgorithmInError.Update();

            GenericFailureOrSevereSoftwareError.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError), exDiagnostics);
            GenericFailureOrSevereSoftwareError.Description = "GenericFailureOrSevereSoftwareError".GetClientResource();
            GenericFailureOrSevereSoftwareError.Update();

            OverOrReverseFlow.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.OverOrReverseFlow) ?? false, exDiagnostics);
            OverOrReverseFlow.Description = "OverOrReverseFlow".GetClientResource();
            OverOrReverseFlow.Update();

            MemoryError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MemoryError) ?? false, exDiagnostics);
            MemoryError.Description = "MemoryError".GetClientResource();
            MemoryError.Update();

            BatteryLevelCritical.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical) ?? false, exDiagnostics);
            BatteryLevelCritical.Description = "BatteryLevelCritical".GetClientResource();
            BatteryLevelCritical.Update();

            BatteryLevelLessThan10Percent.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent) ?? false, exDiagnostics);
            BatteryLevelLessThan10Percent.Description = "BatteryLevelLessThan10Percent".GetClientResource();
            BatteryLevelLessThan10Percent.Update();

            TamperingDetected.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.TamperingDetected) ?? false, exDiagnostics);
            TamperingDetected.Description = "TamperingDetected".GetClientResource();
            TamperingDetected.Update();

            ValveError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ValveError) ?? false, exDiagnostics);
            ValveError.Description = "ValveError".GetClientResource();
            ValveError.Update();

            GeneralAlarm.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GeneralAlarm) ?? false, exDiagnostics);
            GeneralAlarm.Description = "GeneralAlarm".GetClientResource();
            GeneralAlarm.Update();

            //string modemNetworkStatusDescription = Device.ModemNetworkStatus.IsValid ? ContractsResources.GetLocalizedDBDescription(Device.ModemNetworkStatus.Value) : null;
            //ModemNetworkStatus.Property.SetValue(modemNetworkStatusDescription, Device.ModemNetworkStatus.ValueException);
            //ModemNetworkStatus.Description = modemNetworkStatusDescription;

            PowerMainPowerOutage.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage), exDiagnostics);
            PowerMainPowerOutage.Update();

            NoConnectionWithConverter.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter), exDiagnostics);
            NoConnectionWithConverter.Update();

            MisalignedClock.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.MisalignedClock), exDiagnostics);
            MisalignedClock.Update();

            ConverterAlarm.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.ConverterAlarm), exDiagnostics);
            ConverterAlarm.Update();

            TempOutOfRange.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.TempOutOfRange), exDiagnostics);
            TempOutOfRange.Update();

            PressureOutOfRange.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.PressureOutOfRange), exDiagnostics);
            PressureOutOfRange.Update();

            FlowOutOfRange.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.FlowOutOfRange), exDiagnostics);
            FlowOutOfRange.Update();

            ValveErrorClosing.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.ValveErrorClosing), exDiagnostics);
            ValveErrorClosing.Update();

            ValveErrorOpening.Property.SetValue(Device.CurrentDiagnostics.Value.GetFlag(CurrentDiagnosticsValue.ValveErrorOpening), exDiagnostics);
            ValveErrorOpening.Update();

            NoCurrentDiagnosticsIssues.Property.SetValue(this.AreNoCurrentDiagnosticsIssues(), Device.CurrentDiagnostics.ValueException);
            NoCurrentDiagnosticsIssues.Description = Device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Property.Value ? "CurrentDiagnosticNoIssuesDetected".GetClientResource() : null;
            NoCurrentDiagnosticsIssues.Update();

            //if (Device.ModemCurrentDiagnostics.Value == null)
            //    Device.ModemCurrentDiagnostics.Property.SetValue(new CurrentDiagnosticsFlags(), Device.ModemCurrentDiagnostics.ValueException);

            PP4ModemStatus.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.RfMode) ?? false, Device.PP4NetworkStatus.ValueException);
            PP4ModemStatus.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1RFModeDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.RfMode) ?? false)
                                                : null;
            PP4ModemStatus.Update();

            NetworkStatusConnectionState.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttach) ?? false, Device.PP4NetworkStatus.ValueException);
            NetworkStatusConnectionState.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetNetworkStatusConnectionStateDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttach) ?? false)
                                                : null;
            NetworkStatusConnectionState.Update();

            NetworkStatusOrphanState.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.Orphan) ?? false, Device.PP4NetworkStatus.ValueException);
            NetworkStatusOrphanState.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1IsOrfanoDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.Orphan) ?? false)
                                                : null;
            NetworkStatusOrphanState.Update();

            UniTSPP4NetworkStrategy? networkStrategy = Device.PP4NetworkStatus.IsValid ? Device.PP4NetworkStatus.Value.GetUniTSPP4NetworkStrategy(
                                                              Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.StrategyBit4) ?? false,
                                                              Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.StrategyBit5) ?? false) : null;
            var dvNetworkStatusStrategy = NetworkStatusStrategy.Property as IValueInfo<UniTSPP4NetworkStrategy?>;
            dvNetworkStatusStrategy.SetValue(networkStrategy, Device.PP4NetworkStatus.ValueException);
            NetworkStatusStrategy.Description = Device.PP4NetworkStatus.IsValid
                                                ? GetNetworkStrategyDescription(networkStrategy.Value)
                                                : null;
            NetworkStatusStrategy.Update();

            NetworkStatusCommunicationSession.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout) ?? false, Device.PP4NetworkStatus.ValueException);
            NetworkStatusCommunicationSession.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetNetworkStatusCommunicationSessionDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout) ?? false)
                                                : null;
            NetworkStatusCommunicationSession.Update();

            LteEcl.Property.Acquire(Device.LteEcl);
            LteEcl.Description = Device.LteEcl.IsValid && Device.LteEcl.Value != null ? Device.LteEcl.Value.Value.FormatAsUINumeric() : null;
            LteEcl.Update();

            if (Device.LteQualityOfService.IsValid)
            {
                var dvteRSRP = LteRSRP.Property as IValueInfo<double?>;
                dvteRSRP.SetValue(Device.LteQualityOfService.Value?.Rsrp, Device.LteQualityOfService.ValueException);
                string msgRadioSignalNotKnownOrNotDetectable = "RadioSignalNotKnownOrNotDetectable".GetClientResource();
                LteRSRP.Description = Device.LteQualityOfService?.Value?.Rsrp != null ?
                    Device.LteQualityOfService.Value.Rsrp.Value.FormatAsUINumeric() : msgRadioSignalNotKnownOrNotDetectable;
                LteRSRP.Update();

                var dvLteRSRQ = LteRSRQ.Property as IValueInfo<double?>;
                dvLteRSRQ.SetValue(Device.LteQualityOfService.Value?.Rsrq, Device.LteQualityOfService.ValueException);
                LteRSRQ.Description = Device.LteQualityOfService?.Value?.Rsrq != null
                    ? Device.LteQualityOfService.Value.Rsrq.Value.FormatAsUINumeric() : msgRadioSignalNotKnownOrNotDetectable;
                LteRSRQ.Update();
            }

            EnergyPhaseVoltage.Update(Device.PhaseVoltageL1, Device.PhaseVoltageL2, Device.PhaseVoltageL3);
            EnergyPhaseCurrent.Update(Device.CurrentL1, Device.CurrentL2, Device.CurrentL3);
            EnergyPhaseAngle.Update(Device.PhaseAngleL1, Device.PhaseAngleL2, Device.PhaseAngleL3);
            EnergyPhaseAngleL3L1.Update(Device.PhaseAngleL3L1, Device.PhaseAngleL3L2, Device.PhaseAngleL2L1);

            var dvEnergyPhaseCycleFromPhaseAngle = EnergyPhaseCycleFromPhaseAngle.Property as TMDeviceValue<EnergyPhases>;
            if (Device.PhaseAngleL1.IsValid
                || Device.PhaseAngleL2.IsValid
                || Device.PhaseAngleL3.IsValid)
            {
                dvEnergyPhaseCycleFromPhaseAngle.SetValue(
                    new EnergyPhases(Device.PhaseAngleL1.Value, 
                    Device.PhaseAngleL2.Value,
                    Device.PhaseAngleL3.Value
                ));
            }
            EnergyPhaseCycleFromPhaseAngle.Description = GetEnergyPhaseCycleDescription(dvEnergyPhaseCycleFromPhaseAngle);
            EnergyPhaseCycleFromPhaseAngle.Background = GetEnergyBackgroundColor(dvEnergyPhaseCycleFromPhaseAngle,
                () => dvEnergyPhaseCycleFromPhaseAngle.Value.IsOrdineCorretto());


            var dvEnergyPhaseCycleFromPhaseAngleL3L1 = EnergyPhaseCycleFromPhaseAngleL3L1.Property as TMDeviceValue<EnergyPhasesL3L1_L3L2_L2L1>;
            if (Device.PhaseAngleL2L1.IsValid
                || Device.PhaseAngleL3L2.IsValid
                || Device.PhaseAngleL3L1.IsValid)
            {
                dvEnergyPhaseCycleFromPhaseAngleL3L1.SetValue(new EnergyPhasesL3L1_L3L2_L2L1
                {
                    PhaseAngleL2L1 = Device.PhaseAngleL2L1.Value,
                    PhaseAngleL3L1 = Device.PhaseAngleL3L1.Value,
                    PhaseAngleL3L2 = Device.PhaseAngleL3L2.Value
                });
            }
            EnergyPhaseCycleFromPhaseAngleL3L1.Description =
                GetEnergyPhaseCycleDescription(dvEnergyPhaseCycleFromPhaseAngleL3L1);
            EnergyPhaseCycleFromPhaseAngleL3L1.Background =
                GetEnergyBackgroundColor(dvEnergyPhaseCycleFromPhaseAngleL3L1,
                () => dvEnergyPhaseCycleFromPhaseAngleL3L1.Value.IsOrdineCorretto());

            //TMBL !!!! Events Send
            TrnBindingContextChangeMessage message = new TrnBindingContextChangeMessage();
            TrnMessagingCenter.Send(message, TrnBindingContextChangeMessage.Code);
            //SelectedChangedRequest.Invoke(new TMContextChangeEventArgs(UnitOfWork.Context));

#if DEBUG
            //PlantCode = "PlantCode";

#endif
        }

        private string GetEnergyPhaseCycleDescription(TMDeviceValue<EnergyPhases> deviceEnergyPhase)
        {
            var phaseOrders = deviceEnergyPhase.IsValid ? deviceEnergyPhase.Value.GetPhaseOrder() : null;
            return phaseOrders != null ? $"{phaseOrders[0]} - {phaseOrders[1]} - {phaseOrders[2]}" : null;
        }

        private string GetEnergyPhaseCycleDescription(TMDeviceValue<EnergyPhasesL3L1_L3L2_L2L1> deviceEnergyPhase)
        {
            string energyL1Phase = "EnergyL1Phase".GetClientResource();
            string energyL2Phase = "EnergyL2Phase".GetClientResource();
            string energyL3Phase = "EnergyL3Phase".GetClientResource();

            return deviceEnergyPhase.IsValid ? $"{energyL1Phase} - {energyL2Phase} - {energyL3Phase}" : "InversionPhases".GetClientResource();
        }

        private Color GetEnergyBackgroundColor(IValueInfo devicePropertyValue, Func<bool> isOrdineCorretto)
        {
            var resourceDictionaryColors = Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.Instance;
            return devicePropertyValue.IsValid ? 
                (isOrdineCorretto() ? resourceDictionaryColors.ValidationStatusOkColor : resourceDictionaryColors.ValidationStatusErrorColor)
                : resourceDictionaryColors.ReadOnlyColor;
        }

        private string GetHeaderDescriptionFromUnitMeasureWithMask(IValueInfo vi, string unitMeasureMask)
        {
            string unitMeasureDescription = Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(vi.UnitMeasure);
            string headerDescription = string.Format(unitMeasureMask.GetClientResource(), unitMeasureDescription);
            return headerDescription;
        }

        private string GetNetworkStrategyDescription(UniTSPP4NetworkStrategy uniTSPP4NetworkStrategy)
        {
            var networkStrategyDescription = uniTSPP4NetworkStrategy switch
            {
                UniTSPP4NetworkStrategy.Disconnected => Resources.Comm.Resources.NetworkStrategyDisconnected,
                UniTSPP4NetworkStrategy.Normal => Resources.Comm.Resources.NetworkStrategyNormal,
                UniTSPP4NetworkStrategy.Orphan => Resources.Comm.Resources.NetworkStrategyOrphan,
                _ => null
            };

            return networkStrategyDescription;
        }

        public bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            anyIssue |= ClockSynchronizationFailed.Property.Value;
            anyIssue |= MetrologicalEventLogComplete.Property.Value;
            anyIssue |= MetrologicalEventLogEqualOrMoreThan90Percent.Property.Value;
            anyIssue |= MeasurementAlgorithmInError.Property.Value;
            anyIssue |= GenericFailureOrSevereSoftwareError.Property.Value;

            anyIssue |= OverOrReverseFlow.Property.Value;
            anyIssue |= MemoryError.Property.Value;
            //anyIssue |= CopyOfLeastSignificantBitOfTheRegisterUNIOrTSDeviceStatus.Value; //currently not considered as issue
            anyIssue |= BatteryLevelLessThan10Percent.Property.Value;
            anyIssue |= BatteryLevelCritical.Property.Value;
            //anyIssue |= DaylightSavingsActive.Value; //currently not considered as issue
            anyIssue |= TamperingDetected.Property.Value;
            anyIssue |= ValveError.Property.Value;
            anyIssue |= GeneralAlarm.Property.Value;
            anyIssue |= PowerMainPowerOutage.Property.Value;
            anyIssue |= NoConnectionWithConverter.Property.Value;
            anyIssue |= MisalignedClock.Property.Value;
            anyIssue |= ConverterAlarm.Property.Value;
            anyIssue |= TempOutOfRange.Property.Value;
            anyIssue |= PressureOutOfRange.Property.Value;
            anyIssue |= FlowOutOfRange.Property.Value;
            anyIssue |= ValveErrorClosing.Property.Value;
            anyIssue |= ValveErrorOpening.Property.Value;

            return !anyIssue;
        }

        public DeviceModelDefaultBehavior Model { get; set; }

        public DeviceDefaultBehavior SerialNumber { get; set; }

        public DeviceDefaultBehavior MeteringPointId { get; set; }

        //private string _plantCode;
        //public string PlantCode
        //{
        //    get => _plantCode;
        //    set => SetProperty(ref _plantCode, value);
        //}

        public DeviceDefaultBehavior Disco { get; set; }

        public DeviceDefaultBehavior FirmwareVersion { get; set; }

        public DeviceDefaultBehavior MetrologicalFirmwareVersion { get; set; }

        public DeviceDefaultBehavior NonMetrologicalFirmwareVersion { get; set; }

        public DeviceLocalTimeBehavior LocalTime { get; set; }

        public DeviceDefaultBehavior DaylightSavingsEnabled { get; set; }

        public DeviceDefaultBehavior TimeZone { get; set; }

        public DeviceDefaultBehavior VB { get; set; }

        public DeviceDefaultBehavior VE { get; set; }

        public DeviceDefaultBehavior ActiveEnergyImport { get; set; }

        public DeviceDefaultBehavior ActiveEnergyExport { get; set; }

        public DeviceDefaultBehavior ReactiveEnergyQI { get; set; }

        public DeviceDefaultBehavior ReactiveEnergyQII { get; set; }

        public DeviceDefaultBehavior ReactiveEnergyQIII { get; set; }

        public DeviceDefaultBehavior ReactiveEnergyQIV { get; set; }

        public DeviceDefaultBehavior EnergyApparentImport { get; set; }

        public DeviceDefaultBehavior EnergyApparentExport { get; set; }

        public DeviceDefaultBehavior EnergyReactiveImport { get; set; }

        public DeviceDefaultBehavior EnergyReactiveExport { get; set; }

        public DeviceDefaultBehavior EnergyReactiveInd { get; set; }

        public DeviceDefaultBehavior EnergyReactiveCap { get; set; }

        public DeviceDefaultBehavior EnergyActiveImportL1 { get; set; }

        public DeviceDefaultBehavior EnergyActiveImportL2 { get; set; }

        public DeviceDefaultBehavior EnergyActiveImportL3 { get; set; }

        public DeviceDefaultBehavior EnergyActiveExportL1 { get; set; }

        public DeviceDefaultBehavior EnergyActiveExportL2 { get; set; }

        public DeviceDefaultBehavior EnergyActiveExportL3 { get; set; }

        public DeviceDefaultBehavior MaxDemandActivePowerImport { get; set; }

        public DeviceDefaultBehavior MaxDemandActivePowerExport { get; set; }

        public DeviceDefaultBehavior StartOfConventionalGasDay { get; set; }

        public DeviceDefaultBehavior AverageHourConvertedFlow { get; set; }

        public DeviceDefaultBehavior AverageHourNotConvertedFlow { get; set; }

        public DeviceDefaultBehavior CurrentPressure { get; set; }

        public DeviceDefaultBehavior AverageHourPressure { get; set; }

        public DeviceDefaultBehavior CurrentTemp { get; set; }

        public DeviceDefaultBehavior AverageHourTemp { get; set; }

        public DeviceDefaultBehavior EnergyPhaseCycleFromPhaseAngle { get; set; }
        public DeviceDefaultBehavior EnergyPhaseCycleFromPhaseAngleL3L1 { get; set; }

        public ValveOutputStateBehavior ValveOutputState { get; set; }
        public ValveControlStateBehavior ValveControlState { get; set; }

        public CurrentDiagnosticsFlagBehavior ValveClosedDueToCommunicationAbsenceForFewDays { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToFewTamperingAttempts { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToBatteryLevelBelowDefinedValue { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToUnauthorizedBatteryChange { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToMeasuringSystemFault { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToRemoteOrLocalCommand { get; set; }

        public DeviceDefaultBehavior Battery0RemainingUseTime { get; set; }
        public DeviceDefaultBehavior Battery1RemainingUseTime { get; set; }

        public DeviceDefaultBehavior BatteryM1RemainingUseTime { get; set; }
        public DeviceDefaultBehavior BatteryM4RemainingUseTime { get; set; }

        public DeviceDefaultBehavior PP3CellInfo { get; set; }

        public SACCommunicationEnabledBehavior SACCommunicationEnabled { get; set; }

        public RedOrGreenBehavior PM1RFMode { get; set; }

        public GreenOrRedBehavior PM1IsOrfano { get; set; }

        //public RedOrGreenBehavior ModemStatus { get; set; }

        public DeviceDefaultBehavior PM1TransmittingERPower { get; set; }

        public DeviceStatusBehavior DeviceStatus { get; set; }

        public DeviceDefaultBehavior MetrologicalEventLogBookEntriesInUse { get; set; }
        public DeviceDefaultBehavior EventLogBookEntriesInUse { get; set; }
        public DeviceDefaultBehavior StandardEventLogBookEntriesInUse { get; set; }

        public RedOrGreenBehavior PP4ModemStatus { get; set; }

        public GreenOrRedBehavior NetworkStatusCommunicationSession { get; set; }

        public RedOrGreenBehavior NetworkStatusConnectionState { get; set; }

        public GreenOrRedBehavior NetworkStatusOrphanState { get; set; }

        public DeviceDefaultBehavior NetworkStatusStrategy { get; set; }

        public DeviceDefaultBehavior LteEcl { get; set; }

        public DeviceDefaultBehavior LteRSRP { get; set; }

        public DeviceDefaultBehavior LteRSRQ { get; set; }

        public EnergyPhaseViewModel EnergyPhaseVoltage { get; set; }
        public EnergyPhaseViewModel EnergyPhaseCurrent { get; set; }
        public EnergyPhaseViewModel EnergyPhaseAngle { get; set; }
        public EnergyPhaseViewModel EnergyPhaseAngleL3L1 { get; set; }

        public CurrentDiagnosticsFlagBehavior ClockSynchronizationFailed { get; set; }
        public CurrentDiagnosticsFlagBehavior MetrologicalEventLogComplete { get; set; }
        public CurrentDiagnosticsFlagBehavior MetrologicalEventLogEqualOrMoreThan90Percent { get; set; }
        public CurrentDiagnosticsFlagBehavior MeasurementAlgorithmInError { get; set; }
        public CurrentDiagnosticsFlagBehavior GenericFailureOrSevereSoftwareError { get; set; }
        public CurrentDiagnosticsFlagBehavior OverOrReverseFlow { get; set; }
        public CurrentDiagnosticsFlagBehavior MemoryError { get; set; }
        public CurrentDiagnosticsFlagBehavior BatteryLevelLessThan10Percent { get; set; }
        public CurrentDiagnosticsFlagBehavior BatteryLevelCritical { get; set; }
        public CurrentDiagnosticsFlagBehavior TamperingDetected { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveError { get; set; }
        public CurrentDiagnosticsFlagBehavior NoConnectionWithConverter { get; set; }
        public CurrentDiagnosticsFlagBehavior MisalignedClock { get; set; }
        public CurrentDiagnosticsFlagBehavior GeneralAlarm { get; set; }
        public CurrentDiagnosticsFlagBehavior PowerMainPowerOutage { get; set; }
        public CurrentDiagnosticsFlagBehavior ConverterAlarm { get; set; }
        public CurrentDiagnosticsFlagBehavior TempOutOfRange { get; set; }
        public CurrentDiagnosticsFlagBehavior PressureOutOfRange { get; set; }
        public CurrentDiagnosticsFlagBehavior FlowOutOfRange { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveErrorClosing { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveErrorOpening { get; set; }

        public CurrentDiagnosticsIssuePresenceBehavior NoCurrentDiagnosticsIssues { get; set; }
    }

    public class EnergyPhaseViewModel
    {
        public EnergyPhaseViewModel(string header, IValueInfo<double?> deviceValueL1,
            IValueInfo<double?> deviceValueL2,
            IValueInfo<double?> deviceValueL3,
            UnitMeasure defaultUnitMeasure)
        {
            Header = GetHeaderDescriptionFromUnitMeasureWithMask(header, deviceValueL1.IsValid ? deviceValueL1.UnitMeasure : defaultUnitMeasure);
            L1 = new DeviceDefaultBehavior(deviceValueL1);
            L2 = new DeviceDefaultBehavior(deviceValueL2);
            L3 = new DeviceDefaultBehavior(deviceValueL3);

            DefaultTextForL1 = "EnergyL1Phase".GetClientResource();
            DefaultTextForL2 = "EnergyL2Phase".GetClientResource();
            DefaultTextForL3 = "EnergyL3Phase".GetClientResource();
        }

        private string GetHeaderDescriptionFromUnitMeasureWithMask(string header, UnitMeasure unitMeasure)
        {
            string unitMeasureDescription = Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(unitMeasure);
            string headerDescription = string.Format("{0} {1}", header.GetClientResource(), unitMeasureDescription);
            return headerDescription;
        }

        public void Update(IDeviceValue<double?> deviceValueL1,
            IDeviceValue<double?> deviceValueL2,
            IDeviceValue<double?> deviceValueL3)
        {
            L1.Property.Acquire(deviceValueL1);
            L1.Description = string.Format("{0} ({1})", deviceValueL1.IsValid ? deviceValueL1.Value?.FormatAsUIEnergy() : "-", DefaultTextForL1);
            L1.Update();

            L2.Property.Acquire(deviceValueL2);
            L2.Description = string.Format("{0} ({1})", deviceValueL2.IsValid ? deviceValueL2.Value?.FormatAsUIEnergy() : "-", DefaultTextForL2);
            L2.Update();

            L3.Property.Acquire(deviceValueL3);
            L3.Description = string.Format("{0} ({1})", deviceValueL3.IsValid ? deviceValueL3.Value?.FormatAsUIEnergy() : "-", DefaultTextForL3);
            L3.Update();
        }

        public string Header { get; protected set; }
        public DeviceDefaultBehavior L1 { get; protected set; }
        public DeviceDefaultBehavior L2 { get; protected set; }
        public DeviceDefaultBehavior L3 { get; protected set; }

        public string DefaultTextForL1 { get; set; }
        public string DefaultTextForL2 { get; set; }
        public string DefaultTextForL3 { get; set; }
    }
}
