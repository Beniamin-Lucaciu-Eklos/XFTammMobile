using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using TammMobile.ViewModels.Devices.Activities;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasBatteryChangeForCtrPageViewModel : DeviceActivityBaseViewModel, IPendingCapable
    {
        private static ConcurrentStack<SequenceModelParam> _stackCurrentModelParam;

        public GasBatteryChangeForCtrPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.BatteryChange)
        {
            _stackCurrentModelParam = new ConcurrentStack<SequenceModelParam>();
            CreateCommands();
            //_stackCurrentModelParam.Push(SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH);
        }

        private void CreateCommands()
        {
            FiorentiniHMM4Button1Command = new TrnTaskDelegateCommand(ExecuteFiorentiniHMM4Button1Async);
            FiorentiniHMM4Button2Command = new TrnTaskDelegateCommand(ExecuteFiorentiniHMM4Button2Async);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "BatteryChangePageTitle".GetClientResource();
                base.OnInitialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            Batteries = new TrnUIObservableCollection<DeviceBattery?>();
            BatteriesType = new TrnUIObservableCollection<BatteryType?>();

            if (UIDeviceRules.IsBatteryChangeCTRSupported(Device.Model)
                || UIDeviceRules.IsBatteryChangeFiorentiniHMSupported(Device.Model))
            {
                if (UIDeviceRules.IsBatteryM1ChangeCTRSupported(Device.Model))
                {
                    Batteries.Add(DeviceBattery.M1, Resources.Client.Resources.BatteryM1CTR);
                    BatteriesType.Add(BatteryType.Single, Resources.Client.Resources.BatteryType_Single);
                }
                if (UIDeviceRules.IsBatteryM2ChangeCTRSupported(Device.Model))
                {
                    Batteries.Add(DeviceBattery.M2, Resources.Client.Resources.BatteryM2CTR);
                    BatteriesType.Add(BatteryType.Single, Resources.Client.Resources.BatteryType_Single);
                }
                if (UIDeviceRules.IsBatteryM3ChangeCTRSupported(Device.Model))
                {
                    Batteries.Add(DeviceBattery.M3, Resources.Client.Resources.BatteryM3CTR);
                    BatteriesType.Add(BatteryType.Single, Resources.Client.Resources.BatteryType_Single);
                }
                if (UIDeviceRules.IsBatteryM4ChangeCTRSupported(Device.Model))
                {
                    Batteries.Add(DeviceBattery.M4, Resources.Client.Resources.BatteryM4CTR);
                    BatteriesType.Add(BatteryType.Single, Resources.Client.Resources.BatteryType_Single);
                }

                AssignIsProceedEnabled();
            }
            else if (UIDeviceRules.IsBatteryChangeFiorentiniExplorerMiniSupported(Device.Model))
            {
                Batteries.Add(DeviceBattery.M1, Resources.Client.Resources.BatteryEVCD);
                Batteries.Add(DeviceBattery.M4, Resources.Client.Resources.BatteryModem);

                BatteriesType.Add(BatteryType.Single, Resources.Client.Resources.BatteryType_Single);
                BatteriesType.Add(BatteryType.Double, Resources.Client.Resources.BatteryType_Double);
            }
            else if (UIDeviceRules.IsBatteryChangeMeterItaliaEcor4Supported(Device.Model)
                || UIDeviceRules.IsBatteryChangeCplConcordiaF4Supported(Device.Model))
            {
                Batteries.Add(DeviceBattery.M1, Resources.Client.Resources.BatteryEVCD);
                BatteriesType.Add(BatteryType.Single, Resources.Client.Resources.BatteryType_Single);
            }
        }

        protected override void AddRules()
        {
            base.AddRules();

            if (IsChoosingBatteriesAllowed())
            {
                Rules.AddValidationRulesForSelectedBattery(nameof(SelectedBattery), () => SelectedBattery);

                Rules.AddValidationRulesForSelectedBatteryType(nameof(SelectedBatteryType), () => SelectedBatteryType);

                Rules.AddValidationRulesForBatteryCapacity(nameof(BatteryCapacity), () => BatteryCapacity,
                () => SelectedBattery?.Value,
                () => Device, 1, int.MaxValue);
            }
        }

        private bool IsChoosingBatteriesAllowed()
        {
            return UIDeviceRules.IsBatteryChangeFiorentiniExplorerMiniSupported(Device.Model)
                            && UIDeviceRules.IsBatteryChangeMeterItaliaEcor4Supported(Device.Model);
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = BatteryM1CTR
                || BatteryM2CTR
                || BatteryM3CTR
                || BatteryM4CTR;
        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            LoadDemographicsData();

            IsBatteryEVCDSupported = Device.Model.Supports(UIModelParam.BATTERY_PRIMARY_CTR);
            IsBatteryModemSupported = Device.Model.Supports(UIModelParam.BATTERY_SECONDARY_CTR);
            if(UIDeviceRules.IsBatteryChangeFiorentiniHMSupported(Device.Model))
                SelectBattery(false, false);
            else
                SelectBattery(true, false);

            Validate();
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (args.PropertyName == nameof(IsBatteryEVCDToggled))
            {
                SelectBattery(true, false);
            }
            else if (args.PropertyName == nameof(IsBatteryModemToggled))
            {
                SelectBattery(false, true);
            }
        }

        private void SelectBattery(bool isEvcdSelected, bool isModemSelected)
        {
            if (MaskedChanges)
                return;

            if (Batteries.Count() == 0 || BatteriesType.Count() == 0)
                return;

            using var maskChanges = MaskChanges();

            IsBatteryEVCDToggled = isEvcdSelected;
            IsBatteryModemToggled = isModemSelected;

            IsSelectedBatteryTypeEditable = IsBatteryModemToggled && Device.Model.Supports(UIModelParam.BATTERY_SECONDARY_SINGLE_OR_DOUBLE_CTR);

            if (IsBatteryEVCDToggled)
            {
                SelectedBattery = Batteries.First(x => x.Value == DeviceBattery.M1);
                SelectedBatteryType = BatteriesType.First(x => x.Value == BatteryType.Single);
            }
            else if (IsBatteryModemToggled)
            {
                SelectedBattery = Batteries.First(x => x.Value == DeviceBattery.M4);
                SelectedBatteryType = BatteriesType.First(x => x.Value == BatteryType.Single);
            }
            else if (!IsBatteryEVCDToggled && !IsBatteryModemToggled)
            {
                SelectedBattery = null;
                SelectedBatteryType = null;
            }

            AssignBatteryCapacity();
        }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            ITMDevice contextDevice = UnitOfWork.Context.Stage.Device;

            bool cancel = false;

            if (UIDeviceRules.IsBatteryChangeAllowedInMaintenanceStatusOnlySupported(contextDevice.Model)
                && contextDevice.Status.Value != DeviceStatus.Maintenance)
            {
                Navigation.ShowErrorAsync(Resources.Comm.Resources.ErrorForBatteryChangeNotInMaintenanceStatus).ConfigureAwait(false);
                cancel = true;
            }

            e.Cancel = cancel;
        }

        private void AssignBatteryCapacity()
        {
            if (SelectedBattery?.Value == DeviceBattery.Battery0)
            {
                BatteryCapacity = Device.Battery0.Value?.InitialCapacity;
            }
            else if (SelectedBattery?.Value == DeviceBattery.Battery1)
            {
                BatteryCapacity = Device.Battery1.Value?.InitialCapacity;
            }
            else
                BatteryCapacity = null;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();
            IDeviceValues values = Activity.ValuesForWriting;

            BatteryChangeSettings settings = new BatteryChangeSettings();
            if (SelectedBattery is not null)
            {
                settings.Add(SelectedBattery.Value.Value, new BatteryInfo(null, BatteryCapacity, true, SelectedBatteryType.Value.Value));
            }
            settings.OperationDurationTotalMinutes = (ushort)0;

            values.BatteryChangeSettings.SetValue(settings);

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

        private TrnUIObservableCollection<DeviceBattery?> _batteries;
        public TrnUIObservableCollection<DeviceBattery?> Batteries
        {
            get => _batteries;
            set => SetProperty(ref _batteries, value);
        }

        private TrnUIValue<DeviceBattery?> _selectedBattery;
        public TrnUIValue<DeviceBattery?> SelectedBattery
        {
            get => _selectedBattery;
            set
            {
                SetProperty(ref _selectedBattery, value);
                Validate(nameof(SelectedBattery));
            }
        }

        private TrnUIObservableCollection<BatteryType?> _batteryType;
        public TrnUIObservableCollection<BatteryType?> BatteriesType
        {
            get => _batteryType;
            set => SetProperty(ref _batteryType, value);
        }

        private TrnUIValue<BatteryType?> _selectedBatteryType;
        public TrnUIValue<BatteryType?> SelectedBatteryType
        {
            get => _selectedBatteryType;
            set
            {
                SetProperty(ref _selectedBatteryType, value);
                Validate(nameof(SelectedBatteryType));
            }
        }

        private bool _isSelectedBatteryTypeEditable = true;
        public bool IsSelectedBatteryTypeEditable
        {
            get => _isSelectedBatteryTypeEditable;
            set => SetProperty(ref _isSelectedBatteryTypeEditable, value);
        }

        private int? _batteryCapacity;
        public int? BatteryCapacity
        {
            get => _batteryCapacity;
            set
            {
                SetProperty(ref _batteryCapacity, value);
                Validate(nameof(BatteryCapacity));
            }
        }

        private bool _isBatteryEVCDToggled;
        public bool IsBatteryEVCDToggled
        {
            get => _isBatteryEVCDToggled;
            set => SetProperty(ref _isBatteryEVCDToggled, value);
        }

        private bool _isBatteryEVCDSupported;
        public bool IsBatteryEVCDSupported
        {
            get => _isBatteryEVCDSupported;
            set => SetProperty(ref _isBatteryEVCDSupported, value);
        }

        private bool _isBatteryModemToggled;
        public bool IsBatteryModemToggled
        {
            get => _isBatteryModemToggled;
            set => SetProperty(ref _isBatteryModemToggled, value);
        }

        private bool _isBatteryModemSupported;
        public bool IsBatteryModemSupported
        {
            get => _isBatteryModemSupported;
            set => SetProperty(ref _isBatteryModemSupported, value);
        }

        public TrnTaskDelegateCommand FiorentiniHMM4Button1Command { get; protected set; }

        private async Task ExecuteFiorentiniHMM4Button1Async()
        {
            SequenceModelParam sequenceModelParam = new SequenceModelParam();
            sequenceModelParam = SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_START;
            _stackCurrentModelParam.Push(sequenceModelParam);

            try
            {
                await ProceedAsync(this);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
            finally
            {
                _stackCurrentModelParam.TryPop(out sequenceModelParam);
            }
        }

        public TrnTaskDelegateCommand FiorentiniHMM4Button2Command { get; protected set; }


        private async Task ExecuteFiorentiniHMM4Button2Async()
        {
            SequenceModelParam sequenceModelParam = new SequenceModelParam();
            sequenceModelParam = SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_INITIALIZE;
            _stackCurrentModelParam.Push(sequenceModelParam);
            SelectedBattery = Batteries.First(x => x.Value == DeviceBattery.M4);
            SelectedBatteryType = BatteriesType.First(x => x.Value == BatteryType.Single);
            try
            {
                await ProceedAsync(this);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
            finally
            {
                _stackCurrentModelParam.TryPop(out sequenceModelParam);
            }
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            _stackCurrentModelParam.TryPeek(out SequenceModelParam sequenceParam);
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(sequenceParam);
            Activity.ClearSequence(sequence.Id, true);
            return sequence;
        }

        private bool _batteryM1CTR;
        public bool BatteryM1CTR
        {
            get => _batteryM1CTR;
            set
            {
                SetProperty(ref _batteryM1CTR, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _batteryM2CTR;
        public bool BatteryM2CTR
        {
            get => _batteryM2CTR;
            set
            {
                SetProperty(ref _batteryM2CTR, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _batteryM3CTR;
        public bool BatteryM3CTR
        {
            get => _batteryM3CTR;
            set
            {
                SetProperty(ref _batteryM3CTR, value);
                AssignIsProceedEnabled();
            }
        }

        private bool _batteryM4CTR;
        public bool BatteryM4CTR
        {
            get => _batteryM4CTR;
            set
            {
                SetProperty(ref _batteryM4CTR, value);
                AssignIsProceedEnabled();
            }
        }
    }
}
