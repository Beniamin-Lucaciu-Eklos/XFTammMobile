using System;
using System.Collections.Concurrent;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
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
    public class GasBatteryChangeForMeterPageViewModel : DeviceActivityBaseViewModel, IPendingCapable
    {
        private static ConcurrentStack<SequenceModelParam> _stackCurrentModelParam;

        public GasBatteryChangeForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.BatteryChange)
        {
            _stackCurrentModelParam = new ConcurrentStack<SequenceModelParam>();
            _stackCurrentModelParam.Push(SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH);
            InitializeAndRevokeAuthCommand = new TrnTaskDelegateCommand(ExecuteInitializeAndRevokeAuthAsync);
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

            //TMBL [CR-67686]
            if (UIDeviceRules.IsBattery0ChangeSupported(Device.Model))
            {
                Batteries.Add(DeviceBattery.Battery0, Resources.Client.Resources.Batteries_First);
            }

            if (UIDeviceRules.IsBattery1ChangeSupported(Device.Model) || UIDeviceRules.IsBatteryChangeSiconiaNBIoTSupported(Device.Model))
            {
                Batteries.Add(DeviceBattery.Battery1, Resources.Client.Resources.Batteries_Communication);
            }

            if (UIDeviceRules.IsBatteryChangeItronGallusSupported(Device.Model) || UIDeviceRules.IsBatteryChangeAemEus169Supported(Device.Model))
            {
                Batteries.Add(DeviceBattery.Battery0, Resources.Client.Resources.Batteries_First);
                Batteries.Add(DeviceBattery.Battery1, Resources.Client.Resources.Batteries_Second);
            }

            if (UIDeviceRules.IsBatteryChangeAemEus2169Supported(Device.Model) || UIDeviceRules.IsBatteryChangeAemEusGSMSupported(Device.Model))
            {
                Batteries.Add(DeviceBattery.Battery0, Resources.Client.Resources.Batteries_First);
            }

            if (UIDeviceRules.IsBatteryChangeRF1sVGDLMSSupported(Device.Model))
            {
                Batteries.Add(DeviceBattery.Battery0, Resources.Client.Resources.Batteria0);
                Batteries.Add(DeviceBattery.Battery1, Resources.Client.Resources.Batteria1);
            }

            if (Batteries.Count > 1)
            {
                Batteries.Insert(0, new TrnUIValue<DeviceBattery?>(null, string.Empty));
            }
        }

        protected override void AddRules()
        {
            base.AddRules();

            //TMBL [CR-67686]

            Rules.AddValidationRulesForSelectedBattery(nameof(SelectedBattery), () => SelectedBattery);

            Rules.AddValidationRulesForBatteryCapacity(nameof(BatteryCapacity), () => BatteryCapacity,
            () => SelectedBattery?.Value,
            () => Device, 1, int.MaxValue);

            Rules.AddValidationRulesForBatteryChangeDurationMinutes(nameof(TotOperationDurationMinutes),
                () => TotOperationDurationMinutes, 1, ushort.MaxValue, () => Device);
        }

        //TMBL: Add to validation only for supported meters and move it to another viemodel
        private bool IsInitializeBatteryActivity()
        {
            return _stackCurrentModelParam.TryPeek(out SequenceModelParam sequenceParam)
                    && sequenceParam == SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH;
        }

        protected override async Task BindAsync()
        {
            LoadDemographicsData();

            await base.BindAsync();

            if (Batteries.Count == 1)
            {
                SelectedBattery = Batteries.First();
            }

            AssignBatteryCapacity();

            Validate();
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (args.PropertyName == nameof(SelectedBattery))
                SelectedBatteryValueChanged();
        }

        private async Task ExecuteInitializeAndRevokeAuthAsync()
        {
            SequenceModelParam sequenceModelParam = new SequenceModelParam();
            if (UIDeviceRules.IsBatteryChangeRF1sVGDLMSSupported(Device.Model))
            {
                sequenceModelParam = SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH;
                _stackCurrentModelParam.Push(sequenceModelParam);
            }
            else
            {
                sequenceModelParam = SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH;
                _stackCurrentModelParam.Push(sequenceModelParam);
            }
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

        private void SelectedBatteryValueChanged()
        {
            AssignBatteryCapacity();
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

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            _stackCurrentModelParam.TryPeek(out SequenceModelParam sequenceParam);
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(sequenceParam);
            Activity.ClearSequence(sequence.Id, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            BatteryChangeSettings settings = new BatteryChangeSettings();

            //TMBL TODO
            //if (!IsInitializeBatteryActivity())
//          {
                settings.Add(SelectedBattery.Value.Value, new BatteryInfo(BatteryCapacity, true));

                settings.OperationDurationTotalMinutes = TotOperationDurationMinutes is not null ? TotOperationDurationMinutes.Value : (ushort)0;
//          }

            values.BatteryChangeSettings.SetValue(settings);
        }

        public override async Task OnExecutionResultAsync(IDeviceActivityPerformEventArgs e)
        {
            try
            {
                if (UIDeviceRules.IsPendingActivityCountdownSupported(e.Activity.Device.Model))
                {
                    if (e.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable
                        && e.Activity.CurrentSequence.Id != SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH)
/*
//TMBL TODO
&& e.Activity.CurrentSequence.Id != SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH)*/
                    {
                        PendingActivityProgressParams progressParams = new PendingActivityProgressParams(
                            "PendingActivityinProgressBatteryChange".GetClientResource(),
                            TimeSpan.FromMinutes(TotOperationDurationMinutes.Value),
                            isActivityEndingCommandAllowed: UIDeviceRules.IsPendingActivityCountdownEndingCapabilitySupported(Activity.Device.Model),
                            vmActivity: null);

                        await PendingActivityInfo.StartCountdownAsync(progressParams);
                    }
                    else
                        await PendingActivityInfo.StopCountdownAsync();
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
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

        private ushort? _totOperationDurationMinutes;
        public ushort? TotOperationDurationMinutes
        {
            get => _totOperationDurationMinutes;
            set => SetProperty(ref _totOperationDurationMinutes, value);
        }

        private bool _isBatteryModemSupported;
        public bool IsBatteryModemSupported
        {
            get => _isBatteryModemSupported;
            set => SetProperty(ref _isBatteryModemSupported, value);
        }

        public TrnTaskDelegateCommand InitializeAndRevokeAuthCommand { get; protected set; }
    }
}
