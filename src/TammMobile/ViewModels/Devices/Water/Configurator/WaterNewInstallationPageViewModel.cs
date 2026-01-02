using System;
using System.Globalization;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices.Water.Configurator.Communication;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Water.Configurator
{
    public class WaterNewInstallationPageViewModel : DeviceActivityBaseViewModel
    {
        public WaterNewInstallationPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.Installation)
        {
            CommunicationTestWithParametersCommand = new TrnTaskDelegateCommand(ExecuteCommunicationTestWithParameters, CanExecuteCommunicationTest);
            CommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteCommunicationTest, CanExecuteCommunicationTest);
            ForceLoraJoinCommand = new TrnTaskDelegateCommand(ExecuteForceLoraJoin, CanExecuteForceLoraJoin);
            ForceRadioOnCommand = new TrnTaskDelegateCommand(ExecuteForceRadioOn, CanExecuteForceRadioOn);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "InstallationPageTitle".GetClientResource();

                Xamarin.Forms.Device.StartTimer(new TimeSpan(0, 0, 1), () =>
                {
                    BeginInvokeOnMainThread(() => ClockSynchronization = DateTime.Now.AsFormattedDateTimeString());
                    return true;
                });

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
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForGmtOffset(nameof(GmtOffset), () => GmtOffset, () => Device);
            Rules.AddValidationRulesForDstOffset(nameof(DstOffset), () => DstOffset, () => Device);

            Rules.AddValidationRulesForPLMN(nameof(PLMN), () => PLMN, () => Device);

            Rules.AddValidationRulesForAPN(nameof(APN), () => APN, true, () => Device);

            Rules.AddValidationRulesForIpAddress(nameof(IPAddress), () => IPAddress, () => Device);
            Rules.AddValidationRulesForIpPort(nameof(Port), () => Port, () => Device);

            Rules.AddValidationForLeakageThreshold(nameof(LeakageThreshold), () => LeakageThreshold, () => Device);
            Rules.AddValidationForInverseFluxThreshold(nameof(InverseFluxThreshold), () => InverseFluxThreshold, () => Device);
            Rules.AddValidationRulesForFreezingThreshold(nameof(FreezingThreshold), () => FreezingThreshold, () => Device);

            Rules.AddValidationRulesForNightConsumptionThreshold(nameof(NightConsumptionThreshold), () => NightConsumptionThreshold, () => Device);
            Rules.AddValidationRulesForNightConsumptionStartHour(nameof(NightConsumptionStartHour), () => Convert.ToByte(NightConsumptionStartHour.Value.TotalHours, CultureInfo.InvariantCulture), () => Device);
            Rules.AddValidationRulesForNightConsumptionEndHour(nameof(NightConsumptionEndHour), () => Convert.ToByte(NightConsumptionEndHour.Value.TotalHours, CultureInfo.InvariantCulture), () => Device);
            Rules.AddValidationRulesForNightConsumptionRemainingDaysOfLimitation(nameof(NightConsumptionRemainingDaysOfLimitation), () => NightConsumptionRemainingDaysOfLimitation, () => Device);

            Rules.AddValidationRulesForHourlyConsumptionThreshold(nameof(HourlyConsumptionThreshold), () => HourlyConsumptionThreshold, () => Device);
            Rules.AddValidationRulesForZeroConsumptionThreshold(nameof(ZeroConsumptionThreshold), () => ZeroConsumptionThreshold, () => Device);
            Rules.AddValidationRulesForZeroConsumptionDays(nameof(ZeroConsumptionDays), () => ZeroConsumptionDays, () => Device);

        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                var waterDeviceValues = Device.Water;

                ClockSynchronization = Device.LocalDateTime.Value.AsFormattedDateTimeString();

                GmtOffset = waterDeviceValues.GmtOffset.Value;
                DstOffset = waterDeviceValues.DstOffset.Value;

                LeakageThreshold = waterDeviceValues.LeakageThreshold.Value;
                InverseFluxThreshold = waterDeviceValues.InverseFluxThreshold.Value;
                FreezingThreshold = waterDeviceValues.FreezingThreshold.Value;

                DisplayDataVisualization = waterDeviceValues.DisplayDataVisualization.Value;

                //Card Sim
                PLMN = Device.PLMN.Value;

                //Card Rete
                APN = Device.Apn.Value;

                //Card Comunicazione
                IPAddress = Device.IPAddress.Value;
                Port = Device.Port.Value;

                //Card Setup consumo notturno
                NightConsumptionThreshold = waterDeviceValues.NightConsumptionThreshold.Value;
                NightConsumptionStartHour = TimeSpan.FromHours(waterDeviceValues.NightConsumptionStartHour.Value);
                NightConsumptionEndHour = TimeSpan.FromHours(waterDeviceValues.NightConsumptionEndHour.Value);
                NightConsumptionRemainingDaysOfLimitation = waterDeviceValues.NightConsumptionRemainingDaysOfLimitation.Value;

                //Card setup consumo
                HourlyConsumptionThreshold = waterDeviceValues.HourlyConsumptionThreshold.Value;
                ZeroConsumptionThreshold = waterDeviceValues.ZeroConsumptionThreshold.Value;
                ZeroConsumptionDays = waterDeviceValues.ZeroConsumptionDays.Value;
            }

            Validate();
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            BeginInvokeOnMainThread(() =>
            {

            });
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.LocalDateTime.Value = DateTime.Now;

            if (UIDeviceRules.IsGmtOffsetSupported(device.Model))
                values.Water.GmtOffset.Value = GmtOffset;

            if (UIDeviceRules.IsDstOffsetSupported(device.Model))
                values.Water.DstOffset.Value = DstOffset;

            if (UIDeviceRules.IsLeakageThresholdWaterSupported(device.Model))
                values.Water.LeakageThreshold.Value = LeakageThreshold.Value;

            if (UIDeviceRules.IsInverseFluxThresholdWaterSupported(device.Model))
                values.Water.InverseFluxThreshold.Value = InverseFluxThreshold.Value;

            if (UIDeviceRules.IsFreezingThresholdSupported(device.Model))
                values.Water.FreezingThreshold.Value = FreezingThreshold.Value;

            if (UIDeviceRules.IsDisplayDataVisualizationWaterSupported(device.Model))
                values.Water.DisplayDataVisualization.Value = DisplayDataVisualization;

            if (UIDeviceRules.IsCommunicationInsideInstallationSupported(device.Model))
            {
                if (UIDeviceRules.IsClient1Supported(device.Model))
                {
                    values.IPAddress.Value = IPAddress;
                    values.Port.Value = Port;
                }

                if (UIDeviceRules.IsAPNSupported(device.Model))
                    values.Apn.Value = APN;

                if (UIDeviceRules.IsPLMNSupported(device.Model))
                    values.PLMN.Value = PLMN;
            }

            if (UIDeviceRules.IsNightConsumptionThresholdSupported(device.Model))
                values.Water.NightConsumptionThreshold.Value = NightConsumptionThreshold.Value;

            if (UIDeviceRules.IsNightConsumptionStartHourSupported(device.Model))
                values.Water.NightConsumptionStartHour.Value = Convert.ToByte(NightConsumptionStartHour.Value.TotalHours, CultureInfo.InvariantCulture);

            if (UIDeviceRules.IsNightConsumptionEndHourSupported(device.Model))
                values.Water.NightConsumptionEndHour.Value = Convert.ToByte(NightConsumptionEndHour.Value.TotalHours, CultureInfo.InvariantCulture);

            if (UIDeviceRules.IsNightConsumptionRemainingDaysOfLimitationSupported(device.Model))
                values.Water.NightConsumptionRemainingDaysOfLimitation.Value = NightConsumptionRemainingDaysOfLimitation.Value;

            if (UIDeviceRules.IsHourlyConsumptionThresholdSupported(device.Model))
                values.Water.HourlyConsumptionThreshold.Value = HourlyConsumptionThreshold.Value;

            if (UIDeviceRules.IsZeroConsumptionThresholdSupported(device.Model))
                values.Water.ZeroConsumptionThreshold.Value = ZeroConsumptionThreshold.Value;

            if (UIDeviceRules.IsZeroConsumptionDaysSupported(device.Model))
                values.Water.ZeroConsumptionDays.Value = ZeroConsumptionDays.Value;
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

        private short _gmtOffset;
        public short GmtOffset
        {
            get => _gmtOffset;
            set
            {
                SetProperty(ref _gmtOffset, value);
                Validate(nameof(GmtOffset));
            }
        }

        private byte _dstOffset;
        public byte DstOffset
        {
            get => _dstOffset;
            set
            {
                SetProperty(ref _dstOffset, value);
                Validate(nameof(DstOffset));
            }
        }

        private byte? _leakageThreshlod;
        public byte? LeakageThreshold
        {
            get => _leakageThreshlod;
            set
            {
                SetProperty(ref _leakageThreshlod, value);
                Validate(nameof(LeakageThreshold));
            }
        }

        private byte? _inverseFluxThreshlod;
        public byte? InverseFluxThreshold
        {
            get => _inverseFluxThreshlod;
            set
            {
                SetProperty(ref _inverseFluxThreshlod, value);
                Validate(nameof(InverseFluxThreshold));
            }
        }

        private byte? _freezingThreshold;
        public byte? FreezingThreshold
        {
            get => _freezingThreshold;
            set
            {
                SetProperty(ref _freezingThreshold, value);
                Validate(nameof(FreezingThreshold));
            }
        }

        private bool _displayDataVisualization;
        public bool DisplayDataVisualization
        {
            get => _displayDataVisualization;
            set
            {
                SetProperty(ref _displayDataVisualization, value);
                RaisePropertyChanged(nameof(DisplayDataVisualization));
            }
        }

        private string _apn;
        public string APN
        {
            get => _apn;
            set
            {
                SetProperty(ref _apn, value);
                Validate(nameof(APN));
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

        private string _ip;
        public string IPAddress
        {
            get => _ip;
            set
            {
                SetProperty(ref _ip, value);
                Validate(nameof(IPAddress));
            }
        }

        private string _port;
        public string Port
        {
            get => _port;
            set
            {
                SetProperty(ref _port, value);
                Validate(nameof(Port));
            }
        }

        private byte? _nightConsumptionThreshold;
        public byte? NightConsumptionThreshold
        {
            get => _nightConsumptionThreshold;
            set
            {
                SetProperty(ref _nightConsumptionThreshold, value);
                Validate(nameof(NightConsumptionThreshold));
            }
        }

        private TimeSpan? _nightConsumptionStartHour;
        public TimeSpan? NightConsumptionStartHour
        {
            get => _nightConsumptionStartHour;
            set
            {
                SetProperty(ref _nightConsumptionStartHour, value);
                Validate(nameof(NightConsumptionStartHour));
            }
        }

        private TimeSpan? _nightConsumptionEndHour;
        public TimeSpan? NightConsumptionEndHour
        {
            get => _nightConsumptionEndHour;
            set
            {
                SetProperty(ref _nightConsumptionEndHour, value);
                Validate(nameof(NightConsumptionEndHour));
            }
        }

        private byte? _nightConsumptionRemainingDaysOfLimitation;
        public byte? NightConsumptionRemainingDaysOfLimitation
        {
            get => _nightConsumptionRemainingDaysOfLimitation;
            set
            {
                SetProperty(ref _nightConsumptionRemainingDaysOfLimitation, value);
                Validate(nameof(NightConsumptionRemainingDaysOfLimitation));
            }
        }

        private ushort? _hourlyConsumptionThreshold;
        public ushort? HourlyConsumptionThreshold
        {
            get => _hourlyConsumptionThreshold;
            set
            {
                SetProperty(ref _hourlyConsumptionThreshold, value);
                Validate(nameof(HourlyConsumptionThreshold));
            }
        }

        private ushort? _zeroConsumptionThreshold;
        public ushort? ZeroConsumptionThreshold
        {
            get => _zeroConsumptionThreshold;
            set
            {
                SetProperty(ref _zeroConsumptionThreshold, value);
                Validate(nameof(ZeroConsumptionThreshold));
            }
        }

        private ushort? _zeroConsumptionDays;
        public ushort? ZeroConsumptionDays
        {
            get => _zeroConsumptionDays;
            set
            {
                SetProperty(ref _zeroConsumptionDays, value);
                Validate(nameof(ZeroConsumptionDays));
            }
        }

        public TrnTaskDelegateCommand CommunicationTestWithParametersCommand { get; }
        public TrnTaskDelegateCommand CommunicationTestCommand { get; }
        public TrnTaskDelegateCommand ForceLoraJoinCommand { get; }
        public TrnTaskDelegateCommand ForceRadioOnCommand { get; }

        private bool CanExecuteCommunicationTest()
        {
            return true;
        }

        private async Task ExecuteCommunicationTestWithParameters()
        {
            try
            {
                var sacCommunicationTestNavigationParameters = new WaterSacCommunicationTestWithParameters(new TrnDialogParameters());
                var result = await Navigation.ShowWaterSacCommunicationTestWithCommunicationParametersDialogAsync(sacCommunicationTestNavigationParameters);

                var resultParameters = new WaterSacCommunicationTestWithParameters(result.Parameters);

                var performer = new CommunicationTestActivityPerformer(Stage);

                IDeviceValues values = performer.Activity.ValuesForWriting;
                //values.SacCommunicationTestWithCommunicationParameterManualDelay.Value = resultParameters.ManualCommunicationDelay;
                values.SacCommunicationTestWithCommunicationParameterManualPushIndex.Value = resultParameters.ManualCommunicationPushIndex;

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private async Task ExecuteCommunicationTest()
        {
            try
            {
                var performer = new CommunicationTestActivityPerformer(Stage);

                IDeviceValues values = performer.Activity.ValuesForWriting;

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool CanExecuteForceLoraJoin()
        {
            return Device.Model.Supports(UIModelParam.FORCE_LORA_JOIN);
        }

        private async Task ExecuteForceLoraJoin()
        {
            try
            {
                var activity = Stage.CreateActivityIfNeeded(DeviceActivityCode.ForceLoraJoin);

                var performer = new SmartDeviceActivityPerformerViewModel(Stage, activity);

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private bool CanExecuteForceRadioOn()
        {
            return Device.Model.Supports(UIModelParam.FORCE_RADIO_ON);
        }

        private async Task ExecuteForceRadioOn()
        {
            try
            {
                var activity = Stage.CreateActivityIfNeeded(DeviceActivityCode.ForceRadioOn);

                var performer = new SmartDeviceActivityPerformerViewModel(Stage, activity);

                await ProceedAsync(performer);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }
}
