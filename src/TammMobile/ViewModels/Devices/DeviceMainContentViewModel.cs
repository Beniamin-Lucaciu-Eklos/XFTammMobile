using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices
{
    public class DeviceMainContentViewModel : DeviceActivityBaseViewModel
    {
        public DeviceMainContentViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, null)
        {
            BatteryRemaingItronCorusCommand = new TrnTaskDelegateCommand(AskUserForImageBatteryItronCorus);

        }
        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Model = new DeviceModelDefaultBehavior(new TMDeviceValue<string>(nameof(Model)));
            SerialNumber = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(SerialNumber)));
            AssociatedMeterSerialNumber = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(AssociatedMeterSerialNumber)));
            SupplyPointCode = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(SupplyPointCode)));
            Disco = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(Disco)));

            SetsAndActionsEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(SetsAndActionsEnabled)));
            MetrologicalEventLogResetEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(MetrologicalEventLogResetEnabled)));
            MetrologicalRelevantItemsChangesEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(MetrologicalRelevantItemsChangesEnabled)));
            ValveManagementEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(ValveManagementEnabled)));
            BatteryChangeEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(BatteryChangeEnabled)));
            ClockSynchronizationEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(ClockSynchronizationEnabled)));
            DatabaseResetEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(DatabaseResetEnabled)));
            PM1SetsAndActionsEnabled = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PM1SetsAndActionsEnabled)));

            FirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(FirmwareVersion)));
            MetrologicalFirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(MetrologicalFirmwareVersion)));
            NonMetrologicalFirmwareVersion = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(NonMetrologicalFirmwareVersion)));

            LocalDateTime = new DeviceLocalTimeBehavior(new TMDeviceValue<DateTime?>(nameof(LocalDateTime)));
            DaylightSavingsEnabled = new DeviceDefaultBehavior(new TMDeviceValue<bool>(nameof(DaylightSavingsEnabled)));
            TimeZone = new DeviceDefaultBehavior(new TMDeviceValue<KnownTimeZoneValue?>(nameof(TimeZone)));

            VB = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(VB)));
            VE = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(VE)));
            VM = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(VM)));
            VME = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(VME)));
            QB = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(QB)));
            QM = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(QM)));

            StartOfConventionalGasDay = new DeviceDefaultBehavior(new TMDeviceValue<TimeSpan?>(nameof(StartOfConventionalGasDay)));

            AverageHourConvertedFlow = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourConvertedFlow)));
            AverageHourNotConvertedFlow = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourNotConvertedFlow)));
            CurrentPressure = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(CurrentPressure)));
            AverageHourPressure = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourPressure)));
            CurrentTemp = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(CurrentTemp)));
            AverageHourTemp = new DeviceDefaultBehavior(new TMDeviceValue<double>(nameof(AverageHourTemp)));

            ValveOutputState = new ValveOutputStateBehavior(new TMDeviceValue<bool>(nameof(ValveOutputState)));
            ValveControlState = new ValveControlStateBehavior(new TMDeviceValue<ValveControlStateValue?>(nameof(ValveControlState)));
            ValveLastClosureCauseSsmIcon250Lte = new ValveLastClosureCauseBehavior(new TMDeviceValue<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>(nameof(ValveLastClosureCauseSsmIcon250Lte)), Device.ValveState);

            ValveClosedDueToCommunicationAbsenceForFewDays = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToCommunicationAbsenceForFewDays)));
            ValveClosedDueToFewTamperingAttempts = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToFewTamperingAttempts)));
            ValveClosedDueToBatteryLevelBelowDefinedValue = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToBatteryLevelBelowDefinedValue)));
            ValveClosedDueToUnauthorizedBatteryChange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToUnauthorizedBatteryChange)));
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToBatteryChangeTimeExceededMaximumLimit)));
            ValveClosedDueToMeasuringSystemFault = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToMeasuringSystemFault)));
            ValveClosedDueToRemoteOrLocalCommand = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToRemoteOrLocalCommand)));
            ValveClosedDueToExhaustedPasswordAttempts = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToExhaustedPasswordAttempts)));
            ValveClosedDueToExhaustedOpenAttempsDuringLeak = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveClosedDueToExhaustedOpenAttempsDuringLeak)));

            Battery0RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(Battery0RemainingUseTime)));
            Battery1RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(Battery1RemainingUseTime)));
            BatteryM1RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(BatteryM1RemainingUseTime)));
            BatteryM2RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(BatteryM2RemainingUseTime)));
            BatteryM3RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(BatteryM3RemainingUseTime)));
            BatteryM4RemainingUseTime = new DeviceDefaultBehavior(new TMDeviceValue<long?>(nameof(BatteryM4RemainingUseTime)));
            Battery0RemainingUsePercentageTime = new DeviceDefaultBehavior(new TMDeviceValue<int?>(nameof(Battery0RemainingUsePercentageTime)));
            Battery1RemainingUsePercentageTime = new DeviceDefaultBehavior(new TMDeviceValue<int?>(nameof(Battery1RemainingUsePercentageTime)));

            PP3CellInfo = new DeviceDefaultBehavior(new TMDeviceValue<string>(nameof(PP3CellInfo)));
            InstantGSMSignalDB = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(InstantGSMSignalDB)));
            SACCommunicationEnabled = new SACCommunicationEnabledBehavior(new TMDeviceValue<bool>(nameof(SACCommunicationEnabled)));
            PM1RFMode = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PM1RFMode)));
            PM1IsOrfano = new GreenOrRedBehavior(new TMDeviceValue<bool>(nameof(PM1IsOrfano)));
            PM1IsAffiliated = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PM1IsAffiliated)));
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
            PPNetworkCommunicationStatus = new RedOrGreenBehavior(new TMDeviceValue<bool>(nameof(PPNetworkCommunicationStatus)));

            LteEcl = new DeviceDefaultBehavior(new TMDeviceValue<int?>(nameof(LteEcl)));
            LteRSRP = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(LteRSRP)));
            LteRSRQ = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(LteRSRQ)));

            NBIoTMode = new DeviceDefaultBehavior(new TMDeviceValue<NBIoTMode>(nameof(NBIoTMode)));
            RFChannel = new DeviceDefaultBehavior(new TMDeviceValue<PhysicalChannel?>(nameof(RFChannel)));

            CurrentPairingCommunicationModule = new DeviceDefaultBehavior(new TMDeviceValue<PairingCommunicationModuleReading>(nameof(CurrentPairingCommunicationModule)));
            CommunicationPriority = new DeviceDefaultBehavior(new TMDeviceValue<CommunicationPriority?>(nameof(CommunicationPriority)));

            ClockSynchronizationFailed = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ClockSynchronizationFailed)));
            MetrologicalEventLogComplete = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MetrologicalEventLogComplete)));
            MetrologicalEventLogEqualOrMoreThan90Percent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MetrologicalEventLogEqualOrMoreThan90Percent)));
            MeasurementAlgorithmInError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MeasurementAlgorithmInError)));
            GenericFailureOrSevereSoftwareError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GenericFailureOrSevereSoftwareError)));
            GenericFailure = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GenericFailure)));
            OverOrReverseFlow = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(OverOrReverseFlow)));
            GasFlowRateBelowMinimum = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GasFlowRateBelowMinimum)));
            GasFlowRateAboveMaximum = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GasFlowRateAboveMaximum)));
            MemoryError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MemoryError)));
            BatteryLevelLessThan10Percent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(BatteryLevelLessThan10Percent)));
            BatteryLevelCritical = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(BatteryLevelCritical)));
            ModemBatteryLevelCritical = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ModemBatteryLevelCritical)));
            NoExternalPower = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(NoExternalPower)));
            SocketOpeningError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(SocketOpeningError)));
            SIMCardLock = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(SIMCardLock)));
            IncorrectPIN = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(IncorrectPIN)));
            NetworkNotFound = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(NetworkNotFound)));
            EventLogComplete = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(EventLogComplete)));
            EventLogEqualOrMoreThan90Percent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(EventLogEqualOrMoreThan90Percent)));
            FCFWCRCError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(FCFWCRCError)));
            FCParametersCRCError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(FCParametersCRCError)));
            ParamLogFull = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ParamLogFull)));
            ParamLog90Percent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ParamLog90Percent)));
            DatabaseCorrupt = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(DatabaseCorrupt)));
            IncorrectRemoteIP = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(IncorrectRemoteIP)));
            GSMGPRSRegistrationFailure = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GSMGPRSRegistrationFailure)));
            IncorrectRemotePort = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(IncorrectRemotePort)));
            NoRegistration = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(NoRegistration)));
            SIMCardError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(SIMCardError)));
            IncorrectPassword = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(IncorrectPassword)));
            CCTimeSyncError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CCTimeSyncError)));
            AccessRightsSyncError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(AccessRightsSyncError)));
            OtherNetworkFailures = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(OtherNetworkFailures)));
            NetworkNoConnection = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(NetworkNoConnection)));
            BlinkaAuthenticationFailure = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(BlinkaAuthenticationFailure)));
            BlinkaError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(BlinkaError)));
            ExternalMemoryError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ExternalMemoryError)));
            SelfCheckWDT = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(SelfCheckWDT)));
            StackError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(StackError)));
            ModemClockSynchronizationFailed = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ModemClockSynchronizationFailed)));
            NoCurrentDiagnosticsModemIssues = new CurrentDiagnosticsIssuePresenceBehavior(new TMDeviceValue<bool>(nameof(NoCurrentDiagnosticsModemIssues)));
            CCMBTimeSyncError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(CCMBTimeSyncError)));
            PasswordSyncError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(PasswordSyncError)));
            TamperingDetected = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(TamperingDetected)));
            NoConnectionWithConverter = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(NoConnectionWithConverter)));
            MisalignedClock = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MisalignedClock)));
            GeneralAlarm = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GeneralAlarm)));
            SensorBroken = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(SensorBroken)));
            PowerMainPowerOutage = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(PowerMainPowerOutage)));
            ConverterAlarm = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ConverterAlarm)));
            TempOutOfRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(TempOutOfRange)));
            PressureOutOfRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(PressureOutOfRange)));
            GasPressureApplicationLimitBelowMinimum = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GasPressureApplicationLimitBelowMinimum)));
            GasPressureApplicationLimitAboveMaximum = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GasPressureApplicationLimitAboveMaximum)));
            GasTemperatureApplicationLimitBelowMinimum = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GasTemperatureApplicationLimitBelowMinimum)));
            GasTemperatureApplicationLimitAboveMaximum = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(GasTemperatureApplicationLimitAboveMaximum)));
            FlowOutOfRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(FlowOutOfRange)));
            MeasureOutOfPhysicalWorkingRange = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(MeasureOutOfPhysicalWorkingRange)));
            ValveError = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveError)));
            ValveErrorClosing = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveErrorClosing)));
            ValveErrorOpening = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ValveErrorOpening)));
            AirInGasPipe = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(AirInGasPipe)));
            ClockSynchronizationOngoing = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(ClockSynchronizationOngoing)));
            EarthquakeEvent = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(EarthquakeEvent)));
            RemoteCommunicationModuleFailure = new CurrentDiagnosticsFlagBehavior(new TMDeviceValue<bool>(nameof(RemoteCommunicationModuleFailure)));
            NoCurrentDiagnosticsIssues = new CurrentDiagnosticsIssuePresenceBehavior(new TMDeviceValue<bool>(nameof(NoCurrentDiagnosticsIssues)));

            PressureThresholdsSettingMinimumThreshold = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(PressureThresholdsSettingMinimumThreshold)));
            PressureThresholdsSettingLowThreshold = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(PressureThresholdsSettingLowThreshold)));
            PressureThresholdsSettingHighThreshold = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(PressureThresholdsSettingHighThreshold)));
            PressureThresholdsSettingMaximumThreshold = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(PressureThresholdsSettingMaximumThreshold)));

            ProverPulsesNumber = new DeviceDefaultBehavior(new TMDeviceValue<ushort?>(nameof(ProverPulsesNumber)));
            ProverPulseDuration = new DeviceDefaultBehavior(new TMDeviceValue<ushort?>(nameof(ProverPulseDuration)));

            MaximumFlowrateThreshold = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(MaximumFlowrateThreshold)));
            HighFlowrateThreshold = new DeviceDefaultBehavior(new TMDeviceValue<double?>(nameof(HighFlowrateThreshold)));
            RemoteCommunicationActivationDate = new RemoteCommunicationActivationDateBehavior(new TMDeviceValue<DateTime?>(nameof(RemoteCommunicationActivationDate)));
        }

        public bool IsIntegrationMode => UnitOfWork.Context.Application.IsAppToApp;

        public Task OnBindAsync() => BindAsync();

        //TMBL Device Bind Main
        protected override async Task BindAsync()
        {
            UnitOfWork.Logger.WriteTrace(nameof(BindAsync), TMLogTag.Binding);

            await base.BindAsync();

            BindDeviceModel();

            BindSerialNumber();

            BindAssociatedMeterSerialNumber();

            BindSupplyPointCode();

            BindDisco();

            BindPermissions();

            BindFirmwareVersion();

            BindMetrologicalFirmwareVersion();

            BindNonMetrologicalFirmwareVersion();

            BindLocalTime();

            BindClockSettings();

            BindDeviceStatus();

            BindGasMeasures();

            BindFlows();

            BindTemperatureAndPressure();

            BindValve();

            BindDiagnostics();

            BindEvents();

            BindDeviceErrors();

            BindDeviceThresholds();

            BindDeviceBatteries();

            BindAlarms();

            BindNetworkAndCommunication();

            BindModemDiagnostics();

            SendEvent();
        }

        protected virtual void BindDeviceStatus()
        {
            DeviceStatus.Property.Acquire(Device.Status);
            DeviceStatus.Update();
        }

        protected virtual void SendEvent()
        {
            //TMBL !!!! Events Send
            TrnBindingContextChangeMessage message = new TrnBindingContextChangeMessage();
            TrnMessagingCenter.Send(message, TrnBindingContextChangeMessage.Code);
            //SelectedChangedRequest.Invoke(new TMContextChangeEventArgs(UnitOfWork.Context));
        }

        protected virtual void BindDiagnostics()
        {
            NoCurrentDiagnosticsIssues.Property.SetValue(AreNoCurrentDiagnosticsIssues(), Device.CurrentDiagnostics.ValueException);
            NoCurrentDiagnosticsIssues.Description = Device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsIssues.Property.Value ? "CurrentDiagnosticNoIssuesDetected".GetClientResource() : null;
            NoCurrentDiagnosticsIssues.Update();
        }

        protected virtual void BindPermissions()
        {
            SetsAndActionsEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsSetsAndActionsEnabled ?? false, Device.IMSetupPermissions.ValueException);
            SetsAndActionsEnabled.Description = Resources.Client.Resources.DeviceIMSetupPermissions_SetAndActionsAllowed;
            SetsAndActionsEnabled.Update();


            DatabaseResetEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsDatabaseResetEnabled ?? false, Device.IMSetupPermissions.ValueException);
            DatabaseResetEnabled.Description = Resources.Client.Resources.DatabaseReset;
            DatabaseResetEnabled.Update();
        }

        protected virtual void BindDisco()
        {
            Disco.Property.Acquire(Device.Disco);
            Disco.Property.IsExpected = !IsIntegrationMode
                                || Stage.Organizer.Disco.Value.IsNullOrEmpty()
                                || Device.Disco.Value == Stage.Organizer.Disco.Value;
            Disco.Description = Device.Disco.Value;
            Disco.Update();
        }

        protected virtual void BindNonMetrologicalFirmwareVersion()
        {
            NonMetrologicalFirmwareVersion.Property.Acquire(Device.NonMetrologicalFirmwareVersion);
            NonMetrologicalFirmwareVersion.Description = Device.NonMetrologicalFirmwareVersion.Value;
            NonMetrologicalFirmwareVersion.Update();
        }

        protected virtual void BindMetrologicalFirmwareVersion()
        {
            MetrologicalFirmwareVersion.Property.Acquire(Device.MetrologicalFirmwareVersion);
            MetrologicalFirmwareVersion.Description = Device.MetrologicalFirmwareVersion.Value;
            MetrologicalFirmwareVersion.Update();
        }

        protected virtual void BindAlarms()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            TamperingDetected.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.TamperingDetected) ?? false, exDiagnostics);
            TamperingDetected.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.TamperingDetected);
            TamperingDetected.Update();

            GeneralAlarm.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GeneralAlarm) ?? false, exDiagnostics);
            GeneralAlarm.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GeneralAlarm);
            GeneralAlarm.Update();

            SensorBroken.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.SensorBroken) ?? false, exDiagnostics);
            SensorBroken.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.SensorBroken);
            SensorBroken.Update();

            PowerMainPowerOutage.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage) ?? false, exDiagnostics);
            PowerMainPowerOutage.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.PowerMainPowerOutage);
            PowerMainPowerOutage.Update();

            ConverterAlarm.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ConverterAlarm) ?? false, exDiagnostics);
            ConverterAlarm.Update();

            AirInGasPipe.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.AirInGasPipe) ?? false, exDiagnostics);
            AirInGasPipe.Update();

            EarthquakeEvent.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.EarthquakeEvent) ?? false, exDiagnostics);
            EarthquakeEvent.Update();

            AlarmLogbookEntriesInUse.Update((uint)Device.Model.AlarmLogbookProfileEntriesMaxCount, Device.AlarmLogbookEntriesInUse, Device.AlarmLogbookEntriesCount);
        }

        protected virtual void BindEvents()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            MetrologicalEventLogComplete.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete) ?? false, exDiagnostics);
            MetrologicalEventLogComplete.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogComplete);
            MetrologicalEventLogComplete.Update();

            MetrologicalEventLogEqualOrMoreThan90Percent.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent) ?? false, exDiagnostics);
            MetrologicalEventLogEqualOrMoreThan90Percent.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent);
            MetrologicalEventLogEqualOrMoreThan90Percent.Update();

            MetrologicalEventLogResetEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsMetrologicalEventLogResetEnabled ?? false, Device.IMSetupPermissions.ValueException);
            MetrologicalEventLogResetEnabled.Description = Resources.Client.Resources.DeviceIMSetupPermissions_MetrologicalEventLogResetAllowed;
            MetrologicalEventLogResetEnabled.Update();

            MetrologicalRelevantItemsChangesEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsMetrologicalRelevantItemsChangesEnabled ?? false, Device.IMSetupPermissions.ValueException);
            MetrologicalRelevantItemsChangesEnabled.Description = Resources.Client.Resources.ChangingMetrologicalRelevantItemsChangesEnabled;
            MetrologicalRelevantItemsChangesEnabled.Update();

            MetrologicalEventDownloadableRecords.Update((uint)Device.Model.MetrologicalLogbookProfileEntriesMaxCount,
                                                     Device.MetrologicalEventDownloadableRecords, Device.MetrologicalEventLogbookEntriesCount, UIDeviceRules.IsEventBufferFullUiIgnoreSupported(Device.Model));

            NonMetrologicalEventDownloadableRecords.Update((uint)Device.Model.EventLogbookProfileEntriesMaxCount, Device.NonMetrologicalEventDownloadableRecords, Device.EventLogbookEntriesCount);
        }

        protected virtual void BindFlows()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            AverageHourConvertedFlow.Property.Acquire(Device.AverageHourConvertedFlow);
            AverageHourConvertedFlow.Description = Device.AverageHourConvertedFlow.IsValid ? Device.AverageHourConvertedFlow.Value.FormatAsUINumeric() : null;
            AverageHourConvertedFlow.Update();

            AverageHourNotConvertedFlow.Property.Acquire(Device.AverageHourNotConvertedFlow);
            AverageHourNotConvertedFlow.Description = Device.AverageHourNotConvertedFlow.IsValid ? Device.AverageHourNotConvertedFlow.Value.FormatAsUINumeric() : null;
            AverageHourNotConvertedFlow.Update();

            FlowOutOfRange.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.FlowOutOfRange) ?? false, exDiagnostics);
            FlowOutOfRange.Update();

            OverOrReverseFlow.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.OverOrReverseFlow) ?? false, exDiagnostics);
            OverOrReverseFlow.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.OverOrReverseFlow);
            OverOrReverseFlow.Update();

            GasFlowRateBelowMinimum.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GasFlowRateBelowMinimum) ?? false, exDiagnostics);
            GasFlowRateBelowMinimum.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GasFlowRateBelowMinimum);
            GasFlowRateBelowMinimum.Update();

            GasFlowRateAboveMaximum.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GasFlowRateAboveMaximum) ?? false, exDiagnostics);
            GasFlowRateAboveMaximum.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GasFlowRateAboveMaximum);
            GasFlowRateAboveMaximum.Update();

            MeasureOutOfPhysicalWorkingRange.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange) ?? false, exDiagnostics);
            MeasureOutOfPhysicalWorkingRange.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange);
            MeasureOutOfPhysicalWorkingRange.Update();
        }

        protected virtual void BindDeviceErrors()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            MeasurementAlgorithmInError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError) ?? false, exDiagnostics);
            MeasurementAlgorithmInError.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MeasurementAlgorithmInError);
            MeasurementAlgorithmInError.Update();

            GenericFailureOrSevereSoftwareError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError) ?? false, exDiagnostics);
            GenericFailureOrSevereSoftwareError.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError);
            GenericFailureOrSevereSoftwareError.Update();

            GenericFailure.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GenericFailure) ?? false, exDiagnostics);
            GenericFailure.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GenericFailure);
            GenericFailure.Update();

            MemoryError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MemoryError) ?? false, exDiagnostics);
            MemoryError.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.MemoryError);
            MemoryError.Update();
        }

        protected virtual void BindClockSettings()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            var timeZones = ItemsSourceHelper.UITimezones();
            var tzone = timeZones.FirstOrDefault(x => x.Value == Device.TimeZone.Value);
            var dvTzone = TimeZone.Property as TMDeviceValue<KnownTimeZoneValue?>;
            dvTzone.SetValue(Device.TimeZone.IsValid && tzone is not null ? tzone.Value : null, Device.TimeZone.ValueException);

            TimeZone.Property.IsExpected = !IsIntegrationMode || Activity is null || Activity.DB.TimeZone.Value is null || Device.TimeZone.Value == Activity.DB.TimeZone.Value;
            TimeZone.Description = tzone is not null ? tzone.Description : null;
            TimeZone.Update();

            DaylightSavingsEnabled.Property.Acquire(Device.DaylightSavingsEnabled);
            DaylightSavingsEnabled.Property.IsExpected = !IsIntegrationMode || Activity is null
                                                || Activity.DB.AutoDst.Value is null
                                                || Device.DaylightSavingsEnabled.Value == (Activity.DB.AutoDst.Value == AutoDSTValue.Automatica);

            ClockSynchronizationEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsClockSynchronizationEnabled ?? false, Device.IMSetupPermissions.ValueException);
            ClockSynchronizationEnabled.Description = Resources.Client.Resources.DeviceIMSetupPermissions_TimeSynchronizationAllowed;
            ClockSynchronizationEnabled.Update();

            ClockSynchronizationFailed.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed) ?? false, exDiagnostics);
            ClockSynchronizationFailed.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.ClockSynchronizationFailed);
            ClockSynchronizationFailed.Update();

            MisalignedClock.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.MisalignedClock) ?? false, exDiagnostics);
            MisalignedClock.Update();

            ClockSynchronizationOngoing.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationOngoing) ?? false, exDiagnostics);
            ClockSynchronizationOngoing.Update();

            DaylightSavingsEnabled.Description = Device.DaylightSavingsEnabled.IsValid ? (Device.DaylightSavingsEnabled.Value ? "MessageEnabled".GetClientResource() : "MessageDisabled".GetClientResource()) : null;
            DaylightSavingsEnabled.Update();
        }

        protected virtual void BindLocalTime()
        {
            LocalDateTime.Property.SetValue(Device.LocalDateTime.IsValid ? Device.LocalDateTime.Value : (DateTime?)null, Device.LocalDateTime.ValueException, Device.LocalDateTime.IsExpected);
            LocalDateTime.Property.IsExpected = (DateTime.Now - Device.LocalDateTime.Value).TotalMinutes < Constants.MaxDeviceDateTimeDeviationMinutes;
            LocalDateTime.Description = LocalDateTime.Property.Value?.AsFormattedDateTimeString(CultureInfo.CurrentCulture.GetDateTimeWithoutSecondsFormat());
            LocalDateTime.Update();
        }

        protected virtual void BindTemperatureAndPressure()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            CurrentPressure.Property.Acquire(Device.CurrentPressure);
            CurrentPressure.Description = Device.CurrentPressure.IsValid ? Device.CurrentPressure.Value.FormatAsUINumeric() : null;
            CurrentPressure.Update();

            CurrentTemp.Property.Acquire(Device.CurrentTemperature);
            CurrentTemp.Description = Device.CurrentTemperature.IsValid ? Device.CurrentTemperature.Value.FormatAsUINumeric() : null;
            CurrentTemp.Update();

            AverageHourPressure.Property.Acquire(Device.AverageHourPressure);
            AverageHourPressure.Description = Device.AverageHourPressure.IsValid ? Device.AverageHourPressure.Value.FormatAsUINumeric() : null;
            AverageHourPressure.Update();

            AverageHourTemp.Property.Acquire(Device.AverageHourTemperature);
            AverageHourTemp.Description = Device.AverageHourTemperature.IsValid ? Device.AverageHourTemperature.Value.FormatAsUINumeric() : null;
            AverageHourTemp.Update();

            TempOutOfRange.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.TempOutOfRange) ?? false, exDiagnostics);
            TempOutOfRange.Update();

            PressureOutOfRange.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.PressureOutOfRange) ?? false, exDiagnostics);
            PressureOutOfRange.Update();

            GasPressureApplicationLimitBelowMinimum.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitBelowMinimum) ?? false, exDiagnostics);
            GasPressureApplicationLimitBelowMinimum.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GasPressureApplicationLimitBelowMinimum);
            GasPressureApplicationLimitBelowMinimum.Update();

            GasPressureApplicationLimitAboveMaximum.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitAboveMaximum) ?? false, exDiagnostics);
            GasPressureApplicationLimitAboveMaximum.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GasPressureApplicationLimitAboveMaximum);
            GasPressureApplicationLimitAboveMaximum.Update();

            GasTemperatureApplicationLimitBelowMinimum.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitBelowMinimum) ?? false, exDiagnostics);
            GasTemperatureApplicationLimitBelowMinimum.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GasTemperatureApplicationLimitBelowMinimum);
            GasTemperatureApplicationLimitBelowMinimum.Update();

            GasTemperatureApplicationLimitAboveMaximum.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitAboveMaximum) ?? false, exDiagnostics);
            GasTemperatureApplicationLimitAboveMaximum.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.GasTemperatureApplicationLimitAboveMaximum);
            GasTemperatureApplicationLimitAboveMaximum.Update();

        }

        protected virtual void BindNetworkAndCommunication()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            PP4ModemStatus.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.RfMode) ?? false, Device.PP4NetworkStatus.ValueException);
            PP4ModemStatus.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1RFModeDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.RfMode) ?? false)
                                                : null;
            PP4ModemStatus.Update();

            NetworkStatusConnectionState.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError) ?? false, Device.PP4NetworkStatus.ValueException);
            NetworkStatusConnectionState.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetNetworkStatusConnectionStateDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError) ?? false)
                                                : null;
            NetworkStatusConnectionState.Update();

            NetworkStatusOrphanState.Property.SetValue(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.Orphan) ?? false, Device.PP4NetworkStatus.ValueException);
            NetworkStatusOrphanState.Description = Device.PP4NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1IsOrfanoDescription(Device.PP4NetworkStatus.Value?.GetFlag(UniTSPP4NetworkStatusMode.Orphan) ?? false)
                                                : null;
            NetworkStatusOrphanState.Update();

            if (UIDeviceRules.IsPPNetworkCommunicationStatusSupported(Device.Model))
            {
                PPNetworkCommunicationStatus.Property.SetValue(Device.PPNetworkStatus?.Value == PPCommunicationStatus.CallSuccessful, Device.PPNetworkStatus.ValueException);
                PPNetworkCommunicationStatus.Description = Device.PPNetworkStatus.IsValid
                                                           ? Resources.ResourcesHelper.GetLocalizedDBDescription(Device.PPNetworkStatus.Value)
                                                           : null;
                PPNetworkCommunicationStatus.Update();
            }
            else if (UIDeviceRules.IsPPNetworkCommunicationStatusForFiorentiniSsmIcon250LteSupported(Device.Model))
            {
                bool callSuccesful = Device.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte?.Value == PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmOK
                                     || Device.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte?.Value == PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmKO;

                PPNetworkCommunicationStatus.Property.SetValue(callSuccesful, Device.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte.ValueException);
                PPNetworkCommunicationStatus.Description = Device.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte.IsValid
                                                           ? Resources.ResourcesHelper.GetLocalizedDBDescription(Device.PPNetworkStatusForUniTSFiorentiniSSMIcon250Lte.Value)
                                                           : null;
                PPNetworkCommunicationStatus.Update();
            }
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
            LteEcl.Description = Device.LteEcl.IsValid && Device.LteEcl.Value is not null ? Device.LteEcl.Value.Value.FormatAsUINumeric() : null;
            LteEcl.Update();

            if (Device.LteQualityOfService.IsValid)
            {
                var dvteRSRP = LteRSRP.Property as IValueInfo<double?>;
                dvteRSRP.SetValue(Device.LteQualityOfService.Value?.Rsrp, Device.LteQualityOfService.ValueException);
                string msgRadioSignalNotKnownOrNotDetectable = "RadioSignalNotKnownOrNotDetectable".GetClientResource();
                LteRSRP.Description = Device.LteQualityOfService?.Value?.Rsrp is not null ?
                    Device.LteQualityOfService.Value.Rsrp.Value.FormatAsUINumeric() : msgRadioSignalNotKnownOrNotDetectable;
                LteRSRP.Update();

                var dvLteRSRQ = LteRSRQ.Property as IValueInfo<double?>;
                dvLteRSRQ.SetValue(Device.LteQualityOfService.Value?.Rsrq, Device.LteQualityOfService.ValueException);
                LteRSRQ.Description = Device.LteQualityOfService?.Value?.Rsrq is not null
                    ? Device.LteQualityOfService.Value.Rsrq.Value.FormatAsUINumeric() : msgRadioSignalNotKnownOrNotDetectable;
                LteRSRQ.Update();
            }

            var nbiotModes = ItemsSourceHelper.UINBIoTModes();
            var nbiotMode = nbiotModes.FirstOrDefault(x => x.Value == Device.NBIoTMode.Value);
            var nbiotModeProp = NBIoTMode.Property as TMDeviceValue<NBIoTMode>;
            nbiotModeProp.SetValue(Device.NBIoTMode.IsValid ? nbiotMode.Value : Core.Devices.NBIoTMode.DisableCommunication);
            NBIoTMode.Property.IsExpected = !IsIntegrationMode || Activity is null || Device.NBIoTMode.Value == Activity.DB.NBIoTMode.Value;
            NBIoTMode.Description = nbiotMode?.Description;
            NBIoTMode.Update();

            var currentPairingCommunicationModuleItems = ItemsSourceHelper.UIPairingCommunicationModuleReadingItems();
            var currentPairingCommModule = currentPairingCommunicationModuleItems.FirstOrDefault(x => x.Value == Device.CurrentPairingCommunicationModule.Value);
            var dvCurrentPairingCommModule = CurrentPairingCommunicationModule.Property as TMDeviceValue<PairingCommunicationModuleReading>;
            dvCurrentPairingCommModule.SetValue(Device.CurrentPairingCommunicationModule.IsValid ? currentPairingCommModule.Value : PairingCommunicationModuleReading.Disabled);
            CurrentPairingCommunicationModule.Property.IsExpected = !IsIntegrationMode || Activity is null || Device.CurrentPairingCommunicationModule.Value == Activity.DB.CurrentPairingCommunicationModule.Value;
            CurrentPairingCommunicationModule.Description = currentPairingCommModule?.Description;
            CurrentPairingCommunicationModule.Update();

            var communicationPriorities = ItemsSourceHelper.UICommunicationPriorities();
            var communicationPriority = communicationPriorities.FirstOrDefault(x => x.Value == Device.CommunicationPrioritySsmIcon250Lte.Value);
            var dvCommunicationPriority = CommunicationPriority.Property as TMDeviceValue<CommunicationPriority?>;
            dvCommunicationPriority.SetValue(Device.CommunicationPrioritySsmIcon250Lte.IsValid ? communicationPriority.Value : null);
            CommunicationPriority.Property.IsExpected = !IsIntegrationMode || Activity is null;
            CommunicationPriority.Description = communicationPriority?.Description;
            CommunicationPriority.Update();

            RemoteCommunicationActivationDate.Property.SetValue(Device.RemoteCommunicationActivationDate.IsValid ? Device.RemoteCommunicationActivationDate.Value : (DateTime?)null, Device.RemoteCommunicationActivationDate.ValueException, Device.RemoteCommunicationActivationDate.IsExpected);
            RemoteCommunicationActivationDate.Property.IsExpected = (DateTime.Now - Device.RemoteCommunicationActivationDate.Value).TotalMinutes < Constants.MaxDeviceDateTimeDeviationMinutes;
            var dtRca = RemoteCommunicationActivationDate.Property.Value;
            var minUnixDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0);
            RemoteCommunicationActivationDate.Description = (dtRca is not null && dtRca != minUnixDateTime)
                                                            ? dtRca.AsFormattedDateString()
                                                            : null;
            RemoteCommunicationActivationDate.Update();

            NoConnectionWithConverter.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter) ?? false, exDiagnostics);
            NoConnectionWithConverter.Update();

            SACCommunicationEnabled.Property.SetValue(Device.IsSacCommunicationEnabled.Value, Device.IsSacCommunicationEnabled.ValueException, Device.IsSacCommunicationEnabled.IsExpected);
            SACCommunicationEnabled.Update();

            PP3CellInfo.Property.Acquire(Device.PP3CellInfo);
            PP3CellInfo.Description = Device.PP3CellInfo.Value;
            PP3CellInfo.Update();

            InstantGSMSignalDB.Property.Acquire(Device.InstantGSMSignalDB);
            InstantGSMSignalDB.Description = Device.InstantGSMSignalDB.IsValid ? Device.InstantGSMSignalDB.Value.FormatAsUINumeric() : null;
            InstantGSMSignalDB.Update();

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

            PM1IsAffiliated.Property.SetValue(Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) ?? false, Device.PM1NetworkStatus.ValueException);
            PM1IsAffiliated.Description = Device.PM1NetworkStatus.IsValid
                                                ? Resources.Comm.ResourcesHelper.GetPM1IsAffiliatedDescription(Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) ?? false)
                                                : null;
            PM1IsAffiliated.Update();

            //ModemStatus.SetValue(Device.ModemStatus.Value == Contracts.Devices.ModemStatus.On, Device.ModemStatus.ValueException);
            //ModemStatus.Description = Device.ModemStatus.IsValid
            //                                    ? CommResources.GetModemStatusDescription(Device.ModemStatus.Value)
            //                                    : null;

            var dvPM1TransmittingERPower = PM1TransmittingERPower.Property as IValueInfo<string>;
            dvPM1TransmittingERPower.SetValue(Device.PM1TransmittingERPower.IsValid ? Device.PM1TransmittingERPower.Value.ToString() : null, Device.PM1TransmittingERPower.ValueException);
            PM1TransmittingERPower.Description = dvPM1TransmittingERPower.Value;
            PM1TransmittingERPower.Update();

            PM1SetsAndActionsEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsPM1SetsAndActionsEnabled ?? false, Device.IMSetupPermissions.ValueException);
            PM1SetsAndActionsEnabled.Description = Resources.Client.Resources.DeviceIMSetupPermissions_PM1SetAndActionsAllowed;
            PM1SetsAndActionsEnabled.Update();

            //string modemNetworkStatusDescription = Device.ModemNetworkStatus.IsValid ? ContractsResources.GetLocalizedDBDescription(Device.ModemNetworkStatus.Value) : null;
            //ModemNetworkStatus.Property.SetValue(modemNetworkStatusDescription, Device.ModemNetworkStatus.ValueException);
            //ModemNetworkStatus.Description = modemNetworkStatusDescription;

            //if (Device.ModemCurrentDiagnostics.Value is null)
            //    Device.ModemCurrentDiagnostics.Property.SetValue(new CurrentDiagnosticsFlags(), Device.ModemCurrentDiagnostics.ValueException);

            RemoteCommunicationModuleFailure.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.RemoteCommunicationModuleFailure) ?? false, exDiagnostics);
            RemoteCommunicationModuleFailure.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.RemoteCommunicationModuleFailure);
            RemoteCommunicationModuleFailure.Update();

            var rfChannels = ItemsSourceHelper.UIPhysicalChannels();
            var rfChannel = rfChannels.FirstOrDefault(x => x.Value == Device.RFChannel?.Value);
            var rfChannelProp = RFChannel.Property as TMDeviceValue<PhysicalChannel?>;
            rfChannelProp.SetValue(Device.RFChannel.IsValid ? rfChannel.Value : null);
            RFChannel.Property.IsExpected = !IsIntegrationMode || Activity is null;
            RFChannel.Description = communicationPriority?.Description;
            RFChannel.Update();
        }

        protected virtual void BindDeviceBatteries()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            BatteryLevelCritical.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical) ?? false, exDiagnostics);
            BatteryLevelCritical.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelCritical);
            BatteryLevelCritical.Update();

            BatteryLevelLessThan10Percent.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent) ?? false, exDiagnostics);
            BatteryLevelLessThan10Percent.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent);
            BatteryLevelLessThan10Percent.Update();

            var dvBattery0 = Battery0RemainingUseTime.Property as IValueInfo<long?>;
            dvBattery0.SetValue(Device.Battery0.IsValid ? Device.Battery0.Value.RemainingUseTime.Content : (long?)null, Device.Battery0.ValueException);
            Battery0RemainingUseTime.Description = dvBattery0.Value.SecondsToYearsAndMonthsAndHours();
            Battery0RemainingUseTime.Update();

            Battery0RemainingUsePercentageTime.Property.Acquire(Device.BatteryPerc0);
            string _valueTmp = Device.BatteryPerc0.IsValid ? Device.BatteryPerc0.Value.ValueToString() : "0";
            Battery0RemainingUsePercentageTime.Description = string.Format(Resources.Client.Resources.BatteryPercentage, _valueTmp);
            Battery0RemainingUsePercentageTime.Update();

            var dvBattery1 = Battery1RemainingUseTime.Property as IValueInfo<long?>;
            dvBattery1.SetValue(Device.Battery1.IsValid ? Device.Battery1.Value.RemainingUseTime.Content : (long?)null, Device.Battery1.ValueException);
            Battery1RemainingUseTime.Description = dvBattery1.Value.SecondsToYearsAndMonthsAndHours();
            Battery1RemainingUseTime.Update();

            Battery1RemainingUsePercentageTime.Property.Acquire(Device.BatteryPerc1);
            _valueTmp = Device.BatteryPerc1.IsValid ? Device.BatteryPerc1.Value.ValueToString() : "0";
            Battery1RemainingUsePercentageTime.Description = string.Format(Resources.Client.Resources.BatteryPercentage, _valueTmp);
            Battery1RemainingUsePercentageTime.Update();

            var dvBatteryM1 = BatteryM1RemainingUseTime.Property as IValueInfo<long?>;
            dvBatteryM1.SetValue(Device.BatteryM1.IsValid ? Device.BatteryM1.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM1.ValueException);
            BatteryM1RemainingUseTime.Description = dvBatteryM1.Value.SecondsToYearsAndMonthsAndHours();
            BatteryM1RemainingUseTime.Update();

            var dvBatteryM2 = BatteryM2RemainingUseTime.Property as IValueInfo<long?>;
            dvBatteryM2.SetValue(Device.BatteryM2.IsValid ? Device.BatteryM2.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM2.ValueException);
            BatteryM2RemainingUseTime.Description = dvBatteryM2.Value.SecondsToYearsAndMonthsAndHours();
            BatteryM2RemainingUseTime.Update();

            var dvBatteryM3 = BatteryM3RemainingUseTime.Property as IValueInfo<long?>;
            dvBatteryM3.SetValue(Device.BatteryM3.IsValid ? Device.BatteryM3.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM3.ValueException);
            BatteryM3RemainingUseTime.Description = dvBatteryM3.Value.SecondsToYearsAndMonthsAndHours();
            BatteryM3RemainingUseTime.Update();

            var dvBatteryM4 = BatteryM4RemainingUseTime.Property as IValueInfo<long?>;
            dvBatteryM4.SetValue(Device.BatteryM4.IsValid ? Device.BatteryM4.Value.RemainingUseTime.Content : (long?)null, Device.BatteryM4.ValueException);
            BatteryM4RemainingUseTime.Description = dvBatteryM4.Value.SecondsToYearsAndMonthsAndHours();
            BatteryM4RemainingUseTime.Update();

            BatteryChangeEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsBatteryChangeEnabled ?? false, Device.IMSetupPermissions.ValueException);
            BatteryChangeEnabled.Description = Resources.Client.Resources.DeviceIMSetupPermissions_BatteryAuthorizationChangeInIMAllowed;
            BatteryChangeEnabled.Update();
            //BatteryRemaingItronCorusCommand = new TrnTaskDelegateCommand(AskUserForImageBatteryItronCorus);

        }

        protected virtual void BindSupplyPointCode()
        {
            SupplyPointCode.Property.Acquire(Device.SupplyPointCode);
            SupplyPointCode.Property.IsExpected = true;// !IsIntegrationMode || Device.SupplyPointCode.Value == Stage.Organizer.SupplyPointCode.Value;
            SupplyPointCode.Description = Device.SupplyPointCode.Value;
            SupplyPointCode.Update();
        }

        protected virtual void BindDeviceThresholds()
        {
            var dvMinimumPressureThreshold = PressureThresholdsSettingMinimumThreshold.Property as IValueInfo<double?>;
            dvMinimumPressureThreshold.SetValue(Device.MinimumPressureThreshold.Value, Device.MinimumPressureThreshold.ValueException);
            PressureThresholdsSettingMinimumThreshold.Description = Device.MinimumPressureThreshold.IsValid ? Device.MinimumPressureThreshold.Value.FormatAsUINumeric() : null;
            PressureThresholdsSettingMinimumThreshold.Update();

            var dvLowPressureThreshold = PressureThresholdsSettingLowThreshold.Property as IValueInfo<double?>;
            dvLowPressureThreshold.SetValue(Device.LowPressureThreshold.Value, Device.LowPressureThreshold.ValueException);
            PressureThresholdsSettingLowThreshold.Description = Device.LowPressureThreshold.IsValid ? Device.LowPressureThreshold.Value.FormatAsUINumeric() : null;
            PressureThresholdsSettingLowThreshold.Update();

            var dvHighPressureThreshold = PressureThresholdsSettingHighThreshold.Property as IValueInfo<double?>;
            dvHighPressureThreshold.SetValue(Device.HighPressureThreshold.Value, Device.HighPressureThreshold.ValueException);
            PressureThresholdsSettingHighThreshold.Description = Device.HighPressureThreshold.IsValid ? Device.HighPressureThreshold.Value.FormatAsUINumeric() : null;
            PressureThresholdsSettingHighThreshold.Update();

            var dvMaximumPressureThreshold = PressureThresholdsSettingMaximumThreshold.Property as IValueInfo<double?>;
            dvMaximumPressureThreshold.SetValue(Device.MaximumPressureThreshold.Value, Device.MaximumPressureThreshold.ValueException);
            PressureThresholdsSettingMaximumThreshold.Description = Device.MaximumPressureThreshold.IsValid ? Device.MaximumPressureThreshold.Value.FormatAsUINumeric() : null;
            PressureThresholdsSettingMaximumThreshold.Update();

            var dvProverPulsesNumber = ProverPulsesNumber.Property as IValueInfo<ushort?>;
            dvProverPulsesNumber.SetValue(Device.ProverPulsesNumber.IsValid ? Device.ProverPulsesNumber.Value : (ushort?)null, Device.ProverPulsesNumber.ValueException);
            ProverPulsesNumber.Description = dvProverPulsesNumber.Value?.ToString(CultureInfo.InvariantCulture);
            ProverPulsesNumber.Update();

            var dvProverPulseDuration = ProverPulseDuration.Property as IValueInfo<ushort?>;
            dvProverPulseDuration.SetValue(Device.ProverPulseDuration.IsValid ? Device.ProverPulseDuration.Value : (ushort?)null, Device.ProverPulseDuration.ValueException);
            ProverPulseDuration.Description = dvProverPulseDuration.Value?.FormatAsUINumeric();
            ProverPulseDuration.Update();

            var dvMaximumFlowrateThreshold = MaximumFlowrateThreshold.Property as IValueInfo<double?>;
            dvMaximumFlowrateThreshold.SetValue(Device.MaximumFlowrateThreshold.Value, Device.MaximumFlowrateThreshold.ValueException);
            MaximumFlowrateThreshold.Description = Device.MaximumFlowrateThreshold.IsValid ? Device.MaximumFlowrateThreshold.Value.FormatAsUINumeric() : null;
            MaximumFlowrateThreshold.Update();

            var dvHighFlowrateThreshold = HighFlowrateThreshold.Property as IValueInfo<double?>;
            dvHighFlowrateThreshold.SetValue(Device.HighFlowrateThreshold.Value, Device.HighFlowrateThreshold.ValueException);
            HighFlowrateThreshold.Description = Device.HighFlowrateThreshold.IsValid ? Device.HighFlowrateThreshold.Value.FormatAsUINumeric() : null;
            HighFlowrateThreshold.Update();
        }

        protected virtual void BindValve()
        {
            TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

            ValveOutputState.Property.SetValue(Device.ValveState.Value, Device.ValveState.ValueException);
            ValveOutputState.Description = Device.ValveState.IsValid
                ? Resources.Comm.ResourcesHelper.GetValveOutputStateDescription(Device.ValveState.Value) : null;
            ValveOutputState.Update();

            ValveControlState.Property.SetValue(Device.ValveControlState.Value);
            ValveControlState.Description = Device.ValveControlState.IsValid && Device.ValveControlState.Value is not null
                ? ClientResources.GetLocalizedDBDescription(Device.ValveControlState.Value.Value) : null;
            ValveControlState.Update();

            ValveLastClosureCauseSsmIcon250Lte.Property.SetValue(Device.ValveLastClosureCauseSsmIcon250Lte.Value);
            ValveLastClosureCauseSsmIcon250Lte.Description = Device.ValveLastClosureCauseSsmIcon250Lte.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveLastClosureCauseSsmIcon250Lte.Value) : null;
            ValveLastClosureCauseSsmIcon250Lte.Update();

            bool isValveClosed = Device.ValveState.IsValid ? !Device.ValveState.Value : true;

            ValveClosedDueToCommunicationAbsenceForFewDays.Property.SetValue(Device.ValveClosedDueToCommunicationAbsenceForFewDays.Value && isValveClosed);
            ValveClosedDueToCommunicationAbsenceForFewDays.Description = Device.ValveClosedDueToCommunicationAbsenceForFewDays.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToCommunicationAbsenceForFewDays.Value) : null;
            ValveClosedDueToCommunicationAbsenceForFewDays.Update();

            ValveClosedDueToFewTamperingAttempts.Property.SetValue(Device.ValveClosedDueToFewTamperingAttempts.Value && isValveClosed);
            ValveClosedDueToFewTamperingAttempts.Description = Device.ValveClosedDueToFewTamperingAttempts.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToFewTamperingAttempts.Value) : null;
            ValveClosedDueToFewTamperingAttempts.Update();

            ValveClosedDueToBatteryLevelBelowDefinedValue.Property.SetValue(Device.ValveClosedDueToBatteryLevelBelowDefinedValue.Value && isValveClosed);
            ValveClosedDueToBatteryLevelBelowDefinedValue.Description = Device.ValveClosedDueToBatteryLevelBelowDefinedValue.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToBatteryLevelBelowDefinedValue.Value) : null;
            ValveClosedDueToBatteryLevelBelowDefinedValue.Update();

            ValveClosedDueToUnauthorizedBatteryChange.Property.SetValue(Device.ValveClosedDueToUnauthorizedBatteryChange.Value && isValveClosed);
            ValveClosedDueToUnauthorizedBatteryChange.Description = Device.ValveClosedDueToUnauthorizedBatteryChange.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToUnauthorizedBatteryChange.Value) : null;
            ValveClosedDueToUnauthorizedBatteryChange.Update();

            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Property.SetValue(Device.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value && isValveClosed);
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Description = Device.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Value) : null;
            ValveClosedDueToBatteryChangeTimeExceededMaximumLimit.Update();

            ValveClosedDueToMeasuringSystemFault.Property.SetValue(Device.ValveClosedDueToMeasuringSystemFault.Value && isValveClosed);
            ValveClosedDueToMeasuringSystemFault.Description = Device.ValveClosedDueToMeasuringSystemFault.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToMeasuringSystemFault.Value) : null;
            ValveClosedDueToMeasuringSystemFault.Update();

            ValveClosedDueToRemoteOrLocalCommand.Property.SetValue(Device.ValveClosedDueToRemoteOrLocalCommand.Value && isValveClosed);
            ValveClosedDueToRemoteOrLocalCommand.Description = Device.ValveClosedDueToRemoteOrLocalCommand.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToRemoteOrLocalCommand.Value) : null;
            ValveClosedDueToRemoteOrLocalCommand.Update();

            ValveClosedDueToExhaustedPasswordAttempts.Property.SetValue(Device.ValveClosedDueToExhaustedPasswordAttempts.Value && isValveClosed);
            ValveClosedDueToExhaustedPasswordAttempts.Description = Device.ValveClosedDueToExhaustedPasswordAttempts.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToExhaustedPasswordAttempts.Value) : null;
            ValveClosedDueToExhaustedPasswordAttempts.Update();

            ValveClosedDueToExhaustedOpenAttempsDuringLeak.Property.SetValue(Device.ValveClosedDueToExhaustedOpenAttempsDuringLeak.Value && isValveClosed);
            ValveClosedDueToExhaustedOpenAttempsDuringLeak.Description = Device.ValveClosedDueToExhaustedOpenAttempsDuringLeak.IsValid
                ? ClientResources.GetLocalizedDBDescription(Device.ValveClosedDueToExhaustedOpenAttempsDuringLeak.Value) : null;
            ValveClosedDueToExhaustedOpenAttempsDuringLeak.Update();

            ValveManagementEnabled.Property.SetValue(Device.IMSetupPermissions.Value?.IsValveManagementEnabled ?? false, Device.IMSetupPermissions.ValueException);
            ValveManagementEnabled.Description = Resources.Client.Resources.DeviceIMSetupPermissions_ValveManagementAllowed;
            ValveManagementEnabled.Update();

            ValveErrorClosing.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ValveErrorClosing) ?? false, exDiagnostics);
            ValveErrorClosing.Update();

            ValveErrorOpening.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ValveErrorOpening) ?? false, exDiagnostics);
            ValveErrorOpening.Update();

            ValveError.Property.SetValue(Device.CurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ValveError) ?? false, exDiagnostics);
            ValveError.Description = UnitOfWork.Context.Resources.GetConstantResource(CurrentDiagnosticsValue.ValveError);
            ValveError.Update();
        }

        protected virtual void BindGasMeasures()
        {
            var volumeIntegerDigits = Device.Model.VolumeIntegerDigits;
            var volumeFractionDigits = Device.Model.VolumeFractionDigits;

            VB.Property.Acquire(Device.VB);
            VB.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.VB, "CurrentVbWithUnitMeasureMask");
            VB.Description = Device.VB.IsValid ? Device.VB.Value.FormatAsUIVolume(volumeIntegerDigits, volumeFractionDigits) : null;
            VB.Update();

            VE.Property.Acquire(Device.VE);
            VE.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.VE, "CurrentVeWithUnitMeasureMask");
            VE.Description = Device.VE.IsValid ? Device.VE.Value.FormatAsUIVolume(volumeIntegerDigits, volumeFractionDigits) : null;
            VE.Update();

            VM.Property.Acquire(Device.VM);
            VM.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.VM, "CurrentVmWithUnitMeasureMask");
            VM.Description = Device.VM.IsValid ? Device.VM.Value.FormatAsUIVolume(volumeIntegerDigits, volumeFractionDigits) : null;
            VM.Update();

            VME.Property.Acquire(Device.VME);
            VME.Header = GetHeaderDescriptionFromUnitMeasureWithMask(Device.VME, "CurrentVmeWithUnitMeasureMask");
            VME.Description = Device.VME.IsValid ? Device.VME.Value.FormatAsUIVolume(volumeIntegerDigits, volumeFractionDigits) : null;
            VME.Update();

            QB.Property.Acquire(Device.QB);
            QB.Description = Device.QB.IsValid ? Device.QB.Value.FormatAsUINumeric() : null;
            QB.Update();

            QM.Property.Acquire(Device.QM);
            QM.Description = Device.QM.IsValid ? Device.QM.Value.FormatAsUINumeric() : null;
            QM.Update();

            StartOfConventionalGasDay.Property.Acquire(Device.StartOfConventionalGasDay);
            StartOfConventionalGasDay.Property.IsExpected = !IsIntegrationMode || Activity is null
                                                        || Activity.DB.StartOfConventionalGasDay.Value is null
                                                        || Device.StartOfConventionalGasDay.IsValid
                                                        || Device.StartOfConventionalGasDay.Value.TryPackTimeHHmm() == Activity.DB.StartOfConventionalGasDay.Value.TryPackTimeHHmm();
            StartOfConventionalGasDay.Description = Device.StartOfConventionalGasDay.IsValid ? Device.StartOfConventionalGasDay.Value.FormatAsUITime() : null;
            StartOfConventionalGasDay.Update();
        }

        protected virtual void BindDeviceModel()
        {
            if (Device.Model.IsDefined)
            {
                string modelName = UnitOfWork.Resources.GetConstantResource(Device.Model.Kind);
                Model.Description = Device.Model.IsDefined ? modelName : null;
                if (UIDeviceRules.IsSerialNumberSupported(Device.Model))
                {
                    Model.Property.SetValue(modelName, Device.SerialNumber.ValueException, true);
                }
                else
                {
                    Model.Property.SetValue(modelName);
                }
            }
            else
            {
                Model.Description = null;
                Model.Property.SetValue(null);
            }

            Model.Update();
        }

        protected virtual void BindSerialNumber()
        {
            SerialNumber.Description = Device.SerialNumber.Value;
            SerialNumber.Property.Acquire(Device.SerialNumber);
            SerialNumber.Property.IsExpected = true; //!IsIntegrationMode || Stage.Organizer.IDTLL is null || Device.SerialNumber.Value == Stage.Organizer.IDTLL;
            SerialNumber.Update();
        }

        protected virtual void BindAssociatedMeterSerialNumber()
        {
            if (UIDeviceRules.IsAssociatedMeterSerialNumberSupported(Device.Model))
            {
                AssociatedMeterSerialNumber.Description = Device.AssociatedMeterSerialNumber.Value;
                AssociatedMeterSerialNumber.Property.Acquire(Device.AssociatedMeterSerialNumber);
                AssociatedMeterSerialNumber.Update();
            }
        }

        protected virtual void BindFirmwareVersion()
        {
            FirmwareVersion.Property.Acquire(Device.FirmwareVersion);
            FirmwareVersion.Description = Device.FirmwareVersion.Value;
            FirmwareVersion.Update();
        }

        private string GetHeaderDescriptionFromUnitMeasureWithMask(IValueInfo vi, string unitMeasureMask)
        {
            string unitMeasureDescription = ClientResources.GetLocalizedDBDescription(vi.UnitMeasure);
            string headerDescription = string.Format(unitMeasureMask.GetClientResource(), unitMeasureDescription);
            return headerDescription;
        }

        protected virtual void BindModemDiagnostics()
        {
            if (UIDeviceRules.IsCurrentDiagnosticsModemItronGallusSupported(Device.Model))
            {

                NoCurrentDiagnosticsModemIssues.Property.SetValue(AreNoCurrentDiagnosticsModemIssues(), Device.CurrentDiagnostics.ValueException);
                NoCurrentDiagnosticsModemIssues.Description = Device.CurrentDiagnostics.IsValid && NoCurrentDiagnosticsModemIssues.Property.Value ? "CurrentDiagnosticNoIssuesDetected".GetClientResource() : null;
                NoCurrentDiagnosticsModemIssues.Update();


                TammDeviceValueException exDiagnostics = Stage.Device.CurrentDiagnostics.ValueException;

                ModemClockSynchronizationFailed.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ModemClockSynchronizationFailed) ?? false, exDiagnostics);
                ModemClockSynchronizationFailed.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                ModemClockSynchronizationFailed.Update();

                ModemBatteryLevelCritical.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical) ?? false, exDiagnostics);
                ModemBatteryLevelCritical.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                ModemBatteryLevelCritical.Update();

                NoExternalPower.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.NoExternalPower) ?? false, exDiagnostics);
                NoExternalPower.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                NoExternalPower.Update();

                SocketOpeningError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.SocketOpeningError) ?? false, exDiagnostics);
                SocketOpeningError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                SocketOpeningError.Update();

                SIMCardLock.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.SIMCardLock) ?? false, exDiagnostics);
                SIMCardLock.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                SIMCardLock.Update();

                IncorrectPIN.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.IncorrectPIN) ?? false, exDiagnostics);
                IncorrectPIN.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                IncorrectPIN.Update();

                NetworkNotFound.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.NetworkNotFound) ?? false, exDiagnostics);
                NetworkNotFound.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                NetworkNotFound.Update();

                ClockSynchronizationFailed.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed) ?? false, exDiagnostics);
                ClockSynchronizationFailed.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                ClockSynchronizationFailed.Update();

                EventLogComplete.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.EventLogComplete) ?? false, exDiagnostics);
                EventLogComplete.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                EventLogComplete.Update();

                EventLogEqualOrMoreThan90Percent.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.EventLogEqualOrMoreThan90Percent) ?? false, exDiagnostics);
                EventLogEqualOrMoreThan90Percent.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                EventLogEqualOrMoreThan90Percent.Update();

                FCFWCRCError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.FCFWCRCError) ?? false, exDiagnostics);
                FCFWCRCError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                FCFWCRCError.Update();

                FCParametersCRCError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.FCParametersCRCError) ?? false, exDiagnostics);
                FCParametersCRCError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                FCParametersCRCError.Update();

                ParamLogFull.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ParamLogFull) ?? false, exDiagnostics);
                ParamLogFull.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                ParamLogFull.Update();

                ParamLog90Percent.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ParamLog90Percent) ?? false, exDiagnostics);
                ParamLog90Percent.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                ParamLog90Percent.Update();

                DatabaseCorrupt.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.DatabaseCorrupt) ?? false, exDiagnostics);
                DatabaseCorrupt.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                DatabaseCorrupt.Update();

                GeneralAlarm.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GeneralAlarm) ?? false, exDiagnostics);
                GeneralAlarm.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                GeneralAlarm.Update();

                IncorrectRemoteIP.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.IncorrectRemoteIP) ?? false, exDiagnostics);
                IncorrectRemoteIP.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                IncorrectRemoteIP.Update();

                GSMGPRSRegistrationFailure.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.GSMGPRSRegistrationFailure) ?? false, exDiagnostics);
                GSMGPRSRegistrationFailure.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                GSMGPRSRegistrationFailure.Update();

                IncorrectRemotePort.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.IncorrectRemotePort) ?? false, exDiagnostics);
                IncorrectRemotePort.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                IncorrectRemotePort.Update();

                NoRegistration.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.NoRegistration) ?? false, exDiagnostics);
                NoRegistration.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                NoRegistration.Update();

                SIMCardError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.SIMCardError) ?? false, exDiagnostics);
                SIMCardError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                SIMCardError.Update();

                IncorrectPassword.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.IncorrectPassword) ?? false, exDiagnostics);
                IncorrectPassword.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                IncorrectPassword.Update();

                CCTimeSyncError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.CCTimeSyncError) ?? false, exDiagnostics);
                CCTimeSyncError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                CCTimeSyncError.Update();

                AccessRightsSyncError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.AccessRightsSyncError) ?? false, exDiagnostics);
                AccessRightsSyncError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                AccessRightsSyncError.Update();

                OtherNetworkFailures.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.OtherNetworkFailures) ?? false, exDiagnostics);
                OtherNetworkFailures.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                OtherNetworkFailures.Update();

                NetworkNoConnection.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.NetworkNoConnection) ?? false, exDiagnostics);
                NetworkNoConnection.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                NetworkNoConnection.Update();

                BlinkaAuthenticationFailure.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BlinkaAuthenticationFailure) ?? false, exDiagnostics);
                BlinkaAuthenticationFailure.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                BlinkaAuthenticationFailure.Update();

                BlinkaError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.BlinkaError) ?? false, exDiagnostics);
                BlinkaError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                BlinkaError.Update();

                ExternalMemoryError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.ExternalMemoryError) ?? false, exDiagnostics);
                ExternalMemoryError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                ExternalMemoryError.Update();

                SelfCheckWDT.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.SelfCheckWDT) ?? false, exDiagnostics);
                SelfCheckWDT.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                SelfCheckWDT.Update();

                StackError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.StackError) ?? false, exDiagnostics);
                StackError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                StackError.Update();

                CCMBTimeSyncError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.CCMBTimeSyncError) ?? false, exDiagnostics);
                CCMBTimeSyncError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                CCMBTimeSyncError.Update();

                PasswordSyncError.Property.SetValue(Device.ModemCurrentDiagnostics.Value?.GetFlag(CurrentDiagnosticsValue.PasswordSyncError) ?? false, exDiagnostics);
                PasswordSyncError.Description = Device.ModemCurrentDiagnostics.IsValid
                    ? ClientResources.GetLocalizedDBDescription(Device.ModemCurrentDiagnostics.Value) : null;
                PasswordSyncError.Update();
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

        private bool AreNoCurrentDiagnosticsIssues()
        {
            bool anyIssue = false;

            CurrentDiagnosticsFlags currentDiagnosticsFlags = Device.CurrentDiagnostics.Value;
            if (currentDiagnosticsFlags is null)
            {
                currentDiagnosticsFlags = new CurrentDiagnosticsFlags();
            }

            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationFailed);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogComplete);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.MetrologicalEventLogEqualOrMoreThan90Percent);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.MeasurementAlgorithmInError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GenericFailureOrSevereSoftwareError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GenericFailure);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.OverOrReverseFlow);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GasFlowRateBelowMinimum);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GasFlowRateAboveMaximum);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.MemoryError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.BatteryLevelLessThan10Percent);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.RemoteCommunicationModuleFailure);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.TamperingDetected);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ValveError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.PowerMainPowerOutage);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.NoConnectionWithConverter);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.MisalignedClock);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ConverterAlarm);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.TempOutOfRange);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.PressureOutOfRange);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitBelowMinimum);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GasPressureApplicationLimitAboveMaximum);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitBelowMinimum);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GasTemperatureApplicationLimitAboveMaximum);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.FlowOutOfRange);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.MeasureOutOfPhysicalWorkingRange);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ValveErrorClosing);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ValveErrorOpening);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.AirInGasPipe);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ClockSynchronizationOngoing);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.EarthquakeEvent);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GeneralAlarm);

            return !anyIssue;
        }

        private bool AreNoCurrentDiagnosticsModemIssues()
        {
            bool anyIssue = false;

            CurrentDiagnosticsFlags currentDiagnosticsFlags = Device.CurrentDiagnostics.Value;
            if (currentDiagnosticsFlags is null)
            {
                currentDiagnosticsFlags = new CurrentDiagnosticsFlags();
            }

            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ModemClockSynchronizationFailed);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.BatteryLevelCritical);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.SocketOpeningError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.SIMCardLock);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.NoExternalPower);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.IncorrectPIN);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.NetworkNotFound);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.EventLogComplete);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.EventLogEqualOrMoreThan90Percent);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.FCFWCRCError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.FCParametersCRCError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ParamLogFull);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ParamLog90Percent);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.DatabaseCorrupt);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GeneralAlarm);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.IncorrectRemoteIP);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.GSMGPRSRegistrationFailure);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.IncorrectRemotePort);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.NoRegistration);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.SIMCardError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.IncorrectPassword);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.CCMBTimeSyncError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.AccessRightsSyncError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.PasswordSyncError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.OtherNetworkFailures);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.NetworkNoConnection);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.BlinkaAuthenticationFailure);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.BlinkaError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.ExternalMemoryError);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.SelfCheckWDT);
            anyIssue |= currentDiagnosticsFlags.GetFlag(CurrentDiagnosticsValue.StackError);

            return !anyIssue;
        }

        public DeviceModelDefaultBehavior Model { get; set; }

        public DeviceDefaultBehavior SerialNumber { get; set; }

        public DeviceDefaultBehavior AssociatedMeterSerialNumber { get; set; }

        public DeviceDefaultBehavior SupplyPointCode { get; set; }

        public DeviceDefaultBehavior Disco { get; set; }

        public DeviceDefaultBehavior FirmwareVersion { get; set; }

        public DeviceDefaultBehavior MetrologicalFirmwareVersion { get; set; }

        public DeviceDefaultBehavior NonMetrologicalFirmwareVersion { get; set; }

        public RedOrGreenBehavior SetsAndActionsEnabled { get; set; }

        public RedOrGreenBehavior MetrologicalEventLogResetEnabled { get; set; }

        public RedOrGreenBehavior MetrologicalRelevantItemsChangesEnabled { get; set; }

        public RedOrGreenBehavior ClockSynchronizationEnabled { get; set; }

        public RedOrGreenBehavior ValveManagementEnabled { get; set; }

        public RedOrGreenBehavior BatteryChangeEnabled { get; set; }

        public RedOrGreenBehavior DatabaseResetEnabled { get; set; }

        public RedOrGreenBehavior PM1SetsAndActionsEnabled { get; set; }

        public DeviceLocalTimeBehavior LocalDateTime { get; set; }

        public DeviceDefaultBehavior DaylightSavingsEnabled { get; set; }

        public DeviceDefaultBehavior TimeZone { get; set; }

        public DeviceDefaultBehavior VB { get; set; }

        public DeviceDefaultBehavior VE { get; set; }

        public DeviceDefaultBehavior VM { get; set; }

        public DeviceDefaultBehavior VME { get; set; }

        public DeviceDefaultBehavior QB { get; set; }

        public DeviceDefaultBehavior QM { get; set; }

        public DeviceDefaultBehavior StartOfConventionalGasDay { get; set; }

        public DeviceDefaultBehavior AverageHourConvertedFlow { get; set; }

        public DeviceDefaultBehavior AverageHourNotConvertedFlow { get; set; }

        public DeviceDefaultBehavior CurrentPressure { get; set; }

        public DeviceDefaultBehavior AverageHourPressure { get; set; }

        public DeviceDefaultBehavior CurrentTemp { get; set; }

        public DeviceDefaultBehavior AverageHourTemp { get; set; }

        public ValveOutputStateBehavior ValveOutputState { get; set; }
        public ValveControlStateBehavior ValveControlState { get; set; }
        public ValveLastClosureCauseBehavior ValveLastClosureCauseSsmIcon250Lte { get; set; }

        public CurrentDiagnosticsFlagBehavior ValveClosedDueToCommunicationAbsenceForFewDays { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToFewTamperingAttempts { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToBatteryLevelBelowDefinedValue { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToUnauthorizedBatteryChange { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToBatteryChangeTimeExceededMaximumLimit { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToMeasuringSystemFault { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToRemoteOrLocalCommand { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToExhaustedPasswordAttempts { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveClosedDueToExhaustedOpenAttempsDuringLeak { get; set; }

        public DeviceDefaultBehavior Battery0RemainingUseTime { get; set; }
        public DeviceDefaultBehavior Battery1RemainingUseTime { get; set; }

        public DeviceDefaultBehavior Battery0RemainingUsePercentageTime { get; set; }
        public DeviceDefaultBehavior Battery1RemainingUsePercentageTime { get; set; }

        public DeviceDefaultBehavior BatteryM1RemainingUseTime { get; set; }
        public DeviceDefaultBehavior BatteryM2RemainingUseTime { get; set; }
        public DeviceDefaultBehavior BatteryM3RemainingUseTime { get; set; }
        public DeviceDefaultBehavior BatteryM4RemainingUseTime { get; set; }

        public DeviceDefaultBehavior PP3CellInfo { get; set; }

        public DeviceDefaultBehavior InstantGSMSignalDB { get; set; }

        public SACCommunicationEnabledBehavior SACCommunicationEnabled { get; set; }

        public RedOrGreenBehavior PM1RFMode { get; set; }

        public GreenOrRedBehavior PM1IsOrfano { get; set; }

        public RedOrGreenBehavior PM1IsAffiliated { get; set; }

        //public RedOrGreenBehavior ModemStatus { get; set; }

        public DeviceDefaultBehavior PM1TransmittingERPower { get; set; }

        public DeviceStatusBehavior DeviceStatus { get; set; }

        public LogBookEntriesInUseBehavior MetrologicalEventDownloadableRecords { get; set; }
        public LogBookEntriesInUseBehavior NonMetrologicalEventDownloadableRecords { get; set; }
        public LogBookEntriesInUseBehavior AlarmLogbookEntriesInUse { get; set; }
        //public DeviceDefaultBehavior AlarmLogbookEntriesInUse { get; set; }

        public RedOrGreenBehavior PP4ModemStatus { get; set; }

        //public GreenOrRedBehavior NetworkStatusCommunicationSession { get; set; }
        public RedOrGreenBehavior NetworkStatusCommunicationSession { get; set; }

        public RedOrGreenBehavior NetworkStatusConnectionState { get; set; }

        public GreenOrRedBehavior NetworkStatusOrphanState { get; set; }

        public RedOrGreenBehavior PPNetworkCommunicationStatus { get; set; }

        public DeviceDefaultBehavior NetworkStatusStrategy { get; set; }

        public DeviceDefaultBehavior LteEcl { get; set; }

        public DeviceDefaultBehavior LteRSRP { get; set; }

        public DeviceDefaultBehavior LteRSRQ { get; set; }

        public DeviceDefaultBehavior NBIoTMode { get; set; }
        public DeviceDefaultBehavior CurrentPairingCommunicationModule { get; set; }
        public DeviceDefaultBehavior CommunicationPriority { get; set; }
        public DeviceDefaultBehavior RFChannel { get; set; }

        public CurrentDiagnosticsFlagBehavior ClockSynchronizationFailed { get; set; }
        public CurrentDiagnosticsFlagBehavior MetrologicalEventLogComplete { get; set; }
        public CurrentDiagnosticsFlagBehavior MetrologicalEventLogEqualOrMoreThan90Percent { get; set; }
        public CurrentDiagnosticsFlagBehavior MeasurementAlgorithmInError { get; set; }
        public CurrentDiagnosticsFlagBehavior GenericFailureOrSevereSoftwareError { get; set; }
        public CurrentDiagnosticsFlagBehavior GenericFailure { get; set; }
        public CurrentDiagnosticsFlagBehavior OverOrReverseFlow { get; set; }
        public CurrentDiagnosticsFlagBehavior GasFlowRateBelowMinimum { get; set; }
        public CurrentDiagnosticsFlagBehavior GasFlowRateAboveMaximum { get; set; }
        public CurrentDiagnosticsFlagBehavior MemoryError { get; set; }
        public CurrentDiagnosticsFlagBehavior BatteryLevelLessThan10Percent { get; set; }
        public CurrentDiagnosticsFlagBehavior NoExternalPower { get; set; }
        public CurrentDiagnosticsFlagBehavior ModemBatteryLevelCritical { get; set; }
        public CurrentDiagnosticsFlagBehavior SocketOpeningError { get; set; }
        public CurrentDiagnosticsFlagBehavior SIMCardLock { get; set; }
        public CurrentDiagnosticsFlagBehavior IncorrectPIN { get; set; }
        public CurrentDiagnosticsFlagBehavior NetworkNotFound { get; set; }
        public CurrentDiagnosticsFlagBehavior EventLogComplete { get; set; }
        public CurrentDiagnosticsFlagBehavior EventLogEqualOrMoreThan90Percent { get; set; }
        public CurrentDiagnosticsFlagBehavior FCFWCRCError { get; set; }
        public CurrentDiagnosticsFlagBehavior FCParametersCRCError { get; set; }
        public CurrentDiagnosticsFlagBehavior ParamLogFull { get; set; }
        public CurrentDiagnosticsFlagBehavior ParamLog90Percent { get; set; }
        public CurrentDiagnosticsFlagBehavior DatabaseCorrupt { get; set; }
        public CurrentDiagnosticsFlagBehavior IncorrectRemoteIP { get; set; }
        public CurrentDiagnosticsFlagBehavior GSMGPRSRegistrationFailure { get; set; }
        public CurrentDiagnosticsFlagBehavior IncorrectRemotePort { get; set; }
        public CurrentDiagnosticsFlagBehavior NoRegistration { get; set; }
        public CurrentDiagnosticsFlagBehavior SIMCardError { get; set; }
        public CurrentDiagnosticsFlagBehavior IncorrectPassword { get; set; }
        public CurrentDiagnosticsFlagBehavior CCTimeSyncError { get; set; }
        public CurrentDiagnosticsFlagBehavior AccessRightsSyncError { get; set; }
        public CurrentDiagnosticsFlagBehavior OtherNetworkFailures { get; set; }
        public CurrentDiagnosticsFlagBehavior NetworkNoConnection { get; set; }
        public CurrentDiagnosticsFlagBehavior BlinkaAuthenticationFailure { get; set; }
        public CurrentDiagnosticsFlagBehavior BlinkaError { get; set; }
        public CurrentDiagnosticsFlagBehavior ExternalMemoryError { get; set; }
        public CurrentDiagnosticsFlagBehavior SelfCheckWDT { get; set; }
        public CurrentDiagnosticsFlagBehavior StackError { get; set; }
        public CurrentDiagnosticsFlagBehavior ModemClockSynchronizationFailed { get; set; }
        public CurrentDiagnosticsIssuePresenceBehavior NoCurrentDiagnosticsModemIssues { get; set; }
        public CurrentDiagnosticsFlagBehavior CCMBTimeSyncError { get; set; }
        public CurrentDiagnosticsFlagBehavior PasswordSyncError { get; set; }
        public CurrentDiagnosticsFlagBehavior BatteryLevelCritical { get; set; }
        public CurrentDiagnosticsFlagBehavior TamperingDetected { get; set; }
        public CurrentDiagnosticsFlagBehavior NoConnectionWithConverter { get; set; }
        public CurrentDiagnosticsFlagBehavior MisalignedClock { get; set; }
        public CurrentDiagnosticsFlagBehavior GeneralAlarm { get; set; }
        public CurrentDiagnosticsFlagBehavior SensorBroken { get; set; }
        public CurrentDiagnosticsFlagBehavior PowerMainPowerOutage { get; set; }
        public CurrentDiagnosticsFlagBehavior ConverterAlarm { get; set; }
        public CurrentDiagnosticsFlagBehavior TempOutOfRange { get; set; }
        public CurrentDiagnosticsFlagBehavior PressureOutOfRange { get; set; }
        public CurrentDiagnosticsFlagBehavior GasPressureApplicationLimitBelowMinimum { get; set; }
        public CurrentDiagnosticsFlagBehavior GasPressureApplicationLimitAboveMaximum { get; set; }
        public CurrentDiagnosticsFlagBehavior GasTemperatureApplicationLimitBelowMinimum { get; set; }
        public CurrentDiagnosticsFlagBehavior GasTemperatureApplicationLimitAboveMaximum { get; set; }
        public CurrentDiagnosticsFlagBehavior FlowOutOfRange { get; set; }
        public CurrentDiagnosticsFlagBehavior MeasureOutOfPhysicalWorkingRange { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveError { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveErrorClosing { get; set; }
        public CurrentDiagnosticsFlagBehavior ValveErrorOpening { get; set; }
        public CurrentDiagnosticsFlagBehavior AirInGasPipe { get; set; }
        public CurrentDiagnosticsFlagBehavior ClockSynchronizationOngoing { get; set; }
        public CurrentDiagnosticsFlagBehavior EarthquakeEvent { get; set; }
        public CurrentDiagnosticsFlagBehavior RemoteCommunicationModuleFailure { get; set; }
        public CurrentDiagnosticsIssuePresenceBehavior NoCurrentDiagnosticsIssues { get; set; }

        public DeviceDefaultBehavior PressureThresholdsSettingMinimumThreshold { get; set; }

        public DeviceDefaultBehavior PressureThresholdsSettingLowThreshold { get; set; }

        public DeviceDefaultBehavior PressureThresholdsSettingHighThreshold { get; set; }

        public DeviceDefaultBehavior PressureThresholdsSettingMaximumThreshold { get; set; }

        public DeviceDefaultBehavior ProverPulsesNumber { get; set; }

        public DeviceDefaultBehavior ProverPulseDuration { get; set; }

        public DeviceDefaultBehavior MaximumFlowrateThreshold { get; set; }

        public DeviceDefaultBehavior HighFlowrateThreshold { get; set; }

        public RemoteCommunicationActivationDateBehavior RemoteCommunicationActivationDate { get; set; }

        public TrnTaskDelegateCommand BatteryRemaingItronCorusCommand { get; }


        private async Task AskUserForImageBatteryItronCorus()
        {
            try
            {
                await Navigation.ShowBatteryRemaingItronCorusPageAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }

        }
    }
}