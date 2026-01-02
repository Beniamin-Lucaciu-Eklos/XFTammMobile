using System;
using System.Threading.Tasks;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasDiagnosticsResetForMeterPageViewModel : DeviceActivityBaseViewModel
    {
        public GasDiagnosticsResetForMeterPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory, DeviceActivityCode.DiagnosticsReset)
        {
            CreateCommands();
        }

        private void CreateCommands()
        {
            ShowSigilloHWSwitchProgItronCorusViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgItronCorusDialogAsync);
            ShowSigilloHWSwitchProgTecnosystemPitagoraViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync);
            ShowSigilloHWSwitch11FiorentiniExplorerPlusViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitch11FiorentiniExplorerPlusDialogAsync);
            ShowSigilloHWSwitch11FiorentiniExplorerMiniViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitch11FiorentiniExplorerMiniDialogAsync);
            ShowSigilloHWEcorViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWEcorDialogAsync);
            ShowSigilloHWSwitchProgFastModusViewCommand = new TrnTaskDelegateCommand(ShowSigilloHWSwitchProgFastModusDialogAsync);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                Title = "DiagnosticsResetPageTitle".GetClientResource();
                base.OnInitialize(parameters);

                AssignIsProceedEnabled();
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

        }

        protected override async Task BindAsync()
        {
            await base.BindAsync();

            using (MaskChanges())
            {
            }
        }

        private void AssignIsProceedEnabled()
        {
            IsProceedEnabled = IsCurrentDiagnosticsToBeReset || IsMetrologicalEventToBeReset || IsNonMetrologicalEventToBeReset
                               || IsNotEnrolledListToBeReset || IsEnrolledListToBeReset || IsWhiteListToBeReset || IsBlackListToBeReset;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            ITMDevice device = Stage.Device;

            values.IsCurrentDiagnosticsToBeReset.SetValue(IsCurrentDiagnosticsToBeReset);
            values.IsMetrologicalEventToBeReset.SetValue(IsMetrologicalEventToBeReset);
            values.IsNonMetrologicalEventToBeReset.SetValue(IsNonMetrologicalEventToBeReset);

            values.IsNotEnrolledListToBeReset.SetValue(IsNotEnrolledListToBeReset);
            values.IsEnrolledListToBeReset.SetValue(IsEnrolledListToBeReset);
            values.IsWhiteListToBeReset.SetValue(IsWhiteListToBeReset);
            values.IsBlackListToBeReset.SetValue(IsBlackListToBeReset);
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

        private bool _isCurrentDiagnosticsToBeReset;
        public bool IsCurrentDiagnosticsToBeReset
        {
            get => _isCurrentDiagnosticsToBeReset;
            set { SetProperty(ref _isCurrentDiagnosticsToBeReset, value); AssignIsProceedEnabled(); }
        }

        private bool _isMetrologicalEventToBeReset;
        public bool IsMetrologicalEventToBeReset
        {
            get => _isMetrologicalEventToBeReset;
            set { SetProperty(ref _isMetrologicalEventToBeReset, value); AssignIsProceedEnabled(); }
        }

        private bool _isNonMetrologicalEventToBeReset;
        public bool IsNonMetrologicalEventToBeReset
        {
            get => _isNonMetrologicalEventToBeReset;
            set { SetProperty(ref _isNonMetrologicalEventToBeReset, value); AssignIsProceedEnabled(); }
        }

        private bool _isNotEnrolledListToBeReset;
        public bool IsNotEnrolledListToBeReset
        {
            get => _isNotEnrolledListToBeReset;
            set { SetProperty(ref _isNotEnrolledListToBeReset, value); AssignIsProceedEnabled(); }
        }

        private bool _isEnrolledListToBeReset;
        public bool IsEnrolledListToBeReset
        {
            get => _isEnrolledListToBeReset;
            set { SetProperty(ref _isEnrolledListToBeReset, value); AssignIsProceedEnabled(); }
        }

        private bool _isWhiteListToBeReset;
        public bool IsWhiteListToBeReset
        {
            get => _isWhiteListToBeReset;
            set { SetProperty(ref _isWhiteListToBeReset, value); AssignIsProceedEnabled(); }
        }

        private bool _isBlackListToBeReset;
        public bool IsBlackListToBeReset
        {
            get => _isBlackListToBeReset;
            set { SetProperty(ref _isBlackListToBeReset, value); AssignIsProceedEnabled(); }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgItronCorusViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgItronCorusDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgItronCorusDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgTecnosystemPitagoraViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitch11FiorentiniExplorerPlusViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitch11FiorentiniExplorerPlusDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitch11FiorentiniExplorerPlusDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitch11FiorentiniExplorerMiniViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitch11FiorentiniExplorerMiniDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitch11FiorentiniExplorerMiniDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWEcorViewCommand { get; protected set; }
        private async Task ShowSigilloHWEcorDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWEcorDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }

        public TrnTaskDelegateCommand ShowSigilloHWSwitchProgFastModusViewCommand { get; protected set; }

        private async Task ShowSigilloHWSwitchProgFastModusDialogAsync()
        {
            try
            {
                await Navigation.ShowSigilloHWSwitchProgFastModusDialogAsync();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                //intentionally not rethrown
            }
        }
    }
}
