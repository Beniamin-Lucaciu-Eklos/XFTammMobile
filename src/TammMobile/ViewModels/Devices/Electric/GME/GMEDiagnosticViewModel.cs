using System;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Energy;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Xamarin.Forms;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMEDiagnosticViewModel : DeviceMainContentViewModel
    {
        private readonly DateTime ActivePeakPowerNotValueTimestamp = new DateTime(2070, 1, 1, 0, 0, 0);

        public GMEDiagnosticViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Model = new DeviceModelDefaultBehavior(new TMDeviceValue<string>(nameof(Model)));
            SerialNumber = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(SerialNumber)));
            SupplyPointCode = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(SupplyPointCode)));
            Disco = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(Disco)));

            FirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(FirmwareVersion)));
            MetrologicalFirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(MetrologicalFirmwareVersion)));
            NonMetrologicalFirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(NonMetrologicalFirmwareVersion)));

            LocalDateTime = new DeviceLocalTimeBehavior(new TMDeviceValue<DateTime?>(nameof(LocalDateTime)));
            DaylightSavingsEnabled = new DeviceDefaultBehavior(new TMDeviceValue<bool>(nameof(DaylightSavingsEnabled)));
            TimeZone = new DeviceDefaultBehavior(new TMDeviceValue<KnownTimeZoneValue?>(nameof(TimeZone)));

            PP3CellInfo = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(PP3CellInfo)));
            SACCommunicationEnabled = new SACCommunicationEnabledBehavior(new TMDeviceValue<bool>(nameof(SACCommunicationEnabled)));
            PM1RFMode = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PM1RFMode)));
            PM1IsOrfano = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(PM1IsOrfano)));
            //ModemStatus = null;

            PM1TransmittingERPower = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(PM1TransmittingERPower)));
            DeviceStatus = new DeviceStatusBehavior(new TMDeviceValue<DeviceStatus>(nameof(DeviceStatus)));

            MetrologicalEventDownloadableRecords = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(MetrologicalEventDownloadableRecords)));
            NonMetrologicalEventDownloadableRecords = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(NonMetrologicalEventDownloadableRecords)));
            AlarmLogbookEntriesInUse = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(AlarmLogbookEntriesInUse)));

            PP4ModemStatus = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PP4ModemStatus)));
            NetworkStatusCommunicationSession = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(NetworkStatusCommunicationSession)));
            NetworkStatusConnectionState = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(NetworkStatusConnectionState)));
            NetworkStatusOrphanState = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(NetworkStatusOrphanState)));
            NetworkStatusStrategy = new DeviceDefaultBehavior(new TMDeviceValue<UniTSPP4NetworkStrategy?>(nameof(NetworkStatusStrategy)));

            ClockSynchronizationFailed = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ClockSynchronizationFailed)));

            NoCurrentDiagnosticsIssues = new CurrentDiagnosticsIssuePresenceBehavior(new TMDeviceValue<bool>(nameof(NoCurrentDiagnosticsIssues)));

            ImportedActiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedActiveEnergyTotalizer)));
            ExportedActiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedActiveEnergyTotalizer)));

            ImportedReactiveInductiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedReactiveInductiveEnergyTotalizer)));
            ImportedReactiveCapacitiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedReactiveCapacitiveEnergyTotalizer)));
            ExportedReactiveInductiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedReactiveInductiveEnergyTotalizer)));
            ExportedReactiveCapacitiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedReactiveCapacitiveEnergyTotalizer)));

            ImportedApparentEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedApparentEnergyTotalizer)));
            ExportedApparentEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedApparentEnergyTotalizer)));

            ImportedReactiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedReactiveEnergyTotalizer)));
            ExportedReactiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedReactiveEnergyTotalizer)));

            ReactiveInductiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ReactiveInductiveEnergyTotalizer)));
            ReactiveCapacitiveEnergyTotalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ReactiveCapacitiveEnergyTotalizer)));

            ImportedActiveEnergyL1Totalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedActiveEnergyL1Totalizer)));
            ImportedActiveEnergyL2Totalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedActiveEnergyL2Totalizer)));
            ImportedActiveEnergyL3Totalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedActiveEnergyL3Totalizer)));

            ExportedActiveEnergyL1Totalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedActiveEnergyL1Totalizer)));
            ExportedActiveEnergyL2Totalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedActiveEnergyL2Totalizer)));
            ExportedActiveEnergyL3Totalizer = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedActiveEnergyL3Totalizer)));

            ImportedActivePeakPowerWithTimestamp = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedActivePeakPowerWithTimestamp)));
            ExportedActivePeakPowerWithTimestamp = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedActivePeakPowerWithTimestamp)));

            ImportedActivePeakPower = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ImportedActivePeakPower)));
            ExportedActivePeakPower = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(ExportedActivePeakPower)));

            InstantaneousVoltageL1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageL1)));
            InstantaneousVoltageL2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageL2)));
            InstantaneousVoltageL3 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageL3)));

            InstantaneousCurrentL1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousCurrentL1)));
            InstantaneousCurrentL2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousCurrentL2)));
            InstantaneousCurrentL3 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousCurrentL3)));

            InstantaneousVoltageCurrentDisplacementAngleL1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL1)));
            InstantaneousVoltageCurrentDisplacementAngleL2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL2)));
            InstantaneousVoltageCurrentDisplacementAngleL3 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageCurrentDisplacementAngleL3)));

            InstantaneousVoltageDisplacementAngleL3L1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL3L1)));
            InstantaneousVoltageDisplacementAngleL3L2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL3L2)));
            InstantaneousVoltageDisplacementAngleL2L1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousVoltageDisplacementAngleL2L1)));

            InstantaneousPowerFactor = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousPowerFactor)));
            InstantaneousPowerFactorL1 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousPowerFactorL1)));
            InstantaneousPowerFactorL2 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousPowerFactorL2)));
            InstantaneousPowerFactorL3 = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(InstantaneousPowerFactorL2)));

            //V
            EnergyPhaseVoltage = new EnergyPhaseViewModel("EnergyPhaseVoltage",
                                                          Device.InstantaneousVoltageL1,
                                                          Device.InstantaneousVoltageL2,
                                                          Device.InstantaneousVoltageL3,
                                                          UnitMeasure.V);
            //A
            EnergyPhaseCurrent = new EnergyPhaseViewModel("EnergyPhaseCurrent",
                                                          Device.InstantaneousCurrentL1,
                                                          Device.InstantaneousCurrentL2,
                                                          Device.InstantaneousCurrentL3,
                                                          UnitMeasure.A);

            //Cos(fi)
            EnergyPhasePowerFactor = new EnergyPhaseViewModel("EnergyPhasePowerFactor",
                                                              Device.InstantaneousPowerFactorL1,
                                                              Device.InstantaneousPowerFactorL2,
                                                              Device.InstantaneousPowerFactorL3,
                                                              UnitMeasure.Undefined);

            //V displacement
            VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1 = new EnergyPhaseViewModel("VoltageDisplacement",
                                                                                   Device.InstantaneousVoltageDisplacementAngleL3L1,
                                                                                   Device.InstantaneousVoltageDisplacementAngleL3L2,
                                                                                   Device.InstantaneousVoltageDisplacementAngleL2L1,
                                                                                   UnitMeasure.deg);

            VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1.DefaultTextForPhase1 = "EnergyL3L1PhaseAngle".GetClientResource();
            VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1.DefaultTextForPhase2 = "EnergyL3L2PhaseAngle".GetClientResource();
            VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1.DefaultTextForPhase3 = "EnergyL2L1PhaseAngle".GetClientResource();

            //V-A displacement
            VoltageCurrentDisplacementPhaseAngleL1_L2_L3 = new EnergyPhaseViewModel("VoltageCurrentDisplacement",
                                                                                    Device.InstantaneousVoltageCurrentDisplacementAngleL1,
                                                                                    Device.InstantaneousVoltageCurrentDisplacementAngleL2,
                                                                                    Device.InstantaneousVoltageCurrentDisplacementAngleL3,
                                                                                    UnitMeasure.deg);

            VoltageCurrentDisplacementPhaseAngleL1_L2_L3.DefaultTextForPhase1 = "EnergyL1PhaseAngle".GetClientResource();
            VoltageCurrentDisplacementPhaseAngleL1_L2_L3.DefaultTextForPhase2 = "EnergyL2PhaseAngle".GetClientResource();
            VoltageCurrentDisplacementPhaseAngleL1_L2_L3.DefaultTextForPhase3 = "EnergyL3PhaseAngle".GetClientResource();

            //Phase cycle sequence L1-L2-L3
            EnergyPhaseSequenceFromPhaseAngle = new DeviceDefaultBehavior(new TMDeviceValue<EnergyPhases>(nameof(EnergyPhaseSequenceFromPhaseAngle)));
            EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1 = new DeviceDefaultBehavior(new TMDeviceValue<EnergyPhasesL3L1_L3L2_L2L1>(nameof(EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1)));

            NoCurrentDiagnosticsIssues = new CurrentDiagnosticsIssuePresenceBehavior(new TMDeviceValue<bool>(nameof(NoCurrentDiagnosticsIssues)));
        }

        //TMBL Device DiagnosticGMEMeter Bind
        protected override async Task BindAsync()
        {
            UnitOfWork.Logger.WriteTrace(nameof(BindAsync), TMLogTag.Binding);

            await base.BindAsync();

            NonMetrologicalEventDownloadableRecords.Update((uint)Device.Model.EventLogbookProfileEntriesMaxCount, Device.NonMetrologicalEventDownloadableRecords, Device.EventLogbookEntriesCount);

            ImportedActiveEnergyTotalizer.Property.Acquire(Device.ImportedActiveEnergyTotalizer);
            ImportedActiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedActiveEnergyTotalizer, "ImportedActiveEnergyTotalizer");
            ImportedActiveEnergyTotalizer.Description = Device.ImportedActiveEnergyTotalizer.IsValid ? Device.ImportedActiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ImportedActiveEnergyTotalizer.Update();

            ExportedActiveEnergyTotalizer.Property.Acquire(Device.ExportedActiveEnergyTotalizer);
            ExportedActiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedActiveEnergyTotalizer, "ExportedActiveEnergyTotalizer");
            ExportedActiveEnergyTotalizer.Description = Device.ExportedActiveEnergyTotalizer.IsValid ? Device.ExportedActiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ExportedActiveEnergyTotalizer.Update();

            ImportedReactiveInductiveEnergyTotalizer.Property.Acquire(Device.ImportedReactiveInductiveEnergyTotalizer);
            ImportedReactiveInductiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedReactiveInductiveEnergyTotalizer, "ImportedReactiveInductiveEnergyTotalizer");
            ImportedReactiveInductiveEnergyTotalizer.Description = Device.ImportedReactiveInductiveEnergyTotalizer.IsValid ? Device.ImportedReactiveInductiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ImportedReactiveInductiveEnergyTotalizer.Update();

            ImportedReactiveCapacitiveEnergyTotalizer.Property.Acquire(Device.ImportedReactiveCapacitiveEnergyTotalizer);
            ImportedReactiveCapacitiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedReactiveCapacitiveEnergyTotalizer, "ImportedReactiveCapacitiveEnergyTotalizer");
            ImportedReactiveCapacitiveEnergyTotalizer.Description = Device.ImportedReactiveCapacitiveEnergyTotalizer.IsValid ? Device.ImportedReactiveCapacitiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ImportedReactiveCapacitiveEnergyTotalizer.Update();

            ExportedReactiveInductiveEnergyTotalizer.Property.Acquire(Device.ExportedReactiveInductiveEnergyTotalizer);
            ExportedReactiveInductiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedReactiveInductiveEnergyTotalizer, "ExportedReactiveInductiveEnergyTotalizer");
            ExportedReactiveInductiveEnergyTotalizer.Description = Device.ExportedReactiveInductiveEnergyTotalizer.IsValid ? Device.ExportedReactiveInductiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ExportedReactiveInductiveEnergyTotalizer.Update();

            ExportedReactiveCapacitiveEnergyTotalizer.Property.Acquire(Device.ExportedReactiveCapacitiveEnergyTotalizer);
            ExportedReactiveCapacitiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedReactiveCapacitiveEnergyTotalizer, "ExportedReactiveCapacitiveEnergyTotalizer");
            ExportedReactiveCapacitiveEnergyTotalizer.Description = Device.ExportedReactiveCapacitiveEnergyTotalizer.IsValid ? Device.ExportedReactiveCapacitiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ExportedReactiveCapacitiveEnergyTotalizer.Update();

            ImportedApparentEnergyTotalizer.Property.Acquire(Device.ImportedApparentEnergyTotalizer);
            ImportedApparentEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedApparentEnergyTotalizer, "ImportedApparentEnergyTotalizer");
            ImportedApparentEnergyTotalizer.Description = Device.ImportedApparentEnergyTotalizer.IsValid ? Device.ImportedApparentEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ImportedApparentEnergyTotalizer.Update();

            ExportedApparentEnergyTotalizer.Property.Acquire(Device.ExportedApparentEnergyTotalizer);
            ExportedApparentEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedApparentEnergyTotalizer, "ExportedApparentEnergyTotalizer");
            ExportedApparentEnergyTotalizer.Description = Device.ExportedApparentEnergyTotalizer.IsValid ? Device.ExportedApparentEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ExportedApparentEnergyTotalizer.Update();

            ImportedReactiveEnergyTotalizer.Property.Acquire(Device.ImportedReactiveEnergyTotalizer);
            ImportedReactiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedReactiveEnergyTotalizer, "ImportedReactiveEnergyTotalizer");
            ImportedReactiveEnergyTotalizer.Description = Device.ImportedReactiveEnergyTotalizer.IsValid ? Device.ImportedReactiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ImportedReactiveEnergyTotalizer.Update();

            ExportedReactiveEnergyTotalizer.Property.Acquire(Device.ExportedReactiveEnergyTotalizer);
            ExportedReactiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedReactiveEnergyTotalizer, "ExportedReactiveEnergyTotalizer");
            ExportedReactiveEnergyTotalizer.Description = Device.ExportedReactiveEnergyTotalizer.IsValid ? Device.ExportedReactiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ExportedReactiveEnergyTotalizer.Update();

            ReactiveInductiveEnergyTotalizer.Property.Acquire(Device.ReactiveInductiveEnergyTotalizer);
            ReactiveInductiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ReactiveInductiveEnergyTotalizer, "ReactiveInductiveEnergyTotalizer");
            ReactiveInductiveEnergyTotalizer.Description = Device.ReactiveInductiveEnergyTotalizer.IsValid ? Device.ReactiveInductiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ReactiveInductiveEnergyTotalizer.Update();

            ReactiveCapacitiveEnergyTotalizer.Property.Acquire(Device.ReactiveCapacitiveEnergyTotalizer);
            ReactiveCapacitiveEnergyTotalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ReactiveCapacitiveEnergyTotalizer, "ReactiveCapacitiveEnergyTotalizer");
            ReactiveCapacitiveEnergyTotalizer.Description = Device.ReactiveCapacitiveEnergyTotalizer.IsValid ? Device.ReactiveCapacitiveEnergyTotalizer.Value.FormatAsUIEnergy() : null;
            ReactiveCapacitiveEnergyTotalizer.Update();

            ImportedActiveEnergyL1Totalizer.Property.Acquire(Device.ImportedActiveEnergyL1Totalizer);
            ImportedActiveEnergyL1Totalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedActiveEnergyL1Totalizer, "ImportedActiveEnergyL1Totalizer");
            ImportedActiveEnergyL1Totalizer.Description = Device.ImportedActiveEnergyL1Totalizer.IsValid ? Device.ImportedActiveEnergyL1Totalizer.Value.FormatAsUIEnergy() : null;
            ImportedActiveEnergyL1Totalizer.Update();

            ImportedActiveEnergyL2Totalizer.Property.Acquire(Device.ImportedActiveEnergyL2Totalizer);
            ImportedActiveEnergyL2Totalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedActiveEnergyL2Totalizer, "ImportedActiveEnergyL2Totalizer");
            ImportedActiveEnergyL2Totalizer.Description = Device.ImportedActiveEnergyL2Totalizer.IsValid ? Device.ImportedActiveEnergyL2Totalizer.Value.FormatAsUIEnergy() : null;
            ImportedActiveEnergyL2Totalizer.Update();

            ImportedActiveEnergyL3Totalizer.Property.Acquire(Device.ImportedActiveEnergyL3Totalizer);
            ImportedActiveEnergyL3Totalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedActiveEnergyL3Totalizer, "ImportedActiveEnergyL3Totalizer");
            ImportedActiveEnergyL3Totalizer.Description = Device.ImportedActiveEnergyL3Totalizer.IsValid ? Device.ImportedActiveEnergyL3Totalizer.Value.FormatAsUIEnergy() : null;
            ImportedActiveEnergyL3Totalizer.Update();

            ExportedActiveEnergyL1Totalizer.Property.Acquire(Device.ExportedActiveEnergyL1Totalizer);
            ExportedActiveEnergyL1Totalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedActiveEnergyL1Totalizer, "ExportedActiveEnergyL1Totalizer");
            ExportedActiveEnergyL1Totalizer.Description = Device.ExportedActiveEnergyL1Totalizer.IsValid ? Device.ExportedActiveEnergyL1Totalizer.Value.FormatAsUIEnergy() : null;
            ExportedActiveEnergyL1Totalizer.Update();

            ExportedActiveEnergyL2Totalizer.Property.Acquire(Device.ExportedActiveEnergyL2Totalizer);
            ExportedActiveEnergyL2Totalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedActiveEnergyL2Totalizer, "ExportedActiveEnergyL2Totalizer");
            ExportedActiveEnergyL2Totalizer.Description = Device.ExportedActiveEnergyL2Totalizer.IsValid ? Device.ExportedActiveEnergyL2Totalizer.Value.FormatAsUIEnergy() : null;
            ExportedActiveEnergyL2Totalizer.Update();

            ExportedActiveEnergyL3Totalizer.Property.Acquire(Device.ExportedActiveEnergyL3Totalizer);
            ExportedActiveEnergyL3Totalizer.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedActiveEnergyL3Totalizer, "ExportedActiveEnergyL3Totalizer");
            ExportedActiveEnergyL3Totalizer.Description = Device.ExportedActiveEnergyL3Totalizer.IsValid ? Device.ExportedActiveEnergyL3Totalizer.Value.FormatAsUIEnergy() : null;
            ExportedActiveEnergyL3Totalizer.Update();

            ImportedActivePeakPowerWithTimestamp.Property.Acquire(Device.ImportedActivePeakPower);
            ImportedActivePeakPowerWithTimestamp.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedActivePeakPower, "ImportedActivePeakPower");
            ImportedActivePeakPowerWithTimestamp.Description = Device.ImportedActivePeakPower.IsValid
                ? $"{Device.ImportedActivePeakPower.Value} ({Device.ImportedActivePeakPower.Timestamp.FormatAsUIDateTime()})"
                : Device.ImportedActivePeakPower.Timestamp == ActivePeakPowerNotValueTimestamp ? "ActivePeakPowerNotValue".GetClientResource() : null;
            ImportedActivePeakPowerWithTimestamp.Update();

            ExportedActivePeakPowerWithTimestamp.Property.Acquire(Device.ExportedActivePeakPower);
            ExportedActivePeakPowerWithTimestamp.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedActivePeakPower, "ExportedActivePeakPower");
            ExportedActivePeakPowerWithTimestamp.Description = Device.ExportedActivePeakPower.IsValid
                ? $"{Device.ExportedActivePeakPower.Value} ({Device.ExportedActivePeakPower.Timestamp.FormatAsUIDateTime()})"
                : Device.ExportedActivePeakPower.Timestamp == ActivePeakPowerNotValueTimestamp ? "ActivePeakPowerNotValue".GetClientResource() : null;
            ExportedActivePeakPowerWithTimestamp.Update();

            ImportedActivePeakPower.Property.Acquire(Device.ImportedActivePeakPower);
            ImportedActivePeakPower.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ImportedActivePeakPower, "ImportedActivePeakPower");
            ImportedActivePeakPower.Description = Device.ImportedActivePeakPower.IsValid ? Device.ImportedActivePeakPower.Value.FormatAsUIEnergy() : null;
            ImportedActivePeakPower.Update();

            ExportedActivePeakPower.Property.Acquire(Device.ExportedActivePeakPower);
            ExportedActivePeakPower.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.ExportedActivePeakPower, "ExportedActivePeakPower");
            ExportedActivePeakPower.Description = Device.ExportedActivePeakPower.IsValid ? Device.ExportedActivePeakPower.Value.FormatAsUIEnergy() : null;
            ExportedActivePeakPower.Update();

            InstantaneousVoltageL1.Property.Acquire(Device.InstantaneousVoltageL1);
            InstantaneousVoltageL1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageL1, "InstantaneousVoltageL1");
            InstantaneousVoltageL1.Description = Device.InstantaneousVoltageL1.IsValid ? Device.InstantaneousVoltageL1.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageL1.Update();

            InstantaneousVoltageL2.Property.Acquire(Device.InstantaneousVoltageL2);
            InstantaneousVoltageL2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageL2, "InstantaneousVoltageL2");
            InstantaneousVoltageL2.Description = Device.InstantaneousVoltageL2.IsValid ? Device.InstantaneousVoltageL2.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageL2.Update();

            InstantaneousVoltageL3.Property.Acquire(Device.InstantaneousVoltageL3);
            InstantaneousVoltageL3.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageL3, "InstantaneousVoltageL3");
            InstantaneousVoltageL3.Description = Device.InstantaneousVoltageL3.IsValid ? Device.InstantaneousVoltageL3.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageL3.Update();

            InstantaneousCurrentL1.Property.Acquire(Device.InstantaneousCurrentL1);
            InstantaneousCurrentL1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousCurrentL1, "InstantaneousCurrentL1");
            InstantaneousCurrentL1.Description = Device.InstantaneousCurrentL1.IsValid ? Device.InstantaneousCurrentL1.Value.FormatAsUIEnergy() : null;
            InstantaneousCurrentL1.Update();

            InstantaneousCurrentL2.Property.Acquire(Device.InstantaneousCurrentL2);
            InstantaneousCurrentL2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousCurrentL2, "InstantaneousCurrentL2");
            InstantaneousCurrentL2.Description = Device.InstantaneousCurrentL2.IsValid ? Device.InstantaneousCurrentL2.Value.FormatAsUIEnergy() : null;
            InstantaneousCurrentL2.Update();

            InstantaneousCurrentL3.Property.Acquire(Device.InstantaneousCurrentL3);
            InstantaneousCurrentL3.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousCurrentL3, "InstantaneousCurrentL3");
            InstantaneousCurrentL3.Description = Device.InstantaneousCurrentL3.IsValid ? Device.InstantaneousCurrentL3.Value.FormatAsUIEnergy() : null;
            InstantaneousCurrentL3.Update();

            InstantaneousVoltageCurrentDisplacementAngleL1.Property.Acquire(Device.InstantaneousVoltageCurrentDisplacementAngleL1);
            InstantaneousVoltageCurrentDisplacementAngleL1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageCurrentDisplacementAngleL1, "VoltageCurrentDisplacementL1");
            InstantaneousVoltageCurrentDisplacementAngleL1.Description = Device.InstantaneousVoltageCurrentDisplacementAngleL1.IsValid ? Device.InstantaneousVoltageCurrentDisplacementAngleL1.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageCurrentDisplacementAngleL1.Update();

            InstantaneousVoltageCurrentDisplacementAngleL2.Property.Acquire(Device.InstantaneousVoltageCurrentDisplacementAngleL2);
            InstantaneousVoltageCurrentDisplacementAngleL2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageCurrentDisplacementAngleL2, "VoltageCurrentDisplacementL2");
            InstantaneousVoltageCurrentDisplacementAngleL2.Description = Device.InstantaneousVoltageCurrentDisplacementAngleL2.IsValid ? Device.InstantaneousVoltageCurrentDisplacementAngleL2.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageCurrentDisplacementAngleL2.Update();

            InstantaneousVoltageCurrentDisplacementAngleL3.Property.Acquire(Device.InstantaneousVoltageCurrentDisplacementAngleL3);
            InstantaneousVoltageCurrentDisplacementAngleL3.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageCurrentDisplacementAngleL3, "VoltageCurrentDisplacementL3");
            InstantaneousVoltageCurrentDisplacementAngleL3.Description = Device.InstantaneousVoltageCurrentDisplacementAngleL3.IsValid ? Device.InstantaneousVoltageCurrentDisplacementAngleL3.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageCurrentDisplacementAngleL3.Update();

            InstantaneousVoltageDisplacementAngleL3L1.Property.Acquire(Device.InstantaneousVoltageDisplacementAngleL3L1);
            InstantaneousVoltageDisplacementAngleL3L1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageDisplacementAngleL3L1, "VoltageDisplacementL1");
            InstantaneousVoltageDisplacementAngleL3L1.Description = Device.InstantaneousVoltageDisplacementAngleL3L1.IsValid ? Device.InstantaneousVoltageDisplacementAngleL3L1.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageDisplacementAngleL3L1.Update();

            InstantaneousVoltageDisplacementAngleL3L2.Property.Acquire(Device.InstantaneousVoltageDisplacementAngleL3L2);
            InstantaneousVoltageDisplacementAngleL3L2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageDisplacementAngleL3L2, "VoltageDisplacementL2");
            InstantaneousVoltageDisplacementAngleL3L2.Description = Device.InstantaneousVoltageDisplacementAngleL3L2.IsValid ? Device.InstantaneousVoltageDisplacementAngleL3L2.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageDisplacementAngleL3L2.Update();

            InstantaneousVoltageDisplacementAngleL2L1.Property.Acquire(Device.InstantaneousVoltageDisplacementAngleL2L1);
            InstantaneousVoltageDisplacementAngleL2L1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousVoltageDisplacementAngleL2L1, "VoltageDisplacementL3");
            InstantaneousVoltageDisplacementAngleL2L1.Description = Device.InstantaneousVoltageDisplacementAngleL2L1.IsValid ? Device.InstantaneousVoltageDisplacementAngleL2L1.Value.FormatAsUIEnergy() : null;
            InstantaneousVoltageDisplacementAngleL2L1.Update();

            InstantaneousPowerFactor.Property.Acquire(Device.InstantaneousPowerFactor);
            InstantaneousPowerFactor.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousPowerFactor, "InstantaneousPowerFactor");
            InstantaneousPowerFactor.Description = Device.InstantaneousPowerFactor.IsValid ? Device.InstantaneousPowerFactor.Value.FormatAsUIEnergy() : null;
            InstantaneousPowerFactor.Update();

            InstantaneousPowerFactorL1.Property.Acquire(Device.InstantaneousPowerFactorL1);
            InstantaneousPowerFactorL1.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousPowerFactorL1, "InstantaneousPowerFactorL1");
            InstantaneousPowerFactorL1.Description = Device.InstantaneousPowerFactorL1.IsValid ? Device.InstantaneousPowerFactorL1.Value.FormatAsUIEnergy() : null;
            InstantaneousPowerFactorL1.Update();

            InstantaneousPowerFactorL2.Property.Acquire(Device.InstantaneousPowerFactorL2);
            InstantaneousPowerFactorL2.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousPowerFactorL2, "InstantaneousPowerFactorL2");
            InstantaneousPowerFactorL2.Description = Device.InstantaneousPowerFactorL2.IsValid ? Device.InstantaneousPowerFactorL2.Value.FormatAsUIEnergy() : null;
            InstantaneousPowerFactorL2.Update();

            InstantaneousPowerFactorL3.Property.Acquire(Device.InstantaneousPowerFactorL3);
            InstantaneousPowerFactorL3.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.InstantaneousPowerFactorL3, "InstantaneousPowerFactorL3");
            InstantaneousPowerFactorL3.Description = Device.InstantaneousPowerFactorL3.IsValid ? Device.InstantaneousPowerFactorL3.Value.FormatAsUIEnergy() : null;
            InstantaneousPowerFactorL3.Update();

            EnergyPhaseVoltage.Update(Device.InstantaneousVoltageL1, Device.InstantaneousVoltageL2, Device.InstantaneousVoltageL3);
            EnergyPhaseCurrent.Update(Device.InstantaneousCurrentL1, Device.InstantaneousCurrentL2, Device.InstantaneousCurrentL3);
            EnergyPhasePowerFactor.Update(Device.InstantaneousPowerFactorL1, Device.InstantaneousPowerFactorL2, Device.InstantaneousPowerFactorL3);

            VoltageCurrentDisplacementPhaseAngleL1_L2_L3.Update(Device.InstantaneousVoltageCurrentDisplacementAngleL1,
                                                                Device.InstantaneousVoltageCurrentDisplacementAngleL2,
                                                                Device.InstantaneousVoltageCurrentDisplacementAngleL3);

            VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1.Update(Device.InstantaneousVoltageDisplacementAngleL3L1,
                                                               Device.InstantaneousVoltageDisplacementAngleL3L2,
                                                               Device.InstantaneousVoltageDisplacementAngleL2L1);

            var dvEnergyPhaseCycleFromPhaseAngle = EnergyPhaseSequenceFromPhaseAngle.Property as TMDeviceValue<EnergyPhases>;
            if (Device.InstantaneousVoltageCurrentDisplacementAngleL1.IsValid ||
                Device.InstantaneousVoltageCurrentDisplacementAngleL2.IsValid ||
                Device.InstantaneousVoltageCurrentDisplacementAngleL3.IsValid)
            {
                dvEnergyPhaseCycleFromPhaseAngle.SetValue(new EnergyPhases(Device.InstantaneousVoltageCurrentDisplacementAngleL1.Value,
                                                                           Device.InstantaneousVoltageCurrentDisplacementAngleL2.Value,
                                                                           Device.InstantaneousVoltageCurrentDisplacementAngleL3.Value
                ));
            }

            EnergyPhaseSequenceFromPhaseAngle.Description = GetEnergyPhaseCycleDescription(dvEnergyPhaseCycleFromPhaseAngle);
            EnergyPhaseSequenceFromPhaseAngle.Background = GetEnergyBackgroundColor(dvEnergyPhaseCycleFromPhaseAngle,
                                                                                 () => dvEnergyPhaseCycleFromPhaseAngle.Value.IsOrdineCorretto());

            var dvEnergyPhaseCycleFromPhaseAngleL3L1_L3L2_L2L1 = EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1.Property as TMDeviceValue<EnergyPhasesL3L1_L3L2_L2L1>;
            if (Device.InstantaneousVoltageDisplacementAngleL2L1.IsValid ||
                Device.InstantaneousVoltageDisplacementAngleL3L2.IsValid ||
                Device.InstantaneousVoltageDisplacementAngleL3L1.IsValid)
            {
                dvEnergyPhaseCycleFromPhaseAngleL3L1_L3L2_L2L1.SetValue(new EnergyPhasesL3L1_L3L2_L2L1
                {
                    PhaseAngleL2L1 = Device.InstantaneousVoltageDisplacementAngleL2L1.Value,
                    PhaseAngleL3L1 = Device.InstantaneousVoltageDisplacementAngleL3L1.Value,
                    PhaseAngleL3L2 = Device.InstantaneousVoltageDisplacementAngleL3L2.Value
                });
            }

            EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1.Description = GetEnergyPhaseCycleDescription(dvEnergyPhaseCycleFromPhaseAngleL3L1_L3L2_L2L1);
            EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1.Background = GetEnergyBackgroundColor(dvEnergyPhaseCycleFromPhaseAngleL3L1_L3L2_L2L1,
                                                                                                () => dvEnergyPhaseCycleFromPhaseAngleL3L1_L3L2_L2L1.Value.IsOrdineCorretto());

            //TMBL !!!! Events Send
            TrnBindingContextChangeMessage message = new TrnBindingContextChangeMessage();
            TrnMessagingCenter.Send(message, TrnBindingContextChangeMessage.Code);
            //SelectedChangedRequest.Invoke(new TMContextChangeEventArgs(UnitOfWork.Context));
        }

        private string GetEnergyPhaseCycleDescription(TMDeviceValue<EnergyPhases> deviceEnergyPhase)
        {
            var phaseOrders = deviceEnergyPhase.IsValid ? deviceEnergyPhase.Value.GetPhaseOrder() : null;
            return phaseOrders is not null ? $"{phaseOrders[0]} - {phaseOrders[1]} - {phaseOrders[2]}" : null;
        }

        private string GetEnergyPhaseCycleDescription(TMDeviceValue<EnergyPhasesL3L1_L3L2_L2L1> deviceEnergyPhase)
        {
            string energyL1Phase = "EnergyL1PhaseAngle".GetClientResource();
            string energyL2Phase = "EnergyL2PhaseAngle".GetClientResource();
            string energyL3Phase = "EnergyL3PhaseAngle".GetClientResource();

            return deviceEnergyPhase.IsValid ? $"{energyL1Phase} - {energyL2Phase} - {energyL3Phase}" : "InversionPhases".GetClientResource();
        }

        private Color GetEnergyBackgroundColor(IValueInfo devicePropertyValue, Func<bool> isOrdineCorretto)
        {
            var resourceDictionaryColors = Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.Instance;
            return devicePropertyValue.IsValid ?
                isOrdineCorretto() ? resourceDictionaryColors.ValidationStatusOkColor : resourceDictionaryColors.ValidationStatusErrorColor
                : resourceDictionaryColors.ReadOnlyColor;
        }

        private string GetHeaderDescriptionFromUnitMeasureWithMask(IValueInfo vi, string headerMask)
        {
            try
            {
                string unitMeasureDescription = ClientResources.GetLocalizedDBDescription(vi.UnitMeasure);

                string headerDescription = null;
                if (unitMeasureDescription is not null && unitMeasureDescription.Length > 0)
                    headerDescription = string.Format("{0} ({1})", headerMask.GetClientResource(), unitMeasureDescription);
                else
                    headerDescription = string.Format("{0}", headerMask.GetClientResource());

                return headerDescription;
            }
            catch (Exception)
            {
                return null;
            }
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

        public DeviceDefaultBehavior ImportedActiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ExportedActiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ImportedReactiveInductiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ImportedReactiveCapacitiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ExportedReactiveInductiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ExportedReactiveCapacitiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ImportedApparentEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ExportedApparentEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ImportedReactiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ExportedReactiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ReactiveInductiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ReactiveCapacitiveEnergyTotalizer { get; set; }

        public DeviceDefaultBehavior ImportedActiveEnergyL1Totalizer { get; set; }

        public DeviceDefaultBehavior ImportedActiveEnergyL2Totalizer { get; set; }

        public DeviceDefaultBehavior ImportedActiveEnergyL3Totalizer { get; set; }

        public DeviceDefaultBehavior ExportedActiveEnergyL1Totalizer { get; set; }

        public DeviceDefaultBehavior ExportedActiveEnergyL2Totalizer { get; set; }

        public DeviceDefaultBehavior ExportedActiveEnergyL3Totalizer { get; set; }

        public DeviceDefaultBehavior EnergyPhaseSequenceFromPhaseAngle_L3L1_L3L2_L2L1 { get; set; }

        public DeviceDefaultBehavior EnergyPhaseSequenceFromPhaseAngle { get; set; }

        public DeviceDefaultBehavior ImportedActivePeakPowerWithTimestamp { get; set; }

        public DeviceDefaultBehavior ExportedActivePeakPowerWithTimestamp { get; set; }

        public DeviceDefaultBehavior ImportedActivePeakPower { get; set; }

        public DeviceDefaultBehavior ExportedActivePeakPower { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageL1 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageL2 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageL3 { get; set; }

        public DeviceDefaultBehavior InstantaneousCurrentL1 { get; set; }

        public DeviceDefaultBehavior InstantaneousCurrentL2 { get; set; }

        public DeviceDefaultBehavior InstantaneousCurrentL3 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageCurrentDisplacementAngleL1 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageCurrentDisplacementAngleL2 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageCurrentDisplacementAngleL3 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageDisplacementAngleL3L1 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageDisplacementAngleL3L2 { get; set; }

        public DeviceDefaultBehavior InstantaneousVoltageDisplacementAngleL2L1 { get; set; }

        public DeviceDefaultBehavior InstantaneousPowerFactor { get; set; }

        public DeviceDefaultBehavior InstantaneousPowerFactorL1 { get; set; }

        public DeviceDefaultBehavior InstantaneousPowerFactorL2 { get; set; }

        public DeviceDefaultBehavior InstantaneousPowerFactorL3 { get; set; }

        public EnergyPhaseViewModel EnergyPhaseVoltage { get; set; }

        public EnergyPhaseViewModel EnergyPhaseCurrent { get; set; }

        public EnergyPhaseViewModel EnergyPhasePowerFactor { get; set; }

        public EnergyPhaseViewModel VoltageDisplacementPhaseAngleL3L1_L3L2_L2L1 { get; set; }

        public EnergyPhaseViewModel VoltageCurrentDisplacementPhaseAngleL1_L2_L3 { get; set; }
    }

    public class EnergyPhaseViewModel
    {
        public EnergyPhaseViewModel(string header, IValueInfo<double> deviceValuePhase1,
                                                   IValueInfo<double> deviceValuePhase2,
                                                   IValueInfo<double> deviceValuePhase3,
                                                   UnitMeasure defaultUnitMeasure)
        {
            UnitMeasure dvUnitMeasure = defaultUnitMeasure;
            if (deviceValuePhase1.IsValid)
                dvUnitMeasure = deviceValuePhase1.UnitMeasure;
            else if (deviceValuePhase2.IsValid)
                dvUnitMeasure = deviceValuePhase2.UnitMeasure;
            else if (deviceValuePhase3.IsValid)
                dvUnitMeasure = deviceValuePhase3.UnitMeasure;

            Header = GetHeaderDescriptionFromUnitMeasureWithMask(header, dvUnitMeasure);
            Phase1 = new DeviceDefaultBehavior(deviceValuePhase1);
            Phase2 = new DeviceDefaultBehavior(deviceValuePhase2);
            Phase3 = new DeviceDefaultBehavior(deviceValuePhase3);

            DefaultTextForPhase1 = "EnergyL1PhaseAngle".GetClientResource();
            DefaultTextForPhase2 = "EnergyL2PhaseAngle".GetClientResource();
            DefaultTextForPhase3 = "EnergyL3PhaseAngle".GetClientResource();
        }

        private string GetHeaderDescriptionFromUnitMeasureWithMask(string header, UnitMeasure unitMeasure)
        {
            string headerDescription = null;

            if (unitMeasure != UnitMeasure.Undefined)
            {
                var unitMeasureDescription = ClientResources.GetLocalizedDBDescription(unitMeasure);
                headerDescription = string.Format("{0} ({1})", header.GetClientResource(), unitMeasureDescription);
            }
            else
            {
                headerDescription = string.Format("{0}", header.GetClientResource());
            }

            return headerDescription;
        }

        public void Update(IDeviceValue<double> deviceValuePhase1, IDeviceValue<double> deviceValuePhase2, IDeviceValue<double> deviceValuePhase3)
        {
            Phase1.Property.Acquire(deviceValuePhase1);
            Phase1.Description = string.Format("{0} ({1})", deviceValuePhase1.IsValid ? deviceValuePhase1.Value.FormatAsUIEnergy() : "-", DefaultTextForPhase1);
            Phase1.Update();

            Phase2.Property.Acquire(deviceValuePhase2);
            Phase2.Description = string.Format("{0} ({1})", deviceValuePhase2.IsValid ? deviceValuePhase2.Value.FormatAsUIEnergy() : "-", DefaultTextForPhase2);
            Phase2.Update();

            Phase3.Property.Acquire(deviceValuePhase3);
            Phase3.Description = string.Format("{0} ({1})", deviceValuePhase3.IsValid ? deviceValuePhase3.Value.FormatAsUIEnergy() : "-", DefaultTextForPhase3);
            Phase3.Update();
        }

        public string Header { get; protected set; }
        public DeviceDefaultBehavior Phase1 { get; protected set; }
        public DeviceDefaultBehavior Phase2 { get; protected set; }
        public DeviceDefaultBehavior Phase3 { get; protected set; }

        public string DefaultTextForPhase1 { get; set; }
        public string DefaultTextForPhase2 { get; set; }
        public string DefaultTextForPhase3 { get; set; }
    }
}