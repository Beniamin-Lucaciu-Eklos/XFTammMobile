//using Bogus.DataSets;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Water;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices.Water.Configurator.Communication;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Xamarin.Forms.Internals;

namespace TammMobile.ViewModels.Devices.Water.Configurator
{
    public class WaterCommunicationManagementPageViewModel : DeviceActivityBaseViewModel
    {
        public WaterCommunicationManagementPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.CommunicationManagement)
        {
            CommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteCommunicationTest, CanExecuteCommunicationTest);
            CommunicationTestWithParametersCommand = new TrnTaskDelegateCommand(ExecuteCommunicationTestWithParameters, CanExecuteCommunicationTest);
            ForceLoraJoinCommand = new TrnTaskDelegateCommand(ExecuteForceLoraJoin, CanExecuteForceLoraJoin);
            ForceRadioOnCommand = new TrnTaskDelegateCommand(ExecuteForceRadioOn, CanExecuteForceRadioOn);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "CommunicationManagementPageTitle".GetClientResource();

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

            Rules.AddValidationRulesForPLMN(nameof(PLMN), () => PLMN, () => Device);

            Rules.AddValidationRulesForAPN(nameof(APN), () => APN, true, () => Device);

            Rules.AddValidationRulesForIpAddress(nameof(IPAddress), () => IPAddress, () => Device);
            Rules.AddValidationRulesForIpPort(nameof(Port), () => Port, () => Device);

            Rules.AddValidationRulesForLoRaRadioModuleEnabled(nameof(LoRaRadioModuleEnabled), () => LoRaRadioModuleEnabled, () => Device);
            Rules.AddValidationRulesForLoRaSpreadingFactorEnabled(nameof(LoRaSpreadingFactorEnabled), () => LoRaSpreadingFactorEnabled, () => Device);
            Rules.AddValidationRulesForLoRaHourlyDataTransmissionEnabled(nameof(LoRaHourlyDataTransmissionEnabled), () => LoRaHourlyDataTransmissionEnabled, () => Device);
            Rules.AddValidationRulesForLoRaDailyTransmissionsMode(nameof(LoRaDailyTransmissionModes), () => LoRaDailyTransmissionModes, () => Device);

            // TODO [Remira]: add validation logic for WMBus
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
                BindPlmnAndApn();

                BindCommunicationCard();

                BindWMBusModule();

                BindLoraModule();

                BindNbiotTransmissionCard();
            }

            Validate();
        }

        private void BindPlmnAndApn()
        {
            //Card Sim
            PLMN = Device.PLMN.Value;

            //Card Rete
            APN = Device.Apn.Value;
        }

        private void BindNbiotTransmissionCard()
        {
            var waterDeviceValues = Device.Water;

            NBIoTCommunicationEnabled = waterDeviceValues.NBIoTCommunicationEnabled.Value;
        }

        private void BindCommunicationCard()
        {
            IPAddress = Device.IPAddress.Value;
            Port = Device.Port.Value;
        }

        private void BindLoraModule()
        {
            var waterDeviceValues = Device.Water;

            LoRaRadioModuleEnabled = waterDeviceValues.LoRaRadioModuleEnabled.Value;
            LoRaSpreadingFactorEnabled = waterDeviceValues.LoraSpreadingFactorEnabled.Value;
            LoRaHourlyDataTransmissionEnabled = waterDeviceValues.LoraHourlyDataTransmissionEnabled.Value;
            LoRaDailyTransmissionModes = PrepareTransmissionDaysForLoRaModule(waterDeviceValues);
        }

        private void BindWMBusModule()
        {
            var waterDeviceValues = Device.Water;

            //TODO [Remira]: transform numeric properties as formatted string?

            WMBusRadioModuleEnabled = waterDeviceValues.WMbusRadioModuleEnabled.Value;
            WMBusTransmissionInterval = waterDeviceValues.WMBusTransmissionInterval.Value;
            WMBusTransmissionStartHour = TimeSpan.FromHours(waterDeviceValues.WMBusTransmissionStartHour.Value);
            WMBusTransmissionEndHour = TimeSpan.FromHours(waterDeviceValues.WMBusTransmissionEndHour.Value);
            WMBusMonthsOfTransmission = PrepareTransmissionMonthsForWMBusModule(waterDeviceValues);
            WMBusDaysOfTransmission = PrepareTransmissionDaysForWMBusModule(waterDeviceValues);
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

            if (UIDeviceRules.IsWMBusRadioModuleSupported(device.Model))
                values.Water.WMbusRadioModuleEnabled.Value = WMBusRadioModuleEnabled;

            if (UIDeviceRules.IsWMBusTransmissionSetupSupported(device.Model))
            {
                values.Water.WMBusDaysOfTransmission.Value = WMBusDaysOfTransmission.Select(x => x.IsChecked).ToList();
                values.Water.WMBusMonthsOfTransmission.Value = WMBusMonthsOfTransmission.Select(x => x.IsChecked).ToList();
                values.Water.WMBusTransmissionInterval.Value = WMBusTransmissionInterval;
                values.Water.WMBusTransmissionStartHour.Value = Convert.ToByte(WMBusTransmissionStartHour.TotalHours, CultureInfo.InvariantCulture);
                values.Water.WMBusTransmissionEndHour.Value = Convert.ToByte(WMBusTransmissionEndHour.TotalHours, CultureInfo.InvariantCulture);

            }

            if (UIDeviceRules.IsLoraRadioSignalSupported(device.Model))
                values.Water.LoRaRadioModuleEnabled.Value = LoRaRadioModuleEnabled;

            if (UIDeviceRules.IsLoraSpreadingFactorSupported(device.Model))
                values.Water.LoraSpreadingFactorEnabled.Value = LoRaSpreadingFactorEnabled;

            if (UIDeviceRules.IsLoraHourlyDataTransmissionSupported(device.Model))
                values.Water.LoraHourlyDataTransmissionEnabled.Value = LoRaHourlyDataTransmissionEnabled;

            if (UIDeviceRules.IsLoraDailyTransmissionsSupported(device.Model))
                values.Water.LoraDailyTransmission.Value = (ushort)LoRaDailyTransmissionModes.FirstOrDefault(e => e.IsChecked)?.Id;

            if (UIDeviceRules.IsNBIoTConfigWaterSupported(device.Model))
                values.Water.NBIoTCommunicationEnabled.Value = NBIoTCommunicationEnabled;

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

        private bool _wmBusRadioModuleEnabled;
        public bool WMBusRadioModuleEnabled
        {
            get => _wmBusRadioModuleEnabled;
            set
            {
                SetProperty(ref _wmBusRadioModuleEnabled, value);
                Validate(nameof(WMBusRadioModuleEnabled));
            }
        }

        private ObservableCollection<TrnCheckableItem> _wmBusMonthsOfTransmission;
        public ObservableCollection<TrnCheckableItem> WMBusMonthsOfTransmission
        {
            get => _wmBusMonthsOfTransmission;
            set
            {
                SetProperty(ref _wmBusMonthsOfTransmission, value);
                Validate(nameof(WMBusMonthsOfTransmission));
            }
        }

        private ObservableCollection<TrnCheckableItem> _wmBusDaysOfTransmission;
        public ObservableCollection<TrnCheckableItem> WMBusDaysOfTransmission
        {
            get => _wmBusDaysOfTransmission;
            set
            {
                SetProperty(ref _wmBusDaysOfTransmission, value);
                Validate(nameof(WMBusDaysOfTransmission));
            }
        }

        private TrnCheckableItem _wmBusSelectedDayOfTransmission;
        public TrnCheckableItem WmBusSelectedDayOfTransmission
        {
            get => _wmBusSelectedDayOfTransmission;
            set
            {
                SetProperty(ref _wmBusSelectedDayOfTransmission, value);
                Validate(nameof(WmBusSelectedDayOfTransmission));
            }
        }

        private ushort _wmBusTransmissionInterval;
        public ushort WMBusTransmissionInterval
        {
            get => _wmBusTransmissionInterval;
            set
            {
                SetProperty(ref _wmBusTransmissionInterval, value);
                Validate(nameof(WMBusTransmissionInterval));
            }
        }

        private TimeSpan _wmBusTransmissionStartHour;
        public TimeSpan WMBusTransmissionStartHour
        {
            get => _wmBusTransmissionStartHour;
            set
            {
                SetProperty(ref _wmBusTransmissionStartHour, value);
                Validate(nameof(WMBusTransmissionStartHour));
            }
        }

        private TimeSpan _wmBusTransmissionEndHour;
        public TimeSpan WMBusTransmissionEndHour
        {
            get => _wmBusTransmissionEndHour;
            set
            {
                SetProperty(ref _wmBusTransmissionEndHour, value);
                Validate(nameof(WMBusTransmissionEndHour));
            }
        }

        private bool _loRaRadioModuleEnabled;
        public bool LoRaRadioModuleEnabled
        {
            get => _loRaRadioModuleEnabled;
            set
            {
                SetProperty(ref _loRaRadioModuleEnabled, value);
                Validate(nameof(LoRaRadioModuleEnabled));
            }
        }

        private bool _loRaSpreadingFactorEnabled;
        public bool LoRaSpreadingFactorEnabled
        {
            get => _loRaSpreadingFactorEnabled;
            set
            {
                SetProperty(ref _loRaSpreadingFactorEnabled, value);
                Validate(nameof(LoRaSpreadingFactorEnabled));
            }
        }

        private bool _loRaHourlyDataTransmissionEnabled;
        public bool LoRaHourlyDataTransmissionEnabled
        {
            get => _loRaHourlyDataTransmissionEnabled;
            set
            {
                SetProperty(ref _loRaHourlyDataTransmissionEnabled, value);
                Validate(nameof(LoRaHourlyDataTransmissionEnabled));
            }
        }

        private ObservableCollection<TrnCheckableItem> _loRaDailyTransmissionModes;
        public ObservableCollection<TrnCheckableItem> LoRaDailyTransmissionModes
        {
            get => _loRaDailyTransmissionModes;
            set
            {
                SetProperty(ref _loRaDailyTransmissionModes, value);
                Validate(nameof(LoRaDailyTransmissionModes));
            }
        }

        private bool _nBIoTCommunicationEnabled;
        public bool NBIoTCommunicationEnabled
        {
            get => _nBIoTCommunicationEnabled;
            set
            {
                SetProperty(ref _nBIoTCommunicationEnabled, value);
                Validate(nameof(NBIoTCommunicationEnabled));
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

        public TrnTaskDelegateCommand CommunicationTestCommand { get; }
        public TrnTaskDelegateCommand CommunicationTestWithParametersCommand { get; }
        public TrnTaskDelegateCommand ForceLoraJoinCommand { get; }
        public TrnTaskDelegateCommand ForceRadioOnCommand { get; }

        private ObservableCollection<TrnCheckableItem> PrepareTransmissionDaysForWMBusModule(WaterDeviceValues waterDeviceValues)
        {
            var collection = new ObservableCollection<TrnCheckableItem>();

            if (waterDeviceValues.WMBusDaysOfTransmission.Value?.Count == 7)
            {
                try
                {
                    string[] dayNames;

                    if (CultureInfo.CurrentCulture.Name.StartsWith("en"))
                    {
                        dayNames = new[] { "Monday", "Tuesday", "Wednesday", "Thursday",
                        "Friday", "Saturday", "Sunday" };
                    }
                    else
                    {
                        dayNames = new[] { "Lunedì", "Martedì", "Mercoledì", "Giovedì",
                        "Venerdì", "Sabato", "Domenica" };
                    }

                    var daysOfTransmission = waterDeviceValues.WMBusDaysOfTransmission.Value.Take(7).ToArray();

                    var combinedDays = dayNames.Zip(daysOfTransmission, (day, isChecked) => new TrnCheckableItem
                    {
                        Name = day,
                        IsChecked = isChecked
                    });
                    combinedDays.ForEach(e => collection.Add(e));
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }
            }

            return collection;
        }

        private ObservableCollection<TrnCheckableItem> PrepareTransmissionMonthsForWMBusModule(WaterDeviceValues waterDeviceValues)
        {
            var collection = new ObservableCollection<TrnCheckableItem>();

            if (waterDeviceValues.WMBusMonthsOfTransmission.Value?.Count == 12)
            {
                try
                {
                    string[] monthNames = CultureInfo.CurrentCulture.DateTimeFormat.MonthNames.Take(12).ToArray();

                    var monthsOfTransmission = waterDeviceValues.WMBusMonthsOfTransmission.Value.Take(12).ToArray();

                    var combinedMonths = monthNames.Zip(monthsOfTransmission, (month, isChecked) => new TrnCheckableItem
                    {
                        Name = month,
                        IsChecked = isChecked
                    });
                    combinedMonths.ForEach(e => collection.Add(e));
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex);
                }
            }

            return collection;
        }

        private ObservableCollection<TrnCheckableItem> PrepareTransmissionDaysForLoRaModule(WaterDeviceValues waterDeviceValues)
        {
            var selectedValue = waterDeviceValues.LoraDailyTransmission.Value;

            return new ObservableCollection<TrnCheckableItem>
            {
                new () { Id = 1, Name = "1", IsChecked = selectedValue == 1 },
                new () { Id = 2, Name = "2", IsChecked = selectedValue == 2 },
                new () { Id = 4, Name = "4", IsChecked = selectedValue == 4 },
            };
        }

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