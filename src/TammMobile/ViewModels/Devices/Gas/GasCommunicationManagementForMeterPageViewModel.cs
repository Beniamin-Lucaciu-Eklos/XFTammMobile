using DBEnum;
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
    public class GasCommunicationManagementForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasCommunicationManagementForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.CommunicationManagement)
        {
            CommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteCommunicationTest, CanExecuteCommunicationTest);
            PM1PushDataCommand = new TrnTaskDelegateCommand(ExecutePM1PushData, CanExecutePM1PushData);
            StartAffiliationCommand = new TrnTaskDelegateCommand(ExecuteStartAffiliation, CanExecuteAffiliation);
            SacCommunicationTestWithCommunicationParametersCommand = new TrnTaskDelegateCommand(ExecuteSacCommunicationTestWithCommunicationParameters, CanExecuteSacCommunicationTestWithCommunicationParameters);
            SacCommunicationTestFiorentiniSsmIcon250LteCommand = new TrnTaskDelegateCommand(ExecuteSacCommunicationTestFiorentiniSsmIcon250LteSac, CanExecuteSacCommunicationTestFiorentiniSsmIcon250LteSac);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "CommunicationManagementPageTitle".GetClientResource();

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

                CommunicationPriorityBandsSetup = new GasCommunicationPriorityBandsSetupViewModel(Navigation, uowFactory);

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
            Channel_1aEntries = BuildChannelDataSource(PhysicalChannel.Channel_1a);
            Channel_1bEntries = BuildChannelDataSource(PhysicalChannel.Channel_1b);
            Channel_2aEntries = BuildChannelDataSource(PhysicalChannel.Channel_2a);
            Channel_2bEntries = BuildChannelDataSource(PhysicalChannel.Channel_2b);
            Channel_3aEntries = BuildChannelDataSource(PhysicalChannel.Channel_3a);
            Channel_3bEntries = BuildChannelDataSource(PhysicalChannel.Channel_3b);

            RFChannels = ItemsSourceHelper.UIPhysicalChannels();

            NBIoTModes = ItemsSourceHelper.UINBIoTModes();
            PairingCommunicationModuleWritingItems = ItemsSourceHelper.UIPairingCommunicationModuleWritingItems();

            CommunicationPriorities = ItemsSourceHelper.UICommunicationPriorities();
        }

        protected override void AddRules()
        {
            //TODO SSM: vanno aggiunte le regole di valdazione per NBIoT mode e pairing communication module...
            base.AddRules();

            Rules.AddValidationRulesForSACCommunicationEnabled(nameof(SACCommunicationEnabled), () => SACCommunicationEnabled, () => Device);

            Rules.AddValidationRulesForPM1RFMode(nameof(PM1RFMode), () => PM1RFMode, () => Device);

            Rules.AddValidationRulesForPM1IsAffiliated(nameof(PM1IsAffiliated), () => PM1IsAffiliated, () => Device, () => !UIDeviceRules.IsPM1AffiliationSupported(Device.Model, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions));

            WakeUps.SetupValidation(nameof(WakeUps), Rules);

            Rules.AddValidationRulesForWakeUpDurationMinutes(nameof(WakeUpDurationMinutes), () => WakeUpDurationMinutes, 1, 240, () => SACCommunicationEnabled, () => Device);

            Rules.AddValidationRulesForTimeSpan
            (
                nameof(RandomisationStartInterval),
                () => RandomisationStartInterval,
                Device.PM1RandomAwakeningTime,
                new TMDeviceValue<bool>("IsSupported") { Value = UIDeviceRules.IsWakeUpRandomisationStartIntervalSupported(Device.Model) }
            );

            Rules.AddValidationRulesForIsSimOnChip(nameof(IsSimOnChip), nameof(SimICCID), () => IsSimOnChip, () => SimICCID, false, () => Device);

            Rules.AddValidationRulesForPLMN(nameof(PLMN), () => PLMN, () => Device);

            Rules.AddValidationRulesForSimTelephoneNumber(nameof(SimTelephoneNumber), () => SimTelephoneNumber, () => Device);

            Rules.AddValidationRulesForPin(
                nameof(SimPinValue),
                () => SimPinValue,
                () => Device.SimPin.Value,
                Device.SimPin,
                () => false,
                () => Device.Model);

            Rules.AddValidationRulesForAPN(nameof(APN), () => APN, true, () => Device);

            Rules.AddValidationRulesForPPPUsernameAndPassword(nameof(Username), nameof(Password), () => Username, () => Password, () => Device);

            HostAddress.SetupValidation(nameof(HostAddress), Rules);

            Rules.AddValidationRulesPhysicalChannelInformationPlanForChannel(nameof(Channel_1a), () => Channel_1a, PhysicalChannel.Channel_1a, Device.PhysicalChannelInformationPlan, () => Device);
            Rules.AddValidationRulesPhysicalChannelInformationPlanForChannel(nameof(Channel_1b), () => Channel_1b, PhysicalChannel.Channel_1b, Device.PhysicalChannelInformationPlan, () => Device);
            Rules.AddValidationRulesPhysicalChannelInformationPlanForChannel(nameof(Channel_2a), () => Channel_2a, PhysicalChannel.Channel_2a, Device.PhysicalChannelInformationPlan, () => Device);
            Rules.AddValidationRulesPhysicalChannelInformationPlanForChannel(nameof(Channel_2b), () => Channel_2b, PhysicalChannel.Channel_2b, Device.PhysicalChannelInformationPlan, () => Device);
            Rules.AddValidationRulesPhysicalChannelInformationPlanForChannel(nameof(Channel_3a), () => Channel_3a, PhysicalChannel.Channel_3a, Device.PhysicalChannelInformationPlan, () => Device);
            Rules.AddValidationRulesPhysicalChannelInformationPlanForChannel(nameof(Channel_3b), () => Channel_3b, PhysicalChannel.Channel_3b, Device.PhysicalChannelInformationPlan, () => Device);
            Rules.AddValidationRulesForRFChannel(nameof(RFChannel), () => RFChannel, () => Device);

            ClientItem1.SetupValidations(Rules, UIDeviceRules.IsClient1Supported(Device.Model));
            ClientItem2.SetupValidations(Rules, UIDeviceRules.IsClient2Supported(Device.Model));

            SettingsOnOpenedAndCloseValveSchedulerStrategies.SetupValidation(nameof(SettingsOnOpenedAndCloseValveSchedulerStrategies), Rules, UIDeviceRules.IsPushSchedulerOnOpenedAndClosedValveSupported(Device.Model));
            SettingsOnClosedValveSchedulerStrategies.SetupValidation(nameof(SettingsOnClosedValveSchedulerStrategies), Rules, UIDeviceRules.IsPushSchedulerOnClosedValveSupported(Device.Model));
            SettingsOnOrphanStateSchedulerStrategies.SetupValidation(nameof(SettingsOnOrphanStateSchedulerStrategies), Rules, UIDeviceRules.IsPushSchedulerOnOrphanStateSupported(Device.Model));

            Settings1SchedulerStrategies.SetupValidation(nameof(Settings1SchedulerStrategies), Rules, UIDeviceRules.IsPushScheduler1Supported(Device.Model));
            Settings2SchedulerStrategies.SetupValidation(nameof(Settings2SchedulerStrategies), Rules, UIDeviceRules.IsPushScheduler2Supported(Device.Model));
            Settings3SchedulerStrategies.SetupValidation(nameof(Settings3SchedulerStrategies), Rules, UIDeviceRules.IsPushScheduler3Supported(Device.Model));

            CommunicationPriorityBandsSetup.SetupValidation(nameof(CommunicationPriorityBandsSetup), Rules, UIDeviceRules.IsCommunicationBandsSetupSupported(Device.Model));

            Rules.AddValidationForCommunicationPriorities(nameof(SelectedCommunicationPriority), () => SelectedCommunicationPriority, () => Device);

            Rules.AddValidationRulesForPP4CommunicationNBIoTModality(nameof(NBIoTMode), () => NBIoTMode, () => Device);

            Rules.AddValidationRulesForPairingCommunicationModule(nameof(PairingCommunicationModuleWriting), () => PairingCommunicationModuleWriting, () => Device);
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                SACCommunicationEnabled = Device.IsSacCommunicationEnabled.Value;
                PM1RFMode = Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ?? false;
                PM1IsAffiliated = Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) ?? false;
                PM1NetworkStatus = Device.PM1NetworkStatus.Value;

                WakeUps.AwakeningTime1 = Activity?.DB?.AwakeningTime1?.Value;
                WakeUps.AwakeningTime2 = Activity?.DB?.AwakeningTime2?.Value;
                WakeUps.AwakeningTime3 = Activity?.DB?.AwakeningTime3?.Value;
                WakeUps.AwakeningTime4 = Activity?.DB?.AwakeningTime4?.Value;

                //if (WakeUps.AwakeningTime1 is null)
                //    Device.AwakeningTime1.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime1 = ts);

                //if (WakeUps.AwakeningTime2 is null)
                //    Device.AwakeningTime2.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime2 = ts);

                //if (WakeUps.AwakeningTime3 is null)
                //    Device.AwakeningTime3.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime3 = ts);

                //if (WakeUps.AwakeningTime4 is null)
                //    Device.AwakeningTime4.Value.ToggleAssignTo(ts => WakeUps.AwakeningTime4 = ts);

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

                PhysicalChannelInformationPlan channelPlan = Device.PhysicalChannelInformationPlan.Value;
                if (channelPlan is not null)
                {
                    Channel_1a = Channel_1aEntries.FirstOrDefault(x => x.Value == channelPlan.GetChannelBaudRate(PhysicalChannel.Channel_1a));
                    Channel_1b = Channel_1bEntries.FirstOrDefault(x => x.Value == channelPlan.GetChannelBaudRate(PhysicalChannel.Channel_1b));
                    Channel_2a = Channel_2aEntries.FirstOrDefault(x => x.Value == channelPlan.GetChannelBaudRate(PhysicalChannel.Channel_2a));
                    Channel_2b = Channel_2bEntries.FirstOrDefault(x => x.Value == channelPlan.GetChannelBaudRate(PhysicalChannel.Channel_2b));
                    Channel_3a = Channel_3aEntries.FirstOrDefault(x => x.Value == channelPlan.GetChannelBaudRate(PhysicalChannel.Channel_3a));
                    Channel_3b = Channel_3bEntries.FirstOrDefault(x => x.Value == channelPlan.GetChannelBaudRate(PhysicalChannel.Channel_3b));
                }
                if (UIDeviceRules.IsPM1ChannelSupported(Device.Model))
                {
                    RFChannel = RFChannels.FirstOrDefault(x => x.Value == Device.RFChannel?.Value);
                }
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

                SelectedCommunicationPriority = CommunicationPriorities.FirstOrDefault(x => x.Value == Device.CommunicationPrioritySsmIcon250Lte.Value);

                CommunicationPriorityBandsSetup.Bind(Device);

                var deviceStatus = Device.Status.Value;
                IsWarningStatusNONMDependentSequenceVisible = deviceStatus != DeviceStatus.Maintenance && deviceStatus != DeviceStatus.Normal;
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
                    SimTelephoneNumber = Device.SimTelephoneNumber.Value;
                    SimPinValue = Device.SimPin.Value.FormatAsMinimumFourDigitsPin();
                    APN = Device.Apn.Value;
                    Username = Device.Username.Value;
                    Password = Device.Password.Value;
                }
                else
                {
                    SimICCID = Device.ICCIDExternalSim.Value;
                    SimTelephoneNumber = Device.SimTelephoneNumber2.Value;
                    SimPinValue = Device.SimPin2.Value.FormatAsMinimumFourDigitsPin();
                    APN = Device.Apn2.Value;
                    Username = Device.Username2.Value;
                    Password = Device.Password2.Value;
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

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            BeginInvokeOnMainThread(() =>
            {
                if (activityDB.PM1RFMode.IsValid)
                    PM1RFMode = activityDB.PM1RFMode.Value ?? false;

                if (activityDB.AwakeningTime1.IsValid)
                    WakeUps.AwakeningTime1 = activityDB.AwakeningTime1.Value;

                if (activityDB.AwakeningTime2.IsValid)
                    WakeUps.AwakeningTime2 = activityDB.AwakeningTime2.Value;

                if (activityDB.AwakeningTime3.IsValid)
                    WakeUps.AwakeningTime3 = activityDB.AwakeningTime3.Value;

                if (activityDB.AwakeningTime4.IsValid)
                    WakeUps.AwakeningTime4 = activityDB.AwakeningTime4.Value;

                if (activityDB.WakeUpDuration.IsValid)
                    WakeUpDurationMinutes = activityDB.WakeUpDuration.Value;

                if (activityDB.WakeUpRandomInterval.IsValid)
                    RandomisationStartInterval = activityDB.WakeUpRandomInterval.Value;

                if (activityDB.PLMN.IsValid)
                    PLMN = activityDB.PLMN.Value;

                if (activityDB.SACCommunicationEnabled.IsValid)
                    SACCommunicationEnabled = activityDB.SACCommunicationEnabled.Value ?? false;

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

                if (activityDB.RemoteClient1.IsValid)
                    ClientItem1.Bind(activityDB.RemoteClient1.Value, Device.Client1.Value);

                if (activityDB.RemoteClient2.IsValid)
                    ClientItem2.Bind(activityDB.RemoteClient2.Value, Device.Client2.Value);

                if (activityDB.PhysicalChannelInformationPlan.IsValid)
                {
                    Channel_1a = Channel_1aEntries.FirstOrDefault(x => x.Value == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannel.Channel_1a));
                    Channel_1b = Channel_1bEntries.FirstOrDefault(x => x.Value == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannel.Channel_1b));
                    Channel_2a = Channel_2aEntries.FirstOrDefault(x => x.Value == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannel.Channel_2a));
                    Channel_2b = Channel_2bEntries.FirstOrDefault(x => x.Value == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannel.Channel_2b));
                    Channel_3a = Channel_3aEntries.FirstOrDefault(x => x.Value == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannel.Channel_3a));
                    Channel_3b = Channel_3bEntries.FirstOrDefault(x => x.Value == activityDB.PhysicalChannelInformationPlan.Value.GetChannelBaudRate(PhysicalChannel.Channel_3b));
                }

                //if (activityDB.PushFrequency1.IsValid)
                //    PushFrequency1.SetValue(activityDB.PushFrequency1.Value);
                //if (activityDB.PushFrequency2.IsValid)
                //    PushFrequency2.SetValue(activityDB.PushFrequency2.Value);
            });
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.IsSacCommunicationEnabled.Value = SACCommunicationEnabled;
            WakeUps.OnSetupActivityForWriting(values);
            values.WakeUpDurationMinutes.Value = WakeUpDurationMinutes;
            values.PM1RandomAwakeningTime.Value = RandomisationStartInterval;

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

            values.Apn.Value = APN;
            values.NBIoTMode.Value = NBIoTMode.Value;
            values.PairingCommunicationModule.Value = PairingCommunicationModuleWriting.Value;
            values.PLMN.Value = PLMN;

            if (UIDeviceRules.IsPM1ChannelSupported(Device.Model))
            {
                values.RFChannel.Value = RFChannel.Value;
            }

            PhysicalChannelInformationPlan devicePlan = Stage.Device.PhysicalChannelInformationPlan.Value;
            values.PhysicalChannelInformationPlan.SetValue(new PhysicalChannelInformationPlan());
            values.PhysicalChannelInformationPlan.Value.Content = devicePlan is not null ? devicePlan.Content : new PhysicalChannelInformationPlanFlags();

            if (values.PhysicalChannelInformationPlan.Value is not null)
            {
                Action<PhysicalChannel, TrnUIValue<PhysicalChannelBaudRate?>> normalizeChannel = (channel, uiChannel) =>
                {
                    PhysicalChannelBaudRate baudRate = uiChannel?.Value is not null ? uiChannel.Value.Value : PhysicalChannelBaudRate.Disabled;

                    values.PhysicalChannelInformationPlan.Value.SetChannelBaudRate(channel, baudRate);
                };

                normalizeChannel(PhysicalChannel.Channel_1a, Channel_1a);
                normalizeChannel(PhysicalChannel.Channel_1b, Channel_1b);
                normalizeChannel(PhysicalChannel.Channel_2a, Channel_2a);
                normalizeChannel(PhysicalChannel.Channel_2b, Channel_2b);
                normalizeChannel(PhysicalChannel.Channel_3a, Channel_3a);
                normalizeChannel(PhysicalChannel.Channel_3b, Channel_3b);
            }

            values.Username.Value = Username;
            values.Password.Value = Password;
            values.IPAddress.Value = HostAddress.IPAddress;
            values.Port.Value = HostAddress.Port?.ToString(CultureInfo.InvariantCulture);

            var client1 = ClientItem1.GetRemoteClient();
            values.Client1.SetValue(client1);

            var client2 = ClientItem2.GetRemoteClient();
            values.Client2.SetValue(client2);

            if (UIDeviceRules.IsPushSchedulerOnOpenedAndClosedValveSupported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOpenedAndClosedValve.SetValue(SettingsOnOpenedAndCloseValveSchedulerStrategies.RandomisationStartInterval.Value);
            }

            if (UIDeviceRules.IsPushSchedulerOnClosedValveSupported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnClosedValve.SetValue(SettingsOnClosedValveSchedulerStrategies.RandomisationStartInterval.Value);
            }

            if (UIDeviceRules.IsPushSchedulerOnOrphanStateSupported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnOrphanState.SetValue(SettingsOnOrphanStateSchedulerStrategies.RandomisationStartInterval.Value);
            }

            if (UIDeviceRules.IsPushScheduler1Supported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnScheduler1.SetValue(Settings1SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnScheduler1.SetValue(Settings1SchedulerStrategies.RandomisationStartInterval.Value);
            }

            if (UIDeviceRules.IsPushScheduler2Supported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnScheduler2.SetValue(Settings2SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnScheduler2.SetValue(Settings2SchedulerStrategies.RandomisationStartInterval.Value);
            }

            if (UIDeviceRules.IsPushScheduler3Supported(Stage.Device.Model))
            {
                values.PushSchedulerSettings1OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler1ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings2OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler2ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings3OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler3ExecutionTime.GetValueIfEnabled());
                values.PushSchedulerSettings4OnScheduler3.SetValue(Settings3SchedulerStrategies.PushScheduler4ExecutionTime.GetValueIfEnabled());

                values.PushSetupRandomisationStartIntervalOnScheduler3.SetValue(Settings3SchedulerStrategies.RandomisationStartInterval.Value);
            }

            values.PM1NetworkStatus.SetValue(new UniTSPM1NetworkStatusModeFlags());
            values.PM1NetworkStatus.Value.SetFlag(DLMSPM1NetworkStatusMode.RFMode, PM1RFMode);
            values.PM1NetworkStatus.Value.SetFlag(DLMSPM1NetworkStatusMode.InAffilazione, PM1IsAffiliated);

            if (UIDeviceRules.IsCommunicationPriorityFiorentiniSSMIcon250LTESupported(Stage.Device.Model))
                values.CommunicationPrioritySsmIcon250Lte.SetValue(SelectedCommunicationPriority.Value.Value);

            if (UIDeviceRules.IsCommunicationBandsSetupSupported(Stage.Device.Model))
            {
                CommunicationPriorityBandsSetup.OnSetupActivityForWriting(values);
            }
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

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> BuildChannelDataSource(PhysicalChannel channel)
        {
            TrnUIObservableCollection<PhysicalChannelBaudRate?> dsChannel = new TrnUIObservableCollection<PhysicalChannelBaudRate?>();
            dsChannel.Add(new TrnUIValue<PhysicalChannelBaudRate?>(null, string.Empty));

            DBEnum<PhysicalChannelBaudRate>.GetConstants().Each(channelBaudRate =>
            {
                if (PhysicalChannelInformationPlan.CanChannelHaveBaudRate(channel, channelBaudRate))
                {
                    string description = ClientResources.GetLocalizedDBDescription(channelBaudRate);
                    dsChannel.Add(channelBaudRate, description);
                }
            });

            return dsChannel;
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

        private bool _sacCommunicationEnabled;
        public bool SACCommunicationEnabled
        {
            get => _sacCommunicationEnabled;
            set
            {
                SetProperty(ref _sacCommunicationEnabled, value);
                WakeUps?.NotifyValidation();
                RaisePropertyChanged(nameof(WakeUpDurationMinutes));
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

        private bool _pm1RFMode;
        public bool PM1RFMode
        {
            get => _pm1RFMode;
            set
            {
                SetProperty(ref _pm1RFMode, value);
                RaisePropertyChanged(nameof(PM1RFMode));
            }
        }

        private bool _pm1IsAffiliated;
        public bool PM1IsAffiliated
        {
            get => _pm1IsAffiliated;
            set
            {
                SetProperty(ref _pm1IsAffiliated, value);
                RaisePropertyChanged(nameof(PM1IsAffiliated));
            }
        }

        private UniTSPM1NetworkStatusModeFlags _pm1NetworkStatus;
        public UniTSPM1NetworkStatusModeFlags PM1NetworkStatus
        {
            get => _pm1NetworkStatus;
            set
            {
                SetProperty(ref _pm1NetworkStatus, value);
                RaisePropertyChanged(nameof(PM1NetworkStatus));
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

        private string _simTelephoneNumber;
        public string SimTelephoneNumber
        {
            get => _simTelephoneNumber;
            set
            {
                SetProperty(ref _simTelephoneNumber, value);
                RaisePropertyChanged(nameof(SimTelephoneNumber));
            }
        }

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

        public GasHostAddressViewModel HostAddress { get; protected set; }

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> _Channel_1aEntries;
        public TrnUIObservableCollection<PhysicalChannelBaudRate?> Channel_1aEntries
        {
            get => _Channel_1aEntries;
            set => SetProperty(ref _Channel_1aEntries, value);
        }

        private TrnUIValue<PhysicalChannelBaudRate?> _Channel_1a;
        public TrnUIValue<PhysicalChannelBaudRate?> Channel_1a
        {
            get => _Channel_1a;
            set
            {
                SetProperty(ref _Channel_1a, value);
                RaisePropertyChanged(nameof(Channel_1a));
            }
        }

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> _Channel_1bEntries;
        public TrnUIObservableCollection<PhysicalChannelBaudRate?> Channel_1bEntries
        {
            get => _Channel_1bEntries;
            set => SetProperty(ref _Channel_1bEntries, value);
        }

        private TrnUIValue<PhysicalChannelBaudRate?> _Channel_1b;
        public TrnUIValue<PhysicalChannelBaudRate?> Channel_1b
        {
            get => _Channel_1b;
            set
            {
                SetProperty(ref _Channel_1b, value);
                RaisePropertyChanged(nameof(Channel_1b));
            }
        }

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> _Channel_2aEntries;
        public TrnUIObservableCollection<PhysicalChannelBaudRate?> Channel_2aEntries
        {
            get => _Channel_2aEntries;
            set => SetProperty(ref _Channel_2aEntries, value);
        }

        private TrnUIValue<PhysicalChannelBaudRate?> _Channel_2a;
        public TrnUIValue<PhysicalChannelBaudRate?> Channel_2a
        {
            get => _Channel_2a;
            set
            {
                SetProperty(ref _Channel_2a, value);
                RaisePropertyChanged(nameof(Channel_2a));
            }
        }

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> _Channel_2bEntries;
        public TrnUIObservableCollection<PhysicalChannelBaudRate?> Channel_2bEntries
        {
            get => _Channel_2bEntries;
            set => SetProperty(ref _Channel_2bEntries, value);
        }

        private TrnUIValue<PhysicalChannelBaudRate?> _Channel_2b;
        public TrnUIValue<PhysicalChannelBaudRate?> Channel_2b
        {
            get => _Channel_2b;
            set
            {
                SetProperty(ref _Channel_2b, value);
                RaisePropertyChanged(nameof(Channel_2b));
            }
        }

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> _Channel_3aEntries;
        public TrnUIObservableCollection<PhysicalChannelBaudRate?> Channel_3aEntries
        {
            get => _Channel_3aEntries;
            set => SetProperty(ref _Channel_3aEntries, value);
        }

        private TrnUIValue<PhysicalChannelBaudRate?> _Channel_3a;
        public TrnUIValue<PhysicalChannelBaudRate?> Channel_3a
        {
            get => _Channel_3a;
            set
            {
                SetProperty(ref _Channel_3a, value);
                RaisePropertyChanged(nameof(Channel_3a));
            }
        }

        private TrnUIObservableCollection<PhysicalChannelBaudRate?> _Channel_3bEntries;
        public TrnUIObservableCollection<PhysicalChannelBaudRate?> Channel_3bEntries
        {
            get => _Channel_3bEntries;
            set => SetProperty(ref _Channel_3bEntries, value);
        }

        private TrnUIValue<PhysicalChannelBaudRate?> _Channel_3b;
        public TrnUIValue<PhysicalChannelBaudRate?> Channel_3b
        {
            get => _Channel_3b;
            set
            {
                SetProperty(ref _Channel_3b, value);
                RaisePropertyChanged(nameof(Channel_3b));
            }
        }

        public GasClientItemViewModel ClientItem1 { get; protected set; }

        public GasClientItemViewModel ClientItem2 { get; protected set; }

        private TrnUIObservableCollection<CommunicationPriority?> _communicationPriorities;
        public TrnUIObservableCollection<CommunicationPriority?> CommunicationPriorities
        {
            get => _communicationPriorities;
            set => SetProperty(ref _communicationPriorities, value);
        }

        private TrnUIValue<CommunicationPriority?> _selectedCommunicationPriority;
        public TrnUIValue<CommunicationPriority?> SelectedCommunicationPriority
        {
            get => _selectedCommunicationPriority;
            set
            {
                SetProperty(ref _selectedCommunicationPriority, value);
                RaisePropertyChanged(nameof(SelectedCommunicationPriority));
            }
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

        public GasCommunicationPriorityBandsSetupViewModel CommunicationPriorityBandsSetup { get; protected set; }

        private bool _isWarningStatusNONMDependentSequenceVisible;
        public bool IsWarningStatusNONMDependentSequenceVisible
        {
            get => _isWarningStatusNONMDependentSequenceVisible;
            set => SetProperty(ref _isWarningStatusNONMDependentSequenceVisible, value);
        }

        public TrnTaskDelegateCommand CommunicationTestCommand { get; }

        private bool CanExecuteCommunicationTest()
        {
            return true;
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

        public TrnTaskDelegateCommand PM1PushDataCommand { get; }

        private bool CanExecutePM1PushData()
        {
            return Device.PM1NetworkStatus.Value?.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ?? false;
        }

        private async Task ExecutePM1PushData()
        {
            try
            {
                IDeviceActivity activity = Stage.CreateActivityIfNeeded(DeviceActivityCode.PushData);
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
    }
}