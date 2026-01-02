using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices.Gas.Communication;
using TammMobile.ViewModels.Devices.Gas.WakeUp;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasNewInstallationForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        private const int _SimICCIDMaxLength = 20;

        public GasNewInstallationForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.Installation)
        {
            FormatDiscoCommand = new TrnTaskDelegateCommand(FormatDiscoAsync);
            CommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteCommunicationTest, CanExecuteCommunicationTest);
            StartAffiliationCommand = new TrnTaskDelegateCommand(ExecuteStartAffiliation, CanExecuteAffiliation);
            SacCommunicationTestWithCommunicationParametersCommand = new TrnTaskDelegateCommand(ExecuteSacCommunicationTestWithCommunicationParameters, CanExecuteSacCommunicationTestWithCommunicationParameters);
            SacCommunicationTestFiorentiniSsmIcon250LteCommand = new TrnTaskDelegateCommand(ExecuteSacCommunicationTestFiorentiniSsmIcon250LteSac, CanExecuteSacCommunicationTestFiorentiniSsmIcon250LteSac);
            SacCommunicationTestItronCorusCommand = new TrnTaskDelegateCommand(ExecuteSacCommunicationTestItronCorus, CanExecuteSacCommunicationTestItronCorus);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "InstallationPageTitle".GetClientResource();

                TimeSpan ts = new DateTimeOffset(DateTime.Now).Offset;
                Xamarin.Forms.Device.StartTimer(new TimeSpan(0, 0, 1), () =>
                {
                    BeginInvokeOnMainThread(() => ClockSynchronization = DateTime.Now.AsFormattedDateTimeString());
                    return true;
                });
                //ClockSynchronization = DateTime.Now.AsFormattedDateTimeString();

                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();

                HostAddress = new GasHostAddressViewModel(Navigation, uowFactory, this);
                WakeUps = new GasWakeUpsViewModel(Navigation, uowFactory, this);

                ClientItem1 = new GasClientItemViewModel(Navigation, uowFactory, this, nameof(ClientItem1));
                ClientItem2 = new GasClientItemViewModel(Navigation, uowFactory, this, nameof(ClientItem2));

                SettingsOnOpenedAndCloseValveSchedulerStrategies = new GasUnitsPushSchedulerStrategiesViewModel(Navigation, uowFactory);
                SettingsOnClosedValveSchedulerStrategies = new GasUnitsPushSchedulerStrategiesViewModel(Navigation, uowFactory);
                SettingsOnOrphanStateSchedulerStrategies = new GasUnitsPushSchedulerStrategiesViewModel(Navigation, uowFactory);

                Settings1SchedulerStrategies = new GasUnitsPushSchedulerStrategiesViewModel(Navigation, uowFactory);
                Settings2SchedulerStrategies = new GasUnitsPushSchedulerStrategiesViewModel(Navigation, uowFactory);
                Settings3SchedulerStrategies = new GasUnitsPushSchedulerStrategiesViewModel(Navigation, uowFactory);

                PressureThresholdsSettings = new GasPressureThresholdsSettingsViewModel(Navigation, uowFactory, this);

                base.OnInitialize(parameters);
                LoadDemographicsData();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            TimeZones = ItemsSourceHelper.UITimezones();
            Modalities = ItemsSourceHelper.UIAffiliationModalities();
            StartOfConventionalGasDays = new TrnUIObservableCollection<TimeSpan?>();
            NBIoTModes = ItemsSourceHelper.UINBIoTModes();
            PairingCommunicationModuleWritingItems = ItemsSourceHelper.UIPairingCommunicationModuleWritingItems();
            LoadStartOfConventionalGasDays(null);
            RFChannels = ItemsSourceHelper.UIPhysicalChannels();
        }

        private void LoadStartOfConventionalGasDays(TimeSpan? additionalEntry)
        {
            StartOfConventionalGasDays.Clear();
            var startOfConventionalGasDays = ItemsSourceHelper.UIStartOfConventionalGasDays(additionalEntry, Device.Model);
            foreach (var startOfConventionalGasDay in startOfConventionalGasDays)
                StartOfConventionalGasDays.Add(startOfConventionalGasDay);
        }

        protected override void AddRules()
        {
            //TODO SSM: vanno aggiunte le regole di valdazione per NBIoT mode e pairing communication module...
            base.AddRules();

            Rules.AddValidationRulesForSupplyPointCode(nameof(SupplyPointCode), () => SupplyPointCode, () => Device.SupplyPointCode.Value, () => Device);

            Rules.AddValidationRulesForDisco(nameof(Disco), () => Disco, () => Device, () => false);

            Rules.AddValidationRulesForTimezone(nameof(TimeZone), () => TimeZone, () => Device);

            Rules.AddValidationRulesForAssociatedMeterSerialNumber(nameof(AssociatedMeterSerialNumber), () => AssociatedMeterSerialNumber, () => Device, () => false);

            Rules.AddValidationRulesForDaylightSavingsEnabled(nameof(DaylightSavingsEnabled), () => DaylightSavingsEnabled, () => Device, () => false);

            Rules.AddValidationRulesForStartOfConventionalGasDay(nameof(StartOfConventionalGasDay), () => StartOfConventionalGasDay, () => Device);

            WakeUps.SetupValidation(nameof(WakeUps), Rules);

            Rules.AddValidationRulesForWakeUpDurationMinutes(nameof(WakeUpDurationMinutes), () => WakeUpDurationMinutes, 1, 240, () => Device);

            Rules.AddValidationRulesForTimeSpan
            (
                nameof(RandomisationStartInterval),
                () => RandomisationStartInterval,
                Device.PM1RandomAwakeningTime,
                new TMDeviceValue<bool>("IsSupported") { Value = UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(Device.Model) }
            );

            //Rules.AddValidationRulesForSelectedPM1AffiliationModality(nameof(SelectedModality), () => SelectedModality, () => !UIDeviceRules.IsPM1AffiliationSupported(Device.Model, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Configuration.SoftwareOptions));

            Rules.AddValidationRulesForIsSimOnChip(nameof(IsSimOnChip), nameof(SimICCID), () => IsSimOnChip, () => SimICCID, false, () => Device);

            Rules.AddValidationRulesForPLMN(nameof(PLMN), () => PLMN, () => Device);

            Rules.AddValidationRulesForSimTelephoneNumber(nameof(SimTelephoneNumber), () => SimTelephoneNumber, () => Device);

            Rules.AddValidationRulesForPin(nameof(SimPinValue), () => SimPinValue, () => Device.SimPin.Value, Device.SimPin, () => false, () => Device.Model);

            Rules.AddValidationRulesForAPN(nameof(APN), () => APN, true, () => Device);

            Rules.AddValidationRulesForPPPUsernameAndPassword(nameof(Username), nameof(Password), () => Username, () => Password, () => Device);

            HostAddress.SetupValidation(nameof(HostAddress), Rules);

            ClientItem1.SetupValidations(Rules, UIDeviceRules.IsClient1Supported(Device.Model));
            ClientItem2.SetupValidations(Rules, UIDeviceRules.IsClient2Supported(Device.Model));

            SettingsOnOpenedAndCloseValveSchedulerStrategies.SetupValidation(nameof(SettingsOnOpenedAndCloseValveSchedulerStrategies), Rules, UIDeviceRules.IsPushSchedulerOnOpenedAndClosedValveSupported(Device.Model));
            SettingsOnClosedValveSchedulerStrategies.SetupValidation(nameof(SettingsOnClosedValveSchedulerStrategies), Rules, UIDeviceRules.IsPushSchedulerOnClosedValveSupported(Device.Model));
            SettingsOnOrphanStateSchedulerStrategies.SetupValidation(nameof(SettingsOnOrphanStateSchedulerStrategies), Rules, UIDeviceRules.IsPushSchedulerOnOrphanStateSupported(Device.Model));

            Settings1SchedulerStrategies.SetupValidation(nameof(Settings1SchedulerStrategies), Rules, UIDeviceRules.IsPushScheduler1Supported(Device.Model));
            Settings2SchedulerStrategies.SetupValidation(nameof(Settings2SchedulerStrategies), Rules, UIDeviceRules.IsPushScheduler2Supported(Device.Model));
            Settings3SchedulerStrategies.SetupValidation(nameof(Settings3SchedulerStrategies), Rules, UIDeviceRules.IsPushScheduler3Supported(Device.Model));

            PressureThresholdsSettings.SetupValidation(nameof(PressureThresholdsSettings), Rules);

            Rules.AddValidationRulesForPP4CommunicationNBIoTModality(nameof(NBIoTMode), () => NBIoTMode, () => Device);

            Rules.AddValidationRulesForPairingCommunicationModule(nameof(PairingCommunicationModuleWriting), () => PairingCommunicationModuleWriting, () => Device);

            Rules.AddValidationRulesForRFChannel(nameof(RFChannel), () => RFChannel, () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                SupplyPointCode = Device.SupplyPointCode.Value;
                Disco = Device.Disco.Value;
                if (UIDeviceRules.IsAssociatedMeterSerialNumberSupported(Device.Model))
                    AssociatedMeterSerialNumber = Device.AssociatedMeterSerialNumber.Value;
                ClockSynchronization = Device.LocalDateTime.Value.ToString();
                TimeZone = TimeZones.FirstOrDefault(x => x.Value == Device.TimeZone.Value);
                DaylightSavingsEnabled = Device.DaylightSavingsEnabled.Value;

                TimeSpan? startOfConventionalGasDayToBeSelected = Activity.DB.StartOfConventionalGasDay.Value;

                if (startOfConventionalGasDayToBeSelected is null)
                    startOfConventionalGasDayToBeSelected = Device.StartOfConventionalGasDay.Value;

                if (startOfConventionalGasDayToBeSelected is null)
                    startOfConventionalGasDayToBeSelected = UnitOfWork.Context.Application.SoftwareOptions.GetDefaultStartOfConventionalGasDay(UnitOfWork.Context.User.CompanyId);

                LoadStartOfConventionalGasDays(startOfConventionalGasDayToBeSelected);

                StartOfConventionalGasDay = StartOfConventionalGasDays.FirstOrDefault(x => x.Value == startOfConventionalGasDayToBeSelected);

                WakeUps.AwakeningTime1 = Activity?.DB?.AwakeningTime1?.Value;
                WakeUps.AwakeningTime2 = Activity?.DB?.AwakeningTime2?.Value;
                WakeUps.AwakeningTime3 = Activity?.DB?.AwakeningTime3?.Value;
                WakeUps.AwakeningTime4 = Activity?.DB?.AwakeningTime4?.Value;

                if (WakeUps.AwakeningTime1 is null)
                    WakeUps.AwakeningTime1 = Device.AwakeningTime1.Value;

                if (WakeUps.AwakeningTime2 is null)
                    WakeUps.AwakeningTime2 = Device.AwakeningTime2.Value;

                if (WakeUps.AwakeningTime3 is null)
                    WakeUps.AwakeningTime3 = Device.AwakeningTime3.Value;

                if (WakeUps.AwakeningTime4 is null)
                    WakeUps.AwakeningTime4 = Device.AwakeningTime4.Value;

                WakeUpDurationMinutes = Device.WakeUpDurationMinutes.Value;
                RandomisationStartInterval = Device.PM1RandomAwakeningTime.Value;

                PLMN = Device.PLMN.Value;

                if (UIDeviceRules.IsSimOnChipSupported(Device.Model))
                {
                    IsSimOnChip = Device.IsSimOnChip.Value;
                    BindICCID();
                }

                SimTelephoneNumber = Device.SimTelephoneNumber.Value;
                SimPinValue = Device.SimPin.Value.FormatAsMinimumFourDigitsPin();

                APN = Device.Apn.Value;
                NBIoTMode = NBIoTModes.FirstOrDefault(x => x.Value == Device.NBIoTMode.Value);

                PairingCommunicationModuleWriting = PairingCommunicationModuleWritingItems.FirstOrDefault(x => x.Value == Device.CurrentPairingCommunicationModule.ToPairingCommunicationModuleWriting());

                Username = Device.Username.Value;
                Password = Device.Password.Value;

                HostAddress.IPAddress = Device.IPAddress.Value;
                HostAddress.Port = Device.Port.Value.TryParseAsInt();

                ClientItem1.Bind(Device.Client1.Value, Device.Client1.Value);
                ClientItem2.Bind(Device.Client2.Value, Device.Client2.Value);

                if (UIDeviceRules.IsPushSchedulerOnOpenedAndClosedValveSupported(Device.Model))
                {
                    SettingsOnOpenedAndCloseValveSchedulerStrategies.Bind(Device.PushSchedulerSettings1OnOpenedAndClosedValve,
                                                                          Device.PushSchedulerSettings2OnOpenedAndClosedValve,
                                                                          Device.PushSchedulerSettings3OnOpenedAndClosedValve,
                                                                          Device.PushSchedulerSettings4OnOpenedAndClosedValve,
                                                                          Device.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve);
                }

                if (UIDeviceRules.IsPushSchedulerOnClosedValveSupported(Device.Model))
                {
                    SettingsOnClosedValveSchedulerStrategies.Bind(Device.PushSchedulerSettings1OnClosedValve,
                                                                  Device.PushSchedulerSettings2OnClosedValve,
                                                                  Device.PushSchedulerSettings3OnClosedValve,
                                                                  Device.PushSchedulerSettings4OnClosedValve,
                                                                  Device.PushSetupRandomisationStartIntervalOnClosedValve);
                }

                if (UIDeviceRules.IsPushSchedulerOnOrphanStateSupported(Device.Model))
                {
                    SettingsOnOrphanStateSchedulerStrategies.Bind(Device.PushSchedulerSettings1OnOrphanState,
                                                                  Device.PushSchedulerSettings2OnOrphanState,
                                                                  Device.PushSchedulerSettings3OnOrphanState,
                                                                  Device.PushSchedulerSettings4OnOrphanState,
                                                                  Device.PushSetupRandomisationStartIntervalOnOrphanState);
                }

                if (UIDeviceRules.IsPushScheduler1Supported(Device.Model))
                {
                    Settings1SchedulerStrategies.Bind(Device.PushSchedulerSettings1OnScheduler1,
                                                      Device.PushSchedulerSettings2OnScheduler1,
                                                      Device.PushSchedulerSettings3OnScheduler1,
                                                      Device.PushSchedulerSettings4OnScheduler1,
                                                      Device.PushSetupRandomisationStartIntervalOnScheduler1);
                }

                if (UIDeviceRules.IsPushScheduler2Supported(Device.Model))
                {
                    Settings2SchedulerStrategies.Bind(Device.PushSchedulerSettings1OnScheduler2,
                                                      Device.PushSchedulerSettings2OnScheduler2,
                                                      Device.PushSchedulerSettings3OnScheduler2,
                                                      Device.PushSchedulerSettings4OnScheduler2,
                                                      Device.PushSetupRandomisationStartIntervalOnScheduler2);
                }

                if (UIDeviceRules.IsPushScheduler3Supported(Device.Model))
                {
                    Settings3SchedulerStrategies.Bind(Device.PushSchedulerSettings1OnScheduler3,
                                                      Device.PushSchedulerSettings2OnScheduler3,
                                                      Device.PushSchedulerSettings3OnScheduler3,
                                                      Device.PushSchedulerSettings4OnScheduler3,
                                                      Device.PushSetupRandomisationStartIntervalOnScheduler3);
                }

                PressureThresholdsSettings.Bind(Device.MinimumPressureThreshold, Device.MaximumPressureThreshold,
                                                Device.LowPressureThreshold, Device.HighPressureThreshold);

                if (UIDeviceRules.IsPM1ChannelSupported(Device.Model))
                {
                    RFChannel = RFChannels.FirstOrDefault(x => x.Value == Device.RFChannel?.Value);
                }
                var deviceStatus = Device.Status.Value;
                IsWarningStatusNCNMDependentSequenceVisible = deviceStatus != DeviceStatus.Maintenance
                    && deviceStatus != DeviceStatus.NotConfigured;
            }

            Validate();
        }

        private void BindICCID()
        {
            if (UIDeviceRules.IsSimOnChipSupported(Device.Model))
            {
                if (IsSimOnChip)
                {
                    SimICCID = Device.ICCIDEmbeddedSim.Value;
                }
                else
                {
                    SimICCID = Device.ICCIDExternalSim.Value;
                }
            }
            else
            {
                SimICCID = null;
            }
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (args.PropertyName == nameof(IsSimOnChip))
            {
                BindICCID();
            }
        }

        private void FormatDiscoAsync()
        {
            if (Device.Model.Protocol == TammMobileDeviceProtocolKind.Dlms)
                Disco = Disco?.FormatAsDlmsDisco();
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            BeginInvokeOnMainThread(() =>
            {
                //if (organizer.SupplyPointCode.IsValid)
                //    SupplyPointCode = organizer.SupplyPointCode.Value;

                //if (organizer.Disco.IsValid)
                //    Disco = organizer.Disco.Value;

                //if (organizer.AssociatedMeterSerialNumber.IsValid)
                //    AssociatedMeterSerialNumber = organizer.AssociatedMeterSerialNumber.Value;

                if (activityDB.TimeZone.IsValid)
                {
                    if (activityDB.TimeZone.Value is not null)
                    {
                        TimeZone = TimeZones.FirstOrDefault(x => x.Value == activityDB.TimeZone.Value);
                        SupportsDaylightSavingTime = activityDB.TimeZone.Value.SupportsDLS();
                    }
                    else
                    {
                        TimeZone = null;
                        SupportsDaylightSavingTime = false;
                    }
                }

                if (activityDB.AutoDst.IsValid)
                    DaylightSavingsEnabled = SupportsDaylightSavingTime ? activityDB.AutoDst.Value == AutoDSTValue.Automatica : false;

                if (activityDB.StartOfConventionalGasDay.IsValid)
                {
                    if (activityDB.StartOfConventionalGasDay.Value is not null)
                    {
                        LoadStartOfConventionalGasDays(activityDB.StartOfConventionalGasDay.Value);
                        StartOfConventionalGasDay =
                            StartOfConventionalGasDays.FirstOrDefault(x =>
                                x?.Value?.PackTimeHHmm() == activityDB.StartOfConventionalGasDay.Value?.PackTimeHHmm());
                    }
                    else
                    {
                        LoadStartOfConventionalGasDays(null);
                        StartOfConventionalGasDay = null;
                    }
                }

                if (activityDB.AwakeningTime1.IsValid)
                    WakeUps.AwakeningTime1 = activityDB.AwakeningTime1.Value;

                if (activityDB.AwakeningTime2.IsValid)
                    WakeUps.AwakeningTime2 = activityDB.AwakeningTime2.Value;

                if (activityDB.AwakeningTime3.IsValid)
                    WakeUps.AwakeningTime3 = activityDB.AwakeningTime3.Value;

                if (activityDB.AwakeningTime4.IsValid)
                    WakeUps.AwakeningTime4 = activityDB.AwakeningTime4.Value;

                if (activityDB.PLMN.IsValid)
                    PLMN = activityDB.PLMN.Value;

                if (activityDB.WakeUpDuration.IsValid)
                    WakeUpDurationMinutes = activityDB.WakeUpDuration.Value;

                if (activityDB.WakeUpRandomInterval.IsValid)
                    RandomisationStartInterval = activityDB.WakeUpRandomInterval.Value;

                if (activityDB.Iccid.IsValid)
                    SimICCID = activityDB.Iccid.Value;

                if (activityDB.SimTelephoneNumber.IsValid)
                    SimTelephoneNumber = activityDB.SimTelephoneNumber.Value;

                if (activityDB.IsSimOnChip.IsValid && activityDB.IsSimOnChip.Value.HasValue)
                    IsSimOnChip = activityDB.IsSimOnChip.Value.Value;

                if (activityDB.SimPin.IsValid)
                    SimPinValue = activityDB.SimPin.Value.FormatAsMinimumFourDigitsPin();

                if (activityDB.Apn.IsValid)
                    APN = activityDB.Apn.Value;

                if (activityDB.ApnUsn.IsValid)
                    Username = activityDB.ApnUsn.Value;

                if (activityDB.ApnPwd.IsValid)
                    Password = activityDB.ApnPwd.Value;

                if (activityDB.SacIp.IsValid)
                    HostAddress.IPAddress = activityDB.SacIp.Value;

                if (activityDB.SacPort.IsValid)
                    HostAddress.Port = activityDB.SacPort.Value.TryParseAsInt();

                //if (activityDB.PMInstMode.IsValid)
                //    SelectedModality = Modalities.FirstOrDefault(x => x.Value.GetDbValue() == activityDB.PMInstMode.Value);

                if (activityDB.RemoteClient1.IsValid)
                    ClientItem1.Bind(activityDB.RemoteClient1.Value, Device.Client1.Value);

                if (activityDB.RemoteClient2.IsValid)
                    ClientItem2.Bind(activityDB.RemoteClient2.Value, Device.Client2.Value);

                //if (activityDB.PushFrequency1.IsValid)
                //   PushFrequency1.SetValue(activityDB.PushFrequency1.Value);

                //if (activityDB.PushFrequency2.IsValid)
                //    PushFrequency2.SetValue(activityDB.PushFrequency2.Value);
            });
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.SupplyPointCode.Value = SupplyPointCode;
            values.Disco.Value = Disco;
            values.AssociatedMeterSerialNumber.Value = AssociatedMeterSerialNumber;
            values.LocalDateTime.Value = DateTime.Now;
            values.TimeZone.Value = TimeZone.Value;
            values.DaylightSavingsEnabled.Value = DaylightSavingsEnabled;

            values.StartOfConventionalGasDay.Value = StartOfConventionalGasDay.Value;
            values.PLMN.Value = PLMN;

            values.IsSacCommunicationEnabled.Value = true;
            WakeUps.OnSetupActivityForWriting(values);
            values.WakeUpDurationMinutes.Value = WakeUpDurationMinutes;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval;

            values.IPAddress.Value = HostAddress.IPAddress;
            values.Port.Value = HostAddress.Port?.ToString(CultureInfo.InvariantCulture);

            values.Apn.Value = APN;
            values.NBIoTMode.Value = NBIoTMode.Value;
            values.PairingCommunicationModule.Value = PairingCommunicationModuleWriting.Value;

            values.IsSimOnChip.Value = IsSimOnChip;
            if (UIDeviceRules.IsSimOnChipSupported(Device.Model) && !IsSimOnChip)
            {
                values.ICCIDExternalSim.Value = SimICCID;
            }
            else
            {
                values.ICCIDExternalSim.Invalidate();
            }

            values.SimTelephoneNumber.SetValue(SimTelephoneNumber);
            values.SimPin.Value = SimPinValue;
            values.Username.Value = Username;
            values.Password.Value = Password;

            //if (SelectedModality.Value is not null)
            //    values.PM1AffiliationModality.Value = SelectedModality.Value.Value;

            var client1 = ClientItem1.GetRemoteClient();
            values.Client1.SetValue(client1);

            var client2 = ClientItem2.GetRemoteClient();
            values.Client2.SetValue(client2);

            if (UIDeviceRules.IsPM1ChannelSupported(Device.Model))
            {
                values.RFChannel.Value = RFChannel.Value;
            }

            if (UIDeviceRules.IsPushSchedulerOnOpenedAndClosedValveSupported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve.Value = SettingsOnOpenedAndCloseValveSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushSchedulerOnClosedValveSupported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnClosedValve.Value = SettingsOnClosedValveSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushSchedulerOnOrphanStateSupported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOrphanState.Value = SettingsOnOrphanStateSchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushScheduler1Supported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnScheduler1.Value = Settings1SchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushScheduler2Supported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnScheduler2.Value = Settings2SchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsPushScheduler3Supported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnScheduler3.Value = Settings3SchedulerStrategies.RandomisationStartInterval.Value;
            }

            if (UIDeviceRules.IsGasPressureThresholdsFiorentiniSsmIcon250LteSupported(device.Model))
                PressureThresholdsSettings.OnSetupActivityForWriting(values);

            //if (UIDeviceRules.IsPushScheduler4Supported(Stage.Device.Model))
            //{
            //    values.PushSchedulerSettings1OnScheduler4.SetValue(PushScheduler4SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
            //    values.PushSchedulerSettings2OnScheduler4.SetValue(PushScheduler4SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
            //    values.PushSchedulerSettings3OnScheduler4.SetValue(PushScheduler4SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
            //    values.PushSchedulerSettings4OnScheduler4.SetValue(PushScheduler4SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

            //    values.PushSetupRandomisationStartIntervalOnScheduler3.Value = PushScheduler3SchedulerStrategies.RandomisationStartInterval.Value;
            //}

            /*values.PushFrequency1.Value = Convert.ToUInt32(PushFrequency1.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);
            values.PushFrequency2.Value = Convert.ToUInt32(PushFrequency2.Value.With(x => x.Value.TotalSeconds), CultureInfo.InvariantCulture);

            if (UIDeviceRules.IsPulseWeightVmSupported(WorkOrder.Device.Model))
                values.PulseWeightVM.SetValue(PulseWeightVM.Value.TryParseAsFloat() ?? 0);

            if (UIDeviceRules.IsSizeContSupported(WorkOrder.Device.Model))
                values.AssociatedMeterSize.SetValue(SelectedAssociatedMeterSize.Value.Key);

            if (UIDeviceRules.IsCO2CTRSupported(WorkOrder.Device.Model))
                values.CO2CTR.SetValue(CO2CTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsH2CTRSupported(WorkOrder.Device.Model))
                values.H2CTR.SetValue(H2CTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsPCSCTRSupported(WorkOrder.Device.Model))
                values.PCSCTR.SetValue(PCSCTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsDGasCTRSupported(WorkOrder.Device.Model))
                values.DGasCTR.SetValue(DGasCTR.Value.TryParseAsFloat() ?? 0);

            if (UIDeviceRules.IsJanzTraceLoadProfilePeriodSupported(WorkOrder.Device.Model))
                values.TraceLoadProfilePeriod.SetValue(SelectedTraceLoadProfilePeriod.Value.Value);

            values.InternalIPAddress.Value = InternalAddressAndPort.IPAddress.Value;
            values.InternalPort.Value = InternalAddressAndPort.Port.Value;
*/
        }

        protected async override Task OnDeviceContentChangedAsync()
        {
            try
            {
                await StartInvokeOnMainThreadAsync(BindAsync);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private string _supplyPointCode;
        public string SupplyPointCode
        {
            get => _supplyPointCode;
            set
            {
                SetProperty(ref _supplyPointCode, value);
                RaisePropertyChanged(nameof(SupplyPointCode));
            }
        }

        private string _disco;
        public string Disco
        {
            get => _disco;
            set
            {
                SetProperty(ref _disco, value);
                RaisePropertyChanged(nameof(Disco));
            }
        }

        private string _associatedMeterSerialNumber;
        public string AssociatedMeterSerialNumber
        {
            get => _associatedMeterSerialNumber;
            set
            {
                SetProperty(ref _associatedMeterSerialNumber, value);
                RaisePropertyChanged(nameof(AssociatedMeterSerialNumber));
            }
        }

        private string _clockSynchronization;
        public string ClockSynchronization
        {
            get => _clockSynchronization;
            set
            {
                SetProperty(ref _clockSynchronization, value);
                RaisePropertyChanged(nameof(ClockSynchronization));
            }
        }

        private TrnUIObservableCollection<KnownTimeZoneValue?> _timeZones;
        public TrnUIObservableCollection<KnownTimeZoneValue?> TimeZones
        {
            get => _timeZones;
            set => SetProperty(ref _timeZones, value);
        }

        private TrnUIValue<KnownTimeZoneValue?> _timeZone;
        public TrnUIValue<KnownTimeZoneValue?> TimeZone
        {
            get => _timeZone;
            set
            {
                SetProperty(ref _timeZone, value);
                RaisePropertyChanged(nameof(TimeZone));
            }
        }

        private bool _daylightSavingsEnabled;
        public bool DaylightSavingsEnabled
        {
            get => _daylightSavingsEnabled;
            set
            {
                SetProperty(ref _daylightSavingsEnabled, value);
                RaisePropertyChanged(nameof(DaylightSavingsEnabled));
            }
        }

        private bool _supportsDaylightSavingTime = true;
        public bool SupportsDaylightSavingTime
        {
            get => _supportsDaylightSavingTime;
            set
            {
                SetProperty(ref _supportsDaylightSavingTime, value);
                RaisePropertyChanged(nameof(SupportsDaylightSavingTime));
            }
        }

        private TrnUIObservableCollection<TimeSpan?> _startOfConventionalGasDays;
        public TrnUIObservableCollection<TimeSpan?> StartOfConventionalGasDays
        {
            get => _startOfConventionalGasDays;
            set => SetProperty(ref _startOfConventionalGasDays, value);
        }

        private TrnUIValue<TimeSpan?> _startOfConventionalGasDay;
        public TrnUIValue<TimeSpan?> StartOfConventionalGasDay
        {
            get => _startOfConventionalGasDay;
            set
            {
                SetProperty(ref _startOfConventionalGasDay, value);
                RaisePropertyChanged(nameof(StartOfConventionalGasDay));
            }
        }

        public GasWakeUpsViewModel WakeUps { get; protected set; }

        private int? _wakeUpDurationMinutes;
        public int? WakeUpDurationMinutes
        {
            get => _wakeUpDurationMinutes;
            set
            {
                SetProperty(ref _wakeUpDurationMinutes, value);
                RaisePropertyChanged(nameof(WakeUpDurationMinutes));
            }
        }

        private TimeSpan? _randomisationStartInterval;
        public TimeSpan? RandomisationStartInterval
        {
            get => _randomisationStartInterval;
            set
            {
                SetProperty(ref _randomisationStartInterval, value);
                RaisePropertyChanged(nameof(RandomisationStartInterval));
            }
        }

        public GasUnitsPushSchedulerStrategiesViewModel SettingsOnOpenedAndCloseValveSchedulerStrategies { get; protected set; }
        public GasUnitsPushSchedulerStrategiesViewModel SettingsOnClosedValveSchedulerStrategies { get; protected set; }
        public GasUnitsPushSchedulerStrategiesViewModel SettingsOnOrphanStateSchedulerStrategies { get; protected set; }

        public GasUnitsPushSchedulerStrategiesViewModel Settings1SchedulerStrategies { get; protected set; }
        public GasUnitsPushSchedulerStrategiesViewModel Settings2SchedulerStrategies { get; protected set; }
        public GasUnitsPushSchedulerStrategiesViewModel Settings3SchedulerStrategies { get; protected set; }

        private bool _isSimOnChip;
        public bool IsSimOnChip
        {
            get => _isSimOnChip;
            set
            {
                SetProperty(ref _isSimOnChip, value);
                RaisePropertyChanged(nameof(IsSimOnChip));
                Validate(nameof(SimICCID));
                Validate(nameof(IsSimOnChip));
            }
        }

        public int SimICCIDMaxLength { get { return _SimICCIDMaxLength; } }
        private string _simICCID;
        public string SimICCID
        {
            get => _simICCID;
            set
            {
                SetProperty(ref _simICCID, value);
                RaisePropertyChanged(nameof(SimICCID));
                Validate(nameof(SimICCID));
            }
        }

        private string _simTelephoneNumber;
        public string SimTelephoneNumber
        {
            get => _simTelephoneNumber;
            set
            {
                SetProperty(ref _simTelephoneNumber, value);
                RaisePropertyChanged(nameof(SimICCID));
            }
        }

        private string _simPinValue;
        public string SimPinValue
        {
            get => _simPinValue;
            set
            {
                if (CanSetSimPinValue(value))
                {
                    SetProperty(ref _simPinValue, value);
                }
                else
                    RaisePropertyChanged(nameof(SimPinValue));
            }
        }

        private bool CanSetSimPinValue(string newSimPinValue)
        {
            bool canSet = true;

            if (!newSimPinValue.IsNullOrWhiteSpace())
            {
                canSet &= newSimPinValue.Length <= 4;
                canSet &= ushort.TryParse(newSimPinValue, out ushort parsedValue)
                    && parsedValue >= 0 && parsedValue <= 9999;
            }

            return canSet;
        }

        private uint? _plmn;
        public uint? PLMN
        {
            get => _plmn;
            set
            {
                SetProperty(ref _plmn, value);
                Validate(nameof(PLMN));
            }
        }

        private string _apn;
        public string APN
        {
            get => _apn;
            set
            {
                SetProperty(ref _apn, value);
                RaisePropertyChanged(nameof(APN));
            }
        }

        private TrnUIObservableCollection<NBIoTMode> _nbiotModes;
        public TrnUIObservableCollection<NBIoTMode> NBIoTModes
        {
            get => _nbiotModes;
            set => SetProperty(ref _nbiotModes, value);
        }

        private TrnUIValue<NBIoTMode> _nbiotMode;
        public TrnUIValue<NBIoTMode> NBIoTMode
        {
            get => _nbiotMode;
            set
            {
                SetProperty(ref _nbiotMode, value);
                RaisePropertyChanged(nameof(NBIoTMode));
            }
        }

        private TrnUIObservableCollection<PairingCommunicationModuleWriting> _pairingCommunicationModuleWritingItems;
        public TrnUIObservableCollection<PairingCommunicationModuleWriting> PairingCommunicationModuleWritingItems
        {
            get => _pairingCommunicationModuleWritingItems;
            set => SetProperty(ref _pairingCommunicationModuleWritingItems, value);
        }

        private TrnUIValue<PairingCommunicationModuleWriting> _pairingCommunicationModuleWriting;
        public TrnUIValue<PairingCommunicationModuleWriting> PairingCommunicationModuleWriting
        {
            get => _pairingCommunicationModuleWriting;
            set
            {
                SetProperty(ref _pairingCommunicationModuleWriting, value);
                RaisePropertyChanged(nameof(PairingCommunicationModuleWriting));
            }
        }

        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                SetProperty(ref _username, value);
                RaisePropertyChanged(nameof(Password));
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                SetProperty(ref _password, value);
                RaisePropertyChanged(nameof(Username));
            }
        }

        public GasClientItemViewModel ClientItem1 { get; protected set; }

        public GasClientItemViewModel ClientItem2 { get; protected set; }

        private TrnUIObservableCollection<PM1AffiliationModality?> _modalities;
        public TrnUIObservableCollection<PM1AffiliationModality?> Modalities
        {
            get => _modalities;
            set => SetProperty(ref _modalities, value);
        }

        private TrnUIObservableCollection<PhysicalChannel?> _RFChannels;
        public TrnUIObservableCollection<PhysicalChannel?> RFChannels
        {
            get => _RFChannels;
            set => SetProperty(ref _RFChannels, value);
        }

        private TrnUIValue<PhysicalChannel?> _RFChannel;
        public TrnUIValue<PhysicalChannel?> RFChannel
        {
            get => _RFChannel;
            set
            {
                SetProperty(ref _RFChannel, value);
                RaisePropertyChanged(nameof(RFChannel));
            }
        }

        private ushort _sacCommunicationTestWithCommunicationParameterManualDelay;
        public ushort SacCommunicationTestWithCommunicationParameterManualDelay
        {
            get => _sacCommunicationTestWithCommunicationParameterManualDelay;
            set
            {
                SetProperty(ref _sacCommunicationTestWithCommunicationParameterManualDelay, value);
                RaisePropertyChanged(nameof(SacCommunicationTestWithCommunicationParameterManualDelay));
            }
        }

        private byte _sacCommunicationTestWithCommunicationParameterManualPushIndex;
        public byte SacCommunicationTestWithCommunicationParameterManualPushIndex
        {
            get => _sacCommunicationTestWithCommunicationParameterManualPushIndex;
            set
            {
                SetProperty(ref _sacCommunicationTestWithCommunicationParameterManualPushIndex, value);
                RaisePropertyChanged(nameof(SacCommunicationTestWithCommunicationParameterManualPushIndex));
            }
        }

        //private TrnUIValue<PM1AffiliationModality?> _selectedModality;
        //public TrnUIValue<PM1AffiliationModality?> SelectedModality
        //{
        //    get => _selectedModality;
        //    set
        //    {
        //        SetProperty(ref _selectedModality, value);
        //        RaisePropertyChanged(nameof(SelectedModality));
        //    }
        //}

        public GasHostAddressViewModel HostAddress { get; protected set; }

        public GasPressureThresholdsSettingsViewModel PressureThresholdsSettings { get; protected set; }

        private bool _isWarningStatusNCNMDependentSequenceVisible;
        public bool IsWarningStatusNCNMDependentSequenceVisible
        {
            get => _isWarningStatusNCNMDependentSequenceVisible;
            set => SetProperty(ref _isWarningStatusNCNMDependentSequenceVisible, value);
        }

        public TrnTaskDelegateCommand FormatDiscoCommand { get; }

        public TrnTaskDelegateCommand CommunicationTestCommand { get; }

        private bool CanExecuteCommunicationTest()
        {
            return true;
        }

        private async Task ExecuteCommunicationTest()
        {
            try
            {
                var performer = new CommunicationTestActivityPerformer(Stage);
                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnTaskDelegateCommand StartAffiliationCommand { get; }

        private bool CanExecuteAffiliation()
        {
            return Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ?? false;
        }

        private async Task ExecuteStartAffiliation()
        {
            try
            {
                IDeviceActivity activity = Stage.CreateActivityIfNeeded(DeviceActivityCode.PM1Affiliation);
                SmartDeviceActivityPerformerViewModel performer = new SmartDeviceActivityPerformerViewModel(Stage, activity);
                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        public TrnTaskDelegateCommand SacCommunicationTestWithCommunicationParametersCommand { get; }

        private async Task ExecuteSacCommunicationTestWithCommunicationParameters()
        {
            try
            {
                var parameters = new TrnDialogParameters();

                if (UIDeviceRules.IsCommunicationTestWithZennerAdditionalMessageSupported(Stage.Device.Model))
                    parameters.Add("AdditionalMessage", ClientResources.GetResourceString("CommunicationTestZennerAdditionalMessage"));

                var sacCommunicationTestNavigationParameters = new SacCommunicationTestWithCommunicationParametersNavigationParameters(parameters);
                var result = await Navigation.ShowSacCommunicationTestWithCommunicationParametersDialogAsync(sacCommunicationTestNavigationParameters);

                var resultParameters = new SacCommunicationTestWithCommunicationParametersNavigationParameters(result.Parameters);
                SacCommunicationTestWithCommunicationParameterManualDelay = resultParameters.ManualCommunicationDelay;
                SacCommunicationTestWithCommunicationParameterManualPushIndex = resultParameters.ManualCommunicationPushIndex;

                var performer = new CommunicationTestActivityPerformer(Stage,
                                                                       UnitOfWork.Logger,
                                                                       SacCommunicationTestWithCommunicationParameterManualDelay,
                                                                       SacCommunicationTestWithCommunicationParameterManualPushIndex);
                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool CanExecuteSacCommunicationTestWithCommunicationParameters()
        {
            return true;
        }

        public TrnTaskDelegateCommand SacCommunicationTestFiorentiniSsmIcon250LteCommand { get; }

        private async Task ExecuteSacCommunicationTestFiorentiniSsmIcon250LteSac()
        {
            try
            {
                var sacCommunicationTestNavigationParameters = new TrnDialogParameters();
                var result = await Navigation.ShowSacCommunicationTestWithMessageDialogAsync(sacCommunicationTestNavigationParameters);

                var resultParameters = new TrnDialogParameters(result.Parameters);

                var performer = new CommunicationTestActivityPerformer(Stage);

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool CanExecuteSacCommunicationTestFiorentiniSsmIcon250LteSac()
        {
            return true;
        }

        public TrnTaskDelegateCommand SacCommunicationTestItronCorusCommand { get; protected set; }
        private async Task ExecuteSacCommunicationTestItronCorus()
        {
            try
            {
                await Navigation.ShowSacCommunicationTestForItronCorusDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool CanExecuteSacCommunicationTestItronCorus()
        {
            return true;
        }
    }
}
